using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Home;
using Draw___Guess.Networking;
using Draw___Guess.Services;
using Draw___Guess.Session;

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

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (IsDesign) return;

        // "Ghi nhớ đăng nhập": token còn hạn thì vào thẳng màn hình chính.
        if (Sessions.TryRestore() is { } saved)
            CompleteAuthentication(saved, remember: true);
    }

    public void Navigate(UserControl uc)
    {
        if (uc == null) return;

        foreach (Control existing in pnlHost.Controls)
            existing.Dispose();

        pnlHost.Controls.Clear();
        uc.Anchor = AnchorStyles.None;
        pnlHost.Controls.Add(uc);
        CenterHostedControl();

        AcceptButton = uc switch
        {
            UcLogin login => login.DefaultButton,
            UcRegister register => register.DefaultButton,
            UcForgotEmail forgot => forgot.DefaultButton,
            UcOtpReset otp => otp.DefaultButton,
            _ => null
        };
    }

    internal void CompleteAuthentication(AuthSession session, bool remember)
    {
        Sessions.SignIn(session, remember);
        AuthenticatedUser?.Invoke(session.Username);

        var home = new FormHome
        {
            CurrentUsername = session.Username
        };

        bool loggingOut = false;
        home.LogoutRequested += () =>
        {
            loggingOut = true;
            Sessions.SignOut();
            home.Close();
            Show();
            Navigate(new UcLogin());
        };
        home.FormClosed += (_, _) =>
        {
            if (!loggingOut)
                Close();
        };

        Hide();
        home.Show();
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
