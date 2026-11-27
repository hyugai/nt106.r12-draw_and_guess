using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

public partial class HomeForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // ── Background ──
    private DoodleBackgroundPanel _bg = null!;
    private AuthHeader _header = null!;

    // ── Center panel ──
    private RoundedPanel _mainPanel = null!;
    private RoundedButton _btnCreateRoom = null!;
    private RoundedButton _btnJoinRoom = null!;
    private RoundedTextBox _txtRoomCode = null!;
    private Label _lblOnline = null!;

    // ── Top bar ──
    private AvatarIcon _userAvatar = null!;
    private RoundedButton _btnSettings = null!;
    private RoundedButton _btnLogout = null!;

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
        _userAvatar = new AvatarIcon();
        _btnSettings = new RoundedButton();
        _btnLogout = new RoundedButton();
        _mainPanel = new RoundedPanel();
        _btnCreateRoom = new RoundedButton();
        _btnJoinRoom = new RoundedButton();
        _txtRoomCode = new RoundedTextBox();
        _lblOnline = new Label();
        _bg.SuspendLayout();
        _mainPanel.SuspendLayout();
        SuspendLayout();

        // 
        // _bg
        // 
        _bg.Dock = DockStyle.Fill;
        _bg.Location = new Point(0, 0);
        _bg.Name = "_bg";
        _bg.Size = new Size(950, 580);
        _bg.TabIndex = 0;
        _bg.Controls.Add(_header);
        _bg.Controls.Add(_userAvatar);
        _bg.Controls.Add(_btnSettings);
        _bg.Controls.Add(_btnLogout);
        _bg.Controls.Add(_mainPanel);

        // 
        // _header
        // 
        _header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _header.Location = new Point(0, 0);
        _header.Name = "_header";
        _header.Size = new Size(950, 90);
        _header.TabIndex = 0;
        _header.Title = "READY TO DRAW ?";

        // 
        // _userAvatar
        // 
        _userAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _userAvatar.AvatarColor = Color.Gold;
        _userAvatar.Location = new Point(770, 8);
        _userAvatar.Name = "_userAvatar";
        _userAvatar.Size = new Size(40, 40);
        _userAvatar.TabIndex = 1;

        // 
        // _btnSettings
        // 
        _btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnSettings.CornerRadius = 14;
        _btnSettings.FillColor = Color.FromArgb(80, 255, 255, 255);
        _btnSettings.HoverColor = Color.FromArgb(120, 255, 255, 255);
        _btnSettings.Location = new Point(820, 8);
        _btnSettings.Name = "_btnSettings";
        _btnSettings.Size = new Size(38, 38);
        _btnSettings.TabIndex = 2;
        _btnSettings.Text = "⚙";

        // 
        // _btnLogout
        // 
        _btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnLogout.CornerRadius = 14;
        _btnLogout.FillColor = Color.FromArgb(80, 255, 255, 255);
        _btnLogout.HoverColor = Color.FromArgb(120, 255, 255, 255);
        _btnLogout.Location = new Point(865, 8);
        _btnLogout.Name = "_btnLogout";
        _btnLogout.Size = new Size(38, 38);
        _btnLogout.TabIndex = 3;
        _btnLogout.Text = "🚪";

        // 
        // _mainPanel
        // 
        _mainPanel.CornerRadius = 25;
        _mainPanel.DrawShadow = true;
        _mainPanel.FillColor = Color.White;
        _mainPanel.Location = new Point(265, 210);
        _mainPanel.Name = "_mainPanel";
        _mainPanel.Size = new Size(420, 210);
        _mainPanel.TabIndex = 4;
        _mainPanel.Controls.Add(_btnCreateRoom);
        _mainPanel.Controls.Add(_btnJoinRoom);
        _mainPanel.Controls.Add(_txtRoomCode);
        _mainPanel.Controls.Add(_lblOnline);

        // 
        // _btnCreateRoom
        // 
        _btnCreateRoom.CornerRadius = 14;
        _btnCreateRoom.FillColor = Color.FromArgb(254, 166, 215);
        _btnCreateRoom.HoverColor = Color.FromArgb(255, 190, 227);
        _btnCreateRoom.Location = new Point(30, 25);
        _btnCreateRoom.Name = "_btnCreateRoom";
        _btnCreateRoom.Size = new Size(260, 48);
        _btnCreateRoom.TabIndex = 0;
        _btnCreateRoom.Text = "🎨  TẠO PHÒNG MỚI";
        _btnCreateRoom.TextColor = Color.White;

        // 
        // _btnJoinRoom
        // 
        _btnJoinRoom.CornerRadius = 14;
        _btnJoinRoom.FillColor = Color.FromArgb(59, 56, 143);
        _btnJoinRoom.HoverColor = Color.FromArgb(79, 76, 168);
        _btnJoinRoom.Location = new Point(250, 90);
        _btnJoinRoom.Name = "_btnJoinRoom";
        _btnJoinRoom.Size = new Size(140, 48);
        _btnJoinRoom.TabIndex = 1;
        _btnJoinRoom.Text = "THAM GIA";

        // 
        // _txtRoomCode
        // 
        _txtRoomCode.Location = new Point(30, 93);
        _txtRoomCode.Name = "_txtRoomCode";
        _txtRoomCode.PlaceholderText = "Nhập mã phòng...";
        _txtRoomCode.Size = new Size(210, 42);
        _txtRoomCode.TabIndex = 2;

        // 
        // _lblOnline
        // 
        _lblOnline.AutoSize = true;
        _lblOnline.BackColor = Color.Transparent;
        _lblOnline.Font = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
        _lblOnline.ForeColor = Color.LimeGreen;
        _lblOnline.Location = new Point(310, 150);
        _lblOnline.Name = "_lblOnline";
        _lblOnline.Size = new Size(74, 20);
        _lblOnline.TabIndex = 3;
        _lblOnline.Text = "● ONLINE";

        // 
        // HomeForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(950, 580);
        Controls.Add(_bg);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(750, 480);
        Name = "HomeForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Draw & Guess – Trang chủ";
        _bg.ResumeLayout(false);
        _mainPanel.ResumeLayout(false);
        _mainPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
