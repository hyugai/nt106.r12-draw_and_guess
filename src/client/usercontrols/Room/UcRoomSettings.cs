using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Draw___Guess.Controls;
using Draw___Guess.Services;

namespace Draw___Guess.Room;

[ToolboxItem(true)]
public partial class UcRoomSettings : UserControl
{
    public const int MinPlayersToStart = 3;
    private static readonly Font DropBoxFont = Draw___Guess.Theme.FontLoader.GetFont(9.5F, FontStyle.Bold);

    private bool _isHost = true;
    private bool _isRoomCreated;
    private int _playerCount = 1;

    public UcRoomSettings()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        EnableDoubleBuffer(tlpSettings);
        EnableDoubleBuffer(pnlCustomWords);

        ConfigureDropBox(cboMaxPlayers, 5); // 8 người
        ConfigureDropBox(cboLanguage, 0);   // Tiếng Việt
        ConfigureDropBox(cboDrawTime, 1);   // 80 giây
        ConfigureDropBox(cboRounds, 2);     // 3 vòng
        ConfigureDropBox(cboMode, 0);       // Bình thường
        ConfigureDropBox(cboHints, 2);      // 2 gợi ý

        btnClose.Click += (s, e) => CloseClicked?.Invoke();
        btnCreate.Click += BtnCreate_Click;
    }

    private static void EnableDoubleBuffer(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(control, true);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: vẽ đồng bộ toàn bộ control con cùng lúc
            }
            return cp;
        }
    }

    private void ConfigureDropBox(ComboBox cbo, int defaultIndex)
    {
        cbo.DropDownStyle = ComboBoxStyle.DropDownList;
        cbo.FlatStyle = FlatStyle.Flat;
        cbo.Font = DropBoxFont;
        cbo.BackColor = Color.FromArgb(238, 235, 255);
        cbo.ForeColor = Color.FromArgb(42, 42, 122);
        cbo.DrawMode = DrawMode.OwnerDrawFixed;
        cbo.ItemHeight = 24;
        cbo.DrawItem += DropBox_DrawItem;
        cbo.DropDownClosed += DropBox_Repaint;
        cbo.SelectedIndexChanged += DropBox_Repaint;

        if (cbo.SelectedIndex < 0 && defaultIndex >= 0 && defaultIndex < cbo.Items.Count)
        {
            cbo.SelectedIndex = defaultIndex;
        }
    }

    private static void DropBox_Repaint(object? sender, EventArgs e)
    {
        if (sender is Control control && !control.IsDisposed)
        {
            control.Invalidate();
        }
    }

    private static void DropBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox cbo) return;

        bool isEditBox = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
        bool isSelected = !isEditBox && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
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
            ApplyHostState(value);
            UpdateActionButtonState();
        }
    }

    private void ApplyHostState(bool isHost)
    {
        _isHost = isHost;
        cboMaxPlayers.Enabled = isHost;
        cboLanguage.Enabled = isHost;
        cboDrawTime.Enabled = isHost;
        cboRounds.Enabled = isHost;
        cboMode.Enabled = isHost;
        cboHints.Enabled = isHost;
        txtCustomWords.Enabled = isHost;
        chkOnlyCustom.Enabled = isHost;
        btnCreate.Visible = isHost;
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

    [Category("DrawGuess"), DefaultValue(2)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int HintsCount
    {
        get => WordHintGenerator.ClampHintLevel(ParseLeadingInt(cboHints.SelectedItem?.ToString(), 2));
        set
        {
            int clamped = WordHintGenerator.ClampHintLevel(value);
            if (clamped >= 0 && clamped < cboHints.Items.Count)
            {
                cboHints.SelectedIndex = clamped;
            }
        }
    }

    [Category("DrawGuess"), DefaultValue(8)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int MaxPlayers
    {
        get => Math.Max(MinPlayersToStart, ParseLeadingInt(cboMaxPlayers.SelectedItem?.ToString() ?? cboMaxPlayers.Text, 8));
        set => SelectByLeadingInt(cboMaxPlayers, Math.Max(MinPlayersToStart, value));
    }

    public event Action<RoomSettings>? CreateClicked;
    public event Action<RoomSettings>? StartClicked;
    public event Action? CloseClicked;

    public void LoadSettings(RoomSettings? settings)
    {
        LoadSettings(settings, _playerCount, _isHost, _isRoomCreated);
    }

    public void LoadSettings(RoomSettings? settings, int playerCount, bool isHost, bool isRoomCreated)
    {
        settings ??= new RoomSettings();
        SuspendLayout();
        pnlRoot.SuspendLayout();
        tlpSettings.SuspendLayout();
        pnlCustomWords.SuspendLayout();
        try
        {
            if (ActiveControl != null && ActiveControl != btnClose)
            {
                ActiveControl = btnClose;
            }

            _playerCount = Math.Max(0, playerCount);
            _isRoomCreated = isRoomCreated;
            ApplyHostState(isHost);

            MaxPlayers = settings.MaxPlayers;
            SelectByExactText(cboLanguage, settings.Language);
            SelectByLeadingInt(cboDrawTime, settings.DrawTimeSeconds);
            SelectByLeadingInt(cboRounds, Math.Max(1, settings.Rounds));
            SelectByExactText(cboMode, settings.GameMode);
            HintsCount = settings.HintsCount;
            txtCustomWords.Text = settings.CustomWords ?? string.Empty;
            chkOnlyCustom.Checked = settings.OnlyCustomWords;
            UpdateActionButtonState();
        }
        finally
        {
            pnlCustomWords.ResumeLayout(true);
            tlpSettings.ResumeLayout(true);
            pnlRoot.ResumeLayout(true);
            ResumeLayout(true);
        }
    }

    public RoomSettings GetSettings()
    {
        return new RoomSettings
        {
            MaxPlayers = MaxPlayers,
            Language = cboLanguage.SelectedItem?.ToString() ?? "Tiếng Việt",
            DrawTimeSeconds = ParseLeadingInt(cboDrawTime.SelectedItem?.ToString(), 80),
            Rounds = Math.Max(1, ParseLeadingInt(cboRounds.SelectedItem?.ToString() ?? cboRounds.Text, 3)),
            GameMode = cboMode.SelectedItem?.ToString() ?? "Bình thường",
            WordCount = 3,
            HintsCount = HintsCount,
            CustomWords = txtCustomWords.ActualText.Trim(),
            OnlyCustomWords = chkOnlyCustom.Checked
        };
    }

    private static void SelectByLeadingInt(ComboBox cbo, int targetValue)
    {
        int bestIndex = -1;
        int bestDiff = int.MaxValue;
        for (int i = 0; i < cbo.Items.Count; i++)
        {
            int itemVal = ParseLeadingInt(cbo.Items[i]?.ToString(), int.MinValue);
            if (itemVal == targetValue)
            {
                cbo.SelectedIndex = i;
                return;
            }
            if (itemVal != int.MinValue)
            {
                int diff = Math.Abs(itemVal - targetValue);
                if (diff < bestDiff)
                {
                    bestDiff = diff;
                    bestIndex = i;
                }
            }
        }
        if (bestIndex >= 0)
        {
            cbo.SelectedIndex = bestIndex;
        }
    }

    private static void SelectByExactText(ComboBox cbo, string? target)
    {
        if (!string.IsNullOrWhiteSpace(target))
        {
            string trimmed = target.Trim();
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                if (string.Equals(cbo.Items[i]?.ToString(), trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    cbo.SelectedIndex = i;
                    return;
                }
            }
        }
        if (cbo.Items.Count > 0)
        {
            cbo.SelectedIndex = 0;
        }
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
