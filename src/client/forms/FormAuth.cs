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
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        pnlHost.Resize += (_, _) => CenterHostedControl();
    }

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
        uc.Anchor = AnchorStyles.None;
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
