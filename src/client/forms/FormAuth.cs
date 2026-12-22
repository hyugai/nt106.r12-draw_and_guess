using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Home;
using contracts.auth;
using Draw___Guess.Networking;

namespace Draw___Guess.Auth;

public partial class FormAuth : Form
{
    public FormAuth()
    {
        InitializeComponent();
        Icon = Draw___Guess.Theme.Theme.AppIcon;
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        pnlHost.AutoScroll = true;
        pnlHost.Resize += (_, _) => CenterHostedControl();
    }

    internal FormAuth(ServerApi api) : this() => _api = api;

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private ServerApi? _api;
    internal ServerApi Api => _api ??= new ServerApi();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;
        WindowState = FormWindowState.Maximized;
        Navigate(new UcLogin());
    }

    public void Navigate(UserControl uc)
    {
        if (uc == null) return;

        foreach (Control existing in pnlHost.Controls)
            existing.Dispose();

        pnlHost.Controls.Clear();
        uc.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlHost.Controls.Add(uc);
        CenterHostedControl();

        AcceptButton = uc switch
        {
            UcLogin login => login.DefaultButton,
            UcRegister register => register.DefaultButton,
            _ => null
        };
    }

    internal async Task CompleteAuthenticationAsync(AuthResult session)
    {
        await using var connection = new GameConnection(Api.BaseAddress, session,
            SynchronizationContext.Current ?? throw new InvalidOperationException("No WinForms UI context."));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await connection.ConnectAsync(timeout.Token);
        if (IsDisposed || Disposing)
            return;

        using var home = new FormHome(connection, Api);
        void MaximizeHome(object? _, EventArgs __)
        {
            home.Load -= MaximizeHome;
            home.WindowState = FormWindowState.Maximized;
        }
        home.Load += MaximizeHome;
        Hide();
        try
        {
            home.ShowDialog();
        }
        finally
        {
            home.Load -= MaximizeHome;
            if (!IsDisposed && !Disposing)
            {
                Navigate(new UcLogin());
                Show();
                WindowState = FormWindowState.Maximized;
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

        int w = pnlHost.ClientSize.Width;
        var layout = AuthLayout.Fit(pnlHost.ClientSize.Height, uc.Height, lblLogo.Height, avatarRow.Height);
        lblLogo.Visible = layout.ShowLogo;
        avatarRow.Visible = layout.ShowAvatars;
        lblLogo.Location = new Point((w - lblLogo.Width) / 2, layout.Top);
        avatarRow.Location = new Point((w - avatarRow.Width) / 2, lblLogo.Bottom + 6);
        lblLogo.BringToFront();
        avatarRow.BringToFront();

        var scroll = pnlHost.AutoScrollPosition;
        uc.Location = new Point(Math.Max(0, (w - uc.Width) / 2) + scroll.X, layout.PanelTop + scroll.Y);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!IsDesign && e.CloseReason == CloseReason.UserClosing)
        {
            if (!Draw___Guess.Theme.Theme.ConfirmExitApplication())
            {
                e.Cancel = true;
                return;
            }
            Application.Exit();
        }
        base.OnFormClosing(e);
    }
}
