using System;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

/// <summary>
/// Form xác thực – gồm 4 panel (Đăng nhập, Đăng ký, Quên mật khẩu, Đổi mật khẩu/OTP)
/// thiết kế chính xác theo ảnh ui-Login+SignUp.jpg.
/// </summary>
public partial class AuthForm : Form
{
    private RoundedPanel? _currentPanel;

    // ── Dữ liệu tài khoản mẫu & bộ nhớ đăng ký tạm ──
    private static readonly Dictionary<string, (string Password, string Email)> MockAccounts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["player1"] = ("123456Aa", "player1@uit.edu.vn"),
        ["player2"] = ("123456Aa", "player2@uit.edu.vn"),
        ["nhom6"]   = ("123456Aa", "nhom6@uit.edu.vn")
    };

    public AuthForm()
    {
        InitializeComponent();
        AttachEvents();
        ShowPanel(_loginPanel);
    }

    private void AttachEvents()
    {
        Resize += (_, _) => CenterCurrentPanel();

        // 1. Đăng nhập
        _btnForgotPasswordLink.Click += (_, _) => SwitchPanel(_forgotPanel);
        _btnSignUpLink.Click += (_, _) => SwitchPanel(_signUpPanel);
        _btnLogin.Click += BtnLogin_Click;

        // 2. Đăng ký
        _btnSignUpBack.Click += (_, _) => SwitchPanel(_loginPanel);
        _btnSignUpSubmit.Click += BtnSignUp_Click;

        // 3. Quên mật khẩu
        _btnForgotBack.Click += (_, _) => SwitchPanel(_loginPanel);
        _btnForgotSubmit.Click += BtnSendOtp_Click;

        // 4. Đặt lại mật khẩu
        _btnResetBack.Click += (_, _) => SwitchPanel(_forgotPanel);
        _btnResetSubmit.Click += BtnResetSubmit_Click;
    }

    // ══════════════════════════════════════════════════════════════════
    //  PANEL SWITCHING (Chuyển trang)
    // ══════════════════════════════════════════════════════════════════

    private void ShowPanel(RoundedPanel panel)
    {
        _currentPanel = panel;
        CenterCurrentPanel();
        panel.Visible = true;
        panel.BringToFront();
    }

    private void SwitchPanel(RoundedPanel target)
    {
        if (_currentPanel == target) return;

        if (_currentPanel != null)
            _currentPanel.Visible = false;

        ShowPanel(target);

        if (target == _loginPanel) Text = "Draw & Guess – Đăng nhập";
        else if (target == _signUpPanel) Text = "Draw & Guess – Đăng ký";
        else if (target == _forgotPanel) Text = "Draw & Guess – Quên mật khẩu";
        else if (target == _resetPanel) Text = "Draw & Guess – Đổi mật khẩu";
    }

    private void CenterCurrentPanel()
    {
        if (_currentPanel == null) return;
        int headerH = _header?.Height ?? 90;
        int areaH = ClientSize.Height - headerH;
        _currentPanel.Location = new Point(
            (ClientSize.Width - _currentPanel.Width) / 2,
            headerH + (areaH - _currentPanel.Height) / 2 + 5
        );
    }

    // ══════════════════════════════════════════════════════════════════
    //  EVENT HANDLERS & VALIDATION
    // ══════════════════════════════════════════════════════════════════

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string username = _loginUsername.GetActualText().Trim();
        string password = _loginPassword.GetActualText();

        if (!KiemTraDuLieu.KiemTraTaiKhoanDangNhap(username, out _, out string? loi1))
        {
            ShowWarning(loi1!);
            return;
        }
        if (!KiemTraDuLieu.KiemTraMatKhauDangNhap(password, out string? loi2))
        {
            ShowWarning(loi2!);
            return;
        }

        // Đăng nhập thành công -> Mở màn hình Home.
        var home = new HomeForm
        {
            Username = username
        };
        home.FormClosed += (_, _) => Close();
        Hide();
        home.Show();
    }

    private void BtnSignUp_Click(object? sender, EventArgs e)
    {
        string username = _signUpUsername.GetActualText().Trim();
        string email = _signUpEmail.GetActualText().Trim();
        string password = _signUpPassword.GetActualText();
        string confirm = _signUpConfirmPw.GetActualText();

        if (!KiemTraDuLieu.KiemTraTaiKhoanDangKy(username, out string? err1))
        { ShowWarning(err1!); return; }
        if (!KiemTraDuLieu.KiemTraEmailHoacSoDienThoaiDangKy(email, out string? err2))
        { ShowWarning(err2!); return; }
        if (!KiemTraDuLieu.KiemTraMatKhauDangKy(password, out string? err3))
        { ShowWarning(err3!); return; }
        if (!KiemTraDuLieu.KiemTraXacNhanMatKhauDangKy(confirm, password, out string? err4))
        { ShowWarning(err4!); return; }

        // Lưu tài khoản mới
        MockAccounts[username] = (password, email);

        MessageBox.Show($"Đăng ký thành công tài khoản '{username}'!\nBạn có thể đăng nhập ngay bây giờ.", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        _loginUsername.Text = username;
        _loginPassword.Text = password;
        SwitchPanel(_loginPanel);
    }

    private void BtnSendOtp_Click(object? sender, EventArgs e)
    {
        string email = _forgotEmail.GetActualText().Trim();
        if (string.IsNullOrEmpty(email) || !KiemTraDuLieu.LaEmailHopLe(email))
        {
            ShowWarning("Vui lòng nhập email hợp lệ.");
            return;
        }

        MessageBox.Show($"Mã OTP đã được gửi tới {email}.", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        SwitchPanel(_resetPanel);
    }

    private void BtnResetSubmit_Click(object? sender, EventArgs e)
    {
        string otp = _resetOtp.GetActualText().Trim();
        string newPw = _resetNewPw.GetActualText();
        string confirm = _resetConfirmPw.GetActualText();

        if (string.IsNullOrEmpty(otp) || otp.Length < 4)
        { ShowWarning("Vui lòng nhập mã OTP hợp lệ."); return; }
        if (!KiemTraDuLieu.KiemTraMatKhauDangKy(newPw, out string? err1))
        { ShowWarning(err1!); return; }
        if (!KiemTraDuLieu.KiemTraXacNhanMatKhauDangKy(confirm, newPw, out string? err2))
        { ShowWarning(err2!); return; }

        MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        SwitchPanel(_loginPanel);
    }

    private static void ShowWarning(string message)
    {
        MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
