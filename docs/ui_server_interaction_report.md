# Báo cáo Tương tác UI ↔ Server (Draw & Guess)

Tài liệu này đối chiếu kiến trúc và giao thức Server trên nhánh `dev` (`README.md`) với hiện trạng WinForms Client tại `src/client/` để phục vụ quá trình tích hợp.

---

## 1. Kiến trúc tổng quan (`dev` vs `src/client/`)

### Phía Server (Modular Monolith — nhánh `dev`)
- **Process**: 1 ASP.NET Core server (`src/server/`), giao tiếp nội bộ qua `src/contracts/` (không reference chéo implementation hoặc truy cập chéo bảng DB).
- **4 module nghiệp vụ**:
  - **Auth** (`auth.Users` — SQL Server): Đăng ký, đăng nhập, hash mật khẩu, cấp JWT.
  - **Rooms** (In-memory): Tạo/liệt kê/vào/rời phòng, host, sức chứa, vòng đời kết nối.
  - **Gameplay** (In-memory): Vòng chơi, luân phiên người vẽ, từ bí mật (chỉ gửi riêng cho drawer), đoán từ, vẽ, tính điểm, timer và đồng bộ theo từng phòng.
  - **History** (`history.Matches`, `history.MatchPlayers` — SQL Server): Nhận `MatchCompletedEvent` qua `Channel<T>` + `MatchWorker` để lưu bất đồng bộ và truy vấn lịch sử.
- **Multi-server (M4)**: Định tuyến theo phòng (room-based allocation) qua shared room directory + health check + JWT thống nhất; client reconnect về đúng server sở hữu phòng.

### Phía Client WinForms (`src/client/`)
- Cấu trúc hiện tại:
  - `forms/`: `FormAuth`, `FormHome`, `FormRoom`
  - `usercontrols/`: `Auth/` (`UcLogin`, `UcRegister`, `UcForgotEmail`, `UcOtpReset`), `Room/` (`UcGameBoard`, `UcPlayerList`, `UcRoomSettings`)
  - `controls/`: `Avatars/` (`AvatarBox`, `AvatarRow`, `PlayerCard`), `Chat/` (`ChatBox`), `Drawing/` (`DrawingCanvas`, `ColorSwatch`, `ToolButton`), `Common/` (`HintPill`, `PlaceholderTextBox`, `RoundedButton`, `RoundedPanel`, ...)
  - `services/`: `IAuthService`, `IRoomService`, `IGameService`, `GameModels`, `IconPoolManager`, `WordHintGenerator`, `MockServices` (đang chạy chế độ mock cục bộ)
  - `networking/`, `session/`: Đã tạo sẵn thư mục để chứa HTTP client, SignalR client và quản lý phiên JWT.

---

## 2. Giao tiếp HTTP / REST & Ánh xạ UI

| Endpoint Server (`dev`) | Chức năng | Thành phần UI / Service hiện tại (`src/client/`) | Ghi chú tích hợp |
|---|---|---|---|
| `POST /api/auth/register` | Đăng ký tài khoản | `UcRegister` → `IAuthService.RegisterAsync(...)` | Cần xử lý lỗi validation / trùng tài khoản (`400`, `409`) |
| `POST /api/auth/login` | Đăng nhập, trả JWT | `UcLogin` → `IAuthService.LoginAsync(...)` | Lưu JWT token vào `src/client/session/`, xử lý `400`/`401` |
| `GET /api/rooms` | Lấy danh sách phòng | `FormHome` → `IRoomService` | Mở rộng `IRoomService` nếu hiển thị danh sách phòng đang mở |
| `GET /api/history/me` | Lịch sử trận đấu cá nhân | Chưa có màn hình History trên UI | Cần bổ sung form/panel lịch sử đấu cho user |
| `GET /health`, `GET /health/db` | Kiểm tra trạng thái server/DB | `FormHome` (`statusOnline`) | Có thể ping để cập nhật trạng thái kết nối |

---

## 3. Giao tiếp Real-time SignalR (`/hubs/game`) & Ánh xạ UI

Kết nối SignalR tới `/hubs/game` kèm JWT token từ `session/`.

### Client → Server
| Hub Method (`dev`) | Thành phần UI / Service (`src/client/`) | Ghi chú |
|---|---|---|
| `CreateRoom` | `FormHome.BtnCreateRoom_Click` / `UcRoomSettings.CreateClicked` → `IRoomService.CreateRoomAsync` | Đồng bộ `RoomSettings` (`MaxPlayers`, `Language`, `DrawTimeSeconds`, `Rounds`, `GameMode`, `HintsCount`, `CustomWords`, `OnlyCustomWords`) |
| `JoinRoom` | `FormHome.BtnJoin_Click` → `IRoomService.JoinRoomAsync` | Server cấp phát avatar không trùng lặp (`IconPoolManager` logic) |
| `LeaveRoom` | `FormRoom.BtnLeave_Click` / `OnFormClosed` | Giải phóng avatar của người chơi khi rời phòng/ngắt kết nối |
| `StartGame` | `UcRoomSettings.StartClicked` → `IGameService.StartRoundAsync` | Kiểm tra tối thiểu `MinPlayersToStart` (3 người) và quyền host |
| `Draw` | `DrawingCanvas.StrokeCompleted` → `IGameService.SendStroke` | Đồng bộ `Stroke` (`Pen`, `Line`, `Ellipse`, `Rect`, `Fill`); cần bổ sung đồng bộ `UndoRequested` và `ClearRequested` với server |
| `SubmitGuess` | `ChatBox.MessageSubmitted` → `IGameService.SubmitGuessAsync` | Server kiểm tra đáp án với từ bí mật, không gửi từ gốc về client đoán |

### Server → Client
| Hub Event (`dev`) | Thành phần UI nhận (`src/client/`) | Quy tắc bảo mật & hiển thị |
|---|---|---|
| `RoomUpdated` | `IRoomService.PlayersChanged` → `FormRoom.OnPlayersChanged`, `UcPlayerList.SetPlayers` | Cập nhật danh sách người chơi, `AvatarIndex`, `AvatarBgColor`, điểm số |
| `GameStarted` | `FormRoom` | Chuyển trạng thái `_inGame = true`, ẩn `UcRoomSettings`, hiện `UcGameBoard` |
| `RoundStarted` | `IGameService.GuesserRoundStarted` → `UcGameBoard.SetGuesserRound` | Chỉ gửi `GuesserRoundStartPayload` (`role`, `wordLength`, `hintDisplay`) cho người đoán — **tuyệt đối không gửi từ khóa gốc** |
| `SecretWordAssigned` | `IGameService.DrawerRoundStarted` → `UcGameBoard.SetDrawerRound` | Chỉ gửi `DrawerRoundStartPayload` (`role`, `word`, `hintDisplay`) riêng cho người vẽ |
| `DrawingReceived` | `IGameService.StrokeReceived` → `FormRoom.OnStrokeReceived` → `DrawingCanvas.ApplyRemoteStroke` | Chỉ áp dụng lên canvas khi `IsReadOnly == true` (người đoán) |
| `GuessReceived` | `IRoomService.ChatReceived` → `ChatBox.AddMessage` | Hiển thị tin nhắn chat hoặc thông báo đoán đúng |
| `ScoreUpdated` | `UcPlayerList.SetPlayers(..., showScores: true)` | Cập nhật điểm và trạng thái `HasGuessed` |
| `RoundEnded`, `GameOver` | `FormRoom`, `UcGameBoard` | Cần bổ sung xử lý kết thúc lượt (reset canvas/undo history) và tổng kết trận đấu |

---

## 4. Các việc cần làm tiếp để tích hợp Client ↔ Server

1. **Tầng `src/client/networking/`**:
   - Tạo HTTP client (JSON) cho Auth (`/api/auth/register`, `/api/auth/login`), Rooms (`/api/rooms`), History (`/api/history/me`), Health (`/health`).
   - Tạo SignalR client kết nối `/hubs/game` kèm JWT, xử lý disconnect/reconnect (và route về đúng server sở hữu phòng ở M4) mà không làm crash WinForms UI thread (`InvokeRequired` / `BeginInvoke`).
2. **Tầng `src/client/session/`**:
   - Lưu trữ JWT token, thông tin user hiện tại, trạng thái đăng xuất và xóa token khi logout (`FormHome.LogoutRequested`).
3. **Thay thế `MockServices` bằng implementation thật**:
   - Triển khai `IAuthService`, `IRoomService`, `IGameService` gọi qua `networking/` (giữ nguyên hoặc mở rộng interface trong `services/` / `contracts`).
   - Đồng bộ thêm sự kiện `Undo` (`DrawingCanvas.UndoRequested`) và `Clear` (`DrawingCanvas.ClearRequested`) lên SignalR hub để người đoán thấy thao tác hoàn tác/xóa bảng của người vẽ.
4. **Hoàn thiện các màn hình còn thiếu & xử lý lỗi**:
   - Bổ sung UI hiển thị lịch sử trận đấu (`GET /api/history/me`).
   - Hiển thị rõ thông báo lỗi `400`/`401`/`409` trên `UcLogin`, `UcRegister`, `FormHome`, `FormRoom`.
   - Bổ sung xử lý `RoundEnded` và `GameOver` trên `FormRoom` / `UcGameBoard`.
