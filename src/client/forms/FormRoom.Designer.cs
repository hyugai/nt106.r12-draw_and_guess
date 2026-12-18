using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Room;

partial class FormRoom
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private Panel pnlTop = null!;
    private Label lblLogo = null!;
    private RoundedPanel pnlRoomInfo = null!;
    private Label lblRoomCode = null!;
    private Label lblPlayers = null!;
    private Label lblTime = null!;
    private Label lblRound = null!;
    private RoundedPanel pnlProfile = null!;
    private AvatarBox avatarUser = null!;
    private Label lblUsername = null!;
    private RoundedButton btnLeave = null!;
    private RoundedButton btnSettings = null!;

    private TableLayoutPanel tlpMain = null!;
    private UcPlayerList ucPlayerList = null!;
    private Panel pnlCenter = null!;
    private UcRoomSettings ucRoomSettings = null!;
    private UcGameBoard ucGameBoard = null!;
    private ChatBox chatBox = null!;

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
        pnlTop = new Panel();
        btnSettings = new RoundedButton();
        pnlProfile = new RoundedPanel();
        btnLeave = new RoundedButton();
        lblUsername = new Label();
        avatarUser = new AvatarBox();
        pnlRoomInfo = new RoundedPanel();
        lblRound = new Label();
        lblTime = new Label();
        lblPlayers = new Label();
        lblRoomCode = new Label();
        lblLogo = new Label();
        tlpMain = new TableLayoutPanel();
        ucPlayerList = new UcPlayerList();
        pnlCenter = new Panel();
        ucRoomSettings = new UcRoomSettings();
        ucGameBoard = new UcGameBoard();
        chatBox = new ChatBox();
        pnlTop.SuspendLayout();
        pnlProfile.SuspendLayout();
        pnlRoomInfo.SuspendLayout();
        tlpMain.SuspendLayout();
        pnlCenter.SuspendLayout();
        SuspendLayout();

        // 
        // pnlTop
        // 
        pnlTop.BackColor = Color.FromArgb(91, 88, 201);
        pnlTop.Controls.Add(btnSettings);
        pnlTop.Controls.Add(pnlProfile);
        pnlTop.Controls.Add(pnlRoomInfo);
        pnlTop.Controls.Add(lblLogo);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1024, 64);
        pnlTop.TabIndex = 0;

        // 
        // lblLogo
        // 
        lblLogo.AutoSize = true;
        lblLogo.BackColor = Color.Transparent;
        lblLogo.Font = new Font("Arial", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(16, 19);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(148, 25);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "Draw and Guess";

        // 
        // pnlRoomInfo
        // 
        pnlRoomInfo.Anchor = AnchorStyles.Top;
        pnlRoomInfo.BackColor = Color.Transparent;
        pnlRoomInfo.BorderColor = Color.FromArgb(201, 196, 255);
        pnlRoomInfo.BorderWidth = 1.5F;
        pnlRoomInfo.Controls.Add(lblRound);
        pnlRoomInfo.Controls.Add(lblTime);
        pnlRoomInfo.Controls.Add(lblPlayers);
        pnlRoomInfo.Controls.Add(lblRoomCode);
        pnlRoomInfo.CornerRadius = 18;
        pnlRoomInfo.DrawShadow = false;
        pnlRoomInfo.FillColor = Color.FromArgb(47, 46, 148);
        pnlRoomInfo.Location = new Point(200, 11);
        pnlRoomInfo.Name = "pnlRoomInfo";
        pnlRoomInfo.Size = new Size(600, 42);
        pnlRoomInfo.TabIndex = 1;

        // 
        // lblRoomCode
        // 
        lblRoomCode.BackColor = Color.Transparent;
        lblRoomCode.Font = new Font("Arial", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblRoomCode.ForeColor = Color.White;
        lblRoomCode.Location = new Point(16, 9);
        lblRoomCode.Name = "lblRoomCode";
        lblRoomCode.Size = new Size(124, 24);
        lblRoomCode.TabIndex = 0;
        lblRoomCode.Text = "Phòng: abc123";
        lblRoomCode.TextAlign = ContentAlignment.MiddleLeft;

        // 
        // lblPlayers
        // 
        lblPlayers.AutoEllipsis = true;
        lblPlayers.BackColor = Color.Transparent;
        lblPlayers.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPlayers.ForeColor = Color.FromArgb(238, 235, 255);
        lblPlayers.Location = new Point(144, 9);
        lblPlayers.Name = "lblPlayers";
        lblPlayers.Size = new Size(260, 24);
        lblPlayers.TabIndex = 1;
        lblPlayers.Text = "Tên phòng";
        lblPlayers.TextAlign = ContentAlignment.MiddleCenter;
        lblPlayers.UseMnemonic = false;

        // 
        // lblTime
        // 
        lblTime.BackColor = Color.Transparent;
        lblTime.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblTime.ForeColor = Color.FromArgb(238, 235, 255);
        lblTime.Location = new Point(408, 9);
        lblTime.Name = "lblTime";
        lblTime.Size = new Size(74, 24);
        lblTime.TabIndex = 2;
        lblTime.Text = "80s";
        lblTime.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // lblRound
        // 
        lblRound.BackColor = Color.Transparent;
        lblRound.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblRound.ForeColor = Color.FromArgb(238, 235, 255);
        lblRound.Location = new Point(486, 9);
        lblRound.Name = "lblRound";
        lblRound.Size = new Size(100, 24);
        lblRound.TabIndex = 3;
        lblRound.Text = "Vòng 1/3";
        lblRound.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // btnSettings
        // 
        btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSettings.BackColor = Color.Transparent;
        btnSettings.BorderColor = Color.FromArgb(201, 196, 255);
        btnSettings.BorderWidth = 1.5F;
        btnSettings.CornerRadius = 14;
        btnSettings.Cursor = Cursors.Hand;
        btnSettings.FlatAppearance.BorderSize = 0;
        btnSettings.FlatStyle = FlatStyle.Flat;
        btnSettings.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnSettings.ForeColor = Color.White;
        btnSettings.HoverColor = Color.FromArgb(75, 72, 184);
        btnSettings.Location = new Point(718, 11);
        btnSettings.Name = "btnSettings";
        btnSettings.NormalColor = Color.FromArgb(47, 46, 148);
        btnSettings.PressedColor = Color.FromArgb(36, 35, 118);
        btnSettings.Size = new Size(84, 42);
        btnSettings.TabIndex = 3;
        btnSettings.Text = "Cài đặt";
        btnSettings.UseVisualStyleBackColor = false;

        // 
        // pnlProfile
        // 
        pnlProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlProfile.BackColor = Color.Transparent;
        pnlProfile.BorderColor = Color.FromArgb(201, 196, 255);
        pnlProfile.BorderWidth = 1.5F;
        pnlProfile.Controls.Add(btnLeave);
        pnlProfile.Controls.Add(lblUsername);
        pnlProfile.Controls.Add(avatarUser);
        pnlProfile.CornerRadius = 18;
        pnlProfile.DrawShadow = false;
        pnlProfile.FillColor = Color.FromArgb(47, 46, 148);
        pnlProfile.Location = new Point(810, 11);
        pnlProfile.Name = "pnlProfile";
        pnlProfile.Size = new Size(198, 42);
        pnlProfile.TabIndex = 2;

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
        // btnLeave
        // 
        btnLeave.BackColor = Color.Transparent;
        btnLeave.BorderColor = Color.White;
        btnLeave.BorderWidth = 0F;
        btnLeave.CornerRadius = 14;
        btnLeave.Cursor = Cursors.Hand;
        btnLeave.FlatAppearance.BorderSize = 0;
        btnLeave.FlatStyle = FlatStyle.Flat;
        btnLeave.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnLeave.ForeColor = Color.White;
        btnLeave.HoverColor = Color.FromArgb(75, 72, 184);
        btnLeave.IconType = ButtonIconType.Leave;
        btnLeave.Location = new Point(156, 5);
        btnLeave.Name = "btnLeave";
        btnLeave.NormalColor = Color.FromArgb(47, 46, 148);
        btnLeave.PressedColor = Color.FromArgb(36, 35, 118);
        btnLeave.Size = new Size(32, 32);
        btnLeave.TabIndex = 2;
        btnLeave.UseVisualStyleBackColor = false;

        // 
        // tlpMain
        // 
        tlpMain.BackColor = Color.FromArgb(91, 88, 201);
        tlpMain.ColumnCount = 3;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
        tlpMain.Controls.Add(ucPlayerList, 0, 0);
        tlpMain.Controls.Add(pnlCenter, 1, 0);
        tlpMain.Controls.Add(chatBox, 2, 0);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Location = new Point(0, 64);
        tlpMain.Name = "tlpMain";
        tlpMain.Padding = new Padding(12, 8, 12, 12);
        tlpMain.RowCount = 1;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.Size = new Size(1024, 512);
        tlpMain.TabIndex = 1;

        // 
        // ucPlayerList
        // 
        ucPlayerList.BackColor = Color.Transparent;
        ucPlayerList.Dock = DockStyle.Fill;
        ucPlayerList.Location = new Point(15, 11);
        ucPlayerList.MaxPlayers = 8;
        ucPlayerList.Name = "ucPlayerList";
        ucPlayerList.Size = new Size(184, 486);
        ucPlayerList.TabIndex = 0;

        // 
        // pnlCenter
        // 
        pnlCenter.BackColor = Color.Transparent;
        pnlCenter.Controls.Add(ucRoomSettings);
        pnlCenter.Controls.Add(ucGameBoard);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Location = new Point(205, 11);
        pnlCenter.Name = "pnlCenter";
        pnlCenter.Padding = new Padding(6, 0, 6, 0);
        pnlCenter.Size = new Size(574, 486);
        pnlCenter.TabIndex = 1;

        // 
        // ucRoomSettings
        // 
        ucRoomSettings.BackColor = Color.Transparent;
        ucRoomSettings.Dock = DockStyle.Fill;
        ucRoomSettings.IsHost = true;
        ucRoomSettings.IsRoomCreated = false;
        ucRoomSettings.Location = new Point(6, 0);
        ucRoomSettings.Name = "ucRoomSettings";
        ucRoomSettings.Size = new Size(562, 486);
        ucRoomSettings.TabIndex = 0;
        ucRoomSettings.Visible = false;

        // 
        // ucGameBoard
        // 
        ucGameBoard.BackColor = Color.Transparent;
        ucGameBoard.Dock = DockStyle.Fill;
        ucGameBoard.Location = new Point(6, 0);
        ucGameBoard.Name = "ucGameBoard";
        ucGameBoard.Size = new Size(562, 486);
        ucGameBoard.TabIndex = 1;
        ucGameBoard.Visible = true;

        // 
        // chatBox
        // 
        chatBox.BackColor = Color.Transparent;
        chatBox.Dock = DockStyle.Fill;
        chatBox.HeaderText = "Khung chat";
        chatBox.InputPlaceholder = "Nhập đáp án tại đây";
        chatBox.IsInputEnabled = true;
        chatBox.Location = new Point(785, 11);
        chatBox.Name = "chatBox";
        chatBox.Size = new Size(224, 486);
        chatBox.TabIndex = 2;

        // 
        // FormRoom
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(91, 88, 201);
        ClientSize = new Size(1024, 576);
        Controls.Add(tlpMain);
        Controls.Add(pnlTop);
        MinimumSize = new Size(900, 520);
        Name = "FormRoom";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Draw & Guess — Phòng chơi";
        WindowState = FormWindowState.Maximized;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlProfile.ResumeLayout(false);
        pnlRoomInfo.ResumeLayout(false);
        tlpMain.ResumeLayout(false);
        pnlCenter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
