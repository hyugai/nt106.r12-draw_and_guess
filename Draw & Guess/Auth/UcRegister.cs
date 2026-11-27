using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Auth;

public partial class UcRegister : UserControl
{
    public UcRegister()
    {
        InitializeComponent();
        txtUsername.KeyDown += Input_KeyDown;
        txtEmail.KeyDown += Input_KeyDown;
        txtPassword.KeyDown += Input_KeyDown;
        txtConfirm.KeyDown += Input_KeyDown;
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    internal RoundedButton DefaultButton => btnRegister;

    private FormAuth? HostForm => FindForm() as FormAuth;

    private void Input_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnRegister.PerformClick();
        }
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        HostForm?.Navigate(new UcLogin());
    }

    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;

        errorProvider.Clear();
        string user = txtUsername.ActualText.Trim();
        string email = txtEmail.ActualText.Trim();
        string pass = txtPassword.ActualText;
        string confirm = txtConfirm.ActualText;

        bool valid = true;
        if (string.IsNullOrEmpty(user))
        {
            errorProvider.SetError(txtUsername, "Vui lòng nhập tài khoản.");
            valid = false;
        }
        if (!IsValidEmail(email))
        {
            errorProvider.SetError(txtEmail, "Email không đúng định dạng.");
            valid = false;
        }
        if (pass.Length < 6)
        {
            errorProvider.SetError(txtPassword, "Mật khẩu phải có ít nhất 6 ký tự.");
            valid = false;
        }
        if (confirm != pass)
        {
            errorProvider.SetError(txtConfirm, "Xác nhận mật khẩu không khớp.");
            valid = false;
        }
        if (!valid) return;

        var host = HostForm;
        if (host == null) return;

        btnRegister.Enabled = false;
        try
        {
            bool ok = await host.AuthService.RegisterAsync(user, email, pass);
            if (ok)
            {
                host.Navigate(new UcLogin());
            }
            else
            {
                errorProvider.SetError(txtUsername, "Tài khoản đã tồn tại hoặc thông tin không hợp lệ.");
            }
        }
        finally
        {
            if (!IsDisposed)
                btnRegister.Enabled = true;
        }
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email && email.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}
