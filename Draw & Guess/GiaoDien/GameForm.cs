using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Drawing;
using Draw___Guess.Models;
using Draw___Guess.Network;

namespace Draw___Guess.GiaoDien;

/// <summary>
/// Màn hình chơi chính – chia 3 cột dọc:
///   Left: Danh sách người chơi
///   Center: Canvas + Toolbar + Header từ khóa
///   Right: Khung chat
/// Responsive theo kích thước cửa sổ.
/// </summary>
public partial class GameForm : Form
{
    // ── Networking ──
    private readonly NetworkClient _client = new();
    private NetworkServer? _localServer;
    private Game.GameServer? _localGameServer;
    private DrawPanelNetworkBridge? _drawBridge;
    private string _sessionId = string.Empty;
    private string _roomId = string.Empty;
    private string? _pendingCreateRoomName;
    private int _pendingCreateMaxPlayers;
    private string? _pendingJoinRoomId;
    private bool _isFreeDrawing;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Username { get; set; } = "Player";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string RoomId { get => _roomId; set { _roomId = value; UpdateTopBar(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsFreeDrawing
    {
        get => _isFreeDrawing;
        set
        {
            _isFreeDrawing = value;
            if (value)
            {
                _canvas.DrawPanel.IsDrawer = true;
                _canvas.StatusText = "Chế độ vẽ tự do";
                _canvas.WordHint = "TỰ DO VẼ";
            }
        }
    }

    public GameForm()
    {
        InitializeComponent();
        _canvas.DrawPanel.IsDrawer = true;
        InitializeToolButtons();
        InitPlayerList();
        WireEvents();
    }

    private void InitializeToolButtons()
    {
        string[] icons = ["▶", "🔇", "📋", "🎨", "🔗"];
        string[] tips = ["Bắt đầu game", "Âm thanh", "Sao chép mã phòng", "Vẽ tự do", "Chia sẻ phòng"];
        for (int i = 0; i < icons.Length; i++)
        {
            var btn = new RoundedButton
            {
                Text = icons[i],
                Size = new Size(30, 30),
                FillColor = Color.FromArgb(80, 255, 255, 255),
                HoverColor = Color.FromArgb(140, 255, 255, 255),
                CornerRadius = 6,
                Location = new Point(i * 34, 3),
                TabIndex = i
            };

            int index = i;
            btn.Click += (_, _) =>
            {
                switch (index)
                {
                    case 0: // Start Game
                        StartGame();
                        break;
                    case 2: // Copy Room ID
                        if (!string.IsNullOrEmpty(_roomId))
                        {
                            try { Clipboard.SetText(_roomId); MessageBox.Show($"Đã sao chép mã phòng: {_roomId}", "Thông báo"); }
                            catch { }
                        }
                        break;
                    case 3: // Toggle Free Drawing
                        IsFreeDrawing = !IsFreeDrawing;
                        break;
                }
            };
            _toolPanel.Controls.Add(btn);
        }
    }

    private void InitPlayerList()
    {
        _playerList.UpdatePlayers([
            new PlayerInfo { Username = "Nhóm 6", IsHost = true },
            new PlayerInfo { Username = "Người chơi 1", Score = 0 },
            new PlayerInfo { Username = "Người chơi 2", Score = 0 }
        ]);
    }

    // ══════════════════════════════════════════════════════════════════
    //  NETWORKING & EVENTS
    // ══════════════════════════════════════════════════════════════════

    private void WireEvents()
    {
        _client.OnPacketReceived += OnPacketReceived;
        _client.OnDisconnected += () => InvokeOnUi(() => _canvas.StatusText = "Đã mất kết nối.");

        _drawBridge = new DrawPanelNetworkBridge(
            _canvas.DrawPanel, _client,
            () => _roomId, () => _sessionId);

        _chat.MessageSent += (_, text) => SendChat(text);
        FormClosing += OnFormClosing;
    }

    /// <summary>Kết nối tới server TCP.</summary>
    public async Task<bool> ConnectToServerAsync(string host, int port, string username)
    {
        Username = username;
        _lblGroupName.Text = username;
        try
        {
            await _client.ConnectAsync(host, port);
            Send(PacketType.LoginRequest, new LoginRequestPayload { Username = username });
            return true;
        }
        catch (Exception ex)
        {
            _canvas.StatusText = $"Lỗi kết nối: {ex.Message}";
            return false;
        }
    }

    /// <summary>Kết nối tới server TCP (void overload giữ tính tương thích).</summary>
    public async void ConnectToServer(string host, int port, string username)
    {
        await ConnectToServerAsync(host, port, username);
    }

    /// <summary>Host server LAN cục bộ.</summary>
    public async Task HostLocalServerAsync(int port)
    {
        if (_localServer != null) return;
        _localServer = new NetworkServer();
        _localGameServer = new Game.GameServer(_localServer);
        await _localServer.StartAsync(port);
    }

    /// <summary>Host server LAN cục bộ (void overload giữ tính tương thích).</summary>
    public async void HostLocalServer(int port)
    {
        await HostLocalServerAsync(port);
    }

    public void JoinRoom(string roomId)
    {
        _pendingJoinRoomId = roomId;
        if (!string.IsNullOrEmpty(_sessionId))
        {
            Send(PacketType.JoinRoomRequest, new JoinRoomRequestPayload { RoomId = roomId });
        }
    }

    public void CreateRoom(string roomName, int maxPlayers)
    {
        _pendingCreateRoomName = roomName;
        _pendingCreateMaxPlayers = maxPlayers;
        if (!string.IsNullOrEmpty(_sessionId))
        {
            Send(PacketType.CreateRoomRequest, new CreateRoomRequestPayload
            {
                RoomName = roomName,
                MaxPlayers = maxPlayers
            });
        }
    }

    public void StartGame()
    {
        Send(PacketType.GameStart, new GameStartPayload());
    }

    // ── Packet handling ──

    private void OnPacketReceived(Packet packet) => InvokeOnUi(() => HandlePacket(packet));

    private void HandlePacket(Packet packet)
    {
        try
        {
            switch (packet.Type)
            {
                case PacketType.LoginResponse:
                    var login = Deserialize<LoginResponsePayload>(packet);
                    _sessionId = login.SessionId;
                    _canvas.StatusText = login.Success ? "Đăng nhập thành công." : login.Error;
                    if (login.Success)
                    {
                        if (!string.IsNullOrEmpty(_pendingCreateRoomName))
                        {
                            Send(PacketType.CreateRoomRequest, new CreateRoomRequestPayload
                            {
                                RoomName = _pendingCreateRoomName,
                                MaxPlayers = _pendingCreateMaxPlayers
                            });
                            _pendingCreateRoomName = null;
                        }
                        else if (!string.IsNullOrEmpty(_pendingJoinRoomId))
                        {
                            Send(PacketType.JoinRoomRequest, new JoinRoomRequestPayload { RoomId = _pendingJoinRoomId });
                            _pendingJoinRoomId = null;
                        }
                    }
                    break;

                case PacketType.CreateRoomResponse:
                    var created = Deserialize<CreateRoomResponsePayload>(packet);
                    if (created.Success) { _roomId = created.RoomId; UpdateTopBar(); }
                    else _canvas.StatusText = created.Error;
                    break;

                case PacketType.JoinRoomResponse:
                    var joined = Deserialize<JoinRoomResponsePayload>(packet);
                    if (joined.Success) { UpdatePlayers(joined.Players); _canvas.StatusText = "Đã vào phòng."; }
                    else _canvas.StatusText = joined.Error;
                    break;

                case PacketType.RoomPlayerUpdate:
                    UpdatePlayers(Deserialize<RoomPlayerUpdatePayload>(packet).Players);
                    break;

                case PacketType.ChatBroadcast:
                    var chat = Deserialize<ChatBroadcastPayload>(packet);
                    _chat.AppendMessage(
                        chat.IsSystem ? "[Hệ thống]" : chat.Username,
                        chat.Text,
                        chat.IsSystem ? Color.Gold : Color.White);
                    break;

                case PacketType.GuessCorrect:
                    var correct = Deserialize<GuessCorrectPayload>(packet);
                    _chat.AppendSystemMessage($"{correct.Username} đã đoán đúng (+{correct.Score})!");
                    break;

                case PacketType.GuessClose:
                    _chat.AppendSystemMessage("Gần đúng rồi!");
                    break;

                case PacketType.RoundStart:
                    var round = Deserialize<RoundStartPayload>(packet);
                    _canvas.DrawPanel.IsDrawer = round.DrawerName == Username;
                    _canvas.DrawPanel.ApplyRemoteClear();
                    _canvas.StatusText = $"{round.DrawerName} đang vẽ...";
                    _canvas.WordHint = round.Hint;
                    break;

                case PacketType.DrawerWord:
                    _canvas.WordHint = Deserialize<DrawerWordPayload>(packet).Word;
                    break;

                case PacketType.TimerTick:
                    var timer = Deserialize<TimerTickPayload>(packet);
                    Text = $"Draw & Guess — còn {timer.Remaining}s";
                    break;

                case PacketType.HintReveal:
                    _canvas.WordHint = Deserialize<HintRevealPayload>(packet).Hint;
                    break;

                case PacketType.RoundEnd:
                    var ended = Deserialize<RoundEndPayload>(packet);
                    _canvas.DrawPanel.IsDrawer = false;
                    _chat.AppendSystemMessage($"Hết lượt. Đáp án: {ended.Word}");
                    UpdatePlayers(ended.Scores);
                    break;

                case PacketType.GameOver:
                    var gameOver = Deserialize<GameOverPayload>(packet);
                    UpdatePlayers(gameOver.Rankings);
                    _chat.AppendSystemMessage("Trận đấu kết thúc.");
                    break;
            }
        }
        catch (JsonException)
        {
            _canvas.StatusText = "Lỗi dữ liệu từ server.";
        }
    }

    // ── Helpers ──

    private void SendChat(string text)
    {
        if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(_roomId))
            Send(PacketType.ChatMessage, new ChatMessagePayload { Text = text });
    }

    private void Send(PacketType type, object payload)
    {
        if (!_client.IsConnected) { _canvas.StatusText = "Chưa kết nối server."; return; }
        _ = _client.SendAsync(new Packet
        {
            Type = type,
            SenderId = _sessionId,
            RoomId = _roomId,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Payload = JsonSerializer.Serialize(payload)
        });
    }

    private static T Deserialize<T>(Packet p) =>
        JsonSerializer.Deserialize<T>(p.Payload) ?? throw new JsonException();

    private void UpdatePlayers(IEnumerable<PlayerInfo> players) =>
        _playerList.UpdatePlayers(players);

    private void UpdateTopBar()
    {
        if (_lblRoomName != null)
            _lblRoomName.Text = $"Phòng: {_roomId}";
    }

    private void InvokeOnUi(Action action)
    {
        if (IsDisposed || Disposing) return;
        if (InvokeRequired) BeginInvoke(action); else action();
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        _drawBridge?.Dispose();
        _client.Disconnect();
        _localGameServer?.Dispose();
        if (_localServer != null) _ = _localServer.StopAsync();
    }
}
