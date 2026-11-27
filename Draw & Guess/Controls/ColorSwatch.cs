using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[DesignerCategory("Code")]
[ToolboxItem(true)]
[DefaultEvent("Click")]
public class ColorSwatch : Control
{
    private Color _swatchColor = Color.Black;
    private bool _selected;

    public ColorSwatch()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Size = new Size(22, 22);
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SwatchColor
    {
        get => _swatchColor;
        set { _swatchColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int margin = _selected ? 3 : 2;
        var circle = new Rectangle(margin, margin, Width - margin * 2 - 1, Height - margin * 2 - 1);

        using (var brush = new SolidBrush(_swatchColor))
            e.Graphics.FillEllipse(brush, circle);

        if (_selected)
        {
            using var outerPen = new Pen(Color.FromArgb(47, 46, 148), 2.2f);
            e.Graphics.DrawEllipse(outerPen, 1, 1, Width - 3, Height - 3);
        }
        else
        {
            using var borderPen = new Pen(Color.FromArgb(180, 180, 200), 1f);
            e.Graphics.DrawEllipse(borderPen, circle);
        }
    }
}
