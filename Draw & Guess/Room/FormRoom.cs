using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

public partial class FormRoom : Form
{
    private string _roomCode = "ABC123";
    private bool _isHost = true;
    private bool _inGame;
    private RoomSettings _currentSettings = new();
    private IReadOnlyList<PlayerInfo> _currentPlayers = [];

    public FormRoom()
    {
        InitializeComponent();

        btnLeave.Click += BtnLeave_Click;
        btnSettings.Click += BtnSettings_Click;
        ucRoomSettings.CreateClicked += UcRoomSettings_CreateClicked;
        ucRoomSettings.StartClicked += UcRoomSettings_StartClicked;
        ucRoomSettings.CloseClicked += UcRoomSettings_CloseClicked;
    }

    private bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IRoomService RoomService { get; set; } = new MockRoomService();

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IGameService GameService { get; set; } = new MockGameService();

    [Category("DrawGuess"), DefaultValue("ABC123")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string RoomCode
    {
        get => _roomCode;
        set
        {
            _roomCode = string.IsNullOrWhiteSpace(value) ? "ABC123" : value.Trim().ToUpperInvariant();
            lblRoomCode.Text = $"Phòng: {_roomCode}";
        }
    }

    [Category("DrawGuess"), DefaultValue("Nhóm 6")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Username
    {
        get => lblUsername.Text;
        set => lblUsername.Text = string.IsNullOrWhiteSpace(value) ? "Nhóm 6" : value;
    }

    [Category("DrawGuess"), DefaultValue(5)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int AvatarIndex
    {
        get => avatarUser.AvatarIndex;
        set => avatarUser.AvatarIndex = value;
    }

    [Category("DrawGuess"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsHost
    {
        get => _isHost;
        set
        {
            _isHost = value;
            ucRoomSettings.IsHost = value;
            btnSettings.Visible = value;
            if (!value && ucRoomSettings.Visible)
            {
                ucRoomSettings.Visible = false;
                ucGameBoard.Visible = true;
            }
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsRoomCreated
    {
        get => ucRoomSettings.IsRoomCreated;
        set => ucRoomSettings.IsRoomCreated = value;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;

        RoomService.PlayersChanged += OnPlayersChanged;
        RoomService.ChatReceived += OnChatReceived;
        GameService.StrokeReceived += OnStrokeReceived;

        if (RoomService is NetworkBackend net)
        {
            net.RoundStarted += OnNetworkRoundStarted;
            net.DrawerWordReceived += OnNetworkDrawerWordReceived;
            net.TimerTicked += OnNetworkTimerTicked;
            net.RoundEnded += OnNetworkRoundEnded;
            net.CanvasCleared += OnNetworkCanvasCleared;
        }

        chatBox.MessageSubmitted += OnChatMessageSubmitted;
        ucGameBoard.Canvas.StrokeCompleted += s => GameService.SendStroke(s);
        ucGameBoard.Canvas.ClearRequested += () =>
        {
            if (RoomService is NetworkBackend netClient && netClient.IsConnected)
                _ = netClient.ClearCanvasAsync();
        };

        if (RoomService.CurrentPlayers.Count > 0)
        {
            OnPlayersChanged(RoomService.CurrentPlayers);
        }
        else if (RoomService is MockRoomService mockRoom)
        {
            mockRoom.SetLocalPlayer(Username, AvatarIndex, IsHost);
        }
        else
        {
            OnPlayersChanged(
            [
                new PlayerInfo
                {
                    Name = Username,
                    AvatarIndex = AvatarIndex,
                    IsSelf = true,
                    IsHost = IsHost
                }
            ]);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (!IsDesign)
        {
            RoomService.PlayersChanged -= OnPlayersChanged;
            RoomService.ChatReceived -= OnChatReceived;
            GameService.StrokeReceived -= OnStrokeReceived;

            if (RoomService is NetworkBackend net)
            {
                net.RoundStarted -= OnNetworkRoundStarted;
                net.DrawerWordReceived -= OnNetworkDrawerWordReceived;
                net.TimerTicked -= OnNetworkTimerTicked;
                net.RoundEnded -= OnNetworkRoundEnded;
                net.CanvasCleared -= OnNetworkCanvasCleared;
                if (net.IsConnected && !string.IsNullOrEmpty(net.CurrentRoomId))
                    _ = net.LeaveRoomAsync();
            }
            else if (RoomService is MockRoomService mockRoom)
            {
                mockRoom.LeaveRoom();
            }
        }
        base.OnFormClosed(e);
    }

    private void OnPlayersChanged(IReadOnlyList<PlayerInfo> players)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnPlayersChanged(players));
            return;
        }
        _currentPlayers = players;
        ucPlayerList.MaxPlayers = _currentSettings.MaxPlayers;
        ucPlayerList.SetPlayers(players, showScores: _inGame);
        lblPlayers.Text = $"{players.Count}/{_currentSettings.MaxPlayers} người";
        ucRoomSettings.UpdatePlayerCount(players.Count);
    }

    private void OnChatReceived(ChatMessage msg)
    {
        chatBox.AddMessage(msg);
    }

    private void OnStrokeReceived(Stroke stroke)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnStrokeReceived(stroke));
            return;
        }
        if (ucGameBoard.Canvas.IsReadOnly)
        {
            ucGameBoard.Canvas.ApplyRemoteStroke(stroke);
        }
    }

    private async void OnChatMessageSubmitted(string text)
    {
        if (IsDesign) return;
        bool correct = await GameService.SubmitGuessAsync(text);
        if (correct)
        {
            chatBox.AddMessage(new ChatMessage
            {
                Sender = Username,
                Text = "Đã đoán đúng từ!",
                IsCorrectGuess = true
            });
            ucGameBoard.SetState(HintMode.Hidden, string.Empty, isDrawer: false, chatBox: chatBox);
        }
        else
        {
            chatBox.AddMessage(new ChatMessage
            {
                Sender = Username,
                Text = text
            });
        }
    }

    private async void UcRoomSettings_CreateClicked(RoomSettings settings)
    {
        if (IsDesign) return;
        _currentSettings = settings;
        string code = await RoomService.CreateRoomAsync(settings);
        if (!string.IsNullOrWhiteSpace(code))
        {
            RoomCode = code;
        }
        lblPlayers.Text = $"{_currentPlayers.Count}/{settings.MaxPlayers} người";
        lblTime.Text = $"{settings.DrawTimeSeconds}s";
        lblRound.Text = $"Vòng 1/{settings.Rounds}";
        ucPlayerList.MaxPlayers = settings.MaxPlayers;
        ucRoomSettings.Visible = false;
        ucGameBoard.Visible = true;
    }

    private async void UcRoomSettings_StartClicked(RoomSettings settings)
    {
        if (IsDesign) return;
        if (_currentPlayers.Count < UcRoomSettings.MinPlayersToStart)
        {
            MessageBox.Show(
                $"Cần tối thiểu {UcRoomSettings.MinPlayersToStart} người chơi để bắt đầu.",
                "Chưa đủ người chơi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        _currentSettings = settings;
        if (RoomService is NetworkBackend net && net.IsConnected)
        {
            await net.StartGameAsync();
            return;
        }

        _inGame = true;
        lblTime.Text = $"{settings.DrawTimeSeconds}s";
        lblRound.Text = $"Vòng 1/{settings.Rounds}";

        ucRoomSettings.Visible = false;
        ucGameBoard.Visible = true;
        ucGameBoard.SetDrawerName(Username);
        ucGameBoard.SetState(HintMode.DrawerWord, "Con mèo", isDrawer: true, chatBox: chatBox);
        ucPlayerList.SetPlayers(_currentPlayers, showScores: true);
    }

    private void OnNetworkRoundStarted(Models.RoundStartPayload rs)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnNetworkRoundStarted(rs));
            return;
        }
        _inGame = true;
        ucRoomSettings.Visible = false;
        ucGameBoard.Visible = true;
        lblTime.Text = $"{rs.TimeSec}s";

        bool isDrawer = rs.DrawerName.Equals(Username, StringComparison.OrdinalIgnoreCase);
        ucGameBoard.SetDrawerName(rs.DrawerName);
        if (!isDrawer)
        {
            ucGameBoard.SetState(HintMode.GuesserHint, rs.Hint, isDrawer: false, chatBox: chatBox);
        }
    }

    private void OnNetworkDrawerWordReceived(string word)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnNetworkDrawerWordReceived(word));
            return;
        }
        ucGameBoard.SetState(HintMode.DrawerWord, word, isDrawer: true, chatBox: chatBox);
    }

    private void OnNetworkTimerTicked(int remaining)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnNetworkTimerTicked(remaining));
            return;
        }
        lblTime.Text = $"{remaining}s";
    }

    private void OnNetworkRoundEnded(Models.RoundEndPayload re)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnNetworkRoundEnded(re));
            return;
        }
        chatBox.AddMessage(new ChatMessage
        {
            Sender = "Hệ thống",
            Text = $"Hết vòng! Từ đúng là: {re.Word}",
            IsSystem = true
        });
    }

    private void OnNetworkCanvasCleared()
    {
        if (InvokeRequired)
        {
            BeginInvoke(OnNetworkCanvasCleared);
            return;
        }
        ucGameBoard.Canvas.Clear();
    }

    private void BtnSettings_Click(object? sender, EventArgs e)
    {
        if (IsDesign || !_isHost) return;
        bool showSettings = !ucRoomSettings.Visible;
        ucRoomSettings.Visible = showSettings;
        ucGameBoard.Visible = !showSettings;
        if (showSettings)
        {
            ucRoomSettings.Show();
        }
    }

    private void UcRoomSettings_CloseClicked()
    {
        if (IsDesign) return;
        ucRoomSettings.Visible = false;
        ucGameBoard.Visible = true;
    }

    private void BtnLeave_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        var res = MessageBox.Show(
            "Bạn có chắc chắn muốn rời phòng?",
            "Xác nhận rời phòng",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (res == DialogResult.Yes)
        {
            Close();
        }
    }
}
