using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Auth;

public partial class UcForgotEmail : UserControl
{
    public UcForgotEmail()
    {
        InitializeComponent();
        txtEmail.KeyDown += Input_KeyDown;
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    internal RoundedButton DefaultButton => btnSendOtp;

    private FormAuth? HostForm => FindForm() as FormAuth;

    private void Input_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnSendOtp.PerformClick();
        }
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        HostForm?.Navigate(new UcLogin());
    }

    private async void btnSendOtp_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;

        errorProvider.Clear();
        string email = txtEmail.ActualText.Trim();
        if (!IsValidEmail(email))
        {
            errorProvider.SetError(txtEmail, "Vui lòng nhập email hợp lệ.");
            return;
        }

        var host = HostForm;
        if (host == null) return;

        btnSendOtp.Enabled = false;
        try
        {
            await host.AuthService.SendOtpAsync(email);
            host.Navigate(new UcOtpReset(email));
        }
        finally
        {
            if (!IsDisposed)
                btnSendOtp.Enabled = true;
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
