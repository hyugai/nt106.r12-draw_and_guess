using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

public partial class FormRoom : Form
{
    private string _roomCode = "abc123";
    private bool _isHost = true;
    private bool _inGame;
    private RoomSettings _currentSettings = new();
    private IReadOnlyList<PlayerInfo> _currentPlayers = [];
    private string _currentDrawerName = string.Empty;

    public FormRoom()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);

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

    [Category("DrawGuess"), DefaultValue("abc123")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string RoomCode
    {
        get => _roomCode;
        set
        {
            _roomCode = string.IsNullOrWhiteSpace(value) ? "abc123" : value.Trim().ToLowerInvariant();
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

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? AvatarBgColor
    {
        get => avatarUser.AvatarBgColor;
        set => avatarUser.AvatarBgColor = value;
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
                SetSettingsOverlayVisible(false);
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
        GameService.DrawerRoundStarted += OnDrawerRoundStarted;
        GameService.GuesserRoundStarted += OnGuesserRoundStarted;

        chatBox.MessageSubmitted += OnChatMessageSubmitted;
        ucGameBoard.Canvas.StrokeCompleted += s => GameService.SendStroke(s);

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
                    AvatarBgColor = AvatarBgColor,
                    IsSelf = true,
                    IsHost = IsHost
                }
            ]);
        }

        ucRoomSettings.LoadSettings(_currentSettings, _currentPlayers.Count, _isHost, IsRoomCreated);
        SyncRoomHeader(_currentSettings);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (!IsDesign)
        {
            RoomService.PlayersChanged -= OnPlayersChanged;
            RoomService.ChatReceived -= OnChatReceived;
            GameService.StrokeReceived -= OnStrokeReceived;
            GameService.DrawerRoundStarted -= OnDrawerRoundStarted;
            GameService.GuesserRoundStarted -= OnGuesserRoundStarted;

            if (RoomService is MockRoomService mockRoom)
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
        var self = players.FirstOrDefault(p => p.IsSelf);
        if (self != null)
        {
            AvatarIndex = self.AvatarIndex;
            AvatarBgColor = self.AvatarBgColor;
        }
        ucPlayerList.SetPlayers(players, showScores: _inGame);
        SyncCurrentDrawer(players);
        SyncRoomHeader(_currentSettings);
        ucRoomSettings.UpdatePlayerCount(players.Count);
    }

    private void SyncCurrentDrawer(IReadOnlyList<PlayerInfo> players)
    {
        var activeDrawer = players.FirstOrDefault(p => p.IsDrawing);
        if (activeDrawer != null && !string.IsNullOrWhiteSpace(activeDrawer.Name))
        {
            _currentDrawerName = activeDrawer.Name;
            ucGameBoard.SetDrawerName(activeDrawer.Name);
            return;
        }

        if (!_inGame)
        {
            _currentDrawerName = string.Empty;
            ucGameBoard.SetDrawerName(string.Empty);
        }
        else if (!string.IsNullOrWhiteSpace(_currentDrawerName))
        {
            ucGameBoard.SetDrawerName(_currentDrawerName);
        }
    }

    private string ResolveCurrentDrawerName(string fallback)
    {
        string? activeDrawer = _currentPlayers.FirstOrDefault(p => p.IsDrawing)?.Name;
        if (!string.IsNullOrWhiteSpace(activeDrawer))
            return activeDrawer;
        if (!string.IsNullOrWhiteSpace(_currentDrawerName))
            return _currentDrawerName;
        return fallback;
    }

    private void SyncRoomHeader(RoomSettings settings)
    {
        ucPlayerList.MaxPlayers = settings.MaxPlayers;
        lblPlayers.Text = $"{_currentPlayers.Count}/{settings.MaxPlayers} người";
        lblTime.Text = $"{settings.DrawTimeSeconds}s";
        lblRound.Text = $"Vòng 1/{settings.Rounds}";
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
        SyncRoomHeader(settings);
        string code = await RoomService.CreateRoomAsync(settings);
        if (!string.IsNullOrWhiteSpace(code))
        {
            RoomCode = code;
        }
        SyncRoomHeader(settings);
        SetSettingsOverlayVisible(false);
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
        _inGame = true;
        var designatedDrawer = _currentPlayers.FirstOrDefault(p => p.IsDrawing)
            ?? _currentPlayers.FirstOrDefault(p => p.IsSelf);
        bool isLocalDrawer = designatedDrawer?.IsSelf ?? true;
        _currentDrawerName = !string.IsNullOrWhiteSpace(designatedDrawer?.Name)
            ? designatedDrawer.Name
            : Username;

        SyncRoomHeader(settings);

        SetSettingsOverlayVisible(false);
        ucPlayerList.SetPlayers(_currentPlayers, showScores: true);
        await GameService.StartRoundAsync(settings, _currentDrawerName, isLocalDrawer);
    }

    private void OnDrawerRoundStarted(DrawerRoundStartPayload payload)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnDrawerRoundStarted(payload));
            return;
        }
        bool startedNewGame = !_inGame;
        _inGame = true;
        if (ucRoomSettings.Visible)
        {
            SetSettingsOverlayVisible(false);
        }
        if (startedNewGame)
        {
            ucPlayerList.SetPlayers(_currentPlayers, showScores: true);
        }
        string drawerName = ResolveCurrentDrawerName(Username);
        ucGameBoard.SetDrawerRound(payload, drawerName, chatBox);
    }

    private void OnGuesserRoundStarted(GuesserRoundStartPayload payload)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnGuesserRoundStarted(payload));
            return;
        }
        bool startedNewGame = !_inGame;
        _inGame = true;
        if (ucRoomSettings.Visible)
        {
            SetSettingsOverlayVisible(false);
        }
        if (startedNewGame)
        {
            ucPlayerList.SetPlayers(_currentPlayers, showScores: true);
        }
        string drawerName = ResolveCurrentDrawerName("Người vẽ");
        ucGameBoard.SetGuesserRound(payload, drawerName, chatBox);
    }

    private void BtnSettings_Click(object? sender, EventArgs e)
    {
        if (IsDesign || !_isHost) return;
        SetSettingsOverlayVisible(!ucRoomSettings.Visible);
    }

    private void UcRoomSettings_CloseClicked()
    {
        if (IsDesign) return;
        SetSettingsOverlayVisible(false);
    }

    private void SetSettingsOverlayVisible(bool showSettings)
    {
        pnlCenter.SuspendLayout();
        try
        {
            if (showSettings)
            {
                ucRoomSettings.LoadSettings(_currentSettings, _currentPlayers.Count, _isHost, IsRoomCreated);
                ucRoomSettings.BringToFront();
            }
            else
            {
                ucGameBoard.BringToFront();
            }
            ucRoomSettings.Visible = showSettings;
            ucGameBoard.Visible = !showSettings;
        }
        finally
        {
            pnlCenter.ResumeLayout(true);
            if (showSettings)
            {
                ucRoomSettings.PerformLayout();
                ucRoomSettings.Focus();
                ucRoomSettings.Refresh();
            }
        }
    }

    private bool _isLeavingRoom;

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
            _isLeavingRoom = true;
            Close();
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Z) &&
            ucGameBoard.Visible &&
            !ucGameBoard.Canvas.IsReadOnly &&
            ActiveControl is not TextBoxBase)
        {
            if (ucGameBoard.Canvas.RequestUndo())
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!IsDesign && !_isLeavingRoom && e.CloseReason == CloseReason.UserClosing)
        {
            var res = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát ứng dụng?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (res != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }
            Application.Exit();
        }
        base.OnFormClosing(e);
    }
}
