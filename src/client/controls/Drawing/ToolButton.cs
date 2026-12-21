using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

public enum DrawTool
{
    Pen,
    Line,
    Ellipse,
    Rect,
    Fill,
    Eraser,
    Undo,
    Redo,
    Clear
}

[DesignerCategory("Code")]
[ToolboxItem(true)]
[DefaultEvent("Click")]
public class ToolButton : Control
{
    private DrawTool _tool = DrawTool.Pen;
    private bool _selected;
    private bool _hovered;

    public ToolButton()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
        ForeColor = Color.FromArgb(47, 46, 148);
        Cursor = Cursors.Hand;
        Size = new Size(30, 30);
    }

    [Category("DrawGuess"), DefaultValue(DrawTool.Pen)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DrawTool Tool
    {
        get => _tool;
        set { _tool = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (Enabled && (_selected || _hovered))
        {
            Color bg = _selected ? Color.FromArgb(232, 139, 235) : Color.FromArgb(238, 235, 255);
            using var path = new GraphicsPath();
            var r = new RectangleF(1, 1, Width - 3, Height - 3);
            float d = 12f;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            using var br = new SolidBrush(bg);
            g.FillPath(br, path);
        }

        Color fg = !Enabled
            ? Color.FromArgb(145, 143, 190)
            : (_selected ? Color.White : ForeColor);
        using var pen = new Pen(fg, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        int cx = Width / 2;
        int cy = Height / 2;

        switch (_tool)
        {
            case DrawTool.Pen:
                g.DrawLine(pen, cx - 5, cy + 5, cx + 4, cy - 4);
                g.DrawLine(pen, cx + 4, cy - 4, cx + 6, cy - 2);
                g.DrawLine(pen, cx - 6, cy + 6, cx - 3, cy + 5);
                break;
            case DrawTool.Line:
                g.DrawLine(pen, cx - 6, cy + 6, cx + 6, cy - 6);
                break;
            case DrawTool.Ellipse:
                g.DrawEllipse(pen, cx - 7, cy - 7, 14, 14);
                break;
            case DrawTool.Rect:
                g.DrawRectangle(pen, cx - 6, cy - 6, 12, 12);
                break;
            case DrawTool.Fill:
                g.DrawEllipse(pen, cx - 7, cy - 6, 14, 12);
                using (var br = new SolidBrush(fg))
                {
                    g.FillEllipse(br, cx - 4, cy - 2, 3, 3);
                    g.FillEllipse(br, cx + 1, cy - 3, 3, 3);
                    g.FillEllipse(br, cx, cy + 1, 3, 3);
                }
                break;
            case DrawTool.Eraser:
                {
                    PointF[] body =
                    [
                        new(cx - 2, cy - 6),
                        new(cx + 6, cy + 1),
                        new(cx + 1, cy + 6),
                        new(cx - 7, cy - 1)
                    ];
                    g.DrawPolygon(pen, body);
                    g.DrawLine(pen, cx - 4.5f, cy - 3.5f, cx + 3.5f, cy + 3.5f);
                    g.DrawLine(pen, cx - 6, cy + 6, cx + 6, cy + 6);
                }
                break;
            case DrawTool.Undo:
                // Mũi tên cong quay lại bên trái (Undo)
                g.DrawArc(pen, cx - 5, cy - 3, 11, 10, 210, 210);
                g.DrawLine(pen, cx - 6, cy - 1, cx - 6, cy - 6);
                g.DrawLine(pen, cx - 6, cy - 1, cx - 1, cy - 1);
                break;
            case DrawTool.Redo:
                // Mũi tên cong tiến lại bên phải (Redo)
                g.DrawArc(pen, cx - 6, cy - 3, 11, 10, 120, 210);
                g.DrawLine(pen, cx + 6, cy - 1, cx + 6, cy - 6);
                g.DrawLine(pen, cx + 6, cy - 1, cx + 1, cy - 1);
                break;
            case DrawTool.Clear:
                g.DrawLine(pen, cx - 6, cy - 5, cx + 6, cy - 5);
                g.DrawLine(pen, cx - 2, cy - 7, cx + 2, cy - 7);
                g.DrawRectangle(pen, cx - 5, cy - 5, 10, 11);
                g.DrawLine(pen, cx - 2, cy - 2, cx - 2, cy + 3);
                g.DrawLine(pen, cx + 2, cy - 2, cx + 2, cy + 3);
                break;
        }
    }
}
