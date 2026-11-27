using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Room;
using Draw___Guess.Services;

namespace Draw___Guess.Home;

public partial class FormHome : Form
{
    public FormHome()
    {
        InitializeComponent();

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

    public event Action? LogoutRequested;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;
        CenterBodyPanel();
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
        int availTop = pnlTop.Bottom;
        int availH = Math.Max(0, ClientSize.Height - availTop);
        int x = Math.Max(16, (ClientSize.Width - pnlBody.Width) / 2);
        int y = availTop + Math.Max(12, (availH - pnlBody.Height) / 2);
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
        string code = txtRoomCode.ActualText.Trim().ToUpperInvariant();
        if (code.Length != 6)
        {
            lblStatusError.Text = "Mã phòng phải gồm đúng 6 ký tự.";
            return;
        }

        btnJoin.Enabled = false;
        lblStatusError.Text = string.Empty;
        try
        {
            if (RoomService is MockRoomService mock)
            {
                mock.SetLocalPlayer(CurrentUsername, CurrentAvatarIndex, isHost: false);
            }
            bool ok = await RoomService.JoinRoomAsync(code);
            if (!ok)
            {
                lblStatusError.Text = "Không tìm thấy phòng hoặc mã phòng không hợp lệ.";
                return;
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
        using var room = new FormRoom
        {
            RoomService = RoomService,
            RoomCode = roomCode,
            Username = CurrentUsername,
            AvatarIndex = CurrentAvatarIndex,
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

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        LogoutRequested?.Invoke();
        Close();
    }
}
