# Báo Cáo Cơ Chế Tương Tác Giữa UI (Client) Và Server

> **Dự án:** Draw & Guess (`nt106.r12-draw_and_guess-UI`)  
> **Phạm vi phân tích:** `src/client` (WinForms .NET 10), `src/server` (ASP.NET Core + SignalR), `src/contracts`, `src/modules`, `tools/smoke-client`

---

## 1. Tổng Quan Kiến Trúc & Hiện Trạng Kết Nối

Ứng dụng **Draw & Guess** được tổ chức theo mô hình **Client–Server thời gian thực**, trong đó giao diện người dùng (WinForms) được tách khỏi tầng truyền thông mạng thông qua các **Service Interface** (`IAuthService`, `IRoomService`, `IGameService`).

### 1.1. Sơ đồ kiến trúc tổng thể

```mermaid
flowchart LR
    subgraph Client["src/client (WinForms UI)"]
        UI_Auth["FormAuth\n(UcLogin, UcRegister,\nUcForgotEmail, UcOtpReset)"]
        UI_Home["FormHome\n(Tạo / Tham gia phòng)"]
        UI_Room["FormRoom\n(UcRoomSettings, UcGameBoard,\nUcPlayerList, DrawingCanvas, ChatBox)"]

        Svc_Auth["IAuthService"]
        Svc_Room["IRoomService"]
        Svc_Game["IGameService"]

        Mock["MockServices\n(Hiện tại đang gắn mặc định)"]
        Net["networking/ & session/\n(Đã tạo thư mục, chờ triển khai)"]

        UI_Auth --> Svc_Auth
        UI_Home --> Svc_Room
        UI_Room --> Svc_Room
        UI_Room --> Svc_Game

        Svc_Auth -.-> Mock
        Svc_Room -.-> Mock
        Svc_Game -.-> Mock
        Svc_Auth -. "Tích hợp thật" .-> Net
        Svc_Room -. "Tích hợp thật" .-> Net
        Svc_Game -. "Tích hợp thật" .-> Net
    end

    subgraph Server["src/server (ASP.NET Core)"]
        HTTP["HTTP Endpoints\n(/health, Auth/Room API)"]
        Hub["SignalR GameHub\n(/hubs/game)"]
        Mod_Auth["modules/auth"]
        Mod_Rooms["modules/rooms"]
        Mod_Game["modules/gameplay\n(GameService, RoundEngine)"]
        Mod_Hist["modules/history"]

        HTTP --> Mod_Auth
        HTTP --> Mod_Rooms
        Hub --> Mod_Rooms
        Hub --> Mod_Game
        Mod_Game --> Mod_Hist
    end

    Net <-->|"HTTP / REST (JSON)"| HTTP
    Net <-->|"SignalR WebSocket\n(RPC + Server Push)"| Hub
```

### 1.2. Hiện trạng triển khai thực tế

| Thành phần | Trạng thái hiện tại | Ghi chú từ mã nguồn |
|---|---|---|
| **UI Forms & Controls** (`src/client/forms/`, `usercontrols/`) | Đã hoàn thiện luồng màn hình & gắn vào interface | `FormAuth`, `FormHome`, `FormRoom` nhận service qua property (`AuthService`, `RoomService`, `GameService`). |
| **Tầng Service phía Client** (`src/client/services/`) | Đang dùng `MockServices` làm mặc định | `MockAuthService`, `MockRoomService`, `MockGameService` mô phỏng logic cục bộ. |
| **Tầng Mạng & Phiên phía Client** (`src/client/networking/`, `session/`) | Chưa triển khai (chỉ có `.gitkeep`) | `src/client/client.csproj` chưa tham chiếu `src/contracts` và chưa cài `Microsoft.AspNetCore.SignalR.Client`. |
| **Server & SignalR Hub** (`src/server/`) | Đã dựng khung ASP.NET Core + SignalR | `Program.cs` map `/health`, `/health/db`, `/debug/match` và `MapHub<GameHub>("/hubs/game")`. `GameHub` hiện mới có `Ping()` (đã test qua `tools/smoke-client`). |
| **Contracts & Modules** (`src/contracts/`, `src/modules/`) | Contracts đã định nghĩa đầy đủ; `gameplay` đã có logic lõi | `modules/gameplay/implementation/game-service.cs` đã cài đặt luật chơi, chấm điểm, đẩy thông báo qua `IGameNotifier`. `modules/auth` và `modules/rooms` hiện là khung đăng ký DI. |

---

## 2. Cơ Chế Tương Tác Theo Từng Luồng Chức Năng

UI tương tác với tầng Service/Server theo hai chiều:
- **Client → Server (Request/Command):** Gọi các phương thức bất đồng bộ (`Task` / `Task<T>`) hoặc gửi sự kiện trực tiếp từ thao tác người dùng.
- **Server → Client (Push/Notification):** Đăng ký lắng nghe C# `event` trên `IRoomService` và `IGameService` để cập nhật UI theo thời gian thực.

### 2.1. Luồng 1: Xác thực người dùng (`FormAuth` → `IAuthService`)

`FormAuth` đóng vai trò container giữ instance `IAuthService` (`public IAuthService AuthService { get; set; } = new MockAuthService();`). Các `UserControl` con truy cập qua `HostForm.AuthService`.

| Màn hình / Control | Thao tác người dùng | Phương thức gọi trên `IAuthService` | Phản hồi & Hành động của UI |
|---|---|---|---|
| `UcLogin` | Nhấn **Đăng nhập** / `Enter` | `Task<bool> LoginAsync(string user, string pass)` | `true` → gọi `FormAuth.CompleteAuthentication(user)`, ẩn `FormAuth` và mở `FormHome`.<br>`false` → hiển thị lỗi qua `lblError` và `errorProvider`. |
| `UcRegister` | Nhấn **Đăng ký** / `Enter` | `Task<bool> RegisterAsync(string user, string email, string pass)` | `true` → điều hướng về `UcLogin`.<br>`false` → báo tài khoản đã tồn tại hoặc không hợp lệ. |
| `UcForgotEmail` | Nhấn **Gửi mã OTP** / `Enter` | `Task SendOtpAsync(string email)` | Hoàn tất → điều hướng sang `UcOtpReset(email)` và bắt đầu đếm ngược 60s. |
| `UcOtpReset` | Bấm **Gửi lại mã** (khi hết 60s) | `Task SendOtpAsync(string email)` | Gửi lại OTP và reset bộ đếm 60s. |
| `UcOtpReset` | Nhấn **Xác nhận** / `Enter` | `Task<bool> ResetPasswordAsync(string email, string otp, string newPass)` | `true` → dừng timer, quay về `UcLogin`.<br>`false` → báo OTP không hợp lệ hoặc đã hết hạn. |

> **Lưu ý kiểm tra dữ liệu phía UI:** Trước khi gọi `IAuthService`, các control đều validate rỗng, định dạng email (`MailAddress`), độ dài mật khẩu ($\ge 6$ ký tự) và khớp xác nhận mật khẩu.

---

### 2.2. Luồng 2: Sảnh chính & Quản lý phòng (`FormHome`, `FormRoom` → `IRoomService`)

`FormHome` giữ `IRoomService` và truyền cùng instance đó vào `FormRoom` khi mở phòng.

#### Chiều Client → Server (Gọi lệnh)
| Màn hình | Thao tác | Phương thức trên `IRoomService` | Dữ liệu gửi / nhận |
|---|---|---|---|
| `FormHome` | Nhấn **Tạo phòng** | `Task<string> CreateRoomAsync(RoomSettings s)` | Gửi `RoomSettings` mặc định → nhận `roomCode` (6 ký tự) → mở `FormRoom(isHost: true)`. |
| `FormHome` | Nhập mã 6 ký tự & nhấn **Tham gia** | `Task<bool> JoinRoomAsync(string code)` | Gửi mã phòng (lowercase, 6 ký tự) → `true` thì mở `FormRoom(isHost: false)`, `false` thì báo lỗi trên `lblStatusError`. |
| `FormRoom` (`UcRoomSettings`) | Chủ phòng xác nhận cấu hình phòng | `Task<string> CreateRoomAsync(RoomSettings s)` | Gửi cấu hình chi tiết (`MaxPlayers`, `Language`, `DrawTimeSeconds`, `Rounds`, `GameMode`, `WordCount`, `HintsCount`, `CustomWords`, `OnlyCustomWords`) → cập nhật `RoomCode`, header phòng và đóng overlay cài đặt. |
| `FormRoom` | Rời phòng / Đóng form | *(Hiện tại gọi `MockRoomService.LeaveRoom()`)* | Hủy đăng ký toàn bộ event trên `IRoomService` và `IGameService` trong `OnFormClosed`. |

#### Chiều Server → Client (Lắng nghe sự kiện)
| Sự kiện trên `IRoomService` | Nơi đăng ký | Xử lý trên UI |
|---|---|---|
| `event Action<IReadOnlyList<PlayerInfo>>? PlayersChanged` | `FormHome.OnLoad`, `FormRoom.OnLoad` | Đồng bộ avatar người chơi hiện tại (`IsSelf`), cập nhật danh sách `UcPlayerList`, hiển thị tên người đang vẽ (`IsDrawing`), cập nhật số lượng người chơi trên header và `UcRoomSettings`. |
| `event Action<ChatMessage>? ChatReceived` | `FormRoom.OnLoad` | Gọi `chatBox.AddMessage(msg)` để hiển thị tin nhắn hệ thống, tin chat thường hoặc thông báo đoán đúng. |

---

### 2.3. Luồng 3: Gameplay thời gian thực (`FormRoom`, `UcGameBoard`, `DrawingCanvas`, `ChatBox` → `IGameService`)

Đây là luồng tương tác thời gian thực cốt lõi trong `FormRoom`.

#### Chiều Client → Server (Gọi lệnh)
| Nguồn sự kiện UI | Phương thức trên `IGameService` | Mô tả tương tác |
|---|---|---|
| `UcRoomSettings.StartClicked` (Chủ phòng bấm **Bắt đầu**, yêu cầu tối thiểu 3 người chơi) | `Task StartRoundAsync(RoomSettings settings, string drawerName, bool isLocalPlayerDrawer, string? selectedWord = null)` | Đóng overlay cài đặt, bật cột điểm trên `UcPlayerList`, yêu cầu khởi tạo vòng chơi. |
| `DrawingCanvas.StrokeCompleted` (Người vẽ thả chuột sau khi vẽ nét/hình/tô màu) | `void SendStroke(Stroke s)` | Gửi đối tượng `Stroke` (gồm `Tool`, `Color`, `Size`, danh sách `Points`) lên service để phát tán cho người chơi khác. |
| `ChatBox.MessageSubmitted` (Người đoán gõ text & nhấn `Enter`) | `Task<bool> SubmitGuessAsync(string text)` | Gửi câu đoán lên service. Nếu trả về `true`: hiển thị thông báo đoán đúng màu xanh và ẩn khung gợi ý (`HintMode.Hidden`). Nếu `false`: hiển thị tin nhắn thường lên `ChatBox`. |

#### Chiều Server → Client (Lắng nghe sự kiện)
| Sự kiện trên `IGameService` | Dữ liệu nhận | Xử lý trên UI (`FormRoom` → `UcGameBoard`) |
|---|---|---|
| `StrokeReceived` | `Stroke` | Nếu `Canvas.IsReadOnly == true` (tức người đoán), gọi `ucGameBoard.Canvas.ApplyRemoteStroke(stroke)` để vẽ lại nét lên canvas. |
| `DrawerRoundStarted` | `DrawerRoundStartPayload` (`role`, `word`, `hintDisplay`) | Chuyển trạng thái game, mở khóa vẽ (`IsReadOnly = false`), hiện thanh công cụ (`pnlTools.Visible = true`), khóa ô chat (`chatBox.IsInputEnabled = false`), hiển thị **từ khóa gốc** trên `HintPill`. |
| `GuesserRoundStarted` | `GuesserRoundStartPayload` (`role`, `wordLength`, `hintDisplay`) | Chuyển trạng thái game, khóa vẽ (`IsReadOnly = true`), ẩn thanh công cụ, mở ô chat (`chatBox.IsInputEnabled = true`), hiển thị **chuỗi gợi ý dạng gạch dưới** (`_ _ _`). |

> **Thiết kế bảo mật từ khóa:** UI đã phân tách rõ hai payload `DrawerRoundStartPayload` và `GuesserRoundStartPayload`. Người đoán tuyệt đối không nhận chuỗi từ khóa gốc qua mạng, và `UcGameBoard.SetState` còn có lớp phòng thủ tự động hạ cấp `HintMode.DrawerWord` xuống `HintMode.GuesserHint` nếu `isDrawer == false`.

---

### 2.4. Sơ đồ tuần tự một phiên chơi đầy đủ

```mermaid
sequenceDiagram
    actor User as Người chơi
    participant UI as WinForms UI<br/>(FormAuth/Home/Room)
    participant Svc as Client Services<br/>(Auth/Room/Game)
    participant Server as Server<br/>(REST API & SignalR GameHub)

    %% Auth
    User->>UI: Nhập tài khoản & bấm Đăng nhập
    UI->>Svc: LoginAsync(user, pass)
    Svc->>Server: POST /auth/login (LoginRequest)
    Server-->>Svc: AuthResult (UserId, AccessToken)
    Svc-->>UI: true
    UI->>UI: Mở FormHome

    %% Room
    User->>UI: Tạo phòng / Nhập mã phòng
    UI->>Svc: CreateRoomAsync / JoinRoomAsync
    Svc->>Server: SignalR: CreateRoom / JoinRoom
    Server-->>Svc: RoomSnapshot (broadcast PlayersChanged)
    Svc-->>UI: event PlayersChanged
    UI->>UI: Mở FormRoom & cập nhật UcPlayerList

    %% Gameplay
    User->>UI: Chủ phòng bấm Bắt đầu (>= 3 người)
    UI->>Svc: StartRoundAsync(...)
    Svc->>Server: SignalR: StartGame(roomId)
    Server-->>Svc: RoundStartedNotification (cả phòng)
    Server-->>Svc: SecretWordAssignedNotification (riêng Drawer)
    Svc-->>UI: event DrawerRoundStarted / GuesserRoundStarted
    UI->>UI: Cấu hình Canvas, Toolbar, HintPill, ChatBox

    %% Drawing
    User->>UI: Người vẽ thao tác trên DrawingCanvas
    UI->>Svc: SendStroke(stroke)
    Svc->>Server: SignalR: SubmitDrawing(roomId, stroke)
    Server-->>Svc: NotifyDrawingReceived (tới các Guesser)
    Svc-->>UI: event StrokeReceived
    UI->>UI: Canvas.ApplyRemoteStroke(stroke)

    %% Guessing
    User->>UI: Người đoán nhập đáp án vào ChatBox
    UI->>Svc: SubmitGuessAsync(text)
    Svc->>Server: SignalR: SubmitGuess(roomId, text)
    Server-->>Svc: GuessReceivedNotification & ScoreUpdated
    Svc-->>UI: true / event ChatReceived
    UI->>UI: Cập nhật ChatBox, Điểm số, HintPill
```

---

## 3. Xử Lý Bất Đồng Bộ & Đồng Bộ Luồng Giao Diện (Thread Safety)

Do WinForms yêu cầu mọi thao tác cập nhật control phải chạy trên **UI Thread**, trong khi các callback từ SignalR/Socket luôn đến từ **Background Thread**, mã nguồn UI đã áp dụng sẵn hai cơ chế chuẩn:

1. **Chống bấm đúp (Double-submit protection) với `async/await`:**
   - Tại `UcLogin`, `UcRegister`, `UcForgotEmail`, `UcOtpReset`, `FormHome`: nút bấm được vô hiệu hóa (`Enabled = false`) trước khi `await` service và khôi phục trong khối `finally` (kèm kiểm tra `!IsDisposed`).
2. **Thread Marshaling cho mọi Event từ Server:**
   - Các handler nhận sự kiện thời gian thực (`FormHome.OnPlayersChanged`, `FormRoom.OnPlayersChanged`, `FormRoom.OnStrokeReceived`, `FormRoom.OnDrawerRoundStarted`, `FormRoom.OnGuesserRoundStarted`, `ChatBox.AddMessage`) đều kiểm tra:
     ```csharp
     if (InvokeRequired)
     {
         BeginInvoke(() => Handler(payload));
         return;
     }
     ```
   - Nhờ đó, khi thay `MockServices` bằng SignalR Client chạy trên luồng mạng nền, UI sẽ không bị lỗi `Cross-thread operation not valid`.
3. **Dọn dẹp vòng đời (Lifecycle Cleanup):**
   - `FormHome.OnFormClosed` và `FormRoom.OnFormClosed` đều hủy đăng ký (`-=`) toàn bộ event từ `IRoomService` và `IGameService` để tránh rò rỉ bộ nhớ (memory leak) hoặc gọi vào Form đã bị `Dispose`.

---

## 4. Đối Chiếu Contract Giữa Client UI Và Server (Các Điểm Khớp & Khoảng Trống)

Khi kết nối `src/client` với `src/server` qua `src/contracts`, có một số điểm đã đồng bộ tốt và một số **chênh lệch (gaps)** cần thống nhất:

### 4.1. Các điểm đã khớp
- **Quy tắc tối thiểu 3 người chơi:** Cả `UcRoomSettings.MinPlayersToStart = 3` và `src/modules/gameplay/implementation/game-service.cs` (`MinPlayersToStart = 3`) đều đồng nhất.
- **Phân tách bí mật từ khóa:** Server có `RoundStartedNotification` (chỉ chứa `HintMask` cho cả phòng) và `SecretWordAssignedNotification` (gửi riêng cho `drawerId`), tương ứng trực tiếp với `GuesserRoundStartPayload` và `DrawerRoundStartPayload` ở UI.
- **Tách biệt lớp trừu tượng:** UI không phụ thuộc trực tiếp vào lớp mạng cụ thể mà đi qua 3 interface dịch vụ.

### 4.2. Các khoảng trống (Gaps) cần xử lý khi nối Server thật

| Hạng mục | Phía Client UI (`src/client`) | Phía Server & Contracts (`src/contracts`, `src/server`) | Hành động cần làm |
|---|---|---|---|
| **1. Đăng ký & Quên mật khẩu / OTP** | `IAuthService` có `email` trong `RegisterAsync`, và có `SendOtpAsync`, `ResetPasswordAsync`. | `auth-contracts.cs` chỉ có `LoginRequest(Username, Password)` và `RegisterRequest(Username, Password)`; chưa có OTP/Reset password. | Bổ sung `Email` và các endpoint/contract OTP vào `src/contracts/auth` và `src/modules/auth` (hoặc lược bỏ ở UI nếu không nằm trong scope). |
| **2. Lưu phiên & Token xác thực** | `FormAuth.CompleteAuthentication(username)` chỉ truyền `username` sang `FormHome`. | `AuthResult` trả về `UserId (Guid)`, `Username`, `AccessToken (JWT)`. | Tạo lớp `SessionStore` trong `src/client/session/` để lưu `UserId`, `Username`, `AccessToken` và đính kèm Bearer token cho cả HTTP và SignalR (`AccessTokenProvider`). |
| **3. Định danh phòng & Cài đặt phòng** | `IRoomService` dùng mã phòng 6 ký tự (`string code`) và truyền đầy đủ `RoomSettings` (9 thuộc tính). | `room-contracts.cs` dùng `Guid roomId` và `CreateRoomRequest(Name, MaxPlayers)`. | Thống nhất mapping `RoomCode` (6 ký tự) ↔ `RoomId (Guid)` và mở rộng `CreateRoomRequest` nếu server quản lý thời gian vẽ, số vòng, ngôn ngữ, từ tùy chỉnh. |
| **4. Rời phòng (`LeaveRoom`)** | `IRoomService` chưa có method `LeaveRoomAsync()`. `FormRoom` đang cast `if (RoomService is MockRoomService mockRoom) mockRoom.LeaveRoom();`. | `contracts.rooms.IRoomService` có `LeaveRoom(roomId, userId, connectionId)`. | Bổ sung `Task LeaveRoomAsync()` vào `IRoomService` phía Client và bỏ các đoạn ép kiểu trực tiếp `is MockRoomService` trong `FormHome` và `FormRoom`. |
| **5. Dữ liệu nét vẽ (`Stroke` vs `DrawingStroke`)** | `DrawingCanvas` phát ra `Stroke` (nhiều điểm `List<PointF>`, nhiều `DrawTool`: Pen/Line/Ellipse/Rect/Fill). Ngoài ra có `DrawStrokePayload` chuẩn hóa `[0.0, 1.0]` nhưng chưa nối. `UndoRequested` và `ClearRequested` chưa gửi qua `IGameService`. | `game-contracts.cs` định nghĩa `DrawingStroke(Start, End, Color, Width)` (chỉ có 2 điểm, chưa có `Tool`, chưa có `Undo`/`Clear`). | Thống nhất định dạng tọa độ chuẩn hóa `[0.0, 1.0]` (tránh lệch kích thước màn hình), bổ sung `Tool`/chuỗi điểm hoặc chia đoạn, và thêm sự kiện `Undo` / `Clear` vào `IGameService` + `GameHub`. |
| **6. Sự kiện vòng đời trận đấu** | `IGameService` chỉ có `StrokeReceived`, `DrawerRoundStarted`, `GuesserRoundStarted`. Timer đếm ngược & vòng chơi trên header hiện đang tĩnh (`Vòng 1/3`). | `IGameNotifier` đã định nghĩa đủ 8 thông báo: `GameStarted`, `RoundStarted`, `SecretWordAssigned`, `DrawingReceived`, `GuessReceived`, `ScoreUpdated`, `RoundEnded`, `GameOver`. | Mở rộng `IGameService` ở Client để nhận đủ các sự kiện `ScoreUpdated`, `RoundEnded`, `GameOver`, đồng bộ số vòng (`RoundNumber/TotalRounds`) và đồng hồ đếm ngược. |
| **7. Kết quả đoán từ (`SubmitGuessAsync`)** | `FormRoom` tự thêm tin nhắn vào `ChatBox` dựa trên `bool` trả về của `SubmitGuessAsync`. | Server không trả `bool` trực tiếp mà broadcast `GuessReceivedNotification` + `ScoreUpdated` cho cả phòng. | Chuyển luồng hiển thị chat/đoán đúng sang lắng nghe event từ server (`GuessReceived`) thay vì tự append cục bộ, tránh trùng lặp tin nhắn. |
