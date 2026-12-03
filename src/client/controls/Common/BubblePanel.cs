using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

public enum BubbleTailSide
{
    None,
    BottomLeft,
    BottomRight
}

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class BubblePanel : RoundedPanel
{
    private BubbleTailSide _tailSide = BubbleTailSide.BottomLeft;
    private int _tailSize = 18;

    public BubblePanel()
    {
        FillColor = Color.FromArgb(247, 168, 244);
        CornerRadius = 28;
        BorderColor = Color.White;
        BorderWidth = 2f;
    }

    [Category("DrawGuess"), DefaultValue(BubbleTailSide.BottomLeft)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BubbleTailSide TailSide
    {
        get => _tailSide;
        set { _tailSide = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(18)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int TailSize
    {
        get => _tailSize;
        set { _tailSize = Math.Max(0, value); Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int tailH = _tailSide == BubbleTailSide.None ? 0 : _tailSize;
        float pad = BorderWidth > 0 ? BorderWidth / 2f + 1f : 1f;
        var rect = new RectangleF(pad, pad, Math.Max(1, Width - pad * 2), Math.Max(1, Height - pad * 2 - tailH));

        using var path = CreateBubblePath(rect, CornerRadius, _tailSide, tailH);
        using (var fillBrush = new SolidBrush(FillColor))
        {
            e.Graphics.FillPath(fillBrush, path);
        }

        if (BorderWidth > 0)
        {
            using var pen = new Pen(BorderColor, BorderWidth);
            e.Graphics.DrawPath(pen, path);
        }
    }

    private static GraphicsPath CreateBubblePath(RectangleF rect, float radius, BubbleTailSide tailSide, int tailH)
    {
        if (tailSide == BubbleTailSide.None || tailH <= 0)
            return CreateRoundedPath(rect, radius);

        var path = new GraphicsPath();
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);

        if (tailSide == BubbleTailSide.BottomRight)
        {
            float tx = rect.Right - Math.Max(d / 2f + 20, 44);
            path.AddLine(tx + 14, rect.Bottom, tx + 22, rect.Bottom + tailH);
            path.AddLine(tx + 22, rect.Bottom + tailH, tx - 6, rect.Bottom);
        }
        else if (tailSide == BubbleTailSide.BottomLeft)
        {
            float tx = rect.X + Math.Max(d / 2f + 28, 52);
            path.AddLine(tx + 8, rect.Bottom, tx - 14, rect.Bottom + tailH);
            path.AddLine(tx - 14, rect.Bottom + tailH, tx - 10, rect.Bottom);
        }

        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
