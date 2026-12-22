using contracts.rooms;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Theme;
using ThemePalette = Draw___Guess.Theme.Theme;

namespace Draw___Guess.Home;

internal sealed class CreateRoomDialog : Form
{
    public CreateRoomRequest? Request { get; private set; }

    public CreateRoomDialog(string username)
    {
        Text = "Tạo phòng";
        Icon = ThemePalette.AppIcon;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(440, 380);
        MaximizeBox = MinimizeBox = false;
        BackColor = ThemePalette.Bg;
        Padding = new Padding(14);

        var card = ThemePalette.CreateCard(ThemePalette.Lavender, 22, new Padding(18, 14, 18, 14));
        var title = new Label
        {
            Text = "TẠO PHÒNG MỚI",
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = ThemePalette.Ink,
            Font = FontLoader.GetFont(14f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var name = new PlaceholderTextBox
        {
            Text = $"Phòng của {username}",
            PlaceholderText = "Nhập tên phòng…",
            MaxLength = RoomRules.MaximumNameLength,
            FillColor = Color.White,
            BorderColor = ThemePalette.Border,
            TextColor = ThemePalette.Ink,
            PlaceholderColor = Color.FromArgb(145, 143, 190),
            CornerRadius = 12,
            Dock = DockStyle.Fill,
            Height = 38
        };
        var capacity = new NumericUpDown
        {
            Minimum = RoomRules.MinimumRoundPlayers,
            Maximum = RoomRules.MaximumPlayers,
            Value = 8,
            BackColor = Color.White,
            ForeColor = ThemePalette.Ink,
            BorderStyle = BorderStyle.FixedSingle,
            Width = 90
        };
        var rounds = new ComboBox { Dock = DockStyle.Fill };
        ThemePalette.StyleOwnerDrawComboBox(rounds);
        rounds.Items.Add("Mỗi người vẽ một vòng");
        foreach (var count in Enumerable.Range(RoomRules.MinimumRounds, RoomRules.MaximumRounds - RoomRules.MinimumRounds + 1))
            rounds.Items.Add(count);
        rounds.SelectedIndex = 0;

        var hints = new ComboBox { Dock = DockStyle.Fill };
        ThemePalette.StyleOwnerDrawComboBox(hints);
        for (var count = RoomRules.MinimumInitialHints; count <= RoomRules.MaximumHints; count++)
            hints.Items.Add(count == 0 ? "0 chữ cái (không hiện lúc đầu)" : $"{count} chữ cái");
        hints.SelectedIndex = 0;

        var language = new ComboBox { Dock = DockStyle.Fill };
        ThemePalette.StyleOwnerDrawComboBox(language);
        language.Items.AddRange(["Tiếng Anh", "Tiếng Việt"]);
        language.SelectedIndex = 0;

        var create = ThemePalette.CreatePrimaryButton("Tạo phòng", 128);
        var cancel = ThemePalette.CreateSecondaryButton("Hủy", 96);
        cancel.DialogResult = DialogResult.Cancel;

        var actions = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Bottom,
            Height = 46,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 0)
        };
        actions.Controls.AddRange([cancel, create]);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 5,
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 4)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        layout.Controls.Add(MakeFieldLabel("Tên phòng"), 0, 0);
        layout.Controls.Add(name, 1, 0);
        layout.Controls.Add(MakeFieldLabel("Số người tối đa"), 0, 1);
        layout.Controls.Add(capacity, 1, 1);
        layout.Controls.Add(MakeFieldLabel("Số vòng"), 0, 2);
        layout.Controls.Add(rounds, 1, 2);
        layout.Controls.Add(MakeFieldLabel("Gợi ý ban đầu"), 0, 3);
        layout.Controls.Add(hints, 1, 3);
        layout.Controls.Add(MakeFieldLabel("Ngôn ngữ từ"), 0, 4);
        layout.Controls.Add(language, 1, 4);

        card.Controls.Add(layout);
        card.Controls.Add(actions);
        card.Controls.Add(title);
        Controls.Add(card);

        AcceptButton = create;
        CancelButton = cancel;
        FontLoader.ApplyFont(this);

        create.Click += (_, _) =>
        {
            var roomName = name.ActualText;
            if (string.IsNullOrWhiteSpace(roomName))
            {
                name.Focus();
                return;
            }

            var selectedLanguage = language.SelectedIndex == 1 ? WordLanguage.Vietnamese : WordLanguage.English;
            Request = new CreateRoomRequest(
                roomName.Trim(),
                (int)capacity.Value,
                rounds.SelectedItem as int?,
                RoomRules.MinimumInitialHints + Math.Max(0, hints.SelectedIndex),
                selectedLanguage);
            DialogResult = DialogResult.OK;
        };
    }

    private static Label MakeFieldLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        ForeColor = ThemePalette.Ink,
        Font = FontLoader.GetFont(10f, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleLeft
    };
}

internal sealed class RoomBrowser : Form
{
    private readonly GameConnection _connection;
    private readonly ListBox _rooms = new();
    private readonly RoundedButton _join = ThemePalette.CreatePrimaryButton("Tham gia", 120);
    private readonly RoundedButton _copy = ThemePalette.CreateSecondaryButton("Sao chép ID", 126);
    private readonly Label _status = new()
    {
        Dock = DockStyle.Top,
        Height = 26,
        ForeColor = ThemePalette.Ink,
        TextAlign = ContentAlignment.MiddleLeft
    };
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
        Icon = ThemePalette.AppIcon;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, 410);
        MinimumSize = new Size(480, 340);
        BackColor = ThemePalette.Bg;
        Padding = new Padding(14);

        _join.Enabled = false;
        _copy.Enabled = false;
        ThemePalette.StyleOwnerDrawListBox(_rooms);

        var card = ThemePalette.CreateCard(ThemePalette.Lavender, 22, new Padding(16, 12, 16, 12));
        var title = new Label
        {
            Text = "DANH SÁCH PHÒNG",
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = ThemePalette.Ink,
            Font = FontLoader.GetFont(14f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var listCard = ThemePalette.CreateCard(Color.White, 14, new Padding(8));
        listCard.BorderWidth = 1.5f;
        listCard.Controls.Add(_rooms);

        var refresh = ThemePalette.CreateAccentButton("Làm mới", 110);
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };
        actions.Controls.AddRange([_join, _copy, refresh]);

        card.Controls.Add(listCard);
        card.Controls.Add(_status);
        card.Controls.Add(title);
        card.Controls.Add(actions);
        Controls.Add(card);
        FontLoader.ApplyFont(this);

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
