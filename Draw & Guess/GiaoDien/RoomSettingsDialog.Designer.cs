using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

public partial class RoomSettingsDialog
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // ── Controls ──
    private DoodleBackgroundPanel _bg = null!;
    private RoundedPanel _panel = null!;
    private Label _lblTitle = null!;
    private RoundedButton _btnClose = null!;
    private RoundedButton _btnCreate = null!;

    // Các trường cài đặt
    private Label _lblPlayers = null!;
    private ComboBox _cboMaxPlayers = null!;
    private Label _lblLang = null!;
    private ComboBox _cboLanguage = null!;
    private Label _lblTime = null!;
    private ComboBox _cboTimeLimit = null!;
    private Label _lblRounds = null!;
    private ComboBox _cboRounds = null!;
    private Label _lblMode = null!;
    private ComboBox _cboGameMode = null!;
    private Label _lblHints = null!;
    private ComboBox _cboHints = null!;
    private Label _lblFree = null!;
    private CheckBox _chkFreeDrawing = null!;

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
        _panel = new RoundedPanel();
        _lblTitle = new Label();
        _btnClose = new RoundedButton();
        _lblPlayers = new Label();
        _cboMaxPlayers = new ComboBox();
        _lblLang = new Label();
        _cboLanguage = new ComboBox();
        _lblTime = new Label();
        _cboTimeLimit = new ComboBox();
        _lblRounds = new Label();
        _cboRounds = new ComboBox();
        _lblMode = new Label();
        _cboGameMode = new ComboBox();
        _lblHints = new Label();
        _cboHints = new ComboBox();
        _lblFree = new Label();
        _chkFreeDrawing = new CheckBox();
        _btnCreate = new RoundedButton();
        _bg.SuspendLayout();
        _panel.SuspendLayout();
        SuspendLayout();

        // 
        // _bg
        // 
        _bg.BgColor = Color.FromArgb(220, 75, 69, 158);
        _bg.Dock = DockStyle.Fill;
        _bg.Location = new Point(0, 0);
        _bg.Name = "_bg";
        _bg.Size = new Size(500, 430);
        _bg.TabIndex = 0;
        _bg.Controls.Add(_panel);

        // 
        // _panel
        // 
        _panel.CornerRadius = 20;
        _panel.DrawShadow = true;
        _panel.FillColor = Color.White;
        _panel.Location = new Point(30, 25);
        _panel.Name = "_panel";
        _panel.Size = new Size(440, 380);
        _panel.TabIndex = 0;
        _panel.Controls.Add(_lblTitle);
        _panel.Controls.Add(_btnClose);
        _panel.Controls.Add(_lblPlayers);
        _panel.Controls.Add(_cboMaxPlayers);
        _panel.Controls.Add(_lblLang);
        _panel.Controls.Add(_cboLanguage);
        _panel.Controls.Add(_lblTime);
        _panel.Controls.Add(_cboTimeLimit);
        _panel.Controls.Add(_lblRounds);
        _panel.Controls.Add(_cboRounds);
        _panel.Controls.Add(_lblMode);
        _panel.Controls.Add(_cboGameMode);
        _panel.Controls.Add(_lblHints);
        _panel.Controls.Add(_cboHints);
        _panel.Controls.Add(_lblFree);
        _panel.Controls.Add(_chkFreeDrawing);
        _panel.Controls.Add(_btnCreate);

        // 
        // _lblTitle
        // 
        _lblTitle.AutoSize = true;
        _lblTitle.BackColor = Color.Transparent;
        _lblTitle.Font = new Font("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point);
        _lblTitle.ForeColor = Color.FromArgb(40, 40, 40);
        _lblTitle.Location = new Point(25, 15);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Size = new Size(130, 25);
        _lblTitle.TabIndex = 0;
        _lblTitle.Text = "⚙ Cài đặt phòng";

        // 
        // _btnClose
        // 
        _btnClose.CornerRadius = 14;
        _btnClose.FillColor = Color.FromArgb(230, 230, 230);
        _btnClose.HoverColor = Color.FromArgb(255, 100, 100);
        _btnClose.Location = new Point(390, 12);
        _btnClose.Name = "_btnClose";
        _btnClose.Size = new Size(32, 32);
        _btnClose.TabIndex = 1;
        _btnClose.Text = "✕";
        _btnClose.TextColor = Color.FromArgb(40, 40, 40);

        // 
        // _lblPlayers
        // 
        _lblPlayers.AutoSize = true;
        _lblPlayers.BackColor = Color.Transparent;
        _lblPlayers.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblPlayers.ForeColor = Color.FromArgb(40, 40, 40);
        _lblPlayers.Location = new Point(25, 55);
        _lblPlayers.Name = "_lblPlayers";
        _lblPlayers.Size = new Size(100, 20);
        _lblPlayers.TabIndex = 2;
        _lblPlayers.Text = "Số người chơi";

        // 
        // _cboMaxPlayers
        // 
        _cboMaxPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboMaxPlayers.FlatStyle = FlatStyle.Flat;
        _cboMaxPlayers.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _cboMaxPlayers.FormattingEnabled = true;
        _cboMaxPlayers.Items.AddRange(["4", "6", "8", "10", "12"]);
        _cboMaxPlayers.SelectedIndex = 2;
        _cboMaxPlayers.Location = new Point(200, 52);
        _cboMaxPlayers.Name = "_cboMaxPlayers";
        _cboMaxPlayers.Size = new Size(210, 28);
        _cboMaxPlayers.TabIndex = 3;

        // 
        // _lblLang
        // 
        _lblLang.AutoSize = true;
        _lblLang.BackColor = Color.Transparent;
        _lblLang.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblLang.ForeColor = Color.FromArgb(40, 40, 40);
        _lblLang.Location = new Point(25, 95);
        _lblLang.Name = "_lblLang";
        _lblLang.Size = new Size(76, 20);
        _lblLang.TabIndex = 4;
        _lblLang.Text = "Ngôn ngữ";

        // 
        // _cboLanguage
        // 
        _cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLanguage.FlatStyle = FlatStyle.Flat;
        _cboLanguage.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _cboLanguage.FormattingEnabled = true;
        _cboLanguage.Items.AddRange(["Tiếng Việt", "English"]);
        _cboLanguage.SelectedIndex = 0;
        _cboLanguage.Location = new Point(200, 92);
        _cboLanguage.Name = "_cboLanguage";
        _cboLanguage.Size = new Size(210, 28);
        _cboLanguage.TabIndex = 5;

        // 
        // _lblTime
        // 
        _lblTime.AutoSize = true;
        _lblTime.BackColor = Color.Transparent;
        _lblTime.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblTime.ForeColor = Color.FromArgb(40, 40, 40);
        _lblTime.Location = new Point(25, 135);
        _lblTime.Name = "_lblTime";
        _lblTime.Size = new Size(96, 20);
        _lblTime.TabIndex = 6;
        _lblTime.Text = "Thời gian vẽ";

        // 
        // _cboTimeLimit
        // 
        _cboTimeLimit.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboTimeLimit.FlatStyle = FlatStyle.Flat;
        _cboTimeLimit.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _cboTimeLimit.FormattingEnabled = true;
        _cboTimeLimit.Items.AddRange(["30s", "45s", "60s", "90s", "120s"]);
        _cboTimeLimit.SelectedIndex = 2;
        _cboTimeLimit.Location = new Point(200, 132);
        _cboTimeLimit.Name = "_cboTimeLimit";
        _cboTimeLimit.Size = new Size(210, 28);
        _cboTimeLimit.TabIndex = 7;

        // 
        // _lblRounds
        // 
        _lblRounds.AutoSize = true;
        _lblRounds.BackColor = Color.Transparent;
        _lblRounds.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblRounds.ForeColor = Color.FromArgb(40, 40, 40);
        _lblRounds.Location = new Point(25, 175);
        _lblRounds.Name = "_lblRounds";
        _lblRounds.Size = new Size(68, 20);
        _lblRounds.TabIndex = 8;
        _lblRounds.Text = "Số vòng";

        // 
        // _cboRounds
        // 
        _cboRounds.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRounds.FlatStyle = FlatStyle.Flat;
        _cboRounds.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _cboRounds.FormattingEnabled = true;
        _cboRounds.Items.AddRange(["1", "2", "3", "4", "5"]);
        _cboRounds.SelectedIndex = 2;
        _cboRounds.Location = new Point(200, 172);
        _cboRounds.Name = "_cboRounds";
        _cboRounds.Size = new Size(210, 28);
        _cboRounds.TabIndex = 9;

        // 
        // _lblMode
        // 
        _lblMode.AutoSize = true;
        _lblMode.BackColor = Color.Transparent;
        _lblMode.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblMode.ForeColor = Color.FromArgb(40, 40, 40);
        _lblMode.Location = new Point(25, 215);
        _lblMode.Name = "_lblMode";
        _lblMode.Size = new Size(95, 20);
        _lblMode.TabIndex = 10;
        _lblMode.Text = "Chế độ chơi";

        // 
        // _cboGameMode
        // 
        _cboGameMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboGameMode.FlatStyle = FlatStyle.Flat;
        _cboGameMode.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _cboGameMode.FormattingEnabled = true;
        _cboGameMode.Items.AddRange(["Bình thường", "Nâng cao"]);
        _cboGameMode.SelectedIndex = 0;
        _cboGameMode.Location = new Point(200, 212);
        _cboGameMode.Name = "_cboGameMode";
        _cboGameMode.Size = new Size(210, 28);
        _cboGameMode.TabIndex = 11;

        // 
        // _lblHints
        // 
        _lblHints.AutoSize = true;
        _lblHints.BackColor = Color.Transparent;
        _lblHints.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblHints.ForeColor = Color.FromArgb(40, 40, 40);
        _lblHints.Location = new Point(25, 255);
        _lblHints.Name = "_lblHints";
        _lblHints.Size = new Size(46, 20);
        _lblHints.TabIndex = 12;
        _lblHints.Text = "Gợi ý";

        // 
        // _cboHints
        // 
        _cboHints.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboHints.FlatStyle = FlatStyle.Flat;
        _cboHints.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _cboHints.FormattingEnabled = true;
        _cboHints.Items.AddRange(["0", "1", "2", "3"]);
        _cboHints.SelectedIndex = 2;
        _cboHints.Location = new Point(200, 252);
        _cboHints.Name = "_cboHints";
        _cboHints.Size = new Size(210, 28);
        _cboHints.TabIndex = 13;

        // 
        // _lblFree
        // 
        _lblFree.AutoSize = true;
        _lblFree.BackColor = Color.Transparent;
        _lblFree.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _lblFree.ForeColor = Color.FromArgb(40, 40, 40);
        _lblFree.Location = new Point(25, 295);
        _lblFree.Name = "_lblFree";
        _lblFree.Size = new Size(111, 20);
        _lblFree.TabIndex = 14;
        _lblFree.Text = "Tự do vẽ thêm";

        // 
        // _chkFreeDrawing
        // 
        _chkFreeDrawing.AutoSize = true;
        _chkFreeDrawing.BackColor = Color.Transparent;
        _chkFreeDrawing.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        _chkFreeDrawing.Location = new Point(200, 295);
        _chkFreeDrawing.Name = "_chkFreeDrawing";
        _chkFreeDrawing.Size = new Size(185, 24);
        _chkFreeDrawing.TabIndex = 15;
        _chkFreeDrawing.Text = "Cho phép vẽ khi hết giờ";
        _chkFreeDrawing.UseVisualStyleBackColor = false;

        // 
        // _btnCreate
        // 
        _btnCreate.CornerRadius = 14;
        _btnCreate.FillColor = Color.FromArgb(254, 166, 215);
        _btnCreate.HoverColor = Color.FromArgb(255, 190, 227);
        _btnCreate.Location = new Point(25, 335);
        _btnCreate.Name = "_btnCreate";
        _btnCreate.Size = new Size(390, 48);
        _btnCreate.TabIndex = 16;
        _btnCreate.Text = "🏠  TẠO PHÒNG";
        _btnCreate.TextColor = Color.White;

        // 
        // RoomSettingsDialog
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(100, 0, 0, 0);
        ClientSize = new Size(500, 430);
        Controls.Add(_bg);
        FormBorderStyle = FormBorderStyle.None;
        Name = "RoomSettingsDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cài đặt phòng";
        _bg.ResumeLayout(false);
        _panel.ResumeLayout(false);
        _panel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
