using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Draw___Guess.Room;
using Draw___Guess.Services;

namespace Draw___Guess.Home;

public partial class FormHome : Form
{
    public FormHome()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);

        txtRoomCode.TextChanged += TxtRoomCode_TextChanged;
        txtRoomCode.KeyDown += TxtRoomCode_KeyDown;
        btnCreateRoom.Click += BtnCreateRoom_Click;
        btnJoin.Click += BtnJoin_Click;
        btnLogout.Click += BtnLogout_Click;
    }

    private bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IRoomService RoomService { get; set; } = new MockRoomService();

    [Category("DrawGuess"), DefaultValue("Nhóm 6")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string CurrentUsername
    {
        get => lblUsername.Text;
        set => lblUsername.Text = string.IsNullOrWhiteSpace(value) ? "Nhóm 6" : value;
    }

    [Category("DrawGuess"), DefaultValue(5)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CurrentAvatarIndex
    {
        get => avatarUser.AvatarIndex;
        set => avatarUser.AvatarIndex = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? CurrentAvatarBgColor
    {
        get => avatarUser.AvatarBgColor;
        set => avatarUser.AvatarBgColor = value;
    }

    public event Action? LogoutRequested;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;
        RoomService.PlayersChanged += OnPlayersChanged;
        SyncLocalAvatarFromRoom(RoomService.CurrentPlayers);
        CenterBodyPanel();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (!IsDesign)
        {
            RoomService.PlayersChanged -= OnPlayersChanged;
        }
        base.OnFormClosed(e);
    }

    private void OnPlayersChanged(System.Collections.Generic.IReadOnlyList<PlayerInfo> players)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => OnPlayersChanged(players));
            return;
        }
        SyncLocalAvatarFromRoom(players);
    }

    private void SyncLocalAvatarFromRoom(System.Collections.Generic.IReadOnlyList<PlayerInfo> players)
    {
        var self = players.FirstOrDefault(p => p.IsSelf);
        if (self == null) return;
        CurrentAvatarIndex = self.AvatarIndex;
        CurrentAvatarBgColor = self.AvatarBgColor;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (pnlBody != null && pnlTop != null)
        {
            CenterBodyPanel();
        }
    }

    private void CenterBodyPanel()
    {
        int w = ClientSize.Width;
        int h = ClientSize.Height;
        int headerH = lblTitle.Height + 6 + avatarRow.Height;
        int gap = Math.Clamp((h - headerH - pnlBody.Height) / 10, 16, 36);
        int totalH = headerH + gap + pnlBody.Height;
        int headerOffset = Math.Clamp(h / 16, 16, 44);
        int topY = Math.Max(42, (h - totalH) / 2 - headerOffset);

        lblTitle.Location = new Point((w - lblTitle.Width) / 2, topY);
        avatarRow.Location = new Point((w - avatarRow.Width) / 2, lblTitle.Bottom + 6);
        pnlTop.Height = avatarRow.Bottom + 8;

        int x = Math.Max(16, (w - pnlBody.Width) / 2);
        int y = Math.Max(avatarRow.Bottom + 16, avatarRow.Bottom + gap + headerOffset / 2);
        pnlBody.Location = new Point(x, y);
    }

    private void TxtRoomCode_TextChanged(object? sender, EventArgs e)
    {
        lblStatusError.Text = string.Empty;
        btnJoin.Enabled = txtRoomCode.ActualText.Trim().Length == 6;
    }

    private void TxtRoomCode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && btnJoin.Enabled)
        {
            e.SuppressKeyPress = true;
            btnJoin.PerformClick();
        }
    }

    private async void BtnCreateRoom_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        btnCreateRoom.Enabled = false;
        lblStatusError.Text = string.Empty;
        try
        {
            if (RoomService is MockRoomService mock)
            {
                mock.SetLocalPlayer(CurrentUsername, CurrentAvatarIndex, isHost: true);
            }
            string code = await RoomService.CreateRoomAsync(new RoomSettings());
            OpenRoom(code, isHost: true);
        }
        finally
        {
            btnCreateRoom.Enabled = true;
        }
    }

    private async void BtnJoin_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        string code = txtRoomCode.ActualText.Trim().ToLowerInvariant();
        if (code.Length != 6)
        {
            lblStatusError.Text = "Mã phòng phải gồm đúng 6 ký tự.";
            return;
        }

        btnJoin.Enabled = false;
        lblStatusError.Text = string.Empty;
        try
        {
            bool ok = await RoomService.JoinRoomAsync(code);
            if (!ok)
            {
                lblStatusError.Text = "Không tìm thấy phòng hoặc mã phòng không hợp lệ.";
                return;
            }
            if (RoomService is MockRoomService mock && !mock.CurrentPlayers.Any(p => p.IsSelf))
            {
                string safeName = string.IsNullOrWhiteSpace(CurrentUsername) ? "Người chơi" : CurrentUsername.Trim();
                mock.JoinPlayer(safeName, isHost: false, isSelf: true);
            }
            OpenRoom(code, isHost: false);
        }
        finally
        {
            btnJoin.Enabled = txtRoomCode.ActualText.Trim().Length == 6;
        }
    }

    private void OpenRoom(string roomCode, bool isHost)
    {
        var self = RoomService.CurrentPlayers.FirstOrDefault(p => p.IsSelf);
        if (self != null)
        {
            CurrentAvatarIndex = self.AvatarIndex;
            CurrentAvatarBgColor = self.AvatarBgColor;
        }
        using var room = new FormRoom
        {
            RoomService = RoomService,
            RoomCode = roomCode,
            Username = CurrentUsername,
            AvatarIndex = self?.AvatarIndex ?? CurrentAvatarIndex,
            AvatarBgColor = self?.AvatarBgColor ?? CurrentAvatarBgColor,
            IsHost = isHost,
            IsRoomCreated = isHost
        };
        Hide();
        room.ShowDialog(this);
        if (!IsDisposed)
        {
            Show();
        }
    }

    private bool _isLoggingOut;

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        _isLoggingOut = true;
        LogoutRequested?.Invoke();
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!IsDesign && !_isLoggingOut && e.CloseReason == CloseReason.UserClosing)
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
