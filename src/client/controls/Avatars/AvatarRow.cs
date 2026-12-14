using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class AvatarRow : Control
{
    private int _crownIndex = 5;
    private int _avatarSize = 36;
    private int _spacing = 8;
    private Color _borderColor = Color.White;

    public AvatarRow()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Size = new Size(36 * 8 + 8 * 7 + 8, 52);
    }

    [Category("DrawGuess"), DefaultValue(5)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CrownIndex
    {
        get => _crownIndex;
        set { _crownIndex = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(36)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int AvatarSize
    {
        get => _avatarSize;
        set { _avatarSize = Math.Max(16, value); Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(8)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Spacing
    {
        get => _spacing;
        set { _spacing = Math.Max(0, value); Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        const int count = 8;
        float totalW = count * _avatarSize + (count - 1) * _spacing;
        float startX = (Width - totalW) / 2f;
        float crownSpace = _avatarSize * 0.25f;
        float y = crownSpace + Math.Max(0f, (Height - crownSpace - _avatarSize) / 2f);

        for (int i = 0; i < count; i++)
        {
            float x = startX + i * (_avatarSize + _spacing);
            var rect = new RectangleF(x, y, _avatarSize, _avatarSize);
            AvatarBox.DrawAvatar(g, rect, i, i == _crownIndex, _borderColor, 2f);
        }
    }
}
