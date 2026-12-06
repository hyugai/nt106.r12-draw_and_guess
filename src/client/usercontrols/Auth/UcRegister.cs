using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Auth;

public partial class UcRegister : UserControl
{
    private readonly System.Windows.Forms.Label lblError;

    public UcRegister()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        lblError = new System.Windows.Forms.Label
        {
            BackColor = System.Drawing.Color.Transparent,
            Font = Draw___Guess.Theme.FontLoader.GetFont(9F, System.Drawing.FontStyle.Bold),
            ForeColor = System.Drawing.Color.FromArgb(200, 16, 46),
            Location = new System.Drawing.Point(36, 304),
            Size = new System.Drawing.Size(388, 22),
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        };
        bubblePanel.Controls.Add(lblError);
        lblError.BringToFront();
        Load += (_, _) => PositionErrorLabel();
        bubblePanel.Layout += (_, _) => PositionErrorLabel();

        txtUsername.KeyDown += Input_KeyDown;
        txtEmail.KeyDown += Input_KeyDown;
        txtPassword.KeyDown += Input_KeyDown;
        txtConfirm.KeyDown += Input_KeyDown;
        txtUsername.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtEmail.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtPassword.TextChanged += (_, _) => lblError.Text = string.Empty;
        txtConfirm.TextChanged += (_, _) => lblError.Text = string.Empty;
    }

    protected bool IsDesign => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    internal RoundedButton DefaultButton => btnRegister;

    private FormAuth? HostForm => FindForm() as FormAuth;

    private void PositionErrorLabel()
    {
        int h = Math.Max(18, btnRegister.Top - txtConfirm.Bottom - 6);
        lblError.SetBounds(txtConfirm.Left, txtConfirm.Bottom + 4, txtConfirm.Width, h);
    }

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
        lblError.Text = string.Empty;
        string user = txtUsername.ActualText.Trim();
        string email = txtEmail.ActualText.Trim();
        string pass = txtPassword.ActualText;
        string confirm = txtConfirm.ActualText;

        string? firstError = null;
        if (string.IsNullOrEmpty(user))
        {
            errorProvider.SetError(txtUsername, "Vui lòng nhập tài khoản.");
            firstError ??= "Vui lòng nhập tài khoản.";
        }
        if (!IsValidEmail(email))
        {
            errorProvider.SetError(txtEmail, "Email không đúng định dạng.");
            firstError ??= "Email không đúng định dạng.";
        }
        if (pass.Length < 6)
        {
            errorProvider.SetError(txtPassword, "Mật khẩu phải có ít nhất 6 ký tự.");
            firstError ??= "Mật khẩu phải có ít nhất 6 ký tự.";
        }
        if (confirm != pass)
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

        btnRegister.Enabled = false;
        try
        {
            var result = await host.AuthService.RegisterAsync(user, email, pass);
            if (IsDisposed) return;

            if (result.Succeeded)
            {
                host.Navigate(new UcLogin());
            }
            else
            {
                string message = result.ErrorMessage ?? "Tài khoản đã tồn tại hoặc thông tin không hợp lệ.";
                lblError.Text = message;
                errorProvider.SetError(txtUsername, message);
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
