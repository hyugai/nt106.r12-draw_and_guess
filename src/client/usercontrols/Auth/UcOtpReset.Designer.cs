namespace Draw___Guess.Auth;

partial class UcOtpReset
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private Draw___Guess.Controls.BubblePanel bubblePanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblOtp;
    private Draw___Guess.Controls.PlaceholderTextBox txtOtp;
    private System.Windows.Forms.Label lblOtpStatus;
    private System.Windows.Forms.Label lblNewPassword;
    private Draw___Guess.Controls.PlaceholderTextBox txtNewPassword;
    private System.Windows.Forms.Label lblConfirm;
    private Draw___Guess.Controls.PlaceholderTextBox txtConfirm;
    private Draw___Guess.Controls.RoundedButton btnBack;
    private Draw___Guess.Controls.RoundedButton btnConfirm;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.Timer otpTimer;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            otpTimer?.Stop();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.bubblePanel = new Draw___Guess.Controls.BubblePanel();
        this.btnConfirm = new Draw___Guess.Controls.RoundedButton();
        this.btnBack = new Draw___Guess.Controls.RoundedButton();
        this.txtConfirm = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblConfirm = new System.Windows.Forms.Label();
        this.txtNewPassword = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblNewPassword = new System.Windows.Forms.Label();
        this.lblOtpStatus = new System.Windows.Forms.Label();
        this.txtOtp = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblOtp = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
        this.otpTimer = new System.Windows.Forms.Timer(this.components);
        this.bubblePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.SuspendLayout();
        // 
        // bubblePanel
        // 
        this.bubblePanel.BorderColor = System.Drawing.Color.White;
        this.bubblePanel.BorderWidth = 2F;
        this.bubblePanel.Controls.Add(this.btnConfirm);
        this.bubblePanel.Controls.Add(this.btnBack);
        this.bubblePanel.Controls.Add(this.txtConfirm);
        this.bubblePanel.Controls.Add(this.lblConfirm);
        this.bubblePanel.Controls.Add(this.txtNewPassword);
        this.bubblePanel.Controls.Add(this.lblNewPassword);
        this.bubblePanel.Controls.Add(this.lblOtpStatus);
        this.bubblePanel.Controls.Add(this.txtOtp);
        this.bubblePanel.Controls.Add(this.lblOtp);
        this.bubblePanel.Controls.Add(this.lblTitle);
        this.bubblePanel.CornerRadius = 28;
        this.bubblePanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bubblePanel.FillColor = System.Drawing.Color.FromArgb(247, 168, 244);
        this.bubblePanel.Location = new System.Drawing.Point(0, 0);
        this.bubblePanel.Name = "bubblePanel";
        this.bubblePanel.Size = new System.Drawing.Size(460, 410);
        this.bubblePanel.TabIndex = 0;
        this.bubblePanel.TailSide = Draw___Guess.Controls.BubbleTailSide.BottomLeft;
        this.bubblePanel.TailSize = 18;
        // 
        // lblTitle
        // 
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblTitle.Location = new System.Drawing.Point(36, 14);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(388, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "ĐẶT LẠI MẬT KHẨU";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblOtp
        // 
        this.lblOtp.AutoSize = true;
        this.lblOtp.BackColor = System.Drawing.Color.Transparent;
        this.lblOtp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblOtp.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblOtp.Location = new System.Drawing.Point(36, 50);
        this.lblOtp.Name = "lblOtp";
        this.lblOtp.Size = new System.Drawing.Size(57, 17);
        this.lblOtp.TabIndex = 1;
        this.lblOtp.Text = "Mã OTP";
        // 
        // txtOtp
        // 
        this.txtOtp.AutoUpperCase = false;
        this.txtOtp.BackColor = System.Drawing.Color.Transparent;
        this.txtOtp.BorderColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.txtOtp.CornerRadius = 14;
        this.txtOtp.FillColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.txtOtp.IsPassword = false;
        this.txtOtp.Location = new System.Drawing.Point(36, 70);
        this.txtOtp.MaxLength = 12;
        this.txtOtp.Multiline = false;
        this.txtOtp.Name = "txtOtp";
        this.txtOtp.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtOtp.PlaceholderText = "Nhập mã OTP";
        this.txtOtp.Size = new System.Drawing.Size(388, 38);
        this.txtOtp.TabIndex = 2;
        this.txtOtp.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // lblOtpStatus
        // 
        this.lblOtpStatus.AutoSize = true;
        this.lblOtpStatus.BackColor = System.Drawing.Color.Transparent;
        this.lblOtpStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        this.lblOtpStatus.ForeColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.lblOtpStatus.Location = new System.Drawing.Point(38, 112);
        this.lblOtpStatus.Name = "lblOtpStatus";
        this.lblOtpStatus.Size = new System.Drawing.Size(218, 15);
        this.lblOtpStatus.TabIndex = 3;
        this.lblOtpStatus.Text = "(Đã gửi mã OTP — gửi lại sau 60s)";
        this.lblOtpStatus.Click += new System.EventHandler(this.lblOtpStatus_Click);
        // 
        // lblNewPassword
        // 
        this.lblNewPassword.AutoSize = true;
        this.lblNewPassword.BackColor = System.Drawing.Color.Transparent;
        this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblNewPassword.Location = new System.Drawing.Point(36, 142);
        this.lblNewPassword.Name = "lblNewPassword";
        this.lblNewPassword.Size = new System.Drawing.Size(92, 17);
        this.lblNewPassword.TabIndex = 4;
        this.lblNewPassword.Text = "Mật khẩu mới";
        // 
        // txtNewPassword
        // 
        this.txtNewPassword.AutoUpperCase = false;
        this.txtNewPassword.BackColor = System.Drawing.Color.Transparent;
        this.txtNewPassword.BorderColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.txtNewPassword.CornerRadius = 14;
        this.txtNewPassword.FillColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.txtNewPassword.IsPassword = true;
        this.txtNewPassword.Location = new System.Drawing.Point(36, 162);
        this.txtNewPassword.MaxLength = 64;
        this.txtNewPassword.Multiline = false;
        this.txtNewPassword.Name = "txtNewPassword";
        this.txtNewPassword.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtNewPassword.PlaceholderText = "Ít nhất 6 ký tự";
        this.txtNewPassword.Size = new System.Drawing.Size(388, 38);
        this.txtNewPassword.TabIndex = 5;
        this.txtNewPassword.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // lblConfirm
        // 
        this.lblConfirm.AutoSize = true;
        this.lblConfirm.BackColor = System.Drawing.Color.Transparent;
        this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblConfirm.Location = new System.Drawing.Point(36, 214);
        this.lblConfirm.Name = "lblConfirm";
        this.lblConfirm.Size = new System.Drawing.Size(124, 17);
        this.lblConfirm.TabIndex = 6;
        this.lblConfirm.Text = "Xác nhận mật khẩu";
        // 
        // txtConfirm
        // 
        this.txtConfirm.AutoUpperCase = false;
        this.txtConfirm.BackColor = System.Drawing.Color.Transparent;
        this.txtConfirm.BorderColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.txtConfirm.CornerRadius = 14;
        this.txtConfirm.FillColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.txtConfirm.IsPassword = true;
        this.txtConfirm.Location = new System.Drawing.Point(36, 234);
        this.txtConfirm.MaxLength = 64;
        this.txtConfirm.Multiline = false;
        this.txtConfirm.Name = "txtConfirm";
        this.txtConfirm.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtConfirm.PlaceholderText = "Nhập lại mật khẩu";
        this.txtConfirm.Size = new System.Drawing.Size(388, 38);
        this.txtConfirm.TabIndex = 7;
        this.txtConfirm.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // btnBack
        // 
        this.btnBack.BackColor = System.Drawing.Color.Transparent;
        this.btnBack.BorderColor = System.Drawing.Color.White;
        this.btnBack.BorderWidth = 1.5F;
        this.btnBack.CornerRadius = 14;
        this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnBack.ForeColor = System.Drawing.Color.White;
        this.btnBack.HoverColor = System.Drawing.Color.FromArgb(135, 131, 224);
        this.btnBack.IconType = Draw___Guess.Controls.ButtonIconType.None;
        this.btnBack.Location = new System.Drawing.Point(36, 316);
        this.btnBack.Name = "btnBack";
        this.btnBack.NormalColor = System.Drawing.Color.FromArgb(110, 106, 204);
        this.btnBack.PressedColor = System.Drawing.Color.FromArgb(91, 88, 184);
        this.btnBack.Size = new System.Drawing.Size(130, 42);
        this.btnBack.TabIndex = 8;
        this.btnBack.Text = "Quay lại";
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
        // 
        // btnConfirm
        // 
        this.btnConfirm.BackColor = System.Drawing.Color.Transparent;
        this.btnConfirm.BorderColor = System.Drawing.Color.White;
        this.btnConfirm.BorderWidth = 1.5F;
        this.btnConfirm.CornerRadius = 14;
        this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnConfirm.ForeColor = System.Drawing.Color.White;
        this.btnConfirm.HoverColor = System.Drawing.Color.FromArgb(75, 72, 184);
        this.btnConfirm.IconType = Draw___Guess.Controls.ButtonIconType.None;
        this.btnConfirm.Location = new System.Drawing.Point(184, 316);
        this.btnConfirm.Name = "btnConfirm";
        this.btnConfirm.NormalColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.btnConfirm.PressedColor = System.Drawing.Color.FromArgb(36, 35, 118);
        this.btnConfirm.Size = new System.Drawing.Size(240, 42);
        this.btnConfirm.TabIndex = 9;
        this.btnConfirm.Text = "Xác nhận";
        this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
        // 
        // errorProvider
        // 
        this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errorProvider.ContainerControl = this;
        // 
        // otpTimer
        // 
        this.otpTimer.Interval = 1000;
        this.otpTimer.Tick += new System.EventHandler(this.otpTimer_Tick);
        // 
        // UcOtpReset
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.bubblePanel);
        this.Name = "UcOtpReset";
        this.Size = new System.Drawing.Size(460, 410);
        this.bubblePanel.ResumeLayout(false);
        this.bubblePanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion
}
