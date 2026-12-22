using System;
using System.ComponentModel;
using System.Windows.Forms;
using contracts.auth;
using Draw___Guess.Controls;
using Draw___Guess.Networking;

namespace Draw___Guess.Auth;

public partial class UcLogin : UserControl
{
    private const string GoogleButtonText = "Đăng nhập với Google";
    private static readonly TimeSpan GoogleTimeout = TimeSpan.FromMinutes(5);

    // Khác null khi đang chờ người dùng đăng nhập trong trình duyệt.
    private CancellationTokenSource? _googleWait;

    public UcLogin()
    {
        InitializeComponent();
        lnkForgot.Visible = false;
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        txtUsername.KeyDown += Input_KeyDown;
        txtPassword.KeyDown += Input_KeyDown;
        txtUsername.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtPassword.TextChanged += (_, _) => lblError.Text = string.Empty;
        Disposed += (_, _) => _googleWait?.Cancel();
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    internal RoundedButton DefaultButton => btnLogin;

    private FormAuth? HostForm => FindForm() as FormAuth;

    private void Input_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnLogin.PerformClick();
        }
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;

        errorProvider.Clear();
        lblError.Text = string.Empty;
        string user = txtUsername.ActualText.Trim();
        string pass = txtPassword.ActualText;

        bool valid = true;
        if (string.IsNullOrEmpty(user))
        {
            errorProvider.SetError(txtUsername, "Vui lòng nhập tài khoản.");
            valid = false;
        }
        if (string.IsNullOrEmpty(pass))
        {
            errorProvider.SetError(txtPassword, "Vui lòng nhập mật khẩu.");
            valid = false;
        }
        if (!valid)
        {
            lblError.Text = "Vui lòng nhập đầy đủ tài khoản và mật khẩu.";
            return;
        }

        var host = HostForm;
        if (host == null) return;

        btnLogin.Enabled = false;
        btnGoogle.Enabled = false;
        try
        {
            var session = await host.Api.LoginAsync(user, pass);
            if (!IsDisposed && !host.IsDisposed)
                await host.CompleteAuthenticationAsync(session);
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
                lblError.Text = ServerRequestException.Describe(exception);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnLogin.Enabled = true;
                btnGoogle.Enabled = true;
            }
        }
    }

    private async void btnGoogle_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;

        // Đang chờ trình duyệt: bấm lần nữa để huỷ.
        if (_googleWait is not null)
        {
            _googleWait.Cancel();
            return;
        }

        var host = HostForm;
        if (host == null) return;

        errorProvider.Clear();
        lblError.Text = string.Empty;
        btnLogin.Enabled = false;
        btnGoogle.Enabled = false;
        try
        {
            string clientId = await host.Api.GetGoogleClientIdAsync();
            if (IsDisposed) return;

            var login = await WaitForBrowserAsync(clientId);
            if (login is null || IsDisposed) return;

            var session = await host.Api.LoginWithGoogleAsync(login);
            if (IsDisposed || host.IsDisposed) return;

            host.Activate(); // đưa app lên trước trình duyệt
            await host.CompleteAuthenticationAsync(session);
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
                lblError.Text = ServerRequestException.Describe(exception);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnLogin.Enabled = true;
                btnGoogle.Enabled = true;
            }
        }
    }

    // Trả về null khi người dùng huỷ hoặc chờ quá lâu.
    private async Task<GoogleLoginRequest?> WaitForBrowserAsync(string clientId)
    {
        using var wait = new CancellationTokenSource(GoogleTimeout);
        _googleWait = wait;
        btnGoogle.Text = "Đang chờ trình duyệt... (bấm để huỷ)";
        btnGoogle.Enabled = true;
        try
        {
            return await GoogleSignIn.AuthorizeAsync(
                clientId, GoogleSignIn.OpenDefaultBrowser, wait.Token);
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed)
                lblError.Text = "Đã huỷ đăng nhập Google.";
            return null;
        }
        finally
        {
            _googleWait = null;
            if (!IsDisposed)
            {
                btnGoogle.Text = GoogleButtonText;
                btnGoogle.Enabled = false;
            }
        }
    }

    private void lnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (IsDesign) return;
        HostForm?.Navigate(new UcRegister());
    }
}
