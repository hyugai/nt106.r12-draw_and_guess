using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

public partial class AuthForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // ── Nền & Header ──
    private DoodleBackgroundPanel _bg = null!;
    private AuthHeader _header = null!;

    // ── Panel 1: Đăng nhập ──
    private RoundedPanel _loginPanel = null!;
    private Label _lblLoginUser = null!;
    private RoundedTextBox _loginUsername = null!;
    private Label _lblLoginPw = null!;
    private RoundedTextBox _loginPassword = null!;
    private RoundedCheckBox _loginRememberMe = null!;
    private Label _btnForgotPasswordLink = null!;
    private Label _lblNoAccount = null!;
    private Label _btnSignUpLink = null!;
    private RoundedButton _btnLogin = null!;

    // ── Panel 2: Đăng ký ──
    private RoundedPanel _signUpPanel = null!;
    private Label _lblSignUpUser = null!;
    private RoundedTextBox _signUpUsername = null!;
    private Label _lblSignUpEmail = null!;
    private RoundedTextBox _signUpEmail = null!;
    private Label _lblSignUpPw = null!;
    private RoundedTextBox _signUpPassword = null!;
    private Label _lblSignUpConfirm = null!;
    private RoundedTextBox _signUpConfirmPw = null!;
    private RoundedButton _btnSignUpBack = null!;
    private RoundedButton _btnSignUpSubmit = null!;

    // ── Panel 3: Quên mật khẩu ──
    private RoundedPanel _forgotPanel = null!;
    private Label _lblForgotDesc = null!;
    private Label _lblForgotEmail = null!;
    private RoundedTextBox _forgotEmail = null!;
    private RoundedButton _btnForgotBack = null!;
    private RoundedButton _btnForgotSubmit = null!;

    // ── Panel 4: Đặt lại mật khẩu (OTP) ──
    private RoundedPanel _resetPanel = null!;
    private Label _lblResetOtp = null!;
    private RoundedTextBox _resetOtp = null!;
    private Label _lblResetResend = null!;
    private Label _lblResetPw = null!;
    private RoundedTextBox _resetNewPw = null!;
    private Label _lblResetConfirm = null!;
    private RoundedTextBox _resetConfirmPw = null!;
    private RoundedButton _btnResetBack = null!;
    private RoundedButton _btnResetSubmit = null!;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        _bg = new DoodleBackgroundPanel();
        _header = new AuthHeader();

        // 1. Panel Đăng nhập
        _loginPanel = new RoundedPanel();
        _lblLoginUser = new Label();
        _loginUsername = new RoundedTextBox();
        _lblLoginPw = new Label();
        _loginPassword = new RoundedTextBox();
        _loginRememberMe = new RoundedCheckBox();
        _btnForgotPasswordLink = new Label();
        _lblNoAccount = new Label();
        _btnSignUpLink = new Label();
        _btnLogin = new RoundedButton();

        // 2. Panel Đăng ký
        _signUpPanel = new RoundedPanel();
        _lblSignUpUser = new Label();
        _signUpUsername = new RoundedTextBox();
        _lblSignUpEmail = new Label();
        _signUpEmail = new RoundedTextBox();
        _lblSignUpPw = new Label();
        _signUpPassword = new RoundedTextBox();
        _lblSignUpConfirm = new Label();
        _signUpConfirmPw = new RoundedTextBox();
        _btnSignUpBack = new RoundedButton();
        _btnSignUpSubmit = new RoundedButton();

        // 3. Panel Quên mật khẩu
        _forgotPanel = new RoundedPanel();
        _lblForgotDesc = new Label();
        _lblForgotEmail = new Label();
        _forgotEmail = new RoundedTextBox();
        _btnForgotBack = new RoundedButton();
        _btnForgotSubmit = new RoundedButton();

        // 4. Panel Đặt lại mật khẩu
        _resetPanel = new RoundedPanel();
        _lblResetOtp = new Label();
        _resetOtp = new RoundedTextBox();
        _lblResetResend = new Label();
        _lblResetPw = new Label();
        _resetNewPw = new RoundedTextBox();
        _lblResetConfirm = new Label();
        _resetConfirmPw = new RoundedTextBox();
        _btnResetBack = new RoundedButton();
        _btnResetSubmit = new RoundedButton();

        _bg.SuspendLayout();
        _loginPanel.SuspendLayout();
        _signUpPanel.SuspendLayout();
        _forgotPanel.SuspendLayout();
        _resetPanel.SuspendLayout();
        SuspendLayout();

        // 
        // _bg (DoodleBackgroundPanel)
        // 
        _bg.Dock = DockStyle.Fill;
        _bg.Location = new Point(0, 0);
        _bg.Name = "_bg";
        _bg.Size = new Size(880, 540);
        _bg.TabIndex = 0;

        // 
        // _header (AuthHeader)
        // 
        _header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _header.Location = new Point(0, 0);
        _header.Name = "_header";
        _header.Size = new Size(880, 90);
        _header.TabIndex = 0;

        // 
        // _loginPanel
        // 
        _loginPanel.FillColor = Color.FromArgb(254, 166, 215);
        _loginPanel.CornerRadius = 30;
        _loginPanel.Size = new Size(480, 250);
        _loginPanel.Location = new Point((880 - 480) / 2, 90 + (540 - 90 - 250) / 2 + 5);
        _loginPanel.DrawShadow = true;
        _loginPanel.Name = "_loginPanel";
        _loginPanel.TabIndex = 1;

        // _lblLoginUser
        _lblLoginUser.Text = "Tài khoản";
        _lblLoginUser.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblLoginUser.ForeColor = Color.White;
        _lblLoginUser.AutoSize = true;
        _lblLoginUser.BackColor = Color.Transparent;
        _lblLoginUser.Location = new Point(22, 26);
        _lblLoginUser.Name = "_lblLoginUser";

        // _loginUsername
        _loginUsername.PlaceholderText = "Nhập tài khoản";
        _loginUsername.Location = new Point(135, 20);
        _loginUsername.Size = new Size(315, 38);
        _loginUsername.Name = "_loginUsername";

        // _lblLoginPw
        _lblLoginPw.Text = "Mật khẩu";
        _lblLoginPw.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblLoginPw.ForeColor = Color.White;
        _lblLoginPw.AutoSize = true;
        _lblLoginPw.BackColor = Color.Transparent;
        _lblLoginPw.Location = new Point(22, 76);
        _lblLoginPw.Name = "_lblLoginPw";

        // _loginPassword
        _loginPassword.PlaceholderText = "Nhập mật khẩu";
        _loginPassword.Location = new Point(135, 70);
        _loginPassword.Size = new Size(315, 38);
        _loginPassword.IsPassword = true;
        _loginPassword.Name = "_loginPassword";

        // _loginRememberMe
        _loginRememberMe.Text = "Ghi nhớ";
        _loginRememberMe.Location = new Point(135, 118);
        _loginRememberMe.Size = new Size(110, 22);
        _loginRememberMe.Name = "_loginRememberMe";

        // _btnForgotPasswordLink
        _btnForgotPasswordLink.Text = "Quên mật khẩu?";
        _btnForgotPasswordLink.Font = new Font("Segoe UI", 9f, FontStyle.Underline, GraphicsUnit.Point);
        _btnForgotPasswordLink.ForeColor = Color.FromArgb(46, 40, 117);
        _btnForgotPasswordLink.AutoSize = true;
        _btnForgotPasswordLink.BackColor = Color.Transparent;
        _btnForgotPasswordLink.Cursor = Cursors.Hand;
        _btnForgotPasswordLink.Location = new Point(320, 120);
        _btnForgotPasswordLink.Name = "_btnForgotPasswordLink";

        // _lblNoAccount
        _lblNoAccount.Text = "Chưa có tài khoản?";
        _lblNoAccount.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        _lblNoAccount.ForeColor = Color.White;
        _lblNoAccount.AutoSize = true;
        _lblNoAccount.BackColor = Color.Transparent;
        _lblNoAccount.Location = new Point(22, 172);
        _lblNoAccount.Name = "_lblNoAccount";

        // _btnSignUpLink
        _btnSignUpLink.Text = "Đăng ký";
        _btnSignUpLink.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
        _btnSignUpLink.ForeColor = Color.FromArgb(46, 40, 117);
        _btnSignUpLink.AutoSize = true;
        _btnSignUpLink.BackColor = Color.Transparent;
        _btnSignUpLink.Cursor = Cursors.Hand;
        _btnSignUpLink.Location = new Point(142, 171);
        _btnSignUpLink.Name = "_btnSignUpLink";

        // _btnLogin
        _btnLogin.Text = "Đăng nhập";
        _btnLogin.Size = new Size(140, 42);
        _btnLogin.Location = new Point(310, 156);
        _btnLogin.Name = "_btnLogin";

        _loginPanel.Controls.Add(_lblLoginUser);
        _loginPanel.Controls.Add(_loginUsername);
        _loginPanel.Controls.Add(_lblLoginPw);
        _loginPanel.Controls.Add(_loginPassword);
        _loginPanel.Controls.Add(_loginRememberMe);
        _loginPanel.Controls.Add(_btnForgotPasswordLink);
        _loginPanel.Controls.Add(_lblNoAccount);
        _loginPanel.Controls.Add(_btnSignUpLink);
        _loginPanel.Controls.Add(_btnLogin);

        // 
        // _signUpPanel
        // 
        _signUpPanel.FillColor = Color.FromArgb(254, 166, 215);
        _signUpPanel.CornerRadius = 30;
        _signUpPanel.Size = new Size(490, 310);
        _signUpPanel.Location = new Point((880 - 490) / 2, 90 + (540 - 90 - 310) / 2 + 5);
        _signUpPanel.DrawShadow = true;
        _signUpPanel.Visible = false;
        _signUpPanel.Name = "_signUpPanel";
        _signUpPanel.TabIndex = 2;

        // User
        _lblSignUpUser.Text = "Tài khoản";
        _lblSignUpUser.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblSignUpUser.ForeColor = Color.White;
        _lblSignUpUser.AutoSize = true;
        _lblSignUpUser.BackColor = Color.Transparent;
        _lblSignUpUser.Location = new Point(22, 22);
        _lblSignUpUser.Name = "_lblSignUpUser";

        _signUpUsername.PlaceholderText = "Nhập tài khoản";
        _signUpUsername.Location = new Point(145, 16);
        _signUpUsername.Size = new Size(315, 38);
        _signUpUsername.Name = "_signUpUsername";

        // Email
        _lblSignUpEmail.Text = "Email";
        _lblSignUpEmail.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblSignUpEmail.ForeColor = Color.White;
        _lblSignUpEmail.AutoSize = true;
        _lblSignUpEmail.BackColor = Color.Transparent;
        _lblSignUpEmail.Location = new Point(22, 70);
        _lblSignUpEmail.Name = "_lblSignUpEmail";

        _signUpEmail.PlaceholderText = "Nhập email của bạn";
        _signUpEmail.Location = new Point(145, 64);
        _signUpEmail.Size = new Size(315, 38);
        _signUpEmail.Name = "_signUpEmail";

        // Password
        _lblSignUpPw.Text = "Mật khẩu";
        _lblSignUpPw.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblSignUpPw.ForeColor = Color.White;
        _lblSignUpPw.AutoSize = true;
        _lblSignUpPw.BackColor = Color.Transparent;
        _lblSignUpPw.Location = new Point(22, 118);
        _lblSignUpPw.Name = "_lblSignUpPw";

        _signUpPassword.PlaceholderText = "Nhập mật khẩu";
        _signUpPassword.Location = new Point(145, 112);
        _signUpPassword.Size = new Size(315, 38);
        _signUpPassword.IsPassword = true;
        _signUpPassword.Name = "_signUpPassword";

        // Confirm Password
        _lblSignUpConfirm.Text = "Xác nhận\nmật khẩu";
        _lblSignUpConfirm.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblSignUpConfirm.ForeColor = Color.White;
        _lblSignUpConfirm.AutoSize = true;
        _lblSignUpConfirm.BackColor = Color.Transparent;
        _lblSignUpConfirm.Location = new Point(22, 160);
        _lblSignUpConfirm.Name = "_lblSignUpConfirm";

        _signUpConfirmPw.PlaceholderText = "Nhập lại mật khẩu";
        _signUpConfirmPw.Location = new Point(145, 162);
        _signUpConfirmPw.Size = new Size(315, 38);
        _signUpConfirmPw.IsPassword = true;
        _signUpConfirmPw.Name = "_signUpConfirmPw";

        // Buttons
        _btnSignUpBack.Text = "Quay lại";
        _btnSignUpBack.Size = new Size(130, 42);
        _btnSignUpBack.Location = new Point(155, 218);
        _btnSignUpBack.Name = "_btnSignUpBack";

        _btnSignUpSubmit.Text = "Đăng ký";
        _btnSignUpSubmit.Size = new Size(130, 42);
        _btnSignUpSubmit.Location = new Point(305, 218);
        _btnSignUpSubmit.Name = "_btnSignUpSubmit";

        _signUpPanel.Controls.Add(_lblSignUpUser);
        _signUpPanel.Controls.Add(_signUpUsername);
        _signUpPanel.Controls.Add(_lblSignUpEmail);
        _signUpPanel.Controls.Add(_signUpEmail);
        _signUpPanel.Controls.Add(_lblSignUpPw);
        _signUpPanel.Controls.Add(_signUpPassword);
        _signUpPanel.Controls.Add(_lblSignUpConfirm);
        _signUpPanel.Controls.Add(_signUpConfirmPw);
        _signUpPanel.Controls.Add(_btnSignUpBack);
        _signUpPanel.Controls.Add(_btnSignUpSubmit);

        // 
        // _forgotPanel
        // 
        _forgotPanel.FillColor = Color.FromArgb(254, 166, 215);
        _forgotPanel.CornerRadius = 30;
        _forgotPanel.Size = new Size(480, 230);
        _forgotPanel.Location = new Point((880 - 480) / 2, 90 + (540 - 90 - 230) / 2 + 5);
        _forgotPanel.DrawShadow = true;
        _forgotPanel.Visible = false;
        _forgotPanel.Name = "_forgotPanel";
        _forgotPanel.TabIndex = 3;

        _lblForgotDesc.Text = "Vui lòng nhập địa chỉ email đã đăng ký\nđể nhận mã OTP.";
        _lblForgotDesc.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        _lblForgotDesc.ForeColor = Color.White;
        _lblForgotDesc.TextAlign = ContentAlignment.MiddleCenter;
        _lblForgotDesc.Size = new Size(440, 45);
        _lblForgotDesc.Location = new Point(20, 16);
        _lblForgotDesc.BackColor = Color.Transparent;
        _lblForgotDesc.Name = "_lblForgotDesc";

        _lblForgotEmail.Text = "Email";
        _lblForgotEmail.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblForgotEmail.ForeColor = Color.White;
        _lblForgotEmail.AutoSize = true;
        _lblForgotEmail.BackColor = Color.Transparent;
        _lblForgotEmail.Location = new Point(22, 84);
        _lblForgotEmail.Name = "_lblForgotEmail";

        _forgotEmail.PlaceholderText = "Nhập email của bạn";
        _forgotEmail.Location = new Point(135, 78);
        _forgotEmail.Size = new Size(315, 38);
        _forgotEmail.Name = "_forgotEmail";

        _btnForgotBack.Text = "Quay lại";
        _btnForgotBack.Size = new Size(130, 42);
        _btnForgotBack.Location = new Point(145, 140);
        _btnForgotBack.Name = "_btnForgotBack";

        _btnForgotSubmit.Text = "Gửi OTP";
        _btnForgotSubmit.Size = new Size(130, 42);
        _btnForgotSubmit.Location = new Point(295, 140);
        _btnForgotSubmit.Name = "_btnForgotSubmit";

        _forgotPanel.Controls.Add(_lblForgotDesc);
        _forgotPanel.Controls.Add(_lblForgotEmail);
        _forgotPanel.Controls.Add(_forgotEmail);
        _forgotPanel.Controls.Add(_btnForgotBack);
        _forgotPanel.Controls.Add(_btnForgotSubmit);

        // 
        // _resetPanel
        // 
        _resetPanel.FillColor = Color.FromArgb(254, 166, 215);
        _resetPanel.CornerRadius = 30;
        _resetPanel.Size = new Size(490, 280);
        _resetPanel.Location = new Point((880 - 490) / 2, 90 + (540 - 90 - 280) / 2 + 5);
        _resetPanel.DrawShadow = true;
        _resetPanel.Visible = false;
        _resetPanel.Name = "_resetPanel";
        _resetPanel.TabIndex = 4;

        // OTP
        _lblResetOtp.Text = "Mã OTP";
        _lblResetOtp.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblResetOtp.ForeColor = Color.White;
        _lblResetOtp.AutoSize = true;
        _lblResetOtp.BackColor = Color.Transparent;
        _lblResetOtp.Location = new Point(22, 24);
        _lblResetOtp.Name = "_lblResetOtp";

        _resetOtp.PlaceholderText = "Nhập mã OTP";
        _resetOtp.Location = new Point(145, 18);
        _resetOtp.Size = new Size(180, 38);
        _resetOtp.Name = "_resetOtp";

        _lblResetResend.Text = "Gửi lại (60s)";
        _lblResetResend.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        _lblResetResend.ForeColor = Color.White;
        _lblResetResend.AutoSize = true;
        _lblResetResend.BackColor = Color.Transparent;
        _lblResetResend.Location = new Point(340, 27);
        _lblResetResend.Name = "_lblResetResend";

        // Password
        _lblResetPw.Text = "Mật khẩu";
        _lblResetPw.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblResetPw.ForeColor = Color.White;
        _lblResetPw.AutoSize = true;
        _lblResetPw.BackColor = Color.Transparent;
        _lblResetPw.Location = new Point(22, 74);
        _lblResetPw.Name = "_lblResetPw";

        _resetNewPw.PlaceholderText = "Nhập mật khẩu";
        _resetNewPw.Location = new Point(145, 68);
        _resetNewPw.Size = new Size(315, 38);
        _resetNewPw.IsPassword = true;
        _resetNewPw.Name = "_resetNewPw";

        // Confirm Password
        _lblResetConfirm.Text = "Xác nhận\nmật khẩu";
        _lblResetConfirm.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblResetConfirm.ForeColor = Color.White;
        _lblResetConfirm.AutoSize = true;
        _lblResetConfirm.BackColor = Color.Transparent;
        _lblResetConfirm.Location = new Point(22, 118);
        _lblResetConfirm.Name = "_lblResetConfirm";

        _resetConfirmPw.PlaceholderText = "Nhập lại mật khẩu";
        _resetConfirmPw.Location = new Point(145, 120);
        _resetConfirmPw.Size = new Size(315, 38);
        _resetConfirmPw.IsPassword = true;
        _resetConfirmPw.Name = "_resetConfirmPw";

        // Buttons
        _btnResetBack.Text = "Quay lại";
        _btnResetBack.Size = new Size(130, 42);
        _btnResetBack.Location = new Point(155, 180);
        _btnResetBack.Name = "_btnResetBack";

        _btnResetSubmit.Text = "Đổi mật khẩu";
        _btnResetSubmit.Size = new Size(130, 42);
        _btnResetSubmit.Location = new Point(305, 180);
        _btnResetSubmit.Name = "_btnResetSubmit";

        _resetPanel.Controls.Add(_lblResetOtp);
        _resetPanel.Controls.Add(_resetOtp);
        _resetPanel.Controls.Add(_lblResetResend);
        _resetPanel.Controls.Add(_lblResetPw);
        _resetPanel.Controls.Add(_resetNewPw);
        _resetPanel.Controls.Add(_lblResetConfirm);
        _resetPanel.Controls.Add(_resetConfirmPw);
        _resetPanel.Controls.Add(_btnResetBack);
        _resetPanel.Controls.Add(_btnResetSubmit);

        // 
        // Add to _bg
        // 
        _bg.Controls.Add(_header);
        _bg.Controls.Add(_loginPanel);
        _bg.Controls.Add(_signUpPanel);
        _bg.Controls.Add(_forgotPanel);
        _bg.Controls.Add(_resetPanel);

        // 
        // AuthForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(880, 540);
        MinimumSize = new Size(800, 500);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Name = "AuthForm";
        Text = "Draw & Guess – Đăng nhập";
        Controls.Add(_bg);

        _resetPanel.ResumeLayout(false);
        _resetPanel.PerformLayout();
        _forgotPanel.ResumeLayout(false);
        _forgotPanel.PerformLayout();
        _signUpPanel.ResumeLayout(false);
        _signUpPanel.PerformLayout();
        _loginPanel.ResumeLayout(false);
        _loginPanel.PerformLayout();
        _bg.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
