namespace Draw___Guess.Auth;

partial class UcForgotEmail
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private Draw___Guess.Controls.BubblePanel bubblePanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblInstruction;
    private System.Windows.Forms.Label lblEmail;
    private Draw___Guess.Controls.PlaceholderTextBox txtEmail;
    private Draw___Guess.Controls.RoundedButton btnBack;
    private Draw___Guess.Controls.RoundedButton btnSendOtp;
    private System.Windows.Forms.ErrorProvider errorProvider;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.bubblePanel = new Draw___Guess.Controls.BubblePanel();
        this.btnSendOtp = new Draw___Guess.Controls.RoundedButton();
        this.btnBack = new Draw___Guess.Controls.RoundedButton();
        this.txtEmail = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblInstruction = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
        this.bubblePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
        this.SuspendLayout();
        // 
        // bubblePanel
        // 
        this.bubblePanel.BorderColor = System.Drawing.Color.White;
        this.bubblePanel.BorderWidth = 2F;
        this.bubblePanel.Controls.Add(this.btnSendOtp);
        this.bubblePanel.Controls.Add(this.btnBack);
        this.bubblePanel.Controls.Add(this.txtEmail);
        this.bubblePanel.Controls.Add(this.lblEmail);
        this.bubblePanel.Controls.Add(this.lblInstruction);
        this.bubblePanel.Controls.Add(this.lblTitle);
        this.bubblePanel.CornerRadius = 28;
        this.bubblePanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bubblePanel.FillColor = System.Drawing.Color.FromArgb(247, 168, 244);
        this.bubblePanel.Location = new System.Drawing.Point(0, 0);
        this.bubblePanel.Name = "bubblePanel";
        this.bubblePanel.Size = new System.Drawing.Size(460, 300);
        this.bubblePanel.TabIndex = 0;
        this.bubblePanel.TailSide = Draw___Guess.Controls.BubbleTailSide.BottomLeft;
        this.bubblePanel.TailSize = 18;
        // 
        // lblTitle
        // 
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblTitle.Location = new System.Drawing.Point(36, 18);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(388, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "QUÊN MẬT KHẨU";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblInstruction
        // 
        this.lblInstruction.BackColor = System.Drawing.Color.Transparent;
        this.lblInstruction.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblInstruction.Location = new System.Drawing.Point(36, 56);
        this.lblInstruction.Name = "lblInstruction";
        this.lblInstruction.Size = new System.Drawing.Size(388, 40);
        this.lblInstruction.TabIndex = 1;
        this.lblInstruction.Text = "Vui lòng nhập địa chỉ email đã đăng ký để nhận mã OTP!";
        this.lblInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.BackColor = System.Drawing.Color.Transparent;
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblEmail.Location = new System.Drawing.Point(36, 108);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(42, 17);
        this.lblEmail.TabIndex = 2;
        this.lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        this.txtEmail.AutoUpperCase = false;
        this.txtEmail.BackColor = System.Drawing.Color.Transparent;
        this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.txtEmail.CornerRadius = 14;
        this.txtEmail.FillColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.txtEmail.IsPassword = false;
        this.txtEmail.Location = new System.Drawing.Point(36, 130);
        this.txtEmail.MaxLength = 128;
        this.txtEmail.Multiline = false;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtEmail.PlaceholderText = "Nhập email của bạn";
        this.txtEmail.Size = new System.Drawing.Size(388, 40);
        this.txtEmail.TabIndex = 3;
        this.txtEmail.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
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
        this.btnBack.Location = new System.Drawing.Point(36, 200);
        this.btnBack.Name = "btnBack";
        this.btnBack.NormalColor = System.Drawing.Color.FromArgb(110, 106, 204);
        this.btnBack.PressedColor = System.Drawing.Color.FromArgb(91, 88, 184);
        this.btnBack.Size = new System.Drawing.Size(130, 42);
        this.btnBack.TabIndex = 4;
        this.btnBack.Text = "Quay lại";
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
        // 
        // btnSendOtp
        // 
        this.btnSendOtp.BackColor = System.Drawing.Color.Transparent;
        this.btnSendOtp.BorderColor = System.Drawing.Color.White;
        this.btnSendOtp.BorderWidth = 1.5F;
        this.btnSendOtp.CornerRadius = 14;
        this.btnSendOtp.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSendOtp.ForeColor = System.Drawing.Color.White;
        this.btnSendOtp.HoverColor = System.Drawing.Color.FromArgb(75, 72, 184);
        this.btnSendOtp.IconType = Draw___Guess.Controls.ButtonIconType.None;
        this.btnSendOtp.Location = new System.Drawing.Point(184, 200);
        this.btnSendOtp.Name = "btnSendOtp";
        this.btnSendOtp.NormalColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.btnSendOtp.PressedColor = System.Drawing.Color.FromArgb(36, 35, 118);
        this.btnSendOtp.Size = new System.Drawing.Size(240, 42);
        this.btnSendOtp.TabIndex = 5;
        this.btnSendOtp.Text = "Gửi mã OTP";
        this.btnSendOtp.Click += new System.EventHandler(this.btnSendOtp_Click);
        // 
        // errorProvider
        // 
        this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errorProvider.ContainerControl = this;
        // 
        // UcForgotEmail
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.bubblePanel);
        this.Name = "UcForgotEmail";
        this.Size = new System.Drawing.Size(460, 300);
        this.bubblePanel.ResumeLayout(false);
        this.bubblePanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion
}
