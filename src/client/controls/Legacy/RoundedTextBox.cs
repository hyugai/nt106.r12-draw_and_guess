using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

/// <summary>
/// TextBox dạng viên thuốc bo góc GDI+, nền xanh tím, viền trắng,
/// sử dụng PlaceholderText gốc của .NET WinForms để chống crash và không đệ quy.
/// </summary>
public class RoundedTextBox : UserControl
{
    private readonly TextBox _innerTextBox;
    private Color _fillColor = ThemeColors.InputBg;
    private Color _borderColor = ThemeColors.InputBorder;
    private Color _borderFocusColor = ThemeColors.InputBorderFocus;
    private float _cornerRadius = ThemeColors.InputRadius;
    private float _borderWidth = 1.5f;
    private bool _isFocused;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PlaceholderText
    {
        get => _innerTextBox.PlaceholderText;
        set => _innerTextBox.PlaceholderText = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsPassword
    {
        get => _innerTextBox.UseSystemPasswordChar;
        set => _innerTextBox.UseSystemPasswordChar = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [AllowNull]
    public override string Text
    {
        get => _innerTextBox.Text;
        set => _innerTextBox.Text = value ?? string.Empty;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            _innerTextBox.BackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    public TextBox InnerTextBox => _innerTextBox;

    public RoundedTextBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.SupportsTransparentBackColor, true);

        BackColor = Color.Transparent;

        _innerTextBox = new TextBox
        {
            BorderStyle = BorderStyle.None,
            BackColor = _fillColor,
            ForeColor = ThemeColors.InputText,
            Font = ThemeColors.GetFont(10.5f, FontStyle.Bold),
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };

        _innerTextBox.GotFocus += (_, _) => { _isFocused = true; Invalidate(); };
        _innerTextBox.LostFocus += (_, _) => { _isFocused = false; Invalidate(); };
        _innerTextBox.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);

        Controls.Add(_innerTextBox);
        Size = new Size(280, 42);

        // Click vào vùng viền ngoài cũng focus vào ô nhập
        Click += (_, _) => _innerTextBox.Focus();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        _innerTextBox.Focus();
        base.OnGotFocus(e);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (_innerTextBox == null) return;
        int pad = (int)_cornerRadius + 6;
        _innerTextBox.Location = new Point(pad, (Height - _innerTextBox.Height) / 2);
        _innerTextBox.Width = Width - pad * 2;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        GraphicsHelper.SetHighQuality(g);

        var rect = new RectangleF(1, 1, Width - 3, Height - 3);
        using var path = GraphicsHelper.CreateRoundedRectPath(rect, _cornerRadius);

        // Nền ô nhập
        using var fillBrush = new SolidBrush(_fillColor);
        g.FillPath(fillBrush, path);

        // Viền trắng
        var bCol = _isFocused ? _borderFocusColor : _borderColor;
        using var pen = new Pen(bCol, _borderWidth);
        g.DrawPath(pen, path);
    }

    public string GetActualText() => _innerTextBox.Text;

    public void ClearText()
    {
        _innerTextBox.Text = "";
        Invalidate();
    }
}
