# 📅 PLAN — Draw & Guess: Kế hoạch Phát triển

> **Dự án:** Draw & Guess (Vẽ & Đoán)
> **Tham chiếu:** [spec.md](file:///C:/Yatta/Tai%20lieu/UIT/LTMCB/Draw%20&%20Guess/spec.md) — Đặc tả kỹ thuật chi tiết
> **Cập nhật:** 2026-10-29

---

## PHASE 0 — Nền tảng & Models ⏱️ ~1 ngày

### Mục tiêu
Định nghĩa tất cả data class dùng chung, đảm bảo cả Server và Client nói cùng "ngôn ngữ".

### Công việc

- [x] **0.1** Tạo thư mục `Models/`, `Network/`, `Drawing/`, `Game/`
- [x] **0.2** Tạo `Models/Packet.cs`
  - Enum `PacketType` (100–506, xem bảng trong spec.md)
  - Class `Packet { Type, SenderId, RoomId, Timestamp, Payload }`
- [x] **0.3** Tạo `Models/DrawStrokePayload.cs`
  - `{ X1, Y1, X2, Y2 : float, ColorArgb : int, Width : float, Tool : DrawTool }`
  - Enum `DrawTool { Pen, Eraser, Fill }`
- [x] **0.4** Tạo `Models/PlayerInfo.cs` — `{ Id, Username, Score, IsDrawer, HasGuessed }`
- [x] **0.5** Tạo `Models/RoomInfo.cs` — `{ RoomId, RoomName, PlayerCount, MaxPlayers, IsPlaying }`
- [x] **0.6** Tạo `Network/PacketSerializer.cs`
  - `WriteFrameAsync(Stream, Packet)` — ghi 4-byte length + JSON payload
  - `ReadFrameAsync(Stream)` — đọc 4-byte → đọc N-byte → deserialize
  - Sử dụng `System.Text.Json`

### Tiêu chí hoàn thành
✅ Có thể serialize `Packet` → `byte[]` → deserialize ngược lại chính xác.

---

## PHASE 1 — NetworkManager (TCP/IP) ⏱️ ~2 ngày

### Mục tiêu
Hai máy tính có thể kết nối TCP, gửi/nhận `Packet` qua lại ổn định.

### Công việc

- [x] **1.1** Tạo `Network/ClientSession.cs` (server-side)
  - Đóng gói: `TcpClient`, `NetworkStream`, `SessionId`, `Username`, `CurrentRoomId`, `CancellationTokenSource`
- [x] **1.2** Tạo `Network/NetworkServer.cs`
  - `StartAsync(int port)` — khởi chạy `TcpListener`, vòng lặp `AcceptTcpClientAsync`
  - Mỗi client mới → tạo `ClientSession` → spawn `Task.Run(HandleClientAsync)`
  - `HandleClientAsync` → vòng lặp `ReadFrameAsync` → raise event `OnPacketReceived`
  - `SendAsync(sessionId, Packet)` — gửi 1 client
  - `BroadcastToRoomAsync(roomId, Packet, excludeId?)` — gửi tất cả trong phòng
  - Xử lý disconnect: bắt `IOException`/`SocketException` → cleanup session
- [x] **1.3** Tạo `Network/NetworkClient.cs`
  - `ConnectAsync(host, port)` — kết nối TCP
  - Background `Task` chạy `ReceiveLoopAsync` → `ReadFrameAsync` → raise `OnPacketReceived`
  - `SendAsync(Packet)` — bọc trong `SemaphoreSlim` để thread-safe
  - `Disconnect()` — hủy `CancellationTokenSource`, đóng stream
- [ ] **1.4** Test thủ công: chạy Server console + 2 Client → gửi Packet text qua lại

### Lưu ý kỹ thuật
- **Cross-thread:** Client nhận packet ở thread pool → phải `Control.Invoke()` trước khi update UI
- **Dính gói:** Dùng Length-Prefix 4 byte (đã xử lý trong PacketSerializer)
- **Thread-safe write:** `SemaphoreSlim(1,1)` bọc quanh `stream.WriteAsync`

### Tiêu chí hoàn thành
✅ Server chạy → 2+ Client connect → gửi nhận Packet → disconnect an toàn không crash.

---

## PHASE 2 — DrawingBoard (Graphics/Bitmap) ⏱️ ~2 ngày

### Mục tiêu
Người vẽ thao tác chuột → nét vẽ hiện trên canvas local + gửi qua mạng → canvas bên kia hiện y hệt.

### Công việc

- [x] **2.1** Tạo `Drawing/DrawingBoard.cs` — kế thừa `UserControl`
  - `Bitmap _backBuffer` (800×600) + `Graphics _gfx` với AntiAlias
  - Override `OnPaint` → `e.Graphics.DrawImage(_backBuffer, ClientRectangle)`
  - Override `OnMouseDown/Move/Up` (chỉ khi `IsDrawer == true`)
  - `MouseDown` → ghi nhớ `_lastPoint`, set `_isDrawing = true`
  - `MouseMove` → vẽ `DrawLine(_lastPoint, currentPoint)` lên `_backBuffer` → `Invalidate()` → fire `OnStrokeDrawn` event
  - `MouseUp` → `_isDrawing = false`
- [x] **2.2** Tọa độ chuẩn hóa
  - Gửi: `normX = pixelX / _backBuffer.Width`
  - Nhận: `pixelX = normX * _backBuffer.Width`
- [x] **2.3** `ApplyRemoteStroke(DrawStrokePayload)` — vẽ lên `_backBuffer` từ dữ liệu mạng
- [x] **2.4** `ClearCanvas()` — `_gfx.Clear(Color.White)` → `Invalidate()`
- [x] **2.5** Công cụ Eraser — vẽ bằng `Color.White`
- [x] **2.6** Tạo `Drawing/FloodFill.cs` — thuật toán BFS trên `Bitmap.LockBits()`
- [x] **2.7** `ExportSnapshot()` → lưu `_backBuffer` thành `byte[]` PNG (cho người join muộn)
- [x] **2.8** `LoadSnapshot(byte[])` → load PNG vào `_backBuffer`
- [x] **2.9** Thanh công cụ: Bảng chọn màu (palette), Slider kích thước bút, Nút Pen/Eraser/Fill/Clear
- [x] **2.10** Phân quyền: `IsDrawer = false` → disable mouse events + ẩn toolbar

### Tiêu chí hoàn thành
✅ Drawer vẽ → nét vẽ xuất hiện real-time trên Guesser canvas. Clear/Fill hoạt động đúng.

---

## PHASE 3 — Chat & Guess System ⏱️ ~2 ngày

### Mục tiêu
Guesser gõ chat → Server kiểm tra đáp án → phản hồi đúng/gần đúng/sai → tính điểm.

### Công việc

- [x] **3.1** Tạo `Game/WordDictionary.cs`
  - Danh sách từ khóa tiếng Việt (ít nhất 50+ từ), phân loại theo chủ đề (động vật, đồ vật, thức ăn...)
  - Method `string GetRandomWord()` — chọn ngẫu nhiên, không trùng trong 1 trận
- [x] **3.2** Tạo `Game/GuessEngine.cs`
  - `GuessResult Check(string guess, string secretWord)`
  - Normalize: `.Trim().ToLowerInvariant()` + bỏ dấu tiếng Việt (`RemoveDiacritics`)
  - Levenshtein Distance: nếu ≤ 1 → `GuessResult.Close`
  - Exact match → `GuessResult.Correct`
- [x] **3.3** Tạo `Game/ScoreCalculator.cs`
  - Guesser: `50 + floor((remaining / total) * 50)` — đoán sớm = điểm cao
  - Drawer: `15 × số người đoán đúng`
- [x] **3.4** Tạo `Game/HintGenerator.cs`
  - `string GenerateHint(string word)` → `_ _ _   _ _ _ _` (giữ khoảng trắng)
  - `string RevealLetter(string currentHint, string word)` → mở thêm 1 ký tự ngẫu nhiên
- [ ] **3.5** Tích hợp Chat UI trên `ManHinhChoi`
  - `RichTextBox` hoặc `ListBox` hiện tin nhắn (format: `[username]: text`)
  - `TextBox` input + nút gửi / Enter
  - Tin nhắn hệ thống (đoán đúng, round start...) hiện khác màu
- [x] **3.6** Server-side: chặn broadcast nội dung chat nếu đoán đúng (anti-spoil)
- [x] **3.7** Server-side: gửi `GuessClose` riêng tư nếu gần đúng

### Tiêu chí hoàn thành
✅ Guesser gõ đúng từ → được điểm, tin nhắn không lộ đáp án. Hint mở dần theo thời gian.

---

## PHASE 4 — Game Session & Room Manager ⏱️ ~2 ngày

### Mục tiêu
Quản lý phòng chơi, luân phiên Drawer, đếm ngược, kết thúc trận.

### Công việc

- [x] **4.1** Tạo `Game/RoomManager.cs`
  - `CreateRoom(name, maxPlayers, password?)` → trả `RoomInfo`
  - `JoinRoom(roomId, session)` / `LeaveRoom(roomId, session)`
  - `GetRoomList()` → danh sách phòng đang mở
  - Broadcast `RoomPlayerUpdate` khi có người vào/rời
- [x] **4.2** Tạo `Game/GameSession.cs`
  - Quản lý: danh sách players, round hiện tại, total rounds, Drawer index
  - `StartGame()` → set round = 1, chọn Drawer đầu tiên, chọn từ, broadcast `GameStart` + `RoundStart`
  - `NextRound()` → xoay Drawer (index + 1), chọn từ mới, reset trạng thái
  - Timer: `System.Timers.Timer` interval 1s → broadcast `TimerTick` → check 50%/25% gửi `HintReveal` → hết giờ gửi `RoundEnd`
  - `ProcessGuess(playerId, text)` → gọi `GuessEngine` → cập nhật điểm → check tất cả đoán xong → end round sớm
  - Khi hết rounds → broadcast `GameOver` + bảng xếp hạng
- [x] **4.3** Server Packet Router — switch/case trên `PacketType`:
  - `LoginRequest` → xác thực, gán username
  - `RoomListRequest` → trả `RoomListResponse`
  - `CreateRoomRequest` / `JoinRoomRequest` / `LeaveRoom`
  - `DrawStroke/DrawClear/DrawFill` → validate sender là Drawer → broadcast cho phòng
  - `ChatMessage` → qua `GameSession.ProcessGuess`
- [ ] **4.4** Form `4.PhongCho.cs` — Lobby hiện danh sách phòng, nút Tạo/Vào phòng
- [ ] **4.5** Form `5.ManHinhChoi.cs` — Form chính tích hợp:
  - `DrawingBoard` control (bên trái)
  - Danh sách người chơi + điểm (bên phải trên)
  - Chat box (bên phải dưới)
  - Thanh trạng thái: round, timer, hint

### Tiêu chí hoàn thành
✅ 3+ người chơi vào phòng → Start → luân phiên vẽ/đoán → bảng xếp hạng cuối trận.

---

## PHASE 5 — Polish & Kết nối Form Flow ⏱️ ~1 ngày

### Công việc

- [ ] **5.1** Kết nối flow: Đăng Nhập → (Đăng Ký) → Trang Chủ → Phòng Chờ → Màn Hình Chơi
- [ ] **5.2** Xử lý edge cases:
  - Drawer thoát giữa chừng → auto chuyển round hoặc hủy round
  - Mất kết nối → thông báo + quay về Trang Chủ
  - Phòng chỉ còn 1 người → tạm dừng game
- [ ] **5.3** Hiệu ứng UI: âm thanh khi đoán đúng (tùy chọn), animation đổi round
- [ ] **5.4** Testing toàn bộ flow với 3–4 clients trên LAN
- [ ] **5.5** Code cleanup, thêm XML comments cho các public method

### Tiêu chí hoàn thành
✅ Game chạy mượt từ đầu đến cuối, xử lý disconnect ổn định.

---

## TỔNG KẾT TIMELINE

| Phase | Nội dung | Thời gian |
|-------|----------|-----------|
| **0** | Models & PacketSerializer | ~1 ngày |
| **1** | NetworkManager (TCP Server + Client) | ~2 ngày |
| **2** | DrawingBoard (Graphics/Bitmap) | ~2 ngày |
| **3** | Chat & Guess System | ~2 ngày |
| **4** | Game Session & Room Manager + Forms | ~2 ngày |
| **5** | Polish, edge cases, testing | ~1 ngày |
| | **Tổng ước tính** | **~10 ngày** |

---

## THỨ TỰ ƯU TIÊN

```mermaid
flowchart LR
    P0["Phase 0\nModels"] --> P1["Phase 1\nNetworkManager"]
    P1 --> P2["Phase 2\nDrawingBoard"]
    P1 --> P3["Phase 3\nChat & Guess"]
    P2 --> P4["Phase 4\nGameSession\n& Room"]
    P3 --> P4
    P4 --> P5["Phase 5\nPolish"]
```

> **Phase 2 và Phase 3 có thể làm song song** sau khi Phase 1 hoàn thành, vì chúng độc lập nhau.
