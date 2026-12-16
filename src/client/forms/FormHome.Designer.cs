using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Home;

partial class FormHome
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private DoodleBackgroundPanel pnlTop = null!;
    private Label lblLogo = null!;
    private Label lblTitle = null!;
    private AvatarRow avatarRow = null!;
    private RoundedPanel pnlProfile = null!;
    private AvatarBox avatarUser = null!;
    private Label lblUsername = null!;
    private RoundedButton btnLogout = null!;

    private RoundedPanel pnlBody = null!;
    private RoundedButton btnCreateRoom = null!;
    private PlaceholderTextBox txtRoomCode = null!;
    private RoundedButton btnJoin = null!;
    private RoundedButton btnBrowse = null!;
    private RoundedButton btnHistory = null!;
    private StatusDot statusOnline = null!;
    private Label lblStatusError = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new DoodleBackgroundPanel();
        pnlProfile = new RoundedPanel();
        btnLogout = new RoundedButton();
        lblUsername = new Label();
        avatarUser = new AvatarBox();
        avatarRow = new AvatarRow();
        lblTitle = new Label();
        lblLogo = new Label();
        pnlBody = new RoundedPanel();
        lblStatusError = new Label();
        statusOnline = new StatusDot();
        btnHistory = new RoundedButton();
        btnBrowse = new RoundedButton();
        btnJoin = new RoundedButton();
        txtRoomCode = new PlaceholderTextBox();
        btnCreateRoom = new RoundedButton();
        pnlTop.SuspendLayout();
        pnlProfile.SuspendLayout();
        pnlBody.SuspendLayout();
        SuspendLayout();

        // 
        // pnlTop
        // 
        pnlTop.BgColor = Color.FromArgb(91, 88, 201);
        pnlTop.Controls.Add(pnlBody);
        pnlTop.Controls.Add(pnlProfile);
        pnlTop.Controls.Add(avatarRow);
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(lblLogo);
        pnlTop.Dock = DockStyle.Fill;
        pnlTop.HeaderTitle = "";
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.ShowLogo = false;
        pnlTop.Size = new Size(1024, 576);
        pnlTop.TabIndex = 0;

        // 
        // lblLogo
        // 
        lblLogo.AutoSize = true;
        lblLogo.BackColor = Color.Transparent;
        lblLogo.Font = new Font("Arial", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(22, 16);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(148, 25);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "Draw and Guess";

        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Top;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Arial", 36F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(172, 38);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(680, 66);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "READY TO DRAW ?";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // avatarRow
        // 
        avatarRow.Anchor = AnchorStyles.Top;
        avatarRow.AvatarSize = 62;
        avatarRow.BackColor = Color.Transparent;
        avatarRow.BorderColor = Color.White;
        avatarRow.CrownIndex = 5;
        avatarRow.Location = new Point(212, 108);
        avatarRow.Name = "avatarRow";
        avatarRow.Size = new Size(600, 88);
        avatarRow.Spacing = 12;
        avatarRow.TabIndex = 2;

        // 
        // pnlProfile
        // 
        pnlProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlProfile.BackColor = Color.Transparent;
        pnlProfile.BorderColor = Color.FromArgb(201, 196, 255);
        pnlProfile.BorderWidth = 1.5F;
        pnlProfile.Controls.Add(btnLogout);
        pnlProfile.Controls.Add(lblUsername);
        pnlProfile.Controls.Add(avatarUser);
        pnlProfile.CornerRadius = 20;
        pnlProfile.DrawShadow = false;
        pnlProfile.FillColor = Color.FromArgb(47, 46, 148);
        pnlProfile.Location = new Point(806, 14);
        pnlProfile.Name = "pnlProfile";
        pnlProfile.Size = new Size(198, 42);
        pnlProfile.TabIndex = 3;

        // 
        // avatarUser
        // 
        avatarUser.AvatarImage = null;
        avatarUser.AvatarIndex = 5;
        avatarUser.BackColor = Color.Transparent;
        avatarUser.BorderColor = Color.White;
        avatarUser.BorderWidth = 1.5F;
        avatarUser.Location = new Point(8, 5);
        avatarUser.Name = "avatarUser";
        avatarUser.ShowCrown = false;
        avatarUser.Size = new Size(32, 32);
        avatarUser.TabIndex = 0;

        // 
        // lblUsername
        // 
        lblUsername.BackColor = Color.Transparent;
        lblUsername.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblUsername.ForeColor = Color.White;
        lblUsername.Location = new Point(44, 6);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(108, 30);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Nhóm 6";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;

        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.Transparent;
        btnLogout.BorderColor = Color.White;
        btnLogout.BorderWidth = 0F;
        btnLogout.CornerRadius = 14;
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnLogout.ForeColor = Color.White;
        btnLogout.HoverColor = Color.FromArgb(75, 72, 184);
        btnLogout.IconType = ButtonIconType.Leave;
        btnLogout.Location = new Point(156, 5);
        btnLogout.Name = "btnLogout";
        btnLogout.NormalColor = Color.FromArgb(47, 46, 148);
        btnLogout.PressedColor = Color.FromArgb(36, 35, 118);
        btnLogout.Size = new Size(32, 32);
        btnLogout.TabIndex = 2;
        btnLogout.UseVisualStyleBackColor = false;

        // 
        // pnlBody
        // 
        pnlBody.Anchor = AnchorStyles.None;
        pnlBody.BackColor = Color.Transparent;
        pnlBody.BorderColor = Color.FromArgb(201, 196, 255);
        pnlBody.BorderWidth = 2F;
        pnlBody.Controls.Add(lblStatusError);
        pnlBody.Controls.Add(statusOnline);
        pnlBody.Controls.Add(btnHistory);
        pnlBody.Controls.Add(btnBrowse);
        pnlBody.Controls.Add(btnJoin);
        pnlBody.Controls.Add(txtRoomCode);
        pnlBody.Controls.Add(btnCreateRoom);
        pnlBody.CornerRadius = 24;
        pnlBody.DrawShadow = true;
        pnlBody.FillColor = Color.FromArgb(238, 235, 255);
        pnlBody.Location = new Point(152, 204);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new Size(720, 330);
        pnlBody.TabIndex = 1;

        // 
        // btnCreateRoom
        // 
        btnCreateRoom.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCreateRoom.BackColor = Color.Transparent;
        btnCreateRoom.BorderColor = Color.White;
        btnCreateRoom.BorderWidth = 2F;
        btnCreateRoom.CornerRadius = 14;
        btnCreateRoom.Cursor = Cursors.Hand;
        btnCreateRoom.FlatAppearance.BorderSize = 0;
        btnCreateRoom.FlatStyle = FlatStyle.Flat;
        btnCreateRoom.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point);
        btnCreateRoom.ForeColor = Color.White;
        btnCreateRoom.HoverColor = Color.FromArgb(242, 165, 244);
        btnCreateRoom.IconType = ButtonIconType.Users;
        btnCreateRoom.Location = new Point(170, 44);
        btnCreateRoom.Name = "btnCreateRoom";
        btnCreateRoom.NormalColor = Color.FromArgb(232, 139, 235);
        btnCreateRoom.PressedColor = Color.FromArgb(210, 110, 215);
        btnCreateRoom.Size = new Size(380, 54);
        btnCreateRoom.TabIndex = 0;
        btnCreateRoom.Text = "TẠO PHÒNG MỚI";
        btnCreateRoom.UseVisualStyleBackColor = false;

        // 
        // txtRoomCode
        // 
        txtRoomCode.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtRoomCode.AutoUpperCase = false;
        txtRoomCode.BackColor = Color.Transparent;
        txtRoomCode.BorderColor = Color.FromArgb(201, 196, 255);
        txtRoomCode.CornerRadius = 14;
        txtRoomCode.FillColor = Color.White;
        txtRoomCode.Font = new Font("Arial", 11F, FontStyle.Bold, GraphicsUnit.Point);
        txtRoomCode.IsPassword = false;
        txtRoomCode.Location = new Point(170, 116);
        txtRoomCode.MaxLength = 6;
        txtRoomCode.Multiline = false;
        txtRoomCode.Name = "txtRoomCode";
        txtRoomCode.PlaceholderColor = Color.FromArgb(145, 143, 190);
        txtRoomCode.PlaceholderText = "Nhập mã phòng…";
        txtRoomCode.Size = new Size(236, 46);
        txtRoomCode.TabIndex = 1;
        txtRoomCode.Text = "";
        txtRoomCode.TextColor = Color.FromArgb(42, 42, 122);

        // 
        // btnJoin
        // 
        btnJoin.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnJoin.BackColor = Color.Transparent;
        btnJoin.BorderColor = Color.White;
        btnJoin.BorderWidth = 1.5F;
        btnJoin.CornerRadius = 14;
        btnJoin.Cursor = Cursors.Hand;
        btnJoin.Enabled = false;
        btnJoin.FlatAppearance.BorderSize = 0;
        btnJoin.FlatStyle = FlatStyle.Flat;
        btnJoin.Font = new Font("Arial", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnJoin.ForeColor = Color.White;
        btnJoin.HoverColor = Color.FromArgb(75, 72, 184);
        btnJoin.IconType = ButtonIconType.None;
        btnJoin.Location = new Point(418, 116);
        btnJoin.Name = "btnJoin";
        btnJoin.NormalColor = Color.FromArgb(47, 46, 148);
        btnJoin.PressedColor = Color.FromArgb(36, 35, 118);
        btnJoin.Size = new Size(132, 46);
        btnJoin.TabIndex = 2;
        btnJoin.Text = "THAM GIA";
        btnJoin.UseVisualStyleBackColor = false;

        // 
        // btnBrowse
        // 
        btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBrowse.BackColor = Color.Transparent;
        btnBrowse.BorderColor = Color.FromArgb(201, 196, 255);
        btnBrowse.BorderWidth = 1.5F;
        btnBrowse.CornerRadius = 12;
        btnBrowse.Cursor = Cursors.Hand;
        btnBrowse.FlatAppearance.BorderSize = 0;
        btnBrowse.FlatStyle = FlatStyle.Flat;
        btnBrowse.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnBrowse.ForeColor = Color.FromArgb(42, 42, 122);
        btnBrowse.HoverColor = Color.FromArgb(228, 224, 255);
        btnBrowse.IconType = ButtonIconType.None;
        btnBrowse.Location = new Point(170, 180);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.NormalColor = Color.White;
        btnBrowse.PressedColor = Color.FromArgb(212, 206, 250);
        btnBrowse.Size = new Size(184, 42);
        btnBrowse.TabIndex = 3;
        btnBrowse.Text = "Danh sách phòng";
        btnBrowse.UseVisualStyleBackColor = false;

        // 
        // btnHistory
        // 
        btnHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnHistory.BackColor = Color.Transparent;
        btnHistory.BorderColor = Color.FromArgb(201, 196, 255);
        btnHistory.BorderWidth = 1.5F;
        btnHistory.CornerRadius = 12;
        btnHistory.Cursor = Cursors.Hand;
        btnHistory.FlatAppearance.BorderSize = 0;
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnHistory.ForeColor = Color.FromArgb(42, 42, 122);
        btnHistory.HoverColor = Color.FromArgb(228, 224, 255);
        btnHistory.IconType = ButtonIconType.None;
        btnHistory.Location = new Point(366, 180);
        btnHistory.Name = "btnHistory";
        btnHistory.NormalColor = Color.White;
        btnHistory.PressedColor = Color.FromArgb(212, 206, 250);
        btnHistory.Size = new Size(184, 42);
        btnHistory.TabIndex = 4;
        btnHistory.Text = "Lịch sử trận đấu";
        btnHistory.UseVisualStyleBackColor = false;

        // 
        // lblStatusError
        // 
        lblStatusError.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblStatusError.BackColor = Color.Transparent;
        lblStatusError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatusError.ForeColor = Color.FromArgb(200, 16, 46);
        lblStatusError.Location = new Point(170, 238);
        lblStatusError.Name = "lblStatusError";
        lblStatusError.Size = new Size(380, 24);
        lblStatusError.TabIndex = 3;
        lblStatusError.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // statusOnline
        // 
        statusOnline.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        statusOnline.BackColor = Color.Transparent;
        statusOnline.Font = new Font("Arial", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        statusOnline.ForeColor = Color.FromArgb(42, 42, 122);
        statusOnline.IsOnline = true;
        statusOnline.Location = new Point(604, 290);
        statusOnline.Name = "statusOnline";
        statusOnline.Size = new Size(92, 22);
        statusOnline.StatusText = "ONLINE";
        statusOnline.TabIndex = 4;

        // 
        // FormHome
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(91, 88, 201);
        ClientSize = new Size(1024, 576);
        Controls.Add(pnlTop);
        MinimumSize = new Size(900, 520);
        Name = "FormHome";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Draw & Guess — Trang chủ";
        WindowState = FormWindowState.Maximized;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlProfile.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        ResumeLayout(false);
    }
}
