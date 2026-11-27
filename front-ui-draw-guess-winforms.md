# FRONT UI — Draw & Guess (C# WinForms)

Tài liệu đặc tả để dựng giao diện **Đăng nhập, Đăng ký (kèm OTP), Trang chủ, Phòng chờ và Màn chơi** theo 2 file thiết kế `ui-Home.jpg` và `ui-Login_SignUp.jpg`.

> **Nguyên tắc số 1: Designer-first.** Mọi form và control phải kéo thả được trong Visual Studio Designer, và hiển thị đúng (xem trước) ngay trong tab `[Design]` mà không cần chạy ứng dụng.

---

## 1. Phạm vi & kết quả cần có

| Màn hình | Form / UserControl | Nguồn thiết kế |
|---|---|---|
| Đăng nhập | `UcLogin` | ui-Login_SignUp (ô 1) |
| Đăng ký | `UcRegister` | ui-Login_SignUp (ô 2) |
| Quên mật khẩu – nhập email | `UcForgotEmail` | ui-Login_SignUp (ô 3) |
| Quên mật khẩu – nhập OTP + mật khẩu mới | `UcOtpReset` | ui-Login_SignUp (ô 4) |
| Khung chứa 4 màn trên | `FormAuth` | — |
| Trang chủ | `FormHome` | ui-Home (ô 1) |
| Phòng chờ + Cài đặt phòng | `FormRoom` + `UcRoomSettings` | ui-Home (ô 2) |
| Màn chơi (4 trạng thái) | `FormRoom` + `UcGameBoard` | ui-Home (ô 3–6) |

**Lý do tách `UserControl`:** mỗi màn hình đăng nhập/đăng ký là một `UserControl` riêng nên mở được trong Designer độc lập, không phải chạy chương trình để chuyển qua lại. `FormAuth` chỉ là khung nền (doodle + logo + hàng avatar) và đổi nội dung bằng cách thay control trong `pnlHost`.

---

## 2. Quy tắc để giữ kéo thả & xem trước trong Designer

1. **Không tạo control chỉ bằng code.** Mọi control nhìn thấy trên màn hình phải được khai báo trong `*.Designer.cs` (`InitializeComponent`). Code tay chỉ dành cho logic.
2. **Custom control phải có thể kéo từ Toolbox.** Gắn attribute:
   ```csharp
   [DesignerCategory("Code")]
   [ToolboxItem(true)]
   [DefaultEvent("Click")]
   public class RoundedButton : Button { ... }
   ```
   Build solution (`Ctrl+Shift+B`) thì control tự xuất hiện trong Toolbox, mục **"DrawGuess Controls"**.
3. **Mọi tuỳ chỉnh hiển thị là Property công khai** để chỉnh ở cửa sổ Properties (không hard-code trong `OnPaint`):
   ```csharp
   [Category("DrawGuess"), DefaultValue(20)]
   public int CornerRadius { get => _r; set { _r = value; Invalidate(); } }
   ```
   Mỗi property đổi giá trị phải gọi `Invalidate()` để Designer vẽ lại ngay.
4. **Bảo vệ code chạy lúc thiết kế.** Không gọi mạng, database, timer, socket trong constructor hoặc `OnLoad` khi đang ở Designer:
   ```csharp
   protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;
   protected override void OnLoad(EventArgs e)
   {
       base.OnLoad(e);
       if (IsDesign) return;   // chỉ chạy khi chạy thật
       StartRealtime();
   }
   ```
   (Dùng `LicenseManager.UsageMode` thay vì `DesignMode` vì `DesignMode` luôn `false` trong constructor và control lồng nhau.)
5. **Có dữ liệu mẫu để xem trước.** Control có dữ liệu động (`PlayerCard`, `DrawingCanvas`, `ChatBox`, `HintPill`) phải có property `PreviewState` hoặc tự vẽ dữ liệu giả khi `IsDesign == true`, để Designer không hiện ô trống.
6. **Dùng `Anchor`/`Dock`/`TableLayoutPanel`** thay vì toạ độ tuyệt đối, để form co giãn khi người dùng kéo to/nhỏ cửa sổ. Đặt `MinimumSize` cho mọi form.
7. **Tài nguyên (ảnh, icon) lưu trong `Resources.resx`**, không đọc từ đường dẫn file. Designer mới hiển thị được ảnh.
8. **Font:** thiết kế dùng font bo tròn (đề xuất **Quicksand** hoặc **Baloo 2**). Nếu chưa cài font, Designer tự rơi về `Segoe UI`. Cho phép cả hai bằng helper `FontLoader` (nạp qua `PrivateFontCollection` khi chạy thật; ở Designer dùng font fallback).
9. **Bật `DoubleBuffered = true`** cho mọi control tự vẽ để tránh nháy hình.
10. **Không sửa tay vùng `#region Windows Form Designer generated code`.** Nếu cần đổi, sửa trong Designer rồi build lại.

---

## 3. Design tokens (lấy từ ảnh thiết kế)

### Màu sắc
| Tên token | Mã màu (xấp xỉ) | Dùng cho |
|---|---|---|
| `Bg` | `#5B58C9` | Nền form đăng nhập / trang chủ |
| `BgDeep` | `#2F2E94` | Panel người chơi, khung chat, thanh trên |
| `Pink` | `#E88BEB` | Nút "TẠO PHÒNG MỚI", thẻ người chơi đang vẽ, thanh hiển thị từ |
| `PinkSoft` | `#F7A8F4` | Khung form đăng nhập/đăng ký (dạng bong bóng thoại) |
| `Lavender` | `#EEEBFF` | Nền ô nhập, panel trắng trang chủ |
| `Ink` | `#2A2A7A` | Chữ trên nút/ô nhập |
| `White` | `#FFFFFF` | Bảng vẽ, chữ trên nền tối |
| `Online` | `#22C55E` | Chấm trạng thái ONLINE |
| `Border` | `#C9C4FF` | Viền panel, viền ô nhập |

Bảng màu cọ vẽ (từ trên xuống): đen, đỏ, cam, vàng, xanh lá, xanh dương, tím, hồng.

### Kích thước & bo góc
- Cỡ form đề xuất: `ClientSize = 1024 × 576` (tỉ lệ 16:9 như thiết kế), `MinimumSize = 900 × 520`.
- Bo góc: panel lớn `24`, nút/ô nhập `14`, avatar tròn `50%`.
- Khoảng cách chuẩn: `8 / 12 / 16 / 24`.

Đặt toàn bộ ở một file duy nhất:
```csharp
public static class Theme
{
    public static readonly Color Bg      = ColorTranslator.FromHtml("#5B58C9");
    public static readonly Color BgDeep  = ColorTranslator.FromHtml("#2F2E94");
    public static readonly Color Pink    = ColorTranslator.FromHtml("#E88BEB");
    public static readonly Color PinkSoft= ColorTranslator.FromHtml("#F7A8F4");
    public static readonly Color Lavender= ColorTranslator.FromHtml("#EEEBFF");
    public static readonly Color Ink     = ColorTranslator.FromHtml("#2A2A7A");
    public static readonly Color Online  = ColorTranslator.FromHtml("#22C55E");
    public static readonly Color[] Brush = { /* 8 màu cọ theo thứ tự trên */ };
}
```

---

## 4. Cấu trúc solution

```
DrawGuess.sln
└─ DrawGuess.UI
   ├─ Theme/            Theme.cs, FontLoader.cs
   ├─ Controls/         (custom control, kéo từ Toolbox)
   │   ├─ RoundedPanel.cs
   │   ├─ BubblePanel.cs            // khung hồng dạng bong bóng thoại
   │   ├─ RoundedButton.cs
   │   ├─ PlaceholderTextBox.cs     // ô nhập có chữ mờ gợi ý
   │   ├─ AvatarBox.cs              // avatar tròn + vương miện tuỳ chọn
   │   ├─ AvatarRow.cs              // hàng 8 avatar dưới logo
   │   ├─ PlayerCard.cs
   │   ├─ HintPill.cs               // thanh "Nhóm 6 đang vẽ… | Từ cần đoán"
   │   ├─ ToolButton.cs             // nút công cụ vẽ (bút, đường, tròn, vuông, tô)
   │   ├─ ColorSwatch.cs
   │   ├─ DrawingCanvas.cs
   │   ├─ ChatBox.cs
   │   └─ StatusDot.cs
   ├─ Auth/             FormAuth + UcLogin, UcRegister, UcForgotEmail, UcOtpReset
   ├─ Home/             FormHome
   ├─ Room/             FormRoom, UcRoomSettings, UcPlayerList, UcGameBoard
   ├─ Services/         IAuthService, IRoomService, IGameService (+ bản Mock)
   └─ Resources/        Resources.resx (logo, doodle, icon, avatar 8 màu)
```

---

## 5. Danh sách Custom Control

| Control | Kế thừa | Property chính (hiện trong Properties) | Ghi chú vẽ |
|---|---|---|---|
| `RoundedPanel` | `Panel` | `CornerRadius`, `FillColor`, `BorderColor`, `BorderWidth` | `GraphicsPath` bo góc, `SmoothingMode.AntiAlias` |
| `BubblePanel` | `RoundedPanel` | `TailSide` (BottomLeft/BottomRight), `TailSize` | Vẽ thêm "đuôi" bong bóng thoại như khung form đăng nhập |
| `RoundedButton` | `Button` | `CornerRadius`, `NormalColor`, `HoverColor`, `PressedColor`, `Icon` | `FlatStyle.Flat`, vẽ lại trong `OnPaint`, đổi màu khi hover/press |
| `PlaceholderTextBox` | `UserControl` bọc `TextBox` | `PlaceholderText`, `IsPassword`, `CornerRadius` | Nền `Lavender`, không viền thô; chữ mờ biến mất khi gõ |
| `AvatarBox` | `Control` | `AvatarImage`, `ShowCrown`, `BorderColor` | Cắt tròn bằng `Region`/`GraphicsPath` |
| `AvatarRow` | `Control` | `Avatars` (8 ảnh), `CrownIndex` | Hàng 8 avatar cảm xúc dưới logo (avatar thứ 6 có vương miện) |
| `PlayerCard` | `RoundedPanel` | `PlayerName`, `Avatar`, `IsDrawing`, `IsSelf`, `Score`, `HasGuessed` | `IsDrawing` → nền `Pink`; còn lại viền `Border` |
| `HintPill` | `RoundedPanel` | `DrawerText`, `HintText`, `Mode` (enum, xem §8) | Nửa trái "Nhóm 6 đang vẽ…", nửa phải hiện từ/gợi ý |
| `ToolButton` | `Control` | `Tool` (Pen/Line/Ellipse/Rect/Fill), `Selected`, `Icon` | Chọn thì có nền sáng |
| `ColorSwatch` | `Control` | `SwatchColor`, `Selected` | Chấm tròn nhỏ, chọn thì có viền |
| `DrawingCanvas` | `Control` | `IsReadOnly`, `CurrentTool`, `BrushColor`, `BrushSize`, `PreviewImage` | Xem §7 |
| `ChatBox` | `UserControl` | `Messages`, `InputPlaceholder`, `IsInputEnabled` | Tiêu đề "Khung chat", danh sách tin, ô nhập đáy |
| `StatusDot` | `Control` | `IsOnline` | Chấm xanh + chữ "ONLINE" |

---

## 6. Đặc tả từng màn hình

> Tên control theo quy ước tiền tố: `pnl` Panel · `btn` Button · `txt` TextBox · `lbl` Label · `chk` CheckBox · `cbo` ComboBox · `pic` PictureBox · `uc` UserControl.

### 6.1 `FormAuth` (khung nền chung cho đăng nhập / đăng ký)

- `FormBorderStyle = FixedSingle` (hoặc `None` + tự vẽ thanh tiêu đề), `StartPosition = CenterScreen`, `BackColor = Theme.Bg`.
- Nền doodle (bút chì, bảng màu, đồng hồ bấm giờ, bóng đèn, "???", sổ tay, sao, tim) là **ảnh nền** đặt ở `BackgroundImage` + `BackgroundImageLayout = Stretch`. Designer sẽ hiện luôn.
- Control:

| Tên | Loại | Vị trí / ghi chú |
|---|---|---|
| `picLogo` | PictureBox | Căn giữa trên cùng, chữ **DRAW & GUESS** |
| `avatarRow` | `AvatarRow` | Ngay dưới logo, căn giữa |
| `pnlHost` | Panel (Dock=Fill phần dưới) | Chứa 1 UserControl tại một thời điểm |

- Chuyển màn bằng một hàm duy nhất:
```csharp
public void Navigate(UserControl uc)
{
    pnlHost.Controls.Clear();
    uc.Anchor = AnchorStyles.None;
    pnlHost.Controls.Add(uc);
    uc.Location = new Point((pnlHost.Width - uc.Width) / 2, 0);
}
```

### 6.2 `UcLogin` — Đăng nhập
Khung `BubblePanel` nền `PinkSoft`, rộng ~ 460.

| Control | Loại | Nội dung / hành vi |
|---|---|---|
| `lblUser` + `txtUsername` | Label + `PlaceholderTextBox` | "Tài khoản" / *Nhập tài khoản* |
| `lblPass` + `txtPassword` | Label + `PlaceholderTextBox` (`IsPassword=true`) | "Mật khẩu" / *Nhập mật khẩu* |
| `chkRemember` | CheckBox | Ghi nhớ đăng nhập |
| `lnkForgot` | LinkLabel | "Quên mật khẩu?" → `Navigate(new UcForgotEmail())` |
| `lblNoAccount` + `lnkRegister` | Label + LinkLabel | "Chưa có tài khoản? **Đăng ký**" → `Navigate(new UcRegister())` |
| `btnLogin` | `RoundedButton` | **Đăng nhập** (nền `BgDeep`, chữ trắng). `AcceptButton` của form |

Kiểm tra: tài khoản/mật khẩu không rỗng; lỗi hiển thị bằng `ErrorProvider` (không dùng MessageBox).

### 6.3 `UcRegister` — Đăng ký
| Control | Nội dung |
|---|---|
| `txtUsername` | Tài khoản |
| `txtEmail` | Email (kiểm tra định dạng) |
| `txtPassword` | Mật khẩu (≥ 6 ký tự) |
| `txtConfirm` | Xác nhận mật khẩu (phải trùng) |
| `btnBack` | **Quay lại** → `UcLogin` |
| `btnRegister` | **Đăng ký** |

### 6.4 `UcForgotEmail` — Nhập email để nhận OTP
- `lblInstruction`: *"Vui lòng nhập địa chỉ email đã đăng ký để nhận mã OTP!"*
- `txtEmail`: *Nhập email của bạn*
- `btnBack` **Quay lại** · `btnSendOtp` nút chính → `UcOtpReset`.
- ⚠ Trong ảnh thiết kế nút chính ở màn này ghi **"Đăng nhập"**, rất có thể là nhầm lẫn khi dựng mockup. Mặc định trong code đặt chữ **"Gửi mã OTP"**; đổi lại ở Properties nếu bạn muốn giữ nguyên bản thiết kế.

### 6.5 `UcOtpReset` — Nhập OTP + đặt mật khẩu mới
| Control | Nội dung |
|---|---|
| `txtOtp` + `lblOtpStatus` | Mã OTP, nhãn nhỏ trạng thái "(Đã gửi…)" kèm đếm ngược gửi lại |
| `txtNewPassword` | Mật khẩu |
| `txtConfirm` | Xác nhận mật khẩu |
| `btnBack` | **Quay lại** → `UcForgotEmail` |
| `btnConfirm` | Nút chính. Ảnh ghi "Đăng ký"; mặc định đặt **"Xác nhận"** (cùng lưu ý như 6.4) |

### 6.6 `FormHome` — Trang chủ
- Thanh trên (`pnlTop`, Dock=Top, nền `Bg`): logo bút chì + chữ "Draw and Guess" (`picLogo`), tiêu đề **"READY TO DRAW ?"** (`lblTitle`, in đậm, màu trắng), `avatarRow` 8 avatar bên dưới tiêu đề.
- Thân (`pnlBody`): một `RoundedPanel` nền `Lavender`, căn giữa, rộng ~ 70% form.

| Control | Loại | Nội dung / hành vi |
|---|---|---|
| `btnCreateRoom` | `RoundedButton` (nền `Pink`, có icon nhóm người) | **TẠO PHÒNG MỚI** → mở `FormRoom` ở trạng thái Lobby với chủ phòng = người dùng |
| `txtRoomCode` | `PlaceholderTextBox` | *Nhập mã phòng…* (viết hoa tự động, tối đa 6 ký tự) |
| `btnJoin` | `RoundedButton` (nền `BgDeep`, chữ trắng) | **THAM GIA** → kiểm tra mã → `FormRoom` |
| `statusOnline` | `StatusDot` | Góc dưới phải panel: chấm xanh + **ONLINE** |

- Phím `Enter` trong `txtRoomCode` gọi `btnJoin.PerformClick()`.
- `btnJoin` bị vô hiệu hoá khi mã chưa đủ 6 ký tự.

### 6.7 `FormRoom` — Bố cục 3 cột dùng chung cho Phòng chờ và Màn chơi

```
┌──────────────────────────────────────────────────────────────┐
│ [Logo]  [ Phòng: abc123  ⚙ 👥  ⏱  ]            [Avatar Nhóm 6 ⎋]│  pnlTop  (Dock=Top)
├──────────┬───────────────────────────────────┬───────────────┤
│ Người    │                                   │  Khung chat   │
│ chơi 3/8 │        pnlCenter                  │               │
│ [Card]   │  (UcRoomSettings  hoặc            │   ChatBox     │
│ [Card]   │   UcGameBoard)                    │               │
│ [Card]   │                                   │               │
└──────────┴───────────────────────────────────┴───────────────┘
```
Dùng `TableLayoutPanel` 3 cột: `Absolute 190px | Percent 100% | Absolute 230px`. Cột trái & phải nền `BgDeep`, `RoundedPanel`.

**`pnlTop`**
- `picLogo` trái.
- `pnlRoomInfo` (`RoundedPanel` viền sáng): chữ **"Phòng: abc123"** + 3 nhãn nhỏ có icon: *Số người*, *Thời gian vẽ*, *Vòng hiện tại* (`lblPlayers`, `lblTime`, `lblRound`).
- `pnlProfile`: avatar + tên ("Nhóm 6") + nút thoát `btnLeave` (icon cửa ra) → hỏi xác nhận rời phòng.

**Cột trái `ucPlayerList`**
- Tiêu đề: **"Người chơi (3/8)"** kèm icon nhóm.
- Danh sách `PlayerCard`: avatar + tên. Thẻ của người đang vẽ nền `Pink`, các thẻ khác viền sáng.
- Thêm vào thẻ (không có trong ảnh nhưng cần cho gameplay): điểm số, dấu ✓ xanh khi đã đoán đúng — ẩn khi ở Lobby.

**Cột phải `chatBox`**
- Tiêu đề **"Khung chat"**, ô nhập đáy *"Nhập đáp án tại đây"*.
- `Enter` để gửi. Người đang vẽ: `IsInputEnabled = false`.

#### 6.7a `UcRoomSettings` — Hộp "Cài đặt phòng" (Lobby, chỉ chủ phòng chỉnh được)

`RoundedPanel` nền `BgDeep`, viền sáng, tiêu đề **⚙ Cài đặt phòng** và nút đóng `✕`. Dùng `TableLayoutPanel` 2 cột (nhãn có icon | điều khiển).

| Nhãn | Control | Giá trị mẫu |
|---|---|---|
| Số người chơi | `cboMaxPlayers` | 8 người (2–12) |
| Ngôn ngữ | `cboLanguage` | Tiếng Việt |
| Thời gian vẽ | `cboDrawTime` | 80 giây |
| Số vòng | `cboRounds` | 3 vòng |
| Chế độ chơi | `cboMode` | Bình thường |
| Số từ | `cboWordCount` | 3 từ (số từ để người vẽ chọn) |
| Gợi ý | `cboHints` | 2 gợi ý |
| Từ tùy chỉnh | `txtCustomWords` (multiline) + `chkOnlyCustom` "Chỉ dùng từ tùy chỉnh" | placeholder *Nhập từ, cách nhau bằng dấu phẩy…* |
| — | `btnCreate` (`RoundedButton`, nền `Pink`, icon dấu cộng) | **TẠO PHÒNG** |

- Người chơi không phải chủ phòng: các control `Enabled = false`, ẩn `btnCreate`.
- Sau khi bấm **TẠO PHÒNG**, nút đổi thành **BẮT ĐẦU** (cần ≥ 2 người).

#### 6.7b `UcGameBoard` — Màn chơi
Cấu trúc:
- Hàng trên: `hintPill` (xem §8) đặt phía trên bảng vẽ.
- Bên trái bảng vẽ: thanh công cụ dọc `pnlTools` (Dock=Left, rộng ~ 36).
- Giữa: `drawingCanvas` nền trắng, bo góc.

`pnlTools` từ trên xuống (đúng thứ tự ảnh):
1. `tbPen` Bút · 2. `tbLine` Đường thẳng · 3. `tbEllipse` Hình tròn · 4. `tbRect` Hình vuông · 5. `tbFill` Tô màu (icon bảng màu)
6. Dải 8 `ColorSwatch` (đen, đỏ, cam, vàng, xanh lá, xanh dương, tím, hồng)
7. `btnClear` Xoá hết (icon thùng rác) ở đáy

Chỉ **người vẽ** thấy và dùng được `pnlTools`. Người đoán: `pnlTools.Visible = false` (hoặc `Enabled = false`) và `drawingCanvas.IsReadOnly = true`.

---

## 7. `DrawingCanvas` — Bảng vẽ

Mục tiêu: vẽ mượt, đồng bộ qua mạng bằng **dữ liệu nét vẽ (vector)** chứ không gửi ảnh.

```csharp
public enum DrawTool { Pen, Line, Ellipse, Rect, Fill }

public class Stroke
{
    public DrawTool Tool;
    public Color Color;
    public float Size;
    public List<PointF> Points = new();   // toạ độ chuẩn hoá 0..1 để đồng bộ mọi kích thước
}

[ToolboxItem(true), DesignerCategory("Code")]
public class DrawingCanvas : Control
{
    private readonly List<Stroke> _strokes = new();
    private Stroke _current;

    public DrawingCanvas()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    [Category("DrawGuess")] public bool IsReadOnly { get; set; }
    [Category("DrawGuess")] public DrawTool CurrentTool { get; set; } = DrawTool.Pen;
    [Category("DrawGuess")] public Color BrushColor { get; set; } = Color.Black;
    [Category("DrawGuess"), DefaultValue(4f)] public float BrushSize { get; set; } = 4f;

    // Gửi cho server khi hoàn tất một nét
    public event Action<Stroke> StrokeCompleted;
    public event Action ClearRequested;

    // Nhận nét từ mạng
    public void ApplyRemoteStroke(Stroke s) { _strokes.Add(s); Invalidate(); }
    public void Clear() { _strokes.Clear(); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            DrawPreview(e.Graphics);       // vẽ hình con mèo mẫu để xem trước trong Designer
            return;
        }
        foreach (var s in _strokes) DrawStroke(e.Graphics, s);
        if (_current != null) DrawStroke(e.Graphics, _current);
    }

    protected override void OnMouseDown(MouseEventArgs e) { if (IsReadOnly) return; /* bắt đầu nét */ }
    protected override void OnMouseMove(MouseEventArgs e) { if (IsReadOnly || _current == null) return; /* thêm điểm */ }
    protected override void OnMouseUp(MouseEventArgs e)   { if (IsReadOnly || _current == null) return; /* kết thúc + StrokeCompleted */ }
}
```

Yêu cầu:
- **Toạ độ chuẩn hoá (0..1)** để người chơi có cỡ cửa sổ khác nhau vẫn thấy nét vẽ đúng vị trí.
- **Tô màu (Fill)** dùng flood-fill trên `Bitmap` đệm; gửi lệnh `FillCommand(point, color)` thay vì gửi cả ảnh.
- **Hình** (đường, tròn, vuông): xem trước kéo-thả theo chuột (`_current` cập nhật mỗi lần `MouseMove`), chốt khi thả chuột.
- Giới hạn gửi mạng: gom điểm, tối đa ~ 30 gói/giây.
- `PreviewImage` / `DrawPreview`: trong Designer luôn hiện hình mẫu (con mèo) để thấy rõ bố cục.

---

## 8. Bốn trạng thái màn chơi (khớp 4 ô cuối trong `ui-Home.jpg`)

`HintPill.Mode` điều khiển nửa phải của thanh trên bảng vẽ:

```csharp
public enum HintMode
{
    DrawerPicking,   // ô 3: người vẽ đang chọn từ → hiện "Từ cần đoán", bảng trống
    GuesserHint,     // ô 4: người đoán thấy gợi ý "C__ m__o", bảng hiện nét vẽ realtime
    DrawerWord,      // ô 5: người vẽ thấy đầy đủ "Con mèo"
    Hidden           // ô 6: ẩn từ "######" (người đã đoán đúng/khán giả chưa được xem)
}
```

| Trạng thái | `HintPill` bên phải | Bảng vẽ | Thanh công cụ | Ô chat |
|---|---|---|---|---|
| `DrawerPicking` | "Từ cần đoán" | Trống, `IsReadOnly=false` | Hiện | Khoá |
| `GuesserHint` | "C__ m__o" | Hiện nét realtime, `IsReadOnly=true` | Ẩn | Mở |
| `DrawerWord` | "Con mèo" | `IsReadOnly=false` | Hiện | Khoá |
| `Hidden` | "######" | `IsReadOnly=true` | Ẩn | Mở |

Quy ước nửa trái của `HintPill`: **"{Tên} đang vẽ…"** kèm icon bút. Chuyển trạng thái bằng:
```csharp
public void SetState(HintMode mode, string word, bool isDrawer)
{
    hintPill.Mode = mode;
    hintPill.HintText = mode switch {
        HintMode.DrawerPicking => "Từ cần đoán",
        HintMode.GuesserHint   => MaskWord(word),   // "Con mèo" → "C__ m__o"
        HintMode.DrawerWord    => word,
        _                      => "######"
    };
    drawingCanvas.IsReadOnly = !isDrawer;
    pnlTools.Visible = isDrawer;
    chatBox.IsInputEnabled = !isDrawer;
}
```

---

## 9. Luồng chuyển màn hình

```
FormAuth
 ├─ UcLogin ──(Đăng nhập OK)──────────────► FormHome
 │    ├─(Quên mật khẩu?)─► UcForgotEmail ─► UcOtpReset ─► UcLogin
 │    └─(Đăng ký)───────► UcRegister ─────► UcLogin
FormHome
 ├─ TẠO PHÒNG MỚI ─► FormRoom (Lobby + UcRoomSettings, chủ phòng)
 └─ THAM GIA (mã) ─► FormRoom (Lobby, khách)
FormRoom
 └─ Lobby ─(BẮT ĐẦU)─► UcGameBoard (4 trạng thái §8) ─► Kết thúc ─► Lobby / FormHome
```

---

## 10. Tách giao diện khỏi logic (để Designer chạy được)

UI chỉ gọi interface; bản `Mock` dùng cho Designer/chạy thử, bản thật gắn socket sau.

```csharp
public interface IAuthService
{
    Task<bool> LoginAsync(string user, string pass);
    Task<bool> RegisterAsync(string user, string email, string pass);
    Task SendOtpAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string otp, string newPass);
}
public interface IRoomService
{
    Task<string> CreateRoomAsync(RoomSettings s);          // trả về mã 6 ký tự
    Task<bool>   JoinRoomAsync(string code);
    event Action<IReadOnlyList<PlayerInfo>> PlayersChanged;
    event Action<ChatMessage>               ChatReceived;
}
public interface IGameService
{
    event Action<Stroke> StrokeReceived;
    void SendStroke(Stroke s);
    Task<bool> SubmitGuessAsync(string text);
}
```
Form nhận service qua constructor **không tham số** + property `Service` (để Designer khởi tạo được form), ví dụ:
```csharp
public FormRoom() { InitializeComponent(); }                 // Designer dùng
public IRoomService Service { get; set; } = new MockRoomService();
```

---

## 11. Checklist nghiệm thu

- [ ] Mở từng file (`UcLogin`, `UcRegister`, `UcForgotEmail`, `UcOtpReset`, `FormHome`, `FormRoom`, `UcRoomSettings`, `UcGameBoard`) ở tab **Design** thấy giao diện đúng thiết kế, **không lỗi "The designer could not be shown"**.
- [ ] Kéo được mọi custom control từ Toolbox (mục "DrawGuess Controls") vào form trống và chỉnh được thuộc tính trong Properties.
- [ ] Mọi chữ, màu, bo góc đổi được trong Designer mà không sửa code.
- [ ] Không có `new Control()` chỉ-tạo-bằng-code cho thành phần hiển thị cố định.
- [ ] Không có truy cập mạng/DB/timer khi ở Design time.
- [ ] Co giãn cửa sổ: bố cục 3 cột của `FormRoom` giữ đúng tỉ lệ, bảng vẽ không méo.
- [ ] 4 trạng thái §8 có thể xem trước bằng cách đổi `HintPill.Mode` trong Properties.
- [ ] Phím tắt: `Enter` đăng nhập/gửi đáp án/tham gia phòng, `Esc` đóng hộp cài đặt.
- [ ] Mọi chuỗi giao diện tập trung ở `Resources.resx` (chuẩn bị đa ngôn ngữ Việt/Anh).

---

## 12. Danh sách tài nguyên cần xuất từ thiết kế

| Tài nguyên | Ghi chú |
|---|---|
| Logo "Draw and Guess" (bút chì + chữ viết tay) | PNG nền trong suốt, 2 cỡ (header nhỏ / trang đăng nhập lớn) |
| Logo chữ "DRAW & GUESS" trang đăng nhập | PNG trong suốt |
| Nền doodle trang đăng nhập | Ảnh nền 1920×1080, nét trắng trên nền `Bg` |
| 8 avatar cảm xúc (đỏ, cam, vàng, xanh lá, xanh ngọc, xanh dương + vương miện, tím, hồng) | PNG 128×128 |
| Icon công cụ: bút, đường, tròn, vuông, bảng màu, thùng rác | PNG/SVG 24×24, màu trắng |
| Icon: nhóm người, đồng hồ, vòng chơi, cài đặt, thoát phòng, dấu cộng | PNG/SVG 20×20 |
| Hình con mèo mẫu | Dùng cho `PreviewImage` của `DrawingCanvas` |
