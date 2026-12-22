namespace Draw___Guess.Auth;

partial class UcRegister
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private Draw___Guess.Controls.BubblePanel bubblePanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblUser;
    private Draw___Guess.Controls.PlaceholderTextBox txtUsername;
    private System.Windows.Forms.Label lblEmail;
    private Draw___Guess.Controls.PlaceholderTextBox txtEmail;
    private System.Windows.Forms.Label lblPass;
    private Draw___Guess.Controls.PlaceholderTextBox txtPassword;
    private System.Windows.Forms.Label lblConfirm;
    private Draw___Guess.Controls.PlaceholderTextBox txtConfirm;
    private Draw___Guess.Controls.RoundedButton btnBack;
    private Draw___Guess.Controls.RoundedButton btnRegister;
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
        this.btnRegister = new Draw___Guess.Controls.RoundedButton();
        this.btnBack = new Draw___Guess.Controls.RoundedButton();
        this.txtConfirm = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblConfirm = new System.Windows.Forms.Label();
        this.txtPassword = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblPass = new System.Windows.Forms.Label();
        this.txtEmail = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtUsername = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblUser = new System.Windows.Forms.Label();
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
        this.bubblePanel.Controls.Add(this.btnRegister);
        this.bubblePanel.Controls.Add(this.btnBack);
        this.bubblePanel.Controls.Add(this.txtConfirm);
        this.bubblePanel.Controls.Add(this.lblConfirm);
        this.bubblePanel.Controls.Add(this.txtPassword);
        this.bubblePanel.Controls.Add(this.lblPass);
        this.bubblePanel.Controls.Add(this.txtEmail);
        this.bubblePanel.Controls.Add(this.lblEmail);
        this.bubblePanel.Controls.Add(this.txtUsername);
        this.bubblePanel.Controls.Add(this.lblUser);
        this.bubblePanel.Controls.Add(this.lblTitle);
        this.bubblePanel.CornerRadius = 28;
        this.bubblePanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bubblePanel.FillColor = System.Drawing.Color.FromArgb(247, 168, 244);
        this.bubblePanel.Location = new System.Drawing.Point(0, 0);
        this.bubblePanel.Name = "bubblePanel";
        this.bubblePanel.Size = new System.Drawing.Size(460, 424);
        this.bubblePanel.TabIndex = 0;
        this.bubblePanel.TailSide = Draw___Guess.Controls.BubbleTailSide.BottomLeft;
        this.bubblePanel.TailSize = 18;
        // 
        // lblTitle
        // 
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblTitle.Location = new System.Drawing.Point(36, 12);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(388, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "ĐĂNG KÝ";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = true;
        this.lblUser.BackColor = System.Drawing.Color.Transparent;
        this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblUser.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblUser.Location = new System.Drawing.Point(36, 46);
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(66, 17);
        this.lblUser.TabIndex = 1;
        this.lblUser.Text = "Tài khoản";
        // 
        // txtUsername
        // 
        this.txtUsername.AutoUpperCase = false;
        this.txtUsername.BackColor = System.Drawing.Color.Transparent;
        this.txtUsername.BorderColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.txtUsername.CornerRadius = 14;
        this.txtUsername.FillColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.txtUsername.IsPassword = false;
        this.txtUsername.Location = new System.Drawing.Point(36, 66);
        this.txtUsername.MaxLength = 32;
        this.txtUsername.Multiline = false;
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtUsername.PlaceholderText = "Nhập tài khoản";
        this.txtUsername.Size = new System.Drawing.Size(388, 36);
        this.txtUsername.TabIndex = 2;
        this.txtUsername.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.BackColor = System.Drawing.Color.Transparent;
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblEmail.Location = new System.Drawing.Point(36, 110);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(41, 17);
        this.lblEmail.TabIndex = 3;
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
        this.txtEmail.Size = new System.Drawing.Size(388, 36);
        this.txtEmail.TabIndex = 4;
        this.txtEmail.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // lblPass
        // 
        this.lblPass.AutoSize = true;
        this.lblPass.BackColor = System.Drawing.Color.Transparent;
        this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPass.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblPass.Location = new System.Drawing.Point(36, 174);
        this.lblPass.Name = "lblPass";
        this.lblPass.Size = new System.Drawing.Size(64, 17);
        this.lblPass.TabIndex = 5;
        this.lblPass.Text = "Mật khẩu";
        // 
        // txtPassword
        // 
        this.txtPassword.AutoUpperCase = false;
        this.txtPassword.BackColor = System.Drawing.Color.Transparent;
        this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.txtPassword.CornerRadius = 14;
        this.txtPassword.FillColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.txtPassword.IsPassword = true;
        this.txtPassword.Location = new System.Drawing.Point(36, 194);
        this.txtPassword.MaxLength = 64;
        this.txtPassword.Multiline = false;
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtPassword.PlaceholderText = "Từ 6 ký tự, có chữ in hoa và số";
        this.txtPassword.Size = new System.Drawing.Size(388, 36);
        this.txtPassword.TabIndex = 6;
        this.txtPassword.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // lblConfirm
        // 
        this.lblConfirm.AutoSize = true;
        this.lblConfirm.BackColor = System.Drawing.Color.Transparent;
        this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblConfirm.Location = new System.Drawing.Point(36, 238);
        this.lblConfirm.Name = "lblConfirm";
        this.lblConfirm.Size = new System.Drawing.Size(124, 17);
        this.lblConfirm.TabIndex = 7;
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
        this.txtConfirm.Location = new System.Drawing.Point(36, 258);
        this.txtConfirm.MaxLength = 64;
        this.txtConfirm.Multiline = false;
        this.txtConfirm.Name = "txtConfirm";
        this.txtConfirm.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtConfirm.PlaceholderText = "Nhập lại mật khẩu";
        this.txtConfirm.Size = new System.Drawing.Size(388, 36);
        this.txtConfirm.TabIndex = 8;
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
        this.btnBack.Location = new System.Drawing.Point(36, 336);
        this.btnBack.Name = "btnBack";
        this.btnBack.NormalColor = System.Drawing.Color.FromArgb(110, 106, 204);
        this.btnBack.PressedColor = System.Drawing.Color.FromArgb(91, 88, 184);
        this.btnBack.Size = new System.Drawing.Size(130, 40);
        this.btnBack.TabIndex = 9;
        this.btnBack.Text = "Quay lại";
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
        // 
        // btnRegister
        // 
        this.btnRegister.BackColor = System.Drawing.Color.Transparent;
        this.btnRegister.BorderColor = System.Drawing.Color.White;
        this.btnRegister.BorderWidth = 1.5F;
        this.btnRegister.CornerRadius = 14;
        this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnRegister.ForeColor = System.Drawing.Color.White;
        this.btnRegister.HoverColor = System.Drawing.Color.FromArgb(75, 72, 184);
        this.btnRegister.IconType = Draw___Guess.Controls.ButtonIconType.None;
        this.btnRegister.Location = new System.Drawing.Point(184, 336);
        this.btnRegister.Name = "btnRegister";
        this.btnRegister.NormalColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.btnRegister.PressedColor = System.Drawing.Color.FromArgb(36, 35, 118);
        this.btnRegister.Size = new System.Drawing.Size(240, 40);
        this.btnRegister.TabIndex = 10;
        this.btnRegister.Text = "Đăng ký";
        this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
        // 
        // errorProvider
        // 
        this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errorProvider.ContainerControl = this;
        // 
        // UcRegister
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.bubblePanel);
        this.Name = "UcRegister";
        this.Size = new System.Drawing.Size(460, 424);
        this.bubblePanel.ResumeLayout(false);
        this.bubblePanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion
}
