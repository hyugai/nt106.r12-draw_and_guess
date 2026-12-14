using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Draw___Guess.Home;
using contracts.auth;
using Draw___Guess.Networking;
using Draw___Guess.Services;
using Draw___Guess.Session;
using IAuthService = Draw___Guess.Services.IAuthService;

namespace Draw___Guess.Auth;

public partial class FormAuth : Form
{
    public FormAuth()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        pnlHost.Resize += (_, _) => CenterHostedControl();
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    // Đăng nhập / đăng ký / lịch sử trận đi qua ServerApi (luồng multiplayer).
    private ServerApi? _api;
    internal ServerApi Api => _api ??= new ServerApi();

    // Chỉ còn dùng cho quên mật khẩu (OTP).
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IAuthService AuthService { get; set; } = CreateDefaultAuthService();

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public SessionStore Sessions { get; set; } = SessionStore.Shared;

    public event Action<string>? AuthenticatedUser;

    /// <summary>
    /// Mặc định gọi server thật. Đặt biến môi trường DRAWGUESS_USE_MOCK_AUTH=1
    /// để dùng tài khoản giả (admin / Demo@123) khi không chạy server.
    /// </summary>
    public static IAuthService CreateDefaultAuthService() =>
        Environment.GetEnvironmentVariable("DRAWGUESS_USE_MOCK_AUTH") == "1"
            ? new MockAuthService()
            : new HttpAuthService();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;
        Navigate(new UcLogin());
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (IsDesign) return;

        // "Ghi nhớ đăng nhập": token còn hạn thì vào thẳng màn hình chính.
        if (Sessions.TryRestore() is not { } saved)
            return;

        try
        {
            await CompleteAuthenticationAsync(
                new AuthResult(saved.UserId, saved.Username, saved.AccessToken, saved.ExpiresAt),
                remember: true);
        }
        catch (Exception exception)
        {
            // Server không kết nối được hoặc token bị từ chối: bỏ phiên đã lưu, ở lại màn đăng nhập.
            Sessions.SignOut();
            if (!IsDisposed && pnlHost.Controls.Count > 0 && pnlHost.Controls[0] is UcLogin login)
                login.ShowError(ServerRequestException.Describe(exception));
        }
    }

    // Vẽ cả cửa sổ vào buffer (WS_EX_COMPOSITED) để các control nền trong suốt
    // không nhấp nháy khi đổi màn hình đăng nhập / đăng ký.
    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
            return cp;
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    private const int WM_SETREDRAW = 0x000B;

    public void Navigate(UserControl uc)
    {
        if (uc == null) return;

        // Tắt vẽ lại trong lúc đổi control để không thấy khung trống
        // hay control mới "nhảy" từ góc (0,0) vào giữa.
        bool redrawOff = IsHandleCreated;
        if (redrawOff)
            SendMessage(Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        pnlHost.SuspendLayout();
        try
        {
            var old = pnlHost.Controls.Cast<Control>().ToArray();

            uc.Anchor = AnchorStyles.None;
            uc.Visible = false;
            pnlHost.Controls.Add(uc);
            uc.BringToFront();
            CenterHostedControl();
            uc.Visible = true;

            foreach (var existing in old)
            {
                pnlHost.Controls.Remove(existing);
                existing.Dispose();
            }

            AcceptButton = uc switch
            {
                UcLogin login => login.DefaultButton,
                UcRegister register => register.DefaultButton,
                _ => null
            };
        }
        finally
        {
            pnlHost.ResumeLayout(true);
            if (redrawOff)
            {
                SendMessage(Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
                Refresh();
            }
        }
    }

    internal async Task CompleteAuthenticationAsync(AuthResult session, bool remember)
    {
        await using var connection = new GameConnection(Api.BaseAddress, session,
            SynchronizationContext.Current ?? throw new InvalidOperationException("No WinForms UI context."));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await connection.ConnectAsync(timeout.Token);
        if (IsDisposed || Disposing)
            return;

        // Chỉ lưu phiên sau khi kết nối server thành công.
        Sessions.SignIn(new AuthSession(session.UserId, session.Username, session.AccessToken, session.ExpiresAt), remember);
        AuthenticatedUser?.Invoke(session.Username);

        using var home = new FormHome(connection, Api);
        Hide();
        try
        {
            home.ShowDialog();
        }
        finally
        {
            // Chỉ xoá phiên đã nhớ khi bấm Đăng xuất hoặc token hết hạn;
            // đóng cửa sổ thì giữ lại để lần mở app sau tự đăng nhập.
            if (home.LogoutRequested || connection.IsExpired)
                Sessions.SignOut();
            if (!IsDisposed && !Disposing)
            {
                Navigate(new UcLogin());
                Show();
            }
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _api?.Dispose();
        base.OnFormClosed(e);
    }

    private void CenterHostedControl()
    {
        if (pnlHost.Controls.Count == 0) return;
        var uc = pnlHost.Controls[0];

        int w = ClientSize.Width;
        int h = ClientSize.Height;
        int headerH = lblLogo.Height + 6 + avatarRow.Height;
        int gap = Math.Clamp((h - headerH - uc.Height) / 10, 16, 36);
        int totalH = headerH + gap + uc.Height;
        int headerOffset = Math.Clamp(h / 16, 20, 48);
        int topY = Math.Max(16, (h - totalH) / 2 - headerOffset);

        lblLogo.Location = new Point((w - lblLogo.Width) / 2, topY);
        avatarRow.Location = new Point((w - avatarRow.Width) / 2, lblLogo.Bottom + 6);
        lblLogo.BringToFront();
        avatarRow.BringToFront();

        int x = Math.Max(0, (pnlHost.ClientSize.Width - uc.Width) / 2);
        int y = Math.Max(avatarRow.Bottom + 16, avatarRow.Bottom + gap + headerOffset / 2);
        uc.Location = new Point(x, y);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!IsDesign && e.CloseReason == CloseReason.UserClosing)
        {
            var res = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát ứng dụng?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (res != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }
            Application.Exit();
        }
        base.OnFormClosing(e);
    }
}
