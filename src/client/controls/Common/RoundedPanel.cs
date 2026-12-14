using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class RoundedPanel : Panel
{
    private int _cornerRadius = 24;
    private Color _fillColor = Color.FromArgb(238, 235, 255);
    private Color _borderColor = Color.FromArgb(201, 196, 255);
    private float _borderWidth = 0f;
    private bool _drawShadow;

    public RoundedPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    [Category("DrawGuess"), DefaultValue(24)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get => _fillColor;
        set { _fillColor = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(0f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get => _borderWidth;
        set { _borderWidth = Math.Max(0f, value); Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool DrawShadow
    {
        get => _drawShadow;
        set { _drawShadow = value; Invalidate(); }
    }

    protected static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        float pad = _borderWidth > 0 ? _borderWidth / 2f + 1f : 1f;
        var rect = new RectangleF(pad, pad, Math.Max(1, Width - pad * 2 - (_drawShadow ? 4 : 0)), Math.Max(1, Height - pad * 2 - (_drawShadow ? 4 : 0)));

        if (_drawShadow)
        {
            var shadowRect = new RectangleF(rect.X + 3, rect.Y + 4, rect.Width, rect.Height);
            using var shadowPath = CreateRoundedPath(shadowRect, _cornerRadius);
            using var shadowBrush = new SolidBrush(Color.FromArgb(45, 0, 0, 0));
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        using var path = CreateRoundedPath(rect, _cornerRadius);
        using (var fillBrush = new SolidBrush(_fillColor))
        {
            e.Graphics.FillPath(fillBrush, path);
        }

        if (_borderWidth > 0)
        {
            using var pen = new Pen(_borderColor, _borderWidth);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
