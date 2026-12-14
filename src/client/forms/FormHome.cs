using System.ComponentModel;
using contracts.rooms;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Room;

namespace Draw___Guess.Home;

public partial class FormHome : Form
{
    private readonly GameConnection? _connection;
    private readonly ServerApi? _api;
    private readonly RoundedButton _browse = CreateActionButton("DANH SÁCH PHÒNG");
    private readonly RoundedButton _history = CreateActionButton("LỊCH SỬ TRẬN ĐẤU");
    private readonly System.Windows.Forms.Timer _sessionTimer = new() { Interval = 1000 };

    /// <summary>True khi người dùng bấm Đăng xuất (khác với đóng cửa sổ hay hết phiên).</summary>
    internal bool LogoutRequested { get; private set; }
    private bool _busy;

    public FormHome()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
    }

    internal FormHome(GameConnection connection, ServerApi api) : this()
    {
        _connection = connection;
        _api = api;
        lblUsername.Text = connection.Session.Username;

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
        btnLogout.Click += (_, _) =>
        {
            LogoutRequested = true;
            Close();
        };
        _browse.Click += BrowseRooms;
        _history.Click += ShowHistory;

        pnlBody.Controls.AddRange([_browse, _history]);
        _sessionTimer.Tick += CheckSession;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_connection is null)
            return;

        LayoutActionButtons();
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

    private void CheckSession(object? sender, EventArgs e)
    {
        if (_connection?.IsExpired == true)
            Close();
    }

    private void UpdateActions()
    {
        var online = _connection?.IsConnected == true;
        statusOnline.IsOnline = online;
        statusOnline.StatusText = online ? "ONLINE" : "OFFLINE";
        btnCreateRoom.Enabled = _browse.Enabled = online && !_busy;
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
            _ => string.Empty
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

    private static RoundedButton CreateActionButton(string text) => new()
    {
        Text = text,
        CornerRadius = 14,
        Cursor = Cursors.Hand,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
        ForeColor = Color.White,
        NormalColor = Color.FromArgb(47, 46, 148),
        HoverColor = Color.FromArgb(75, 72, 184),
        PressedColor = Color.FromArgb(36, 35, 118),
        IconType = ButtonIconType.None,
        UseVisualStyleBackColor = false
    };

    // Hai nút này tạo bằng code sau khi Designer đã scale theo font/DPI,
    // nên đặt vị trí theo các control đã scale thay vì toạ độ cứng.
    private void LayoutActionButtons()
    {
        _browse.FlatAppearance.BorderSize = 0;
        _history.FlatAppearance.BorderSize = 0;

        // Ô nhập mã phòng tự đổi chiều cao theo font sau khi scale,
        // nên căn nút Tham gia theo nó để hai cái nằm cùng một hàng.
        btnJoin.SetBounds(btnJoin.Left, txtRoomCode.Top, btnJoin.Width, txtRoomCode.Height);

        int gap = btnJoin.Left - txtRoomCode.Right;
        int width = (btnCreateRoom.Width - gap) / 2;
        int top = lblStatusError.Bottom + gap;
        int height = btnJoin.Height;

        _browse.Bounds = new Rectangle(btnCreateRoom.Left, top, width, height);
        _history.Bounds = new Rectangle(btnCreateRoom.Right - width, top, width, height);
    }

    private void CenterBodyPanel()
    {
        var avatar = pnlTop.PointToScreen(avatarRow.Location);
        int avatarBottom = PointToClient(avatar).Y + avatarRow.Height;
        pnlBody.Location = new Point(
            Math.Max(0, (ClientSize.Width - pnlBody.Width) / 2),
            Math.Max(avatarBottom + 16, pnlTop.Bottom + (ClientSize.Height - pnlTop.Bottom - pnlBody.Height) / 2));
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
            Close();
    }

    private async Task OpenRoomAsync(Func<Task<RoomSnapshot>> join)
    {
        if (_connection?.IsConnected != true || _busy)
            return;

        _busy = true;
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
                form.ShowDialog(this);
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
}
