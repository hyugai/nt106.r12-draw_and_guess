using System.ComponentModel;
using contracts.rooms;
using Draw___Guess.Networking;
using Draw___Guess.Room;

namespace Draw___Guess.Home;

public partial class FormHome : Form
{
    private readonly GameConnection? _connection;
    private readonly ServerApi? _api;
    private readonly System.Windows.Forms.Timer _sessionTimer = new() { Interval = 1000 };
    private Draw___Guess.Controls.ProfileNameFitter? _profileName;
    private bool _busy;
    private string _notice = string.Empty;
    private bool _returning;

    public FormHome()
    {
        InitializeComponent();
        Icon = Draw___Guess.Theme.Theme.AppIcon;
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
    }

    internal FormHome(GameConnection connection, ServerApi api) : this()
    {
        _connection = connection;
        _api = api;
        lblUsername.Text = connection.Session.Username;
        avatarUser.AvatarIndex = Draw___Guess.Theme.Theme.AvatarIndexForUser(connection.Session.UserId);

        txtRoomCode.MaxLength = 36;
        txtRoomCode.PlaceholderText = "Nhập ID phòng…";
        txtRoomCode.TextChanged += (_, _) => UpdateActions();
        txtRoomCode.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && btnJoin.Enabled)
            {
                e.SuppressKeyPress = true;
                btnJoin.PerformClick();
            }
        };
        btnCreateRoom.Click += CreateRoom;
        btnJoin.Click += JoinRoom;
        btnLogout.Click += (_, _) => ReturnToLogin();
        btnBrowse.Click += BrowseRooms;
        btnHistory.Click += ShowHistory;

        _sessionTimer.Tick += CheckSession;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_connection is null)
            return;

        // The email tells apart Google accounts that share a name.
        Label? email = null;
        if (!string.IsNullOrEmpty(_connection.Session.Email))
        {
            email = new Label
            {
                Name = "lblEmail",
                Text = _connection.Session.Email,
                Font = Draw___Guess.Theme.FontLoader.GetFont(7.5F),
                ForeColor = Color.FromArgb(201, 196, 255),
                BackColor = Color.Transparent
            };
            pnlProfile.Controls.Add(email);
        }
        _profileName = new(pnlProfile, lblUsername, btnLogout, detail: email);
        _profileName.Fit(maxExtraWidth: lblUsername.Width);
        WindowState = FormWindowState.Maximized;
        _connection.Notification += OnNotification;
        _sessionTimer.Start();
        UpdateActions();
        CenterBodyPanel();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (_connection is not null)
            _connection.Notification -= OnNotification;
        _sessionTimer.Dispose();
        base.OnFormClosed(e);
    }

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

    private void ReturnToLogin()
    {
        _returning = true;
        Close();
    }

    private void CheckSession(object? sender, EventArgs e)
    {
        if (_connection?.IsExpired == true)
            ReturnToLogin();
    }

    private void UpdateActions()
    {
        var online = _connection?.IsConnected == true;
        statusOnline.IsOnline = online;
        statusOnline.StatusText = online ? "ONLINE" : "OFFLINE";
        btnCreateRoom.Enabled = btnBrowse.Enabled = online && !_busy;
        btnJoin.Enabled = online && !_busy && Guid.TryParse(txtRoomCode.ActualText.Trim(), out _);
    }

    private void OnNotification(object notification)
    {
        if (notification is not ConnectionStatus status)
            return;

        lblStatusError.Text = status switch
        {
            ConnectionStatus.Reconnecting => "Đang kết nối lại…",
            ConnectionStatus.Disconnected => "Mất kết nối. Hãy đăng nhập lại.",
            _ => _notice
        };
        CheckSession(this, EventArgs.Empty);
        if (!IsDisposed)
            UpdateActions();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (pnlBody is not null && pnlTop is not null)
            CenterBodyPanel();
    }

    private void CenterBodyPanel()
    {
        int avatarBottom = avatarRow.Bottom;
        pnlBody.Location = new Point(
            Math.Max(0, (pnlTop.ClientSize.Width - pnlBody.Width) / 2),
            Math.Max(avatarBottom + 16, avatarBottom + (pnlTop.ClientSize.Height - avatarBottom - pnlBody.Height) / 2));
    }

    private async void CreateRoom(object? sender, EventArgs e)
    {
        if (_connection?.IsConnected != true || _busy)
            return;

        using var settings = new CreateRoomDialog(_connection.Session.Username);
        if (settings.ShowDialog(this) == DialogResult.OK && settings.Request is { } request)
            await OpenRoomAsync(() => _connection.CreateRoomAsync(request));
    }

    private async void JoinRoom(object? sender, EventArgs e)
    {
        if (_connection is not null && Guid.TryParse(txtRoomCode.ActualText.Trim(), out var id))
            await OpenRoomAsync(() => _connection.JoinRoomAsync(id));
    }

    private async void BrowseRooms(object? sender, EventArgs e)
    {
        if (_connection?.IsConnected != true || _busy)
            return;

        using var browser = new RoomBrowser(_connection);
        if (browser.ShowDialog(this) == DialogResult.OK && browser.SelectedRoomId is { } id)
            await OpenRoomAsync(() => _connection.JoinRoomAsync(id));
    }

    private void ShowHistory(object? sender, EventArgs e)
    {
        if (_api is null || _connection is null)
            return;

        using var history = new MatchHistoryDialog(_api, _connection.Session);
        history.ShowDialog(this);
        if (history.SessionExpired)
            ReturnToLogin();
    }

    private async Task OpenRoomAsync(Func<Task<RoomSnapshot>> join)
    {
        if (_connection?.IsConnected != true || _busy)
            return;

        _busy = true;
        _notice = string.Empty;
        lblStatusError.Text = string.Empty;
        UpdateActions();
        RoomSnapshot? room = null;
        var pendingNotifications = new List<object>();
        void CaptureRoomNotification(object message)
        {
            if (message is not (RoomSnapshot[] or ConnectionStatus))
                pendingNotifications.Add(message);
        }

        _connection.Notification += CaptureRoomNotification;
        try
        {
            room = await join();
            _connection.Notification -= CaptureRoomNotification;
            if (!IsDisposed && _connection.IsConnected)
            {
                using var form = new FormRoom(_connection, room, pendingNotifications);
                ShowDialogMaximized(form);
                if (form.LostConnection && !IsDisposed)
                {
                    _notice = "Bạn đã rời phòng vì mất kết nối.";
                    if (_connection.IsConnected)
                        lblStatusError.Text = _notice;
                }
            }
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
                lblStatusError.Text = ServerRequestException.Describe(exception);
        }
        finally
        {
            _connection.Notification -= CaptureRoomNotification;
            if (room is not null && _connection.IsConnected)
            {
                try { await _connection.LeaveRoomAsync(room.RoomId); }
                catch (Exception exception)
                {
                    if (!IsDisposed)
                        lblStatusError.Text = ServerRequestException.Describe(exception);
                }
            }
            _busy = false;
            if (!IsDisposed)
                UpdateActions();
        }
    }

    private DialogResult ShowDialogMaximized(Form dialog)
    {
        dialog.StartPosition = FormStartPosition.CenterScreen;
        dialog.WindowState = FormWindowState.Maximized;
        void MaximizeOnLoad(object? _, EventArgs __)
        {
            dialog.Load -= MaximizeOnLoad;
            dialog.WindowState = FormWindowState.Maximized;
        }
        dialog.Load += MaximizeOnLoad;
        Hide();
        try
        {
            return dialog.ShowDialog();
        }
        finally
        {
            dialog.Load -= MaximizeOnLoad;
            if (!IsDisposed && !Disposing)
            {
                Show();
                WindowState = FormWindowState.Maximized;
            }
        }
    }
}
