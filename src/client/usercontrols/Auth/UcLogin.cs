using System;
using System.ComponentModel;
using System.Windows.Forms;
using contracts.auth;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Services;

namespace Draw___Guess.Auth;

public partial class UcLogin : UserControl
{
    private const string GoogleButtonText = "Đăng nhập với Google";
    private static readonly TimeSpan GoogleTimeout = TimeSpan.FromMinutes(5);
    private string? _googleClientId;
    private bool _canStartGoogle;

    // Khác null khi đang chờ người dùng đăng nhập trong trình duyệt.
    private CancellationTokenSource? _googleWait;

    public UcLogin()
    {
        InitializeComponent();
        btnGoogle.Enabled = false;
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

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign || HostForm is not { } host) return;

        if (RememberedAccount.Default.Load() is { } remembered)
        {
            txtUsername.Text = remembered;
            chkRemember.Checked = true;
            BeginInvoke(() => txtPassword.Focus());
        }

        btnGoogle.Text = "Đang kiểm tra Google…";
        try
        {
            await LoadGoogleConfigAsync(host);
        }
        catch (Exception)
        {
            if (IsDisposed) return;
            // A cold server can time out. Keep password login available and allow a retry.
            _canStartGoogle = true;
            btnGoogle.Text = "Thử lại đăng nhập Google";
        }
        if (!IsDisposed)
            btnGoogle.Enabled = btnLogin.Enabled && _canStartGoogle;
    }

    private async Task LoadGoogleConfigAsync(FormAuth host)
    {
        var api = host.Api;
        _googleClientId = await api.GetGoogleClientIdAsync();
        if (IsDisposed) return;

        _canStartGoogle = _googleClientId is not null;
        btnGoogle.Text = _canStartGoogle ? GoogleButtonText :
            api.AllowsGoogleSignIn ? "Máy chủ chưa bật Google" : "Google cần HTTPS";
    }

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
            RememberedAccount.Default.Save(chkRemember.Checked ? user : null);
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
                btnGoogle.Enabled = _canStartGoogle;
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
            if (_googleClientId is null)
                await LoadGoogleConfigAsync(host);
            if (IsDisposed || _googleClientId is null) return;

            var login = await WaitForBrowserAsync(_googleClientId);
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
                btnGoogle.Enabled = _canStartGoogle;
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
