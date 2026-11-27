namespace Draw___Guess.Auth;

partial class FormAuth
{
    private System.ComponentModel.IContainer? components = null;
    private Draw___Guess.Controls.DoodleBackgroundPanel doodleBg;
    private System.Windows.Forms.Label lblLogo;
    private Draw___Guess.Controls.AvatarRow avatarRow;
    private System.Windows.Forms.Panel pnlHost;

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
        this.doodleBg = new Draw___Guess.Controls.DoodleBackgroundPanel();
        this.lblLogo = new System.Windows.Forms.Label();
        this.avatarRow = new Draw___Guess.Controls.AvatarRow();
        this.pnlHost = new System.Windows.Forms.Panel();
        this.doodleBg.SuspendLayout();
        this.SuspendLayout();
        // 
        // doodleBg
        // 
        this.doodleBg.BgColor = System.Drawing.Color.FromArgb(91, 88, 201);
        this.doodleBg.Controls.Add(this.pnlHost);
        this.doodleBg.Controls.Add(this.avatarRow);
        this.doodleBg.Controls.Add(this.lblLogo);
        this.doodleBg.Dock = System.Windows.Forms.DockStyle.Fill;
        this.doodleBg.HeaderTitle = "";
        this.doodleBg.Location = new System.Drawing.Point(0, 0);
        this.doodleBg.Name = "doodleBg";
        this.doodleBg.ShowLogo = false;
        this.doodleBg.Size = new System.Drawing.Size(1024, 576);
        this.doodleBg.TabIndex = 0;
        // 
        // lblLogo
        // 
        this.lblLogo.Anchor = System.Windows.Forms.AnchorStyles.Top;
        this.lblLogo.BackColor = System.Drawing.Color.Transparent;
        this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblLogo.ForeColor = System.Drawing.Color.White;
        this.lblLogo.Location = new System.Drawing.Point(282, 18);
        this.lblLogo.Name = "lblLogo";
        this.lblLogo.Size = new System.Drawing.Size(460, 48);
        this.lblLogo.TabIndex = 0;
        this.lblLogo.Text = "DRAW AND GUESS";
        this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // avatarRow
        // 
        this.avatarRow.Anchor = System.Windows.Forms.AnchorStyles.Top;
        this.avatarRow.AvatarSize = 44;
        this.avatarRow.BackColor = System.Drawing.Color.Transparent;
        this.avatarRow.BorderColor = System.Drawing.Color.White;
        this.avatarRow.CrownIndex = 5;
        this.avatarRow.Location = new System.Drawing.Point(302, 64);
        this.avatarRow.Name = "avatarRow";
        this.avatarRow.Size = new System.Drawing.Size(420, 60);
        this.avatarRow.Spacing = 8;
        this.avatarRow.TabIndex = 1;
        // 
        // pnlHost
        // 
        this.pnlHost.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlHost.BackColor = System.Drawing.Color.Transparent;
        this.pnlHost.Location = new System.Drawing.Point(0, 126);
        this.pnlHost.Name = "pnlHost";
        this.pnlHost.Size = new System.Drawing.Size(1024, 450);
        this.pnlHost.TabIndex = 2;
        // 
        // FormAuth
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(91, 88, 201);
        this.ClientSize = new System.Drawing.Size(1024, 576);
        this.Controls.Add(this.doodleBg);
        this.MinimumSize = new System.Drawing.Size(900, 520);
        this.Name = "FormAuth";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Draw & Guess — Đăng nhập";
        this.doodleBg.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion
}
