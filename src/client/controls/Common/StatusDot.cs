using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class StatusDot : Control
{
    private bool _isOnline = true;
    private string _statusText = "ONLINE";

    public StatusDot()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
        ForeColor = Color.FromArgb(42, 42, 122);
        Font = Draw___Guess.Theme.FontLoader.GetFont(8.5f, FontStyle.Bold);
        Size = new Size(92, 22);
    }

    [Category("DrawGuess"), DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsOnline
    {
        get => _isOnline;
        set
        {
            _isOnline = value;
            _statusText = value ? "ONLINE" : "OFFLINE";
            Invalidate();
        }
    }

    [Category("DrawGuess"), DefaultValue("ONLINE")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Color dotColor = _isOnline ? Color.FromArgb(34, 197, 94) : Color.FromArgb(239, 68, 68);
        int dotSize = 11;
        int y = (Height - dotSize) / 2;

        using (var brush = new SolidBrush(dotColor))
            e.Graphics.FillEllipse(brush, 2, y, dotSize, dotSize);

        var textRect = new Rectangle(dotSize + 7, 0, Width - dotSize - 8, Height);
        TextRenderer.DrawText(e.Graphics, _statusText, Font, textRect, ForeColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }
}
