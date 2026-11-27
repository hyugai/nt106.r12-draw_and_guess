using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

[ToolboxItem(true)]
public partial class UcRoomSettings : UserControl
{
    public const int MinPlayersToStart = 3;

    private bool _isHost = true;
    private bool _isRoomCreated;
    private int _playerCount = 1;

    public UcRoomSettings()
    {
        InitializeComponent();
        DoubleBuffered = true;

        ConfigureDropBox(cboMaxPlayers, 5); // 8 người
        ConfigureDropBox(cboLanguage, 0);   // Tiếng Việt
        ConfigureDropBox(cboDrawTime, 1);   // 80 giây
        ConfigureDropBox(cboRounds, 1);     // 3 vòng
        ConfigureDropBox(cboMode, 0);       // Bình thường
        ConfigureDropBox(cboWordCount, 1);  // 3 từ
        ConfigureDropBox(cboHints, 2);      // 2 gợi ý

        btnClose.Click += (s, e) => CloseClicked?.Invoke();
        btnCreate.Click += BtnCreate_Click;
    }

    private void ConfigureDropBox(ComboBox cbo, int defaultIndex)
    {
        cbo.DropDownStyle = ComboBoxStyle.DropDownList;
        cbo.FlatStyle = FlatStyle.Flat;
        cbo.DrawMode = DrawMode.OwnerDrawFixed;
        cbo.ItemHeight = 24;
        cbo.Font = new Font("Arial", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        cbo.BackColor = Color.FromArgb(238, 235, 255);
        cbo.ForeColor = Color.FromArgb(42, 42, 122);
        cbo.DrawItem += DropBox_DrawItem;

        if (cbo.SelectedIndex < 0 && defaultIndex >= 0 && defaultIndex < cbo.Items.Count)
        {
            cbo.SelectedIndex = defaultIndex;
        }
    }

    private static void DropBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox cbo) return;

        bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        bool isDisabled = !cbo.Enabled;

        Color bgColor = isSelected
            ? Color.FromArgb(209, 201, 255)
            : Color.FromArgb(238, 235, 255);

        Color textColor = isDisabled
            ? Color.FromArgb(145, 143, 190)
            : Color.FromArgb(42, 42, 122);

        using var bgBrush = new SolidBrush(bgColor);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        if (e.Index >= 0 && e.Index < cbo.Items.Count)
        {
            string text = cbo.GetItemText(cbo.Items[e.Index]) ?? string.Empty;
            var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 12), e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cbo.Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.ComboBoxEdit) != DrawItemState.ComboBoxEdit)
        {
            e.DrawFocusRectangle();
        }
    }

    [Category("DrawGuess"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsHost
    {
        get => _isHost;
        set
        {
            _isHost = value;
            cboMaxPlayers.Enabled = value;
            cboLanguage.Enabled = value;
            cboDrawTime.Enabled = value;
            cboRounds.Enabled = value;
            cboMode.Enabled = value;
            cboWordCount.Enabled = value;
            cboHints.Enabled = value;
            txtCustomWords.Enabled = value;
            chkOnlyCustom.Enabled = value;
            btnCreate.Visible = value;
            UpdateActionButtonState();
        }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsRoomCreated
    {
        get => _isRoomCreated;
        set
        {
            _isRoomCreated = value;
            UpdateActionButtonState();
        }
    }

    public void UpdatePlayerCount(int count)
    {
        _playerCount = Math.Max(0, count);
        UpdateActionButtonState();
    }

    private void UpdateActionButtonState()
    {
        if (!_isRoomCreated)
        {
            btnCreate.Text = "TẠO PHÒNG";
            btnCreate.IconType = ButtonIconType.Plus;
            btnCreate.Enabled = _isHost;
            return;
        }

        btnCreate.IconType = ButtonIconType.Play;
        if (_playerCount < MinPlayersToStart)
        {
            btnCreate.Text = $"CHỜ THÊM NGƯỜI ({_playerCount}/{MinPlayersToStart})";
            btnCreate.Enabled = false;
        }
        else
        {
            btnCreate.Text = "BẮT ĐẦU";
            btnCreate.Enabled = _isHost;
        }
    }

    public event Action<RoomSettings>? CreateClicked;
    public event Action<RoomSettings>? StartClicked;
    public event Action? CloseClicked;

    public RoomSettings GetSettings()
    {
        return new RoomSettings
        {
            MaxPlayers = ParseLeadingInt(cboMaxPlayers.SelectedItem?.ToString(), 8),
            Language = cboLanguage.SelectedItem?.ToString() ?? "Tiếng Việt",
            DrawTimeSeconds = ParseLeadingInt(cboDrawTime.SelectedItem?.ToString(), 80),
            Rounds = ParseLeadingInt(cboRounds.SelectedItem?.ToString(), 3),
            GameMode = cboMode.SelectedItem?.ToString() ?? "Bình thường",
            WordCount = ParseLeadingInt(cboWordCount.SelectedItem?.ToString(), 3),
            HintsCount = ParseLeadingInt(cboHints.SelectedItem?.ToString(), 2),
            CustomWords = txtCustomWords.ActualText.Trim(),
            OnlyCustomWords = chkOnlyCustom.Checked
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            CloseClicked?.Invoke();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        var settings = GetSettings();
        if (!_isRoomCreated)
        {
            IsRoomCreated = true;
            CreateClicked?.Invoke(settings);
        }
        else
        {
            if (_playerCount < MinPlayersToStart)
            {
                MessageBox.Show(
                    $"Cần tối thiểu {MinPlayersToStart} người chơi để bắt đầu.",
                    "Chưa đủ người chơi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            StartClicked?.Invoke(settings);
        }
    }

    private static int ParseLeadingInt(string? text, int fallback)
    {
        if (string.IsNullOrWhiteSpace(text)) return fallback;
        int space = text.IndexOf(' ');
        string token = space > 0 ? text.Substring(0, space) : text;
        return int.TryParse(token, out int val) ? val : fallback;
    }
}
