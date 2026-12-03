# 📋 SPEC — Draw & Guess: Đặc tả Kỹ thuật Chi tiết

> **Dự án:** Draw & Guess (Vẽ & Đoán)
> **Nền tảng:** C# WinForms — .NET 10.0
> **Namespace:** `Draw___Guess`
> **Giao thức mạng:** TCP/IP Socket (Length-Prefix Framing)
> **Cập nhật:** 2026-10-29

---

## 1. TỔNG QUAN HỆ THỐNG

### 1.1 Mô tả
Game multiplayer qua mạng LAN/Internet: **một người vẽ** tranh theo từ khóa bí mật, **nhiều người đoán** qua chat. Giao tiếp Client ↔ Server hoàn toàn qua **TCP Socket**.

### 1.2 Kiến trúc tổng thể

```
┌──────────────────────────────────────────────────────────────┐
│                        SERVER                                │
│                                                              │
│  ┌─────────────┐  ┌──────────────┐  ┌─────────────────────┐ │
│  │ TcpListener  │  │ RoomManager  │  │ GameSessionManager  │ │
│  │ (port 9000)  │──│ (quản lý     │──│ (vòng chơi, từ      │ │
│  │              │  │  phòng)      │  │  khóa, điểm, timer) │ │
│  └──────┬───────┘  └──────────────┘  └─────────────────────┘ │
│         │                                                     │
│  ┌──────▼───────────────────────────────────────────┐        │
│  │ ClientSession Pool (ConcurrentDictionary)        │        │
│  │  - Session A: TcpClient + Stream + PlayerInfo    │        │
│  │  - Session B: TcpClient + Stream + PlayerInfo    │        │
│  │  - Session C: ...                                │        │
│  └──────────────────────────────────────────────────┘        │
└──────────────────────────────────────────────────────────────┘
         ▲               ▲               ▲
         │ TCP            │ TCP            │ TCP
         ▼               ▼               ▼
   ┌───────────┐   ┌───────────┐   ┌───────────┐
   │ CLIENT A  │   │ CLIENT B  │   │ CLIENT C  │
   │ (Drawer)  │   │ (Guesser) │   │ (Guesser) │
   │           │   │           │   │           │
   │ Drawing   │   │ Canvas    │   │ Canvas    │
   │ Board     │   │ (readonly)│   │ (readonly)│
   │ + Toolbar │   │ + Chat    │   │ + Chat    │
   └───────────┘   └───────────┘   └───────────┘
```

### 1.3 Nguyên tắc thiết kế
| Nguyên tắc | Chi tiết |
|---|---|
| **Anti-Cheat** | Từ khóa bí mật CHỈ gửi cho Drawer, không bao giờ gửi cho Guesser. Mọi so khớp đáp án diễn ra trên Server. |
| **Thread Safety** | Mọi cập nhật UI từ network thread phải qua `Control.Invoke()`. Stream gửi dùng `SemaphoreSlim` lock. |
| **Framing** | TCP là byte stream → dùng Length-Prefix 4 byte trước mỗi message để tránh dính/xé gói. |
| **Normalized Coords** | Tọa độ vẽ chuẩn hóa `[0.0 – 1.0]` để tương thích mọi kích thước màn hình. |

---

## 2. GIAO THỨC MẠNG (NETWORK PROTOCOL)

### 2.1 Frame Format (Length-Prefix Framing)

```
┌──────────────────────┬──────────────────────────────────┐
│ Length (4 bytes)      │ Payload (N bytes, JSON UTF-8)    │
│ Little-Endian Int32   │ Serialized Packet object         │
└──────────────────────┴──────────────────────────────────┘
```

**Đọc:** Đọc đúng 4 byte → parse thành `int length` → đọc đúng `length` byte → deserialize JSON.
**Ghi:** Serialize `Packet` → tính `byte[] payload` → ghi `BitConverter.GetBytes(payload.Length)` + `payload`.

### 2.2 Cấu trúc Packet

```csharp
public enum PacketType : int
{
    // === Xác thực ===
    LoginRequest        = 100,
    LoginResponse       = 101,

    // === Quản lý phòng ===
    RoomListRequest     = 200,
    RoomListResponse    = 201,
    CreateRoomRequest   = 202,
    CreateRoomResponse  = 203,
    JoinRoomRequest     = 204,
    JoinRoomResponse    = 205,
    LeaveRoom           = 206,
    RoomPlayerUpdate    = 207,  // broadcast danh sách người chơi trong phòng

    // === Vẽ ===
    DrawStroke          = 300,  // Drawer → Server → all Guessers
    DrawClear           = 301,  // Xóa canvas
    DrawFill            = 302,  // Flood-fill tại (x, y)
    CanvasSnapshot      = 303,  // Server gửi snapshot cho người mới vào

    // === Chat & Đoán ===
    ChatMessage         = 400,  // Client → Server (tin nhắn / câu đoán)
    ChatBroadcast       = 401,  // Server → Clients (broadcast chat)
    GuessCorrect        = 402,  // Server → Clients (thông báo đoán đúng)
    GuessClose          = 403,  // Server → 1 Client (gần đúng, riêng tư)

    // === Điều khiển Game ===
    GameStart           = 500,
    RoundStart          = 501,  // chỉ định Drawer + hint (dấu gạch)
    DrawerWord          = 502,  // Server → Drawer only (từ bí mật)
    TimerTick           = 503,  // đếm ngược mỗi giây
    HintReveal          = 504,  // mở thêm 1 chữ cái gợi ý
    RoundEnd            = 505,  // kết thúc lượt, công bố đáp án + điểm
    GameOver            = 506,  // kết thúc trận, bảng xếp hạng
}

public class Packet
{
    public PacketType Type { get; set; }
    public string SenderId { get; set; } = "";
    public string RoomId { get; set; } = "";
    public long Timestamp { get; set; }
    public string Payload { get; set; } = "";  // JSON con chứa dữ liệu cụ thể
}
```

### 2.3 Bảng tổng hợp PacketType

| Code | Tên | Hướng | Payload chứa gì |
|------|------|-------|------------------|
| 100 | `LoginRequest` | C→S | `{ "Username": "...", "Password": "..." }` |
| 101 | `LoginResponse` | S→C | `{ "Success": true, "SessionId": "...", "Error": "" }` |
| 200 | `RoomListRequest` | C→S | *(trống)* |
| 201 | `RoomListResponse` | S→C | `{ "Rooms": [{ "Id","Name","PlayerCount","MaxPlayers","IsPlaying" }] }` |
| 202 | `CreateRoomRequest` | C→S | `{ "RoomName": "...", "MaxPlayers": 8, "Password": "" }` |
| 203 | `CreateRoomResponse` | S→C | `{ "Success": true, "RoomId": "..." }` |
| 204 | `JoinRoomRequest` | C→S | `{ "RoomId": "...", "Password": "" }` |
| 205 | `JoinRoomResponse` | S→C | `{ "Success": true, "Players": [...] }` |
| 206 | `LeaveRoom` | C↔S | *(trống hoặc username rời)* |
| 207 | `RoomPlayerUpdate` | S→C* | `{ "Players": [{ "Id","Name","Score","IsDrawer","HasGuessed" }] }` |
| 300 | `DrawStroke` | C→S→C* | `{ "X1","Y1","X2","Y2": float, "ColorArgb": int, "Width": float, "Tool": int }` |
| 301 | `DrawClear` | C→S→C* | *(trống)* |
| 302 | `DrawFill` | C→S→C* | `{ "X","Y": float, "ColorArgb": int }` |
| 303 | `CanvasSnapshot` | S→C | `{ "PngBase64": "..." }` |
| 400 | `ChatMessage` | C→S | `{ "Text": "..." }` |
| 401 | `ChatBroadcast` | S→C* | `{ "Username": "...", "Text": "...", "IsSystem": false }` |
| 402 | `GuessCorrect` | S→C* | `{ "Username": "...", "Score": 85 }` |
| 403 | `GuessClose` | S→C | `{ "Message": "Gần đúng rồi!" }` |
| 500 | `GameStart` | S→C* | `{ "TotalRounds": 3 }` |
| 501 | `RoundStart` | S→C* | `{ "DrawerName": "...", "Hint": "_ _ _   _ _ _ _", "TimeSec": 80 }` |
| 502 | `DrawerWord` | S→C(drawer) | `{ "Word": "MÁY TÍNH" }` |
| 503 | `TimerTick` | S→C* | `{ "Remaining": 45 }` |
| 504 | `HintReveal` | S→C* | `{ "Hint": "M _ _   T _ _ _" }` |
| 505 | `RoundEnd` | S→C* | `{ "Word": "MÁY TÍNH", "Scores": { "player1": 85, ... } }` |
| 506 | `GameOver` | S→C* | `{ "Rankings": [{ "Name","TotalScore" }] }` |

---

## 3. MODULE 1: NETWORK MANAGER (TCP/IP)

### 3.1 NetworkServer

```csharp
public class NetworkServer
{
    // --- Trạng thái ---
    private TcpListener _listener;
    private ConcurrentDictionary<string, ClientSession> _sessions; // key = sessionId

    // --- Sự kiện ---
    public event Action<ClientSession> OnClientConnected;
    public event Action<ClientSession> OnClientDisconnected;
    public event Action<ClientSession, Packet> OnPacketReceived;

    // --- API chính ---
    public Task StartAsync(int port, CancellationToken ct);
    public Task StopAsync();
    public Task SendAsync(string sessionId, Packet packet);
    public Task BroadcastToRoomAsync(string roomId, Packet packet, string? excludeId = null);
}
```

**Vòng lặp Accept (mỗi client mới = 1 Task riêng):**
```
while (!ct.IsCancellationRequested)
    TcpClient tcp = await _listener.AcceptTcpClientAsync(ct);
    var session = new ClientSession(tcp, Guid.NewGuid().ToString());
    _sessions[session.Id] = session;
    _ = Task.Run(() => HandleClientAsync(session, ct));
```

**Vòng lặp đọc tin của mỗi client:**
```
while (connected)
    byte[] lenBuf = ReadExactly(4)          // đọc đúng 4 byte
    int len = BitConverter.ToInt32(lenBuf)
    byte[] data = ReadExactly(len)          // đọc đúng len byte
    Packet pkt = JsonSerializer.Deserialize<Packet>(data)
    OnPacketReceived?.Invoke(session, pkt)
```

### 3.2 NetworkClient

```csharp
public class NetworkClient
{
    private TcpClient _client;
    private NetworkStream _stream;
    private SemaphoreSlim _writeLock = new(1, 1);  // thread-safe gửi
    private CancellationTokenSource _cts;

    public event Action<Packet> OnPacketReceived;
    public event Action OnDisconnected;

    public Task ConnectAsync(string host, int port);
    public Task SendAsync(Packet packet);
    public void Disconnect();
}
```

**Cross-thread UI update pattern:**
```csharp
_networkClient.OnPacketReceived += (packet) =>
{
    if (this.InvokeRequired)
        this.Invoke(() => HandlePacket(packet));
    else
        HandlePacket(packet);
};
```

### 3.3 ClientSession (Server-side)

```csharp
public class ClientSession
{
    public string Id { get; }            // GUID duy nhất
    public TcpClient TcpClient { get; }
    public NetworkStream Stream { get; }
    public string Username { get; set; }
    public string? CurrentRoomId { get; set; }
    public CancellationTokenSource Cts { get; }
}
```

---

## 4. MODULE 2: DRAWING BOARD (Graphics/Bitmap)

### 4.1 DrawingBoard — UserControl

```csharp
public class DrawingBoard : UserControl
{
    // --- Bộ đệm kép ---
    private Bitmap _backBuffer;      // vẽ nội bộ, kích thước chuẩn 800×600
    private Graphics _gfx;           // Graphics từ _backBuffer

    // --- Trạng thái vẽ ---
    public bool IsDrawer { get; set; }
    public Color CurrentColor { get; set; } = Color.Black;
    public float BrushSize { get; set; } = 3f;
    public DrawTool CurrentTool { get; set; } = DrawTool.Pen;

    // --- Sự kiện gửi ra ngoài ---
    public event Action<DrawStrokePayload> OnStrokeDrawn;
    public event Action OnClearRequested;
    public event Action<DrawFillPayload> OnFillRequested;

    // --- API nhận từ mạng ---
    public void ApplyRemoteStroke(DrawStrokePayload stroke);
    public void ApplyRemoteClear();
    public void ApplyRemoteFill(DrawFillPayload fill);
    public void LoadSnapshot(byte[] pngData);
    public byte[] ExportSnapshot();  // xuất PNG cho người join muộn
}
```

### 4.2 Kỹ thuật Double Buffering
```
Sự kiện Mouse → vẽ lên _backBuffer (Bitmap) → Invalidate()
                                                     ↓
Sự kiện OnPaint → e.Graphics.DrawImage(_backBuffer, ...) → hiển thị
```

Thiết lập `Graphics`:
```csharp
_gfx.SmoothingMode = SmoothingMode.AntiAlias;
_gfx.InterpolationMode = InterpolationMode.HighQualityBicubic;
_gfx.PixelOffsetMode = PixelOffsetMode.HighQuality;
```

### 4.3 Chuẩn hóa tọa độ (0.0 → 1.0)

| Bước | Công thức |
|------|-----------|
| **Gửi** (Drawer) | `normX = point.X / canvasWidth` ; `normY = point.Y / canvasHeight` |
| **Nhận** (Guesser) | `realX = normX * localCanvasWidth` ; `realY = normY * localCanvasHeight` |

→ Tất cả tọa độ trong `DrawStrokePayload` là `float` trong khoảng `[0.0, 1.0]`.

### 4.4 DrawStrokePayload

```csharp
public class DrawStrokePayload
{
    public float X1 { get; set; }  // normalized start
    public float Y1 { get; set; }
    public float X2 { get; set; }  // normalized end
    public float Y2 { get; set; }
    public int ColorArgb { get; set; }
    public float Width { get; set; }
    public DrawTool Tool { get; set; }  // Pen = 0, Eraser = 1
}

public enum DrawTool { Pen = 0, Eraser = 1, Fill = 2 }
```

### 4.5 Các công cụ vẽ

| Công cụ | Cách hoạt động |
|---------|----------------|
| **Pen** | `g.DrawLine(pen, lastPoint, currentPoint)` với `LineCap.Round`, `LineJoin.Round` |
| **Eraser** | Vẽ bằng `Color.White` (màu nền canvas) |
| **Fill (Flood Fill)** | BFS trên pixel array của `Bitmap.LockBits()` từ điểm click ra ngoài |
| **Clear** | `g.Clear(Color.White)` + broadcast `DrawClear` packet |

### 4.6 Phân quyền

| Role | Chuột trên canvas | Thanh công cụ | Chat input |
|------|-------------------|---------------|------------|
| **Drawer** | ✅ Bật → gửi DrawStroke | ✅ Hiện | ❌ Tắt (không được chat) |
| **Guesser** | ❌ Tắt (chỉ xem) | ❌ Ẩn | ✅ Bật → gửi ChatMessage |

---

## 5. MODULE 3: CHAT & GUESS SYSTEM

### 5.1 Luồng xử lý đoán từ (Server-side)

```
Client gửi ChatMessage { Text = "máy tính" }
        │
        ▼
Server nhận → GuessEngine.Check(guess, secretWord)
        │
        ├── ĐÚNG → gửi GuessCorrect (broadcast, KHÔNG broadcast nội dung chat)
        │          → cộng điểm Guesser + Drawer
        │          → đánh dấu player hasGuessed = true
        │          → nếu tất cả đã đoán đúng → kết thúc round sớm
        │
        ├── GẦN ĐÚNG (Levenshtein ≤ 1) → gửi GuessClose riêng cho người đó
        │
        └── SAI → broadcast ChatBroadcast (hiện tin nhắn bình thường)
```

### 5.2 Thuật toán so khớp

```csharp
public static class GuessEngine
{
    public static GuessResult Check(string guess, string secretWord)
    {
        string normGuess  = Normalize(guess);
        string normSecret = Normalize(secretWord);

        if (normGuess == normSecret)
            return GuessResult.Correct;

        if (LevenshteinDistance(normGuess, normSecret) <= 1)
            return GuessResult.Close;

        return GuessResult.Wrong;
    }

    // Chuẩn hóa: trim, lowercase, bỏ dấu tiếng Việt (tùy chọn)
    private static string Normalize(string s)
    {
        s = s.Trim().ToLowerInvariant();
        // Bỏ dấu tiếng Việt: "máy tính" → "may tinh"
        s = RemoveVietnameseDiacritics(s);
        return s;
    }
}

public enum GuessResult { Correct, Close, Wrong }
```

### 5.3 Hệ thống Tính điểm

| Đối tượng | Công thức | Ví dụ |
|-----------|-----------|-------|
| **Guesser** | `50 + ⌊(timeRemaining / totalTime) × 50⌋` | Còn 60/80 giây → `50 + 37 = 87` điểm |
| **Drawer** | `15 × số người đoán đúng` | 3 người đúng → `45` điểm |

- Tối đa Guesser: **100 điểm** (đoán ngay lập tức)
- Tối thiểu Guesser: **50 điểm** (đoán ngay trước khi hết giờ)

### 5.4 Hệ thống Gợi ý (Hint)

| Thời điểm | Hành động | Ví dụ (`MÁY TÍNH`) |
|-----------|-----------|---------------------|
| Bắt đầu round | Ẩn hết, giữ khoảng trắng | `_ _ _   _ _ _ _` |
| Còn 50% thời gian | Mở 1 ký tự ngẫu nhiên | `M _ _   _ _ _ _` |
| Còn 25% thời gian | Mở thêm 1 ký tự | `M _ _   T _ _ _` |

### 5.5 Luồng một ván đấu hoàn chỉnh

```
GameStart (Server chọn số round, ví dụ 3)
  │
  ├── Round 1
  │     ├── Server chọn Drawer (luân phiên) + chọn từ bí mật
  │     ├── Gửi RoundStart → all (hint dạng gạch)
  │     ├── Gửi DrawerWord → Drawer only
  │     ├── Timer đếm ngược 80 giây
  │     │     ├── Drawer vẽ → broadcast DrawStroke
  │     │     ├── Guessers chat → Server kiểm tra đáp án
  │     │     ├── Hint tự mở tại 50%, 25% thời gian
  │     │     └── Kết thúc khi: hết giờ HOẶC tất cả đoán đúng
  │     └── RoundEnd → công bố từ + bảng điểm lượt
  │
  ├── Round 2 → tương tự, Drawer = người tiếp theo
  ├── Round 3 → ...
  │
  └── GameOver → bảng xếp hạng tổng
```

---

## 6. CẤU TRÚC THƯ MỤC ĐỀ XUẤT

```
Draw & Guess/
├── Draw & Guess.slnx
├── spec.md                          ← (file này)
├── plan.md                          ← kế hoạch phát triển
│
└── Draw & Guess/                    ← Project chính
    ├── Draw & Guess.csproj
    ├── Program.cs
    │
    ├── Models/                      ← Data classes
    │   ├── Packet.cs                   PacketType enum + Packet class
    │   ├── DrawStrokePayload.cs        Dữ liệu nét vẽ
    │   ├── PlayerInfo.cs               Thông tin người chơi
    │   └── RoomInfo.cs                 Thông tin phòng
    │
    ├── Network/                     ← Module 1: NetworkManager
    │   ├── NetworkServer.cs            TCP Server (TcpListener)
    │   ├── NetworkClient.cs            TCP Client (TcpClient)
    │   ├── ClientSession.cs            Đóng gói kết nối server-side
    │   └── PacketSerializer.cs         Đọc/ghi frame (length-prefix)
    │
    ├── Drawing/                     ← Module 2: DrawingBoard
    │   ├── DrawingBoard.cs             UserControl vẽ (double-buffer)
    │   ├── DrawToolType.cs             Enum: Pen, Eraser, Fill
    │   └── FloodFill.cs               Thuật toán đổ màu BFS
    │
    ├── Game/                        ← Module 3: ChatAndGuessSystem + Logic
    │   ├── GameSession.cs              Quản lý vòng chơi, timer, từ khóa
    │   ├── RoomManager.cs              Quản lý danh sách phòng
    │   ├── GuessEngine.cs              So khớp đáp án + Levenshtein
    │   ├── ScoreCalculator.cs          Tính điểm
    │   ├── HintGenerator.cs            Tạo hint che chữ + mở dần
    │   └── WordDictionary.cs           Ngân hàng từ khóa
    │
    ├── GiaoDien/                    ← Forms (đã có sẵn)
    │   ├── 1.DangNhap.cs / .Designer.cs
    │   ├── 2.DangKy.cs / .Designer.cs
    │   ├── 3.TrangChu.cs / .Designer.cs
    │   ├── 4.PhongCho.cs               (mới) Lobby phòng chờ
    │   └── 5.ManHinhChoi.cs            (mới) Form chính khi chơi
    │
    ├── Class1.cs                    ← KiemTraDuLieu (đã có)
    └── Properties/
```

---

## 7. CLASS DIAGRAM

```mermaid
classDiagram
    class Packet {
        +PacketType Type
        +string SenderId
        +string RoomId
        +long Timestamp
        +string Payload
    }

    class PacketSerializer {
        +byte[] Serialize(Packet pkt)
        +Packet Deserialize(byte[] data)
        +Task WriteFrameAsync(Stream, Packet)
        +Task~Packet~ ReadFrameAsync(Stream)
    }

    class NetworkClient {
        -TcpClient _client
        -SemaphoreSlim _writeLock
        +event Action~Packet~ OnPacketReceived
        +event Action OnDisconnected
        +Task ConnectAsync(host, port)
        +Task SendAsync(Packet)
        +void Disconnect()
    }

    class NetworkServer {
        -TcpListener _listener
        -ConcurrentDictionary _sessions
        +event Action~ClientSession,Packet~ OnPacketReceived
        +Task StartAsync(port)
        +Task SendAsync(sessionId, Packet)
        +Task BroadcastToRoomAsync(roomId, Packet)
    }

    class ClientSession {
        +string Id
        +TcpClient TcpClient
        +string Username
        +string CurrentRoomId
    }

    class DrawingBoard {
        -Bitmap _backBuffer
        -Graphics _gfx
        +bool IsDrawer
        +Color CurrentColor
        +float BrushSize
        +DrawTool CurrentTool
        +event Action~DrawStrokePayload~ OnStrokeDrawn
        +void ApplyRemoteStroke()
        +void ClearCanvas()
        +byte[] ExportSnapshot()
    }

    class GameSession {
        +string RoomId
        +List~PlayerInfo~ Players
        +string CurrentDrawerId
        +string SecretWord
        +int RemainingSeconds
        +void StartGame()
        +void NextRound()
        +GuessResult ProcessGuess(playerId, text)
    }

    class GuessEngine {
        +GuessResult Check(guess, secret)
        -string Normalize(s)
        -int LevenshteinDistance(a, b)
    }

    NetworkServer --> ClientSession
    NetworkServer --> Packet
    NetworkClient --> Packet
    PacketSerializer --> Packet
    GameSession --> GuessEngine
    DrawingBoard ..> Packet : "fires events"
```
