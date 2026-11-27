using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Home;
using Draw___Guess.Services;

namespace Draw___Guess.Auth;

public partial class FormAuth : Form
{
    public FormAuth()
    {
        InitializeComponent();
        pnlHost.Resize += (_, _) => CenterHostedControl();
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IAuthService AuthService { get; set; } = new MockAuthService();

    public event Action<string>? AuthenticatedUser;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;
        Navigate(new UcLogin());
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

    internal void CompleteAuthentication(string username)
    {
        AuthenticatedUser?.Invoke(username);

        var home = new FormHome
        {
            CurrentUsername = username
        };

        bool loggingOut = false;
        home.LogoutRequested += () =>
        {
            loggingOut = true;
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
        int x = Math.Max(0, (pnlHost.ClientSize.Width - uc.Width) / 2);
        int y = Math.Max(4, (pnlHost.ClientSize.Height - uc.Height) / 2 - 8);
        uc.Location = new Point(x, y);
    }
}
