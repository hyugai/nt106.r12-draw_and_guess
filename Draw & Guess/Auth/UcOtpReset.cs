using System;
using System.ComponentModel;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Auth;

public partial class UcOtpReset : UserControl
{
    private readonly string _email;
    private int _resendSeconds = 60;

    public UcOtpReset() : this(string.Empty)
    {
    }

    public UcOtpReset(string email)
    {
        _email = email ?? string.Empty;
        InitializeComponent();
        txtOtp.KeyDown += Input_KeyDown;
        txtNewPassword.KeyDown += Input_KeyDown;
        txtConfirm.KeyDown += Input_KeyDown;
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    internal RoundedButton DefaultButton => btnConfirm;

    private FormAuth? HostForm => FindForm() as FormAuth;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsDesign) return;

        StartCountdown();
    }

    private void StartCountdown()
    {
        _resendSeconds = 60;
        UpdateOtpStatusLabel();
        otpTimer.Start();
    }

    private void otpTimer_Tick(object? sender, EventArgs e)
    {
        if (IsDesign) return;

        if (_resendSeconds > 0)
        {
            _resendSeconds--;
            UpdateOtpStatusLabel();
        }

        if (_resendSeconds <= 0)
        {
            otpTimer.Stop();
        }
    }

    private void UpdateOtpStatusLabel()
    {
        if (_resendSeconds > 0)
        {
            lblOtpStatus.Text = $"(Đã gửi mã OTP — gửi lại sau {_resendSeconds}s)";
            lblOtpStatus.Cursor = Cursors.Default;
        }
        else
        {
            lblOtpStatus.Text = "(Chưa nhận được mã? Bấm để gửi lại)";
            lblOtpStatus.Cursor = Cursors.Hand;
        }
    }

    private async void lblOtpStatus_Click(object? sender, EventArgs e)
    {
        if (IsDesign || _resendSeconds > 0) return;
        var host = HostForm;
        if (host == null || string.IsNullOrWhiteSpace(_email)) return;

        await host.AuthService.SendOtpAsync(_email);
        StartCountdown();
    }

    private void Input_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnConfirm.PerformClick();
        }
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;
        otpTimer.Stop();
        HostForm?.Navigate(new UcForgotEmail());
    }

    private async void btnConfirm_Click(object? sender, EventArgs e)
    {
        if (IsDesign) return;

        errorProvider.Clear();
        string otp = txtOtp.ActualText.Trim();
        string newPass = txtNewPassword.ActualText;
        string confirm = txtConfirm.ActualText;

        bool valid = true;
        if (string.IsNullOrEmpty(otp))
        {
            errorProvider.SetError(txtOtp, "Vui lòng nhập mã OTP.");
            valid = false;
        }
        if (newPass.Length < 6)
        {
            errorProvider.SetError(txtNewPassword, "Mật khẩu mới phải có ít nhất 6 ký tự.");
            valid = false;
        }
        if (confirm != newPass)
        {
            errorProvider.SetError(txtConfirm, "Xác nhận mật khẩu không khớp.");
            valid = false;
        }
        if (!valid) return;

        var host = HostForm;
        if (host == null) return;

        btnConfirm.Enabled = false;
        try
        {
            bool ok = await host.AuthService.ResetPasswordAsync(_email, otp, newPass);
            if (ok)
            {
                otpTimer.Stop();
                host.Navigate(new UcLogin());
            }
            else
            {
                errorProvider.SetError(txtOtp, "Mã OTP không hợp lệ hoặc đã hết hạn.");
            }
        }
        finally
        {
            if (!IsDisposed)
                btnConfirm.Enabled = true;
        }
    }
}
