using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Draw___Guess.Controls;

namespace Draw___Guess.GiaoDien;

/// <summary>
/// Dialog cài đặt phòng – popup đè lên màn hình chính.
/// Chứa: Số người chơi, Ngôn ngữ, Thời gian, Số vòng, Chế độ chơi, Gợi ý, Tự do vẽ.
/// </summary>
public partial class RoomSettingsDialog : Form
{
    // ── Kết quả ──
    public int MaxPlayers => int.TryParse(_cboMaxPlayers.SelectedItem?.ToString(), out int v) ? v : 8;
    public string Language => _cboLanguage.SelectedItem?.ToString() ?? "Tiếng Việt";
    public int TimeLimitSec => int.TryParse(_cboTimeLimit.SelectedItem?.ToString()?.Replace("s", ""), out int v) ? v : 60;
    public int Rounds => int.TryParse(_cboRounds.SelectedItem?.ToString(), out int v) ? v : 3;
    public string GameMode => _cboGameMode.SelectedItem?.ToString() ?? "Bình thường";
    public int HintCount => int.TryParse(_cboHints.SelectedItem?.ToString(), out int v) ? v : 2;
    public bool FreeDrawing => _chkFreeDrawing.Checked;

    public RoomSettingsDialog()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        _btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        _btnCreate.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };
        Resize += (_, _) => CenterPanel();
        CenterPanel();
    }

    private void CenterPanel()
    {
        if (_panel == null) return;
        _panel.Location = new Point(
            (ClientSize.Width - _panel.Width) / 2,
            (ClientSize.Height - _panel.Height) / 2
        );
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // Nền mờ overlay
        using var overlayBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
        e.Graphics.FillRectangle(overlayBrush, ClientRectangle);
        base.OnPaint(e);
    }
}
