using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

/// <summary>
/// Checkbox tùy chỉnh GDI+ – bo góc, style phù hợp theme hồng.
/// </summary>
public class RoundedCheckBox : Control
{
    private bool _checked;
    private Color _checkColor = ThemeColors.ButtonPrimary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Checked
    {
        get => _checked;
        set { _checked = value; Invalidate(); CheckedChanged?.Invoke(this, EventArgs.Empty); }
    }

    public event EventHandler? CheckedChanged;

    public RoundedCheckBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(150, 24);
        Cursor = Cursors.Hand;
    }

    protected override void OnClick(EventArgs e)
    {
        Checked = !Checked;
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        GraphicsHelper.SetHighQuality(g);

        int boxSize = 18;
        int boxY = (Height - boxSize) / 2;

        var boxRect = new RectangleF(1, boxY, boxSize, boxSize);
        using var boxPath = GraphicsHelper.CreateRoundedRectPath(boxRect, 4);
        using var boxBrush = new SolidBrush(_checked ? _checkColor : Color.White);
        g.FillPath(boxBrush, boxPath);
        using var borderPen = new Pen(ThemeColors.TextBoxBorder, 1.5f);
        g.DrawPath(borderPen, boxPath);

        if (_checked)
        {
            using var checkPen = new Pen(Color.White, 2.5f) { LineJoin = LineJoin.Round };
            g.DrawLine(checkPen, 5, boxY + 9, 8, boxY + 13);
            g.DrawLine(checkPen, 8, boxY + 13, 15, boxY + 5);
        }

        using var font = ThemeColors.GetFont(10f);
        using var textBrush = new SolidBrush(ThemeColors.TextDark);
        float textX = boxSize + 6;
        g.DrawString(Text, font, textBrush,
            new RectangleF(textX, 0, Width - textX, Height),
            new StringFormat { LineAlignment = StringAlignment.Center });
    }
}
