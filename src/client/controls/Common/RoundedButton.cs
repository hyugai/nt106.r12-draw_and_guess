using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

public enum ButtonIconType
{
    None,
    Users,
    Plus,
    Play,
    Leave,
    Close
}

public sealed class FlatButtonAppearanceStub
{
    public int BorderSize { get; set; }
    public Color BorderColor { get; set; }
    public Color MouseDownBackColor { get; set; }
    public Color MouseOverBackColor { get; set; }
}

[DesignerCategory("Code")]
[ToolboxItem(true)]
[DefaultEvent("Click")]
public class RoundedButton : Control, IButtonControl
{
    private int _cornerRadius = 14;
    private Color _normalColor = Color.FromArgb(47, 46, 148);
    private Color _hoverColor = Color.FromArgb(75, 72, 184);
    private Color _pressedColor = Color.FromArgb(36, 35, 118);
    private Color _borderColor = Color.White;
    private float _borderWidth = 1.5f;
    private ButtonIconType _iconType = ButtonIconType.None;
    private bool _isHovered;
    private bool _isPressed;
    private bool _isDefault;

    public RoundedButton()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        SetStyle(ControlStyles.StandardDoubleClick, false);
        AccessibleRole = AccessibleRole.PushButton;
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Cursor = Cursors.Hand;
        Font = Draw___Guess.Theme.FontLoader.GetFont(10f, FontStyle.Bold);
        Size = new Size(140, 40);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public FlatStyle FlatStyle { get; set; } = FlatStyle.Flat;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool UseVisualStyleBackColor { get; set; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public FlatButtonAppearanceStub FlatAppearance { get; } = new();

    [Category("Behavior"), DefaultValue(DialogResult.None)]
    public DialogResult DialogResult { get; set; } = DialogResult.None;

    public void NotifyDefault(bool value)
    {
        if (_isDefault != value)
        {
            _isDefault = value;
            Invalidate();
        }
    }

    public void PerformClick()
    {
        if (CanSelect)
            OnClick(EventArgs.Empty);
    }

    [Category("DrawGuess"), DefaultValue(14)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color NormalColor
    {
        get => _normalColor;
        set { _normalColor = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverColor
    {
        get => _hoverColor;
        set { _hoverColor = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PressedColor
    {
        get => _pressedColor;
        set { _pressedColor = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(1.5f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get => _borderWidth;
        set { _borderWidth = Math.Max(0f, value); Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(ButtonIconType.None)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public ButtonIconType IconType
    {
        get => _iconType;
        set { _iconType = value; Invalidate(); }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            _isHovered = false;
            _isPressed = false;
        }
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        _isPressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _isPressed = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _isPressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Enter)
        {
            _isPressed = true;
            Invalidate();
        }
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Enter)
        {
            _isPressed = false;
            Invalidate();
            if (e.KeyCode == Keys.Space)
                PerformClick();
        }
        base.OnKeyUp(e);
    }

    protected override void OnClick(EventArgs e)
    {
        var form = FindForm();
        if (form != null && DialogResult != DialogResult.None)
            form.DialogResult = DialogResult;
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color bg = !Enabled
            ? Color.FromArgb(140, _normalColor)
            : _isPressed ? _pressedColor : _isHovered ? _hoverColor : _normalColor;

        float pad = _borderWidth > 0 ? _borderWidth / 2f + 1f : 1f;
        var rect = new RectangleF(pad, pad, Math.Max(1, Width - pad * 2), Math.Max(1, Height - pad * 2));

        using var path = CreatePath(rect, _cornerRadius);
        using (var brush = new SolidBrush(bg))
            g.FillPath(brush, path);

        if (_borderWidth > 0)
        {
            using var pen = new Pen(_borderColor, _borderWidth);
            g.DrawPath(pen, path);
        }

        Color fg = Enabled ? ForeColor : Color.FromArgb(200, ForeColor);
        Rectangle textRect = ClientRectangle;
        if (_iconType != ButtonIconType.None)
        {
            int iconSize = Math.Min(18, Height - 12);
            int iconX = string.IsNullOrEmpty(Text) ? (Width - iconSize) / 2 : 14;
            int iconY = (Height - iconSize) / 2;
            DrawIcon(g, _iconType, new Rectangle(iconX, iconY, iconSize, iconSize), fg);
            if (!string.IsNullOrEmpty(Text))
                textRect = new Rectangle(iconX + iconSize + 4, 0, Width - (iconX + iconSize + 10), Height);
        }

        if (!string.IsNullOrEmpty(Text))
        {
            TextRenderer.DrawText(g, Text, Font, textRect, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    private static void DrawIcon(Graphics g, ButtonIconType type, Rectangle r, Color color)
    {
        using var pen = new Pen(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        switch (type)
        {
            case ButtonIconType.Plus:
                g.DrawEllipse(pen, r);
                int cx = r.X + r.Width / 2;
                int cy = r.Y + r.Height / 2;
                g.DrawLine(pen, cx - 4, cy, cx + 4, cy);
                g.DrawLine(pen, cx, cy - 4, cx, cy + 4);
                break;
            case ButtonIconType.Users:
                g.DrawEllipse(pen, r.X + 2, r.Y + 2, 7, 7);
                g.DrawArc(pen, r.X, r.Y + 10, 11, 7, 180, 180);
                g.DrawEllipse(pen, r.X + 9, r.Y + 3, 6, 6);
                g.DrawArc(pen, r.X + 8, r.Y + 10, 9, 6, 180, 180);
                break;
            case ButtonIconType.Play:
                using (var br = new SolidBrush(color))
                {
                    g.FillPolygon(br, [
                        new Point(r.X + 4, r.Y + 2),
                        new Point(r.Right - 2, r.Y + r.Height / 2),
                        new Point(r.X + 4, r.Bottom - 2)
                    ]);
                }
                break;
            case ButtonIconType.Leave:
                g.DrawRectangle(pen, r.X + 1, r.Y + 2, r.Width / 2, r.Height - 4);
                g.DrawLine(pen, r.X + 7, r.Y + r.Height / 2, r.Right - 1, r.Y + r.Height / 2);
                g.DrawLine(pen, r.Right - 5, r.Y + r.Height / 2 - 4, r.Right - 1, r.Y + r.Height / 2);
                g.DrawLine(pen, r.Right - 5, r.Y + r.Height / 2 + 4, r.Right - 1, r.Y + r.Height / 2);
                break;
            case ButtonIconType.Close:
                g.DrawLine(pen, r.X + 3, r.Y + 3, r.Right - 3, r.Bottom - 3);
                g.DrawLine(pen, r.Right - 3, r.Y + 3, r.X + 3, r.Bottom - 3);
                break;
        }
    }

    private static GraphicsPath CreatePath(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0.5f) { path.AddRectangle(rect); return path; }
        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
