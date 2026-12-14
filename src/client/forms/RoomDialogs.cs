using contracts.rooms;
using Draw___Guess.Networking;

namespace Draw___Guess.Home;

internal sealed class CreateRoomDialog : Form
{
    public CreateRoomRequest? Request { get; private set; }

    public CreateRoomDialog(string username)
    {
        Text = "Tạo phòng";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        // Co giãn theo nội dung để nhãn không bị xuống dòng và nút không bị tràn khi scale DPI.
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var name = new TextBox { Text = $"Phòng của {username}", MaxLength = 64, Width = 240, Anchor = AnchorStyles.Left | AnchorStyles.Right };
        var capacity = new NumericUpDown
        {
            Minimum = RoomRules.MinimumRoundPlayers, Maximum = RoomRules.MaximumPlayers, Value = 8,
            Width = 90, Anchor = AnchorStyles.Left
        };
        var rounds = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240, Anchor = AnchorStyles.Left | AnchorStyles.Right };
        rounds.Items.Add("Mỗi người vẽ một vòng");
        foreach (var count in Enumerable.Range(1, RoomRules.MaximumRounds))
            rounds.Items.Add(count);
        rounds.SelectedIndex = 0;

        var create = new Button { Text = "Tạo phòng", AutoSize = true };
        var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
        var actions = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Right, Margin = new Padding(0, 12, 0, 0)
        };
        actions.Controls.AddRange([cancel, create]);
        var layout = new TableLayoutPanel
        {
            ColumnCount = 2, RowCount = 4, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(16)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (int row = 0; row < 4; row++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(CreateFieldLabel("Tên phòng"), 0, 0);
        layout.Controls.Add(name, 1, 0);
        layout.Controls.Add(CreateFieldLabel("Số người tối đa"), 0, 1);
        layout.Controls.Add(capacity, 1, 1);
        layout.Controls.Add(CreateFieldLabel("Số vòng"), 0, 2);
        layout.Controls.Add(rounds, 1, 2);
        layout.Controls.Add(actions, 0, 3);
        layout.SetColumnSpan(actions, 2);
        Controls.Add(layout);
        AcceptButton = create;
        CancelButton = cancel;

        create.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                name.Focus();
                return;
            }

            Request = new CreateRoomRequest(name.Text.Trim(), (int)capacity.Value, rounds.SelectedItem as int?);
            DialogResult = DialogResult.OK;
        };
    }

    private static Label CreateFieldLabel(string text) => new()
    {
        Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 12, 6)
    };
}

internal sealed class RoomBrowser : Form
{
    private readonly GameConnection _connection;
    private readonly ListBox _rooms = new() { Dock = DockStyle.Fill };
    private readonly Button _join = new() { Text = "Tham gia", AutoSize = true, Enabled = false };
    private readonly Button _copy = new() { Text = "Sao chép ID", AutoSize = true, Enabled = false };
    private readonly Label _status = new() { Dock = DockStyle.Top, Height = 25, TextAlign = ContentAlignment.MiddleLeft };
    private int _version;

    private sealed record RoomEntry(RoomSnapshot Snapshot)
    {
        public override string ToString()
            => $"{Snapshot.Name}  ·  {Snapshot.Players.Count}/{Snapshot.MaxPlayers}" +
                (Snapshot.IsPlaying ? "  ·  Đang chơi" : string.Empty);
    }

    public Guid? SelectedRoomId { get; private set; }
    private RoomSnapshot? Selected => (_rooms.SelectedItem as RoomEntry)?.Snapshot;

    public RoomBrowser(GameConnection connection)
    {
        _connection = connection;
        Text = "Danh sách phòng";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 335);
        var refresh = new Button { Text = "Làm mới", AutoSize = true };
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(6) };
        actions.Controls.AddRange([_join, _copy, refresh]);
        Controls.AddRange([_rooms, _status, actions]);

        _rooms.SelectedIndexChanged += (_, _) =>
        {
            _join.Enabled = Selected is { IsPlaying: false } room && room.Players.Count < room.MaxPlayers;
            _copy.Enabled = Selected is not null;
        };
        _join.Click += (_, _) => SelectRoom();
        _rooms.DoubleClick += (_, _) => SelectRoom();
        _copy.Click += (_, _) =>
        {
            if (Selected is { } room)
            {
                Clipboard.SetText(room.RoomId.ToString());
                _status.Text = "Đã sao chép ID phòng.";
            }
        };
        refresh.Click += async (_, _) => await RefreshAsync();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _connection.Notification += OnNotification;
        await RefreshAsync();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _connection.Notification -= OnNotification;
        base.OnFormClosed(e);
    }

    private async Task RefreshAsync()
    {
        var version = ++_version;
        try
        {
            var rooms = await _connection.GetRoomsAsync();
            if (!IsDisposed && version == _version)
                SetRooms(rooms);
        }
        catch (Exception exception)
        {
            if (!IsDisposed && version == _version)
                _status.Text = ServerRequestException.Describe(exception);
        }
    }

    private void OnNotification(object notification)
    {
        if (notification is RoomSnapshot[] rooms)
        {
            _version++;
            SetRooms(rooms);
        }
        else if (notification is ConnectionStatus.Connected)
        {
            _ = RefreshAsync();
        }
        else if (notification is ConnectionStatus)
        {
            _version++;
            SetRooms([]);
            _status.Text = "Đã mất kết nối với máy chủ.";
        }
    }

    private void SetRooms(RoomSnapshot[] rooms)
    {
        var selected = Selected?.RoomId;
        _rooms.BeginUpdate();
        _rooms.Items.Clear();
        foreach (var room in rooms.OrderBy(room => room.Name))
        {
            var index = _rooms.Items.Add(new RoomEntry(room));
            if (room.RoomId == selected)
                _rooms.SelectedIndex = index;
        }
        _rooms.EndUpdate();
        _status.Text = rooms.Length == 0 ? "Chưa có phòng." : string.Empty;
    }

    private void SelectRoom()
    {
        if (_join.Enabled && Selected is { } room)
        {
            SelectedRoomId = room.RoomId;
            DialogResult = DialogResult.OK;
        }
    }
}
