using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Auth;

public partial class UcForgotEmail : UserControl
{
    private readonly System.Windows.Forms.Label lblError;

    public UcForgotEmail()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        lblError = new System.Windows.Forms.Label
        {
            BackColor = System.Drawing.Color.Transparent,
            Font = Draw___Guess.Theme.FontLoader.GetFont(9F, System.Drawing.FontStyle.Bold),
            ForeColor = System.Drawing.Color.FromArgb(200, 16, 46),
            Location = new System.Drawing.Point(36, 174),
            Size = new System.Drawing.Size(388, 20),
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        };
        bubblePanel.Controls.Add(lblError);
        lblError.BringToFront();
        Load += (_, _) => PositionErrorLabel();
        bubblePanel.Layout += (_, _) => PositionErrorLabel();

        txtEmail.KeyDown += Input_KeyDown;
        txtEmail.TextChanged += (_, _) => lblError.Text = string.Empty;
    }

    private void PositionErrorLabel()
    {
        int h = Math.Max(18, btnSendOtp.Top - txtEmail.Bottom - 4);
        lblError.SetBounds(txtEmail.Left, txtEmail.Bottom + 2, txtEmail.Width, h);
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
        lblError.Text = string.Empty;
        string email = txtEmail.ActualText.Trim();
        if (!IsValidEmail(email))
        {
            lblError.Text = "Vui lòng nhập email hợp lệ.";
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
        catch (NotSupportedException ex)
        {
            lblError.Text = ex.Message;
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
