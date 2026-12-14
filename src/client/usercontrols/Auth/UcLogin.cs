using System;
using System.ComponentModel;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Networking;

namespace Draw___Guess.Auth;

public partial class UcLogin : UserControl
{
    public UcLogin()
    {
        InitializeComponent();
        lnkForgot.Visible = false;
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        txtUsername.KeyDown += Input_KeyDown;
        txtPassword.KeyDown += Input_KeyDown;
        txtUsername.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtPassword.TextChanged += (_, _) => lblError.Text = string.Empty;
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
        try
        {
            var session = await host.Api.LoginAsync(user, pass);
            if (!IsDisposed && !host.IsDisposed)
                await host.CompleteAuthenticationAsync(session, chkRemember.Checked);
        }
        catch (Exception exception)
        {
            if (!IsDisposed)
                ShowError(ServerRequestException.Describe(exception));
        }
        finally
        {
            if (!IsDisposed)
                btnLogin.Enabled = true;
        }
    }

    internal void ShowError(string message) => lblError.Text = message;

    private void lnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (IsDesign) return;
        HostForm?.Navigate(new UcRegister());
    }
}
