using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.Room;

partial class UcRoomSettings
{
#nullable enable
    private System.ComponentModel.IContainer? components = null;
#nullable disable

    private RoundedPanel pnlRoot = null!;
    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private RoundedButton btnClose = null!;
    private TableLayoutPanel tlpSettings = null!;

    private Label lblMaxPlayers = null!;
    private Label lblLanguage = null!;
    private Label lblDrawTime = null!;
    private Label lblRounds = null!;
    private Label lblMode = null!;
    private Label lblWordCount = null!;
    private Label lblHints = null!;
    private Label lblCustomWords = null!;

    private ComboBox cboMaxPlayers = null!;
    private ComboBox cboLanguage = null!;
    private ComboBox cboDrawTime = null!;
    private ComboBox cboRounds = null!;
    private ComboBox cboMode = null!;
    private ComboBox cboWordCount = null!;
    private ComboBox cboHints = null!;
    private Panel pnlCustomWords = null!;
    private PlaceholderTextBox txtCustomWords = null!;
    private CheckBox chkOnlyCustom = null!;
    private RoundedButton btnCreate = null!;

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
        pnlRoot = new RoundedPanel();
        tlpSettings = new TableLayoutPanel();
        lblMaxPlayers = new Label();
        cboMaxPlayers = new ComboBox();
        lblLanguage = new Label();
        cboLanguage = new ComboBox();
        lblDrawTime = new Label();
        cboDrawTime = new ComboBox();
        lblRounds = new Label();
        cboRounds = new ComboBox();
        lblMode = new Label();
        cboMode = new ComboBox();
        lblWordCount = new Label();
        cboWordCount = new ComboBox();
        lblHints = new Label();
        cboHints = new ComboBox();
        lblCustomWords = new Label();
        pnlCustomWords = new Panel();
        chkOnlyCustom = new CheckBox();
        txtCustomWords = new PlaceholderTextBox();
        btnCreate = new RoundedButton();
        pnlHeader = new Panel();
        btnClose = new RoundedButton();
        lblTitle = new Label();
        pnlRoot.SuspendLayout();
        tlpSettings.SuspendLayout();
        pnlCustomWords.SuspendLayout();
        pnlHeader.SuspendLayout();
        SuspendLayout();
        // 
        // pnlRoot
        // 
        pnlRoot.BackColor = Color.Transparent;
        pnlRoot.BorderColor = Color.FromArgb(201, 196, 255);
        pnlRoot.BorderWidth = 1.5F;
        pnlRoot.Controls.Add(tlpSettings);
        pnlRoot.Controls.Add(btnCreate);
        pnlRoot.Controls.Add(pnlHeader);
        pnlRoot.Dock = DockStyle.Fill;
        pnlRoot.FillColor = Color.FromArgb(47, 46, 148);
        pnlRoot.Location = new Point(0, 0);
        pnlRoot.Margin = new Padding(4);
        pnlRoot.Name = "pnlRoot";
        pnlRoot.Padding = new Padding(23, 14, 23, 17);
        pnlRoot.Size = new Size(694, 564);
        pnlRoot.TabIndex = 0;
        // 
        // tlpSettings
        // 
        tlpSettings.BackColor = Color.Transparent;
        tlpSettings.ColumnCount = 2;
        tlpSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tlpSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        tlpSettings.Controls.Add(lblMaxPlayers, 0, 0);
        tlpSettings.Controls.Add(cboMaxPlayers, 1, 0);
        tlpSettings.Controls.Add(lblLanguage, 0, 1);
        tlpSettings.Controls.Add(cboLanguage, 1, 1);
        tlpSettings.Controls.Add(lblDrawTime, 0, 2);
        tlpSettings.Controls.Add(cboDrawTime, 1, 2);
        tlpSettings.Controls.Add(lblRounds, 0, 3);
        tlpSettings.Controls.Add(cboRounds, 1, 3);
        tlpSettings.Controls.Add(lblMode, 0, 4);
        tlpSettings.Controls.Add(cboMode, 1, 4);
        // lblWordCount removed
        // cboWordCount removed
        tlpSettings.Controls.Add(lblHints, 0, 5);
        tlpSettings.Controls.Add(cboHints, 1, 5);
        tlpSettings.Controls.Add(lblCustomWords, 0, 6);
        tlpSettings.Controls.Add(pnlCustomWords, 1, 6);
        tlpSettings.Dock = DockStyle.Fill;
        tlpSettings.Location = new Point(23, 60);
        tlpSettings.Margin = new Padding(4);
        tlpSettings.Name = "tlpSettings";
        tlpSettings.Padding = new Padding(0, 7, 0, 7);
        tlpSettings.RowCount = 7;
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSettings.Size = new Size(648, 429);
        tlpSettings.TabIndex = 1;
        // 
        // lblMaxPlayers
        // 
        lblMaxPlayers.BackColor = Color.Transparent;
        lblMaxPlayers.Dock = DockStyle.Fill;
        lblMaxPlayers.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblMaxPlayers.ForeColor = Color.White;
        lblMaxPlayers.Location = new Point(4, 7);
        lblMaxPlayers.Margin = new Padding(4, 0, 4, 0);
        lblMaxPlayers.Name = "lblMaxPlayers";
        lblMaxPlayers.Size = new Size(251, 41);
        lblMaxPlayers.TabIndex = 0;
        lblMaxPlayers.Text = "Số người chơi";
        lblMaxPlayers.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboMaxPlayers
        // 
        cboMaxPlayers.BackColor = Color.FromArgb(238, 235, 255);
        cboMaxPlayers.Dock = DockStyle.Fill;
        cboMaxPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMaxPlayers.FlatStyle = FlatStyle.Flat;
        cboMaxPlayers.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboMaxPlayers.ForeColor = Color.FromArgb(42, 42, 122);
        cboMaxPlayers.FormattingEnabled = true;
        cboMaxPlayers.Items.AddRange(new object[] { "3 người", "4 người", "5 người", "6 người", "7 người", "8 người", "9 người", "10 người", "11 người", "12 người", "14 người", "16 người" });
        cboMaxPlayers.Location = new Point(263, 12);
        cboMaxPlayers.Margin = new Padding(4, 5, 4, 5);
        cboMaxPlayers.Name = "cboMaxPlayers";
        cboMaxPlayers.Size = new Size(381, 28);
        cboMaxPlayers.TabIndex = 1;
        // 
        // lblLanguage
        // 
        lblLanguage.BackColor = Color.Transparent;
        lblLanguage.Dock = DockStyle.Fill;
        lblLanguage.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblLanguage.ForeColor = Color.White;
        lblLanguage.Location = new Point(4, 48);
        lblLanguage.Margin = new Padding(4, 0, 4, 0);
        lblLanguage.Name = "lblLanguage";
        lblLanguage.Size = new Size(251, 41);
        lblLanguage.TabIndex = 2;
        lblLanguage.Text = "Ngôn ngữ";
        lblLanguage.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboLanguage
        // 
        cboLanguage.BackColor = Color.FromArgb(238, 235, 255);
        cboLanguage.Dock = DockStyle.Fill;
        cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLanguage.FlatStyle = FlatStyle.Flat;
        cboLanguage.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboLanguage.ForeColor = Color.FromArgb(42, 42, 122);
        cboLanguage.FormattingEnabled = true;
        cboLanguage.Items.AddRange(new object[] { "Tiếng Việt", "English" });
        cboLanguage.Location = new Point(263, 53);
        cboLanguage.Margin = new Padding(4, 5, 4, 5);
        cboLanguage.Name = "cboLanguage";
        cboLanguage.Size = new Size(381, 28);
        cboLanguage.TabIndex = 3;
        // 
        // lblDrawTime
        // 
        lblDrawTime.BackColor = Color.Transparent;
        lblDrawTime.Dock = DockStyle.Fill;
        lblDrawTime.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblDrawTime.ForeColor = Color.White;
        lblDrawTime.Location = new Point(4, 89);
        lblDrawTime.Margin = new Padding(4, 0, 4, 0);
        lblDrawTime.Name = "lblDrawTime";
        lblDrawTime.Size = new Size(251, 41);
        lblDrawTime.TabIndex = 4;
        lblDrawTime.Text = "Thời gian vẽ";
        lblDrawTime.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboDrawTime
        // 
        cboDrawTime.BackColor = Color.FromArgb(238, 235, 255);
        cboDrawTime.Dock = DockStyle.Fill;
        cboDrawTime.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDrawTime.FlatStyle = FlatStyle.Flat;
        cboDrawTime.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboDrawTime.ForeColor = Color.FromArgb(42, 42, 122);
        cboDrawTime.FormattingEnabled = true;
        cboDrawTime.Items.AddRange(new object[] { "60 giây", "80 giây", "100 giây", "120 giây" });
        cboDrawTime.Location = new Point(263, 94);
        cboDrawTime.Margin = new Padding(4, 5, 4, 5);
        cboDrawTime.Name = "cboDrawTime";
        cboDrawTime.Size = new Size(381, 28);
        cboDrawTime.TabIndex = 5;
        // 
        // lblRounds
        // 
        lblRounds.BackColor = Color.Transparent;
        lblRounds.Dock = DockStyle.Fill;
        lblRounds.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblRounds.ForeColor = Color.White;
        lblRounds.Location = new Point(4, 130);
        lblRounds.Margin = new Padding(4, 0, 4, 0);
        lblRounds.Name = "lblRounds";
        lblRounds.Size = new Size(251, 41);
        lblRounds.TabIndex = 6;
        lblRounds.Text = "Số vòng";
        lblRounds.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboRounds
        // 
        cboRounds.BackColor = Color.FromArgb(238, 235, 255);
        cboRounds.Dock = DockStyle.Fill;
        cboRounds.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRounds.FlatStyle = FlatStyle.Flat;
        cboRounds.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboRounds.ForeColor = Color.FromArgb(42, 42, 122);
        cboRounds.FormattingEnabled = true;
        cboRounds.Items.AddRange(new object[] { "1 vòng", "2 vòng", "3 vòng", "4 vòng", "5 vòng", "6 vòng", "8 vòng", "10 vòng" });
        cboRounds.Location = new Point(263, 135);
        cboRounds.Margin = new Padding(4, 5, 4, 5);
        cboRounds.Name = "cboRounds";
        cboRounds.Size = new Size(381, 28);
        cboRounds.TabIndex = 7;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.Transparent;
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(4, 171);
        lblMode.Margin = new Padding(4, 0, 4, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(251, 41);
        lblMode.TabIndex = 8;
        lblMode.Text = "Chế độ chơi";
        lblMode.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboMode
        // 
        cboMode.BackColor = Color.FromArgb(238, 235, 255);
        cboMode.Dock = DockStyle.Fill;
        cboMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMode.FlatStyle = FlatStyle.Flat;
        cboMode.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboMode.ForeColor = Color.FromArgb(42, 42, 122);
        cboMode.FormattingEnabled = true;
        cboMode.Items.AddRange(new object[] { "Bình thường", "Nhanh" });
        cboMode.Location = new Point(263, 176);
        cboMode.Margin = new Padding(4, 5, 4, 5);
        cboMode.Name = "cboMode";
        cboMode.Size = new Size(381, 28);
        cboMode.TabIndex = 9;
        // 
        // lblWordCount
        // 
        lblWordCount.BackColor = Color.Transparent;
        lblWordCount.Dock = DockStyle.Fill;
        lblWordCount.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblWordCount.ForeColor = Color.White;
        lblWordCount.Location = new Point(4, 212);
        lblWordCount.Margin = new Padding(4, 0, 4, 0);
        lblWordCount.Name = "lblWordCount";
        lblWordCount.Size = new Size(251, 41);
        lblWordCount.TabIndex = 10;
        lblWordCount.Visible = false;
        lblWordCount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboWordCount
        // 
        cboWordCount.BackColor = Color.FromArgb(238, 235, 255);
        cboWordCount.Dock = DockStyle.Fill;
        cboWordCount.DropDownStyle = ComboBoxStyle.DropDownList;
        cboWordCount.FlatStyle = FlatStyle.Flat;
        cboWordCount.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboWordCount.ForeColor = Color.FromArgb(42, 42, 122);
        cboWordCount.FormattingEnabled = true;
        cboWordCount.Items.AddRange(new object[] { "2 từ", "3 từ", "4 từ" });
        cboWordCount.Location = new Point(263, 217);
        cboWordCount.Margin = new Padding(4, 5, 4, 5);
        cboWordCount.Name = "cboWordCount";
        cboWordCount.Size = new Size(381, 28);
        cboWordCount.TabIndex = 11;
        // 
        // lblHints
        // 
        lblHints.BackColor = Color.Transparent;
        lblHints.Dock = DockStyle.Fill;
        lblHints.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblHints.ForeColor = Color.White;
        lblHints.Location = new Point(4, 253);
        lblHints.Margin = new Padding(4, 0, 4, 0);
        lblHints.Name = "lblHints";
        lblHints.Size = new Size(251, 41);
        lblHints.TabIndex = 12;
        lblHints.Text = "Gợi ý";
        lblHints.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboHints
        // 
        cboHints.BackColor = Color.FromArgb(238, 235, 255);
        cboHints.Dock = DockStyle.Fill;
        cboHints.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHints.FlatStyle = FlatStyle.Flat;
        cboHints.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        cboHints.ForeColor = Color.FromArgb(42, 42, 122);
        cboHints.FormattingEnabled = true;
        cboHints.Items.AddRange(new object[] { "0 gợi ý", "1 gợi ý", "2 gợi ý", "3 gợi ý" });
        cboHints.Location = new Point(263, 258);
        cboHints.Margin = new Padding(4, 5, 4, 5);
        cboHints.Name = "cboHints";
        cboHints.Size = new Size(381, 28);
        cboHints.TabIndex = 13;
        // 
        // lblCustomWords
        // 
        lblCustomWords.BackColor = Color.Transparent;
        lblCustomWords.Dock = DockStyle.Fill;
        lblCustomWords.Font = new Font("Arial", 9.5F, FontStyle.Bold);
        lblCustomWords.ForeColor = Color.White;
        lblCustomWords.Location = new Point(4, 294);
        lblCustomWords.Margin = new Padding(4, 0, 4, 0);
        lblCustomWords.Name = "lblCustomWords";
        lblCustomWords.Padding = new Padding(0, 7, 0, 0);
        lblCustomWords.Size = new Size(251, 128);
        lblCustomWords.TabIndex = 14;
        lblCustomWords.Text = "Từ tùy chỉnh";
        // 
        // pnlCustomWords
        // 
        pnlCustomWords.BackColor = Color.Transparent;
        pnlCustomWords.Controls.Add(txtCustomWords);
        pnlCustomWords.Controls.Add(chkOnlyCustom);
        pnlCustomWords.Dock = DockStyle.Fill;
        pnlCustomWords.Location = new Point(263, 298);
        pnlCustomWords.Margin = new Padding(4);
        pnlCustomWords.Name = "pnlCustomWords";
        pnlCustomWords.Size = new Size(381, 120);
        pnlCustomWords.TabIndex = 15;
        // 
        // chkOnlyCustom
        // 
        chkOnlyCustom.AutoSize = true;
        chkOnlyCustom.BackColor = Color.Transparent;
        chkOnlyCustom.Dock = DockStyle.Bottom;
        chkOnlyCustom.Font = new Font("Arial", 9F);
        chkOnlyCustom.ForeColor = Color.White;
        chkOnlyCustom.Location = new Point(0, 93);
        chkOnlyCustom.Margin = new Padding(4);
        chkOnlyCustom.Name = "chkOnlyCustom";
        chkOnlyCustom.Padding = new Padding(3, 5, 0, 0);
        chkOnlyCustom.Size = new Size(381, 27);
        chkOnlyCustom.TabIndex = 1;
        chkOnlyCustom.Text = "Chỉ dùng từ tùy chỉnh";
        chkOnlyCustom.UseVisualStyleBackColor = false;
        // 
        // txtCustomWords
        // 
        txtCustomWords.BackColor = Color.Transparent;
        txtCustomWords.BorderColor = Color.FromArgb(201, 196, 255);
        txtCustomWords.CornerRadius = 12;
        txtCustomWords.Dock = DockStyle.Fill;
        txtCustomWords.FillColor = Color.FromArgb(238, 235, 255);
        txtCustomWords.Font = new Font("Arial", 9.5F);
        txtCustomWords.Location = new Point(0, 0);
        txtCustomWords.Margin = new Padding(4);
        txtCustomWords.MaxLength = 1000;
        txtCustomWords.Multiline = true;
        txtCustomWords.Name = "txtCustomWords";
        txtCustomWords.Padding = new Padding(15, 11, 15, 11);
        txtCustomWords.PlaceholderColor = Color.FromArgb(145, 143, 190);
        txtCustomWords.PlaceholderText = "Nhập từ, cách nhau bằng dấu phẩy…";
        txtCustomWords.Size = new Size(381, 120);
        txtCustomWords.TabIndex = 0;
        txtCustomWords.TextColor = Color.FromArgb(42, 42, 122);
        // 
        // btnCreate
        // 
        btnCreate.BackColor = Color.Transparent;
        btnCreate.BorderColor = Color.White;
        btnCreate.Cursor = Cursors.Hand;
        btnCreate.Dock = DockStyle.Bottom;
        btnCreate.FlatAppearance.BorderSize = 0;
        btnCreate.FlatStyle = FlatStyle.Flat;
        btnCreate.Font = new Font("Arial", 11F, FontStyle.Bold);
        btnCreate.ForeColor = Color.White;
        btnCreate.HoverColor = Color.FromArgb(242, 165, 244);
        btnCreate.IconType = ButtonIconType.Plus;
        btnCreate.Location = new Point(23, 489);
        btnCreate.Margin = new Padding(4);
        btnCreate.Name = "btnCreate";
        btnCreate.NormalColor = Color.FromArgb(232, 139, 235);
        btnCreate.PressedColor = Color.FromArgb(210, 110, 215);
        btnCreate.Size = new Size(648, 58);
        btnCreate.TabIndex = 2;
        btnCreate.Text = "TẠO PHÒNG";
        btnCreate.UseVisualStyleBackColor = false;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.Transparent;
        pnlHeader.Controls.Add(btnClose);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(23, 14);
        pnlHeader.Margin = new Padding(4);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(648, 46);
        pnlHeader.TabIndex = 0;
        // 
        // btnClose
        // 
        btnClose.BackColor = Color.Transparent;
        btnClose.BorderColor = Color.White;
        btnClose.BorderWidth = 0F;
        btnClose.CornerRadius = 14;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Dock = DockStyle.Right;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Arial", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.HoverColor = Color.FromArgb(75, 72, 184);
        btnClose.IconType = ButtonIconType.Close;
        btnClose.Location = new Point(602, 0);
        btnClose.Margin = new Padding(4);
        btnClose.Name = "btnClose";
        btnClose.NormalColor = Color.FromArgb(47, 46, 148);
        btnClose.PressedColor = Color.FromArgb(36, 35, 118);
        btnClose.Size = new Size(46, 46);
        btnClose.TabIndex = 1;
        btnClose.UseVisualStyleBackColor = false;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Arial", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(648, 46);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Cài đặt phòng";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // UcRoomSettings
        // 
        AutoScaleDimensions = new SizeF(9F, 18F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Transparent;
        Controls.Add(pnlRoot);
        Margin = new Padding(4);
        Name = "UcRoomSettings";
        Size = new Size(694, 564);
        pnlRoot.ResumeLayout(false);
        tlpSettings.ResumeLayout(false);
        pnlCustomWords.ResumeLayout(false);
        pnlCustomWords.PerformLayout();
        pnlHeader.ResumeLayout(false);
        ResumeLayout(false);
    }
}
