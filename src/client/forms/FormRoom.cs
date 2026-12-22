using contracts.gameplay;
using contracts.rooms;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

public partial class FormRoom : Form
{
    private readonly GameConnection? _connection;
    private readonly IReadOnlyList<object> _pendingNotifications = [];
    private RoomSnapshot? _room;
    private Guid? _matchId;
    private Guid _drawerId;
    private int _roundNumber;
    private int _totalRounds;
    private int _canvasSequence;
    private DateTimeOffset? _endsAt;
    private bool _roundActive;
    private bool _starting;
    private bool _guessing;
    private ProfileNameFitter? _profileName;
    private int _roomInfoWidth;
    private int _roomNameWidth;
    private bool _returning;

    // Tells the home screen why the player is back.
    internal bool LostConnection { get; private set; }
    private readonly HashSet<Guid> _correctGuesses = [];
    private IReadOnlyList<PlayerScore> _scores = [];
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 250 };

    public FormRoom()
    {
        InitializeComponent();
        Icon = Draw___Guess.Theme.Theme.AppIcon;
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
    }

    internal FormRoom(GameConnection connection, RoomSnapshot room, IReadOnlyList<object> pendingNotifications) : this()
    {
        _connection = connection;
        _room = room;
        _pendingNotifications = pendingNotifications;
        Text = $"Draw & Guess — {room.Name}";
        lblUsername.Text = connection.Session.Username;
        avatarUser.AvatarIndex = Draw___Guess.Theme.Theme.AvatarIndexForUser(connection.Session.UserId);
        var fullRoomId = room.RoomId.ToString();
        var roomIdDisplay = $"ID: {fullRoomId[..8]}…";
        lblRoomCode.Text = roomIdDisplay;
        lblRoomCode.Cursor = Cursors.Hand;
        new ToolTip().SetToolTip(lblRoomCode, $"ID phòng: {fullRoomId}\nBấm để sao chép");
        new ToolTip().SetToolTip(lblPlayers, room.Name);
        lblRoomCode.Click += async (_, _) =>
        {
            Clipboard.SetText(fullRoomId);
            ShowStatus($"Đã sao chép ID phòng: {fullRoomId}");
            lblRoomCode.Text = "Đã sao chép!";
            await Task.Delay(1500);
            if (!IsDisposed)
                lblRoomCode.Text = roomIdDisplay;
        };

        btnLeave.Click += (_, _) => ReturnToHome();
        btnSettings.Text = "Bắt đầu";
        btnSettings.Click += StartGame;
        ucGameBoard.Canvas.UseServerDrawing = true;
        ucGameBoard.Canvas.StrokeCompleted += SubmitStroke;
        ucGameBoard.Canvas.RedoRequested += SubmitStroke;
        ucGameBoard.Canvas.ClearRequested += () => SubmitCanvasAction(new(CanvasActionKind.Clear));
        ucGameBoard.Canvas.UndoRequested += () => SubmitCanvasAction(new(CanvasActionKind.Undo));
        chatBox.MessageSubmitted += SubmitGuess;
        _clock.Tick += (_, _) => UpdateClock();
        ResetBoard();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_connection is null)
            return;
        _roomInfoWidth = pnlRoomInfo.Width;
        _roomNameWidth = lblPlayers.Width;
        pnlRoomInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left; // placed by FitRoomInfo
        _profileName = new(pnlProfile, lblUsername, btnLeave, btnSettings);
        FitProfileName();
        WindowState = FormWindowState.Maximized;
        _connection.Notification += OnNotification;
        _clock.Start();
        UpdatePlayers();
        UpdateClock();
        foreach (var message in _pendingNotifications)
            OnNotification(message);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        FitProfileName();
    }

    // The start button moves left together with the profile panel, as long as the room info keeps its full width.
    private void FitProfileName()
    {
        if (_profileName is null)
            return;

        var gap = LogicalToDeviceUnits(8);
        _profileName.Fit(btnSettings.Left + _profileName.ExtraWidth - gap - (lblLogo.Right + gap + _roomInfoWidth));
        FitRoomInfo(gap);
    }

    // Keeps the room info between the logo and the buttons. In a narrow window the room name gives up its space.
    private void FitRoomInfo(int gap)
    {
        var left = lblLogo.Right + gap;
        var right = (IsHostInLobby ? btnSettings.Left : pnlProfile.Left) - gap;
        var width = Math.Min(_roomInfoWidth, Math.Max(_roomInfoWidth - _roomNameWidth, right - left));
        var change = width - pnlRoomInfo.Width;

        pnlRoomInfo.SetBounds(Math.Max(left, Math.Min((pnlTop.Width - width) / 2, right - width)),
            pnlRoomInfo.Top, width, pnlRoomInfo.Height);
        lblPlayers.Width += change;
        lblTime.Left += change;
        lblRound.Left += change;
    }

    private bool IsHostInLobby => _room is not null && _room.HostId == _connection?.Session.UserId && _matchId is null;

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_returning && e.CloseReason == CloseReason.UserClosing)
        {
            if (!Draw___Guess.Theme.Theme.ConfirmExitApplication())
            {
                e.Cancel = true;
                return;
            }
            Application.Exit();
        }
        base.OnFormClosing(e);
    }

    private void ReturnToHome()
    {
        _returning = true;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (_connection is not null)
            _connection.Notification -= OnNotification;
        _clock.Dispose();
        base.OnFormClosed(e);
    }

    private bool IsDrawer => _connection is not null && _drawerId == _connection.Session.UserId;
    private bool CanGuess => _roundActive && !IsDrawer && !_guessing && _connection?.IsConnected == true &&
        !_correctGuesses.Contains(_connection.Session.UserId);
    private bool CanChatInLobby => !_roundActive && !_guessing && _connection?.IsConnected == true;

    private void OnNotification(object message)
    {
        if (_room is null || IsDisposed)
            return;

        var roomId = _room.RoomId;
        switch (message)
        {
            case ConnectionStatus.Reconnecting or ConnectionStatus.Disconnected:
                LostConnection = true;
                ReturnToHome();
                break;
            case RoomSnapshot room when room.RoomId == roomId:
                _room = room;
                UpdatePlayers();
                break;
            case GameStartedNotification started when started.RoomId == roomId:
                _matchId = started.MatchId;
                _scores = started.Scores;
                _totalRounds = started.TotalRounds;
                _roundNumber = 0;
                ResetBoard();
                UpdatePlayers();
                break;
            case RoundStartedNotification round when round.RoomId == roomId && _matchId.HasValue:
                _roundNumber = round.RoundNumber;
                _totalRounds = round.TotalRounds;
                _drawerId = round.DrawerId;
                _endsAt = round.EndsAtUtc;
                _canvasSequence = 0;
                _correctGuesses.Clear();
                _roundActive = true;
                ucGameBoard.Canvas.Clear();
                ucGameBoard.SetDrawerName(round.DrawerUsername);
                ucGameBoard.SetState(HintMode.GuesserHint, round.HintMask, isDrawer: false);
                UpdateInput();
                UpdateClock();
                UpdatePlayers();
                break;
            case SecretWordAssignedNotification secret when secret.RoomId == roomId &&
                secret.RoundNumber == _roundNumber && _roundActive && IsDrawer:
                ucGameBoard.SetState(HintMode.DrawerWord, secret.SecretWord, isDrawer: true);
                break;
            case HintUpdatedNotification hint when hint.RoomId == roomId &&
                hint.RoundNumber == _roundNumber && _roundActive && !IsDrawer:
                ucGameBoard.SetState(HintMode.GuesserHint, hint.HintMask, isDrawer: false);
                break;
            case CanvasActionApplied canvas when canvas.RoomId == roomId &&
                canvas.MatchId == _matchId && canvas.RoundNumber == _roundNumber && _roundActive:
                ApplyCanvasAction(canvas);
                break;
            case GuessReceivedNotification guess when guess.RoomId == roomId && _roundActive:
                if (guess.IsCorrect)
                    _correctGuesses.Add(guess.SenderId);
                chatBox.AddMessage(new ChatMessage
                {
                    Sender = guess.SenderUsername, Text = guess.IsCorrect ? "Đã đoán đúng từ!" : guess.Text,
                    IsCorrectGuess = guess.IsCorrect
                });
                UpdateInput();
                UpdatePlayers();
                break;
            case RoomChatMessage chat when chat.RoomId == roomId:
                chatBox.AddMessage(new ChatMessage { Sender = chat.SenderUsername, Text = chat.Text });
                break;
            case ScoreUpdatedNotification scores when scores.RoomId == roomId:
                _scores = scores.Scores;
                UpdatePlayers();
                break;
            case RoundEndedNotification ended when ended.RoomId == roomId && ended.RoundNumber == _roundNumber:
                _scores = ended.Scores;
                _roundActive = false;
                _endsAt = null;
                ucGameBoard.SetState(HintMode.Hidden, string.Empty, isDrawer: false);
                ShowStatus(DescribeRound(ended));
                UpdateInput();
                UpdateClock();
                UpdatePlayers();
                break;
            case GameOverResult over when over.RoomId == roomId && over.MatchId == _matchId:
                _scores = over.Scores;
                FinishMatch();
                ShowStatus("Kết quả: " + string.Join(", ", over.Scores.Select(p => $"{p.Username}: {p.Score}")));
                ShowGameOverDialog(over.Scores);
                break;
            case MatchCancelledNotification cancelled when cancelled.RoomId == roomId && cancelled.MatchId == _matchId:
                _scores = [];
                FinishMatch();
                ShowStatus("Đã hủy trận đấu vì còn ít hơn 3 người chơi.");
                break;
        }
    }

    internal static string DescribeRound(RoundEndedNotification ended)
    {
        var leaders = ended.Scores.OrderByDescending(score => score.Score).Take(3)
            .Select(score => $"{score.Username} {score.Score}");
        return $"Hết vòng {ended.RoundNumber}. Đáp án: {ended.RevealedWord}. Dẫn đầu: {string.Join(", ", leaders)}";
    }

    private void FinishMatch()
    {
        _matchId = null;
        _roundNumber = 0;
        _totalRounds = 0;
        _room = _room! with { IsPlaying = false };
        ResetBoard();
        UpdatePlayers();
    }

    private void ShowGameOverDialog(IReadOnlyList<PlayerScore> scores)
    {
        if (IsDisposed || !Visible || scores.Count == 0 || _connection is null)
            return;

        using var dialog = new GameOverDialog(scores, _connection.Session.UserId);
        dialog.ShowDialog(this);
    }

    private void ResetBoard()
    {
        _roundActive = false;
        _endsAt = null;
        _drawerId = Guid.Empty;
        _correctGuesses.Clear();
        ucGameBoard.Canvas.Clear();
        ucGameBoard.SetDrawerName(string.Empty);
        ucGameBoard.SetState(HintMode.Hidden, string.Empty, isDrawer: false);
        UpdateInput();
        UpdateClock();
    }

    private void UpdateInput() => chatBox.IsInputEnabled = CanGuess || CanChatInLobby;

    private void UpdateClock()
    {
        if (_endsAt is { } endsAt)
            lblTime.Text = $"{Math.Max(0, Math.Ceiling((endsAt - DateTimeOffset.UtcNow).TotalSeconds))}s";
        else
            lblTime.Text = string.Empty;
    }

    private void UpdatePlayers()
    {
        if (_room is null || _connection is null)
            return;

        var room = _room;
        ucPlayerList.MaxPlayers = room.MaxPlayers;
        lblPlayers.Text = room.Name;
        var totalRounds = _totalRounds > 0 ? _totalRounds : (room.RoundCount ?? room.Players.Count);
        lblRound.Text = _roundNumber > 0
            ? $"Vòng {_roundNumber}/{totalRounds}"
            : $"Số vòng: {totalRounds}";
        btnSettings.Visible = IsHostInLobby;
        FitProfileName();
        avatarUser.ShowCrown = room.HostId == _connection.Session.UserId;
        btnSettings.Enabled = !_starting && _connection.IsConnected &&
            room.Players.Count >= RoomRules.MinimumRoundPlayers && !room.IsPlaying;
        btnSettings.Text = room.Players.Count < RoomRules.MinimumRoundPlayers
            ? $"Chờ {room.Players.Count}/{RoomRules.MinimumRoundPlayers}" : "Bắt đầu";

        var players = room.Players.Select(player => new PlayerInfo
        {
            Name = player.Username,
            AvatarIndex = Draw___Guess.Theme.Theme.AvatarIndexForUser(player.UserId),
            IsSelf = player.UserId == _connection.Session.UserId,
            IsHost = player.UserId == room.HostId,
            IsDrawing = _roundActive && player.UserId == _drawerId,
            Score = _scores.FirstOrDefault(score => score.UserId == player.UserId)?.Score ?? 0,
            HasGuessed = _correctGuesses.Contains(player.UserId)
        }).ToArray();
        ucPlayerList.SetPlayers(players, showScores: _scores.Count > 0);
    }

    private async void StartGame(object? sender, EventArgs e)
    {
        if (_connection is null || _room is null || !btnSettings.Enabled)
            return;
        _starting = true;
        UpdatePlayers();
        try { await _connection.StartGameAsync(_room.RoomId); }
        catch (Exception exception) { ShowStatus(ServerRequestException.Describe(exception)); }
        finally
        {
            _starting = false;
            if (!IsDisposed)
                UpdatePlayers();
        }
    }

    private async void SubmitGuess(string guess)
    {
        if (_room is null || _connection is null)
            return;

        if (_roundActive)
        {
            if (!CanGuess || _matchId is not { } matchId)
                return;
            _guessing = true;
            UpdateInput();
            try { await _connection.GuessAsync(_room.RoomId, matchId, _roundNumber, guess); }
            catch (Exception exception) { ShowStatus(ServerRequestException.Describe(exception)); }
            finally
            {
                _guessing = false;
                if (!IsDisposed)
                    UpdateInput();
            }
            return;
        }

        if (!CanChatInLobby)
            return;
        _guessing = true;
        UpdateInput();
        try { await _connection.SendChatAsync(_room.RoomId, guess); }
        catch (Exception exception) { ShowStatus(ServerRequestException.Describe(exception)); }
        finally
        {
            _guessing = false;
            if (!IsDisposed)
                UpdateInput();
        }
    }

    private void SubmitStroke(Stroke stroke)
    {
        if (stroke.Points.Count > 0)
            SubmitCanvasAction(CanvasWire.Encode(stroke), stroke);
    }

    // The hub runs the calls of one connection in order, so the next stroke need not wait for this one.
    private async void SubmitCanvasAction(CanvasAction action, Stroke? stroke = null)
    {
        if (!_roundActive || !IsDrawer || _room is null ||
            _connection?.IsConnected != true || _matchId is not { } matchId)
            return;

        var canvas = ucGameBoard.Canvas;
        var roundNumber = _roundNumber;
        if (stroke is not null)
            canvas.AddPending(stroke);
        try { await _connection.DrawAsync(_room.RoomId, matchId, roundNumber, action); }
        catch (Exception exception)
        {
            if (IsDisposed)
                return;
            if (stroke is not null)
                canvas.RemovePending(stroke);
            // A stroke that arrives just after the round ended needs no message.
            if (_matchId == matchId && _roundNumber == roundNumber && _roundActive)
                ShowStatus(ServerRequestException.Describe(exception));
        }
    }

    private void ApplyCanvasAction(CanvasActionApplied notification)
    {
        if (notification.Sequence <= _canvasSequence)
            return;
        if (notification.Sequence != _canvasSequence + 1)
        {
            MessageBox.Show(this, "Nét vẽ không đồng bộ. Bạn sẽ trở về màn hình chính.");
            ReturnToHome();
            return;
        }

        _canvasSequence = notification.Sequence;
        var canvas = ucGameBoard.Canvas;
        var action = notification.Action;
        if (action.Kind == CanvasActionKind.Clear)
        {
            canvas.Clear();
            return;
        }
        if (action.Kind == CanvasActionKind.Undo)
        {
            canvas.Undo();
            return;
        }

        if (IsDrawer)
            canvas.ConfirmOldestPending();
        canvas.ApplyRemoteStroke(CanvasWire.Decode(action));
    }

    private void ShowStatus(string text)
    {
        if (!IsDisposed)
            chatBox.AddMessage(new ChatMessage { Sender = "Hệ thống", Text = text, IsSystem = true });
    }
}
