using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

public partial class GameForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // ── Layout ──
    private DoodleBackgroundPanel _bg = null!;
    private TableLayoutPanel _rootLayout = null!;

    // ── Top bar ──
    private Panel _topBar = null!;
    private AuthHeader _logoHeader = null!;
    private Label _lblRoomName = null!;
    private Panel _toolPanel = null!;
    private Label _lblGroupName = null!;
    private AvatarIcon _userAvatar = null!;

    // ── 3 columns ──
    private PlayerListPanel _playerList = null!;
    private GameCanvasPanel _canvas = null!;
    private ChatPanel _chat = null!;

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
        _topBar = new Panel();
        _logoHeader = new AuthHeader();
        _lblRoomName = new Label();
        _toolPanel = new Panel();
        _userAvatar = new AvatarIcon();
        _lblGroupName = new Label();
        _rootLayout = new TableLayoutPanel();
        _playerList = new PlayerListPanel();
        _canvas = new GameCanvasPanel();
        _chat = new ChatPanel();
        _bg.SuspendLayout();
        _topBar.SuspendLayout();
        _rootLayout.SuspendLayout();
        SuspendLayout();

        // 
        // _bg
        // 
        _bg.Dock = DockStyle.Fill;
        _bg.Location = new Point(0, 0);
        _bg.Name = "_bg";
        _bg.Size = new Size(1200, 720);
        _bg.TabIndex = 0;
        _bg.Controls.Add(_rootLayout);
        _bg.Controls.Add(_topBar);

        // 
        // _topBar
        // 
        _topBar.BackColor = Color.FromArgb(60, 0, 0, 0);
        _topBar.Dock = DockStyle.Top;
        _topBar.Height = 48;
        _topBar.Location = new Point(0, 0);
        _topBar.Name = "_topBar";
        _topBar.Size = new Size(1200, 48);
        _topBar.TabIndex = 1;
        _topBar.Controls.Add(_logoHeader);
        _topBar.Controls.Add(_lblRoomName);
        _topBar.Controls.Add(_toolPanel);
        _topBar.Controls.Add(_userAvatar);
        _topBar.Controls.Add(_lblGroupName);

        // 
        // _logoHeader
        // 
        _logoHeader.Location = new Point(0, -8);
        _logoHeader.Name = "_logoHeader";
        _logoHeader.Size = new Size(100, 48);
        _logoHeader.TabIndex = 0;
        _logoHeader.Title = "";

        // 
        // _lblRoomName
        // 
        _lblRoomName.AutoSize = true;
        _lblRoomName.BackColor = Color.Transparent;
        _lblRoomName.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblRoomName.ForeColor = Color.White;
        _lblRoomName.Location = new Point(110, 14);
        _lblRoomName.Name = "_lblRoomName";
        _lblRoomName.Size = new Size(89, 20);
        _lblRoomName.TabIndex = 1;
        _lblRoomName.Text = "Phòng: ---";

        // 
        // _toolPanel
        // 
        _toolPanel.BackColor = Color.Transparent;
        _toolPanel.Location = new Point(300, 6);
        _toolPanel.Name = "_toolPanel";
        _toolPanel.Size = new Size(160, 36);
        _toolPanel.TabIndex = 2;

        // 
        // _userAvatar
        // 
        _userAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _userAvatar.AvatarColor = Color.Gold;
        _userAvatar.Location = new Point(1030, 7);
        _userAvatar.Name = "_userAvatar";
        _userAvatar.Size = new Size(34, 34);
        _userAvatar.TabIndex = 3;

        // 
        // _lblGroupName
        // 
        _lblGroupName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _lblGroupName.AutoSize = true;
        _lblGroupName.BackColor = Color.Transparent;
        _lblGroupName.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblGroupName.ForeColor = Color.White;
        _lblGroupName.Location = new Point(1070, 14);
        _lblGroupName.Name = "_lblGroupName";
        _lblGroupName.Size = new Size(70, 20);
        _lblGroupName.TabIndex = 4;
        _lblGroupName.Text = "Nhóm 6";

        // 
        // _rootLayout
        // 
        _rootLayout.BackColor = Color.Transparent;
        _rootLayout.ColumnCount = 3;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        _rootLayout.RowCount = 1;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Location = new Point(0, 48);
        _rootLayout.Name = "_rootLayout";
        _rootLayout.Padding = new Padding(8, 0, 8, 8);
        _rootLayout.Size = new Size(1200, 672);
        _rootLayout.TabIndex = 0;
        _rootLayout.Controls.Add(_playerList, 0, 0);
        _rootLayout.Controls.Add(_canvas, 1, 0);
        _rootLayout.Controls.Add(_chat, 2, 0);

        // 
        // _playerList
        // 
        _playerList.Dock = DockStyle.Fill;
        _playerList.HeaderText = "Người chơi";
        _playerList.Location = new Point(8, 0);
        _playerList.Name = "_playerList";
        _playerList.Size = new Size(185, 664);
        _playerList.TabIndex = 0;

        // 
        // _canvas
        // 
        _canvas.Dock = DockStyle.Fill;
        _canvas.Location = new Point(199, 0);
        _canvas.Name = "_canvas";
        _canvas.Size = new Size(633, 664);
        _canvas.StatusText = "Nhóm 6 đang vẽ...";
        _canvas.TabIndex = 1;
        _canvas.WordHint = "_ _ _ _ _";

        // 
        // _chat
        // 
        _chat.Dock = DockStyle.Fill;
        _chat.HeaderText = "Khung chat";
        _chat.Location = new Point(838, 0);
        _chat.Name = "_chat";
        _chat.Size = new Size(354, 664);
        _chat.TabIndex = 2;

        // 
        // GameForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 720);
        Controls.Add(_bg);
        MinimumSize = new Size(960, 600);
        Name = "GameForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Draw & Guess – Phòng chơi";
        _bg.ResumeLayout(false);
        _topBar.ResumeLayout(false);
        _topBar.PerformLayout();
        _rootLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
