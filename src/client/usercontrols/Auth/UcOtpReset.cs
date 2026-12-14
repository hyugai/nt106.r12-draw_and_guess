using System;
using System.ComponentModel;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Auth;

public partial class UcOtpReset : UserControl
{
    private readonly string _email;
    private int _resendSeconds = 60;
    private readonly System.Windows.Forms.Label lblError;

    public UcOtpReset() : this(string.Empty)
    {
    }

    public UcOtpReset(string email)
    {
        _email = email ?? string.Empty;
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        lblError = new System.Windows.Forms.Label
        {
            BackColor = System.Drawing.Color.Transparent,
            Font = Draw___Guess.Theme.FontLoader.GetFont(9F, System.Drawing.FontStyle.Bold),
            ForeColor = System.Drawing.Color.FromArgb(200, 16, 46),
            Location = new System.Drawing.Point(36, 282),
            Size = new System.Drawing.Size(388, 22),
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        };
        bubblePanel.Controls.Add(lblError);
        lblError.BringToFront();
        Load += (_, _) => PositionErrorLabel();
        bubblePanel.Layout += (_, _) => PositionErrorLabel();

        txtOtp.KeyDown += Input_KeyDown;
        txtNewPassword.KeyDown += Input_KeyDown;
        txtConfirm.KeyDown += Input_KeyDown;
        txtOtp.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtNewPassword.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtConfirm.TextChanged += (_, _) => lblError.Text = string.Empty;
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    internal RoundedButton DefaultButton => btnConfirm;

    private FormAuth? HostForm => FindForm() as FormAuth;

    private void PositionErrorLabel()
    {
        int h = Math.Max(18, btnConfirm.Top - txtConfirm.Bottom - 6);
        lblError.SetBounds(txtConfirm.Left, txtConfirm.Bottom + 4, txtConfirm.Width, h);
    }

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

        try
        {
            await host.AuthService.SendOtpAsync(_email);
            StartCountdown();
        }
        catch (NotSupportedException ex)
        {
            lblError.Text = ex.Message;
        }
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
        lblError.Text = string.Empty;
        string otp = txtOtp.ActualText.Trim();
        string newPass = txtNewPassword.ActualText;
        string confirm = txtConfirm.ActualText;

        string? firstError = null;
        if (string.IsNullOrEmpty(otp))
        {
            errorProvider.SetError(txtOtp, "Vui lòng nhập mã OTP.");
            firstError ??= "Vui lòng nhập mã OTP.";
        }
        if (newPass.Length < 6)
        {
            errorProvider.SetError(txtNewPassword, "Mật khẩu mới phải có ít nhất 6 ký tự.");
            firstError ??= "Mật khẩu mới phải có ít nhất 6 ký tự.";
        }
        if (confirm != newPass)
        {
            errorProvider.SetError(txtConfirm, "Xác nhận mật khẩu không khớp.");
            firstError ??= "Xác nhận mật khẩu không khớp.";
        }
        if (firstError != null)
        {
            lblError.Text = firstError;
            return;
        }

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
                lblError.Text = "Mã OTP không hợp lệ hoặc đã hết hạn.";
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
