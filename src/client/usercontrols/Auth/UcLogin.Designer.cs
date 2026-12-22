namespace Draw___Guess.Auth;

partial class UcLogin
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private Draw___Guess.Controls.BubblePanel bubblePanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblUser;
    private Draw___Guess.Controls.PlaceholderTextBox txtUsername;
    private System.Windows.Forms.Label lblPass;
    private Draw___Guess.Controls.PlaceholderTextBox txtPassword;
    private System.Windows.Forms.CheckBox chkRemember;
    private System.Windows.Forms.LinkLabel lnkForgot;
    private Draw___Guess.Controls.RoundedButton btnLogin;
    private Draw___Guess.Controls.RoundedButton btnGoogle;
    private System.Windows.Forms.Label lblNoAccount;
    private System.Windows.Forms.LinkLabel lnkRegister;
    private System.Windows.Forms.Label lblError;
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
        this.lnkRegister = new System.Windows.Forms.LinkLabel();
        this.lblNoAccount = new System.Windows.Forms.Label();
        this.lblError = new System.Windows.Forms.Label();
        this.btnLogin = new Draw___Guess.Controls.RoundedButton();
        this.btnGoogle = new Draw___Guess.Controls.RoundedButton();
        this.lnkForgot = new System.Windows.Forms.LinkLabel();
        this.chkRemember = new System.Windows.Forms.CheckBox();
        this.txtPassword = new Draw___Guess.Controls.PlaceholderTextBox();
        this.lblPass = new System.Windows.Forms.Label();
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
        this.bubblePanel.Controls.Add(this.lnkRegister);
        this.bubblePanel.Controls.Add(this.lblNoAccount);
        this.bubblePanel.Controls.Add(this.lblError);
        this.bubblePanel.Controls.Add(this.btnGoogle);
        this.bubblePanel.Controls.Add(this.btnLogin);
        this.bubblePanel.Controls.Add(this.lnkForgot);
        this.bubblePanel.Controls.Add(this.chkRemember);
        this.bubblePanel.Controls.Add(this.txtPassword);
        this.bubblePanel.Controls.Add(this.lblPass);
        this.bubblePanel.Controls.Add(this.txtUsername);
        this.bubblePanel.Controls.Add(this.lblUser);
        this.bubblePanel.Controls.Add(this.lblTitle);
        this.bubblePanel.CornerRadius = 28;
        this.bubblePanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.bubblePanel.FillColor = System.Drawing.Color.FromArgb(247, 168, 244);
        this.bubblePanel.Location = new System.Drawing.Point(0, 0);
        this.bubblePanel.Name = "bubblePanel";
        this.bubblePanel.Size = new System.Drawing.Size(460, 432);
        this.bubblePanel.TabIndex = 0;
        this.bubblePanel.TailSide = Draw___Guess.Controls.BubbleTailSide.BottomLeft;
        this.bubblePanel.TailSize = 18;
        // 
        // lblTitle
        // 
        this.lblTitle.BackColor = System.Drawing.Color.Transparent;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblTitle.Location = new System.Drawing.Point(36, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(388, 32);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "ĐĂNG NHẬP";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblUser
        // 
        this.lblUser.AutoSize = true;
        this.lblUser.BackColor = System.Drawing.Color.Transparent;
        this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblUser.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblUser.Location = new System.Drawing.Point(36, 56);
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(67, 17);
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
        this.txtUsername.Location = new System.Drawing.Point(36, 78);
        this.txtUsername.MaxLength = 32;
        this.txtUsername.Multiline = false;
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtUsername.PlaceholderText = "Nhập tài khoản";
        this.txtUsername.Size = new System.Drawing.Size(388, 40);
        this.txtUsername.TabIndex = 2;
        this.txtUsername.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // lblPass
        // 
        this.lblPass.AutoSize = true;
        this.lblPass.BackColor = System.Drawing.Color.Transparent;
        this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPass.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblPass.Location = new System.Drawing.Point(36, 128);
        this.lblPass.Name = "lblPass";
        this.lblPass.Size = new System.Drawing.Size(65, 17);
        this.lblPass.TabIndex = 3;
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
        this.txtPassword.Location = new System.Drawing.Point(36, 150);
        this.txtPassword.MaxLength = 64;
        this.txtPassword.Multiline = false;
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PlaceholderColor = System.Drawing.Color.FromArgb(145, 143, 190);
        this.txtPassword.PlaceholderText = "Nhập mật khẩu";
        this.txtPassword.Size = new System.Drawing.Size(388, 40);
        this.txtPassword.TabIndex = 4;
        this.txtPassword.TextColor = System.Drawing.Color.FromArgb(42, 42, 122);
        // 
        // chkRemember
        // 
        this.chkRemember.AutoSize = true;
        this.chkRemember.BackColor = System.Drawing.Color.Transparent;
        this.chkRemember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.chkRemember.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.chkRemember.Location = new System.Drawing.Point(36, 202);
        this.chkRemember.Name = "chkRemember";
        this.chkRemember.Size = new System.Drawing.Size(134, 19);
        this.chkRemember.TabIndex = 5;
        this.chkRemember.Text = "Ghi nhớ tài khoản";
        this.chkRemember.UseVisualStyleBackColor = false;
        // 
        // lnkForgot
        // 
        this.lnkForgot.ActiveLinkColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lnkForgot.AutoSize = true;
        this.lnkForgot.BackColor = System.Drawing.Color.Transparent;
        this.lnkForgot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lnkForgot.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
        this.lnkForgot.LinkColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.lnkForgot.Location = new System.Drawing.Point(314, 203);
        this.lnkForgot.Name = "lnkForgot";
        this.lnkForgot.Size = new System.Drawing.Size(110, 15);
        this.lnkForgot.TabIndex = 6;
        this.lnkForgot.TabStop = true;
        this.lnkForgot.Text = "Quên mật khẩu?";
        // 
        // lblError
        // 
        this.lblError.BackColor = System.Drawing.Color.Transparent;
        this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblError.ForeColor = System.Drawing.Color.FromArgb(200, 16, 46);
        this.lblError.Location = new System.Drawing.Point(36, 224);
        this.lblError.Name = "lblError";
        this.lblError.Size = new System.Drawing.Size(388, 20);
        this.lblError.TabIndex = 11;
        this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnLogin
        // 
        this.btnLogin.BackColor = System.Drawing.Color.Transparent;
        this.btnLogin.BorderColor = System.Drawing.Color.White;
        this.btnLogin.BorderWidth = 1.5F;
        this.btnLogin.CornerRadius = 14;
        this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnLogin.ForeColor = System.Drawing.Color.White;
        this.btnLogin.HoverColor = System.Drawing.Color.FromArgb(75, 72, 184);
        this.btnLogin.IconType = Draw___Guess.Controls.ButtonIconType.None;
        this.btnLogin.Location = new System.Drawing.Point(130, 248);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.NormalColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.btnLogin.PressedColor = System.Drawing.Color.FromArgb(36, 35, 118);
        this.btnLogin.Size = new System.Drawing.Size(200, 44);
        this.btnLogin.TabIndex = 7;
        this.btnLogin.Text = "Đăng nhập";
        this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
        // 
        // btnGoogle
        // 
        this.btnGoogle.BackColor = System.Drawing.Color.Transparent;
        this.btnGoogle.BorderColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.btnGoogle.BorderWidth = 1.5F;
        this.btnGoogle.CornerRadius = 14;
        this.btnGoogle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnGoogle.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.btnGoogle.HoverColor = System.Drawing.Color.FromArgb(238, 235, 255);
        this.btnGoogle.IconType = Draw___Guess.Controls.ButtonIconType.None;
        this.btnGoogle.Location = new System.Drawing.Point(100, 300);
        this.btnGoogle.Name = "btnGoogle";
        this.btnGoogle.NormalColor = System.Drawing.Color.White;
        this.btnGoogle.PressedColor = System.Drawing.Color.FromArgb(201, 196, 255);
        this.btnGoogle.Size = new System.Drawing.Size(260, 44);
        this.btnGoogle.TabIndex = 8;
        this.btnGoogle.Text = "Đăng nhập với Google";
        this.btnGoogle.Click += new System.EventHandler(this.btnGoogle_Click);
        // 
        // lblNoAccount
        // 
        this.lblNoAccount.AutoSize = true;
        this.lblNoAccount.BackColor = System.Drawing.Color.Transparent;
        this.lblNoAccount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblNoAccount.ForeColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lblNoAccount.Location = new System.Drawing.Point(132, 354);
        this.lblNoAccount.Name = "lblNoAccount";
        this.lblNoAccount.Size = new System.Drawing.Size(124, 17);
        this.lblNoAccount.TabIndex = 9;
        this.lblNoAccount.Text = "Chưa có tài khoản?";
        // 
        // lnkRegister
        // 
        this.lnkRegister.ActiveLinkColor = System.Drawing.Color.FromArgb(42, 42, 122);
        this.lnkRegister.AutoSize = true;
        this.lnkRegister.BackColor = System.Drawing.Color.Transparent;
        this.lnkRegister.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lnkRegister.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
        this.lnkRegister.LinkColor = System.Drawing.Color.FromArgb(47, 46, 148);
        this.lnkRegister.Location = new System.Drawing.Point(262, 354);
        this.lnkRegister.Name = "lnkRegister";
        this.lnkRegister.Size = new System.Drawing.Size(60, 17);
        this.lnkRegister.TabIndex = 10;
        this.lnkRegister.TabStop = true;
        this.lnkRegister.Text = "Đăng ký";
        this.lnkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegister_LinkClicked);
        // 
        // errorProvider
        // 
        this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
        this.errorProvider.ContainerControl = this;
        // 
        // UcLogin
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.Transparent;
        this.Controls.Add(this.bubblePanel);
        this.Name = "UcLogin";
        this.Size = new System.Drawing.Size(460, 432);
        this.bubblePanel.ResumeLayout(false);
        this.bubblePanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion
}
