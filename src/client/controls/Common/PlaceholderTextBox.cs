using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[ToolboxItem(true)]
[DefaultEvent("TextChanged")]
public partial class PlaceholderTextBox : UserControl
{
    private string _placeholderText = string.Empty;
    private bool _isPassword;
    private int _cornerRadius = 14;
    private Color _fillColor = Color.FromArgb(238, 235, 255);
    private Color _borderColor = Color.FromArgb(201, 196, 255);
    private Color _textColor = Color.FromArgb(42, 42, 122);
    private Color _placeholderColor = Color.FromArgb(145, 143, 190);
    private bool _autoUpperCase;
    private bool _showingPlaceholder;
    private bool _suppressTextChanged;
    private bool _isFocused;

    public PlaceholderTextBox()
    {
        InitializeComponent();
        Draw___Guess.Theme.FontLoader.ApplyFont(this);
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.IBeam;

        _textBox.Enter += TextBox_Enter;
        _textBox.Leave += TextBox_Leave;
        _textBox.TextChanged += TextBox_TextChanged;
        _textBox.KeyDown += (s, e) => OnKeyDown(e);
        _textBox.KeyUp += (s, e) => OnKeyUp(e);
        _textBox.KeyPress += (s, e) => OnKeyPress(e);

        UpdatePlaceholderState();
        UpdateTextBoxBounds();
    }

    [Category("DrawGuess"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string PlaceholderText
    {
        get => _placeholderText;
        set
        {
            _placeholderText = value ?? string.Empty;
            _textBox.AccessibleName = _placeholderText;
            if (_showingPlaceholder)
                ApplyPlaceholder();
            else if (string.IsNullOrEmpty(_textBox.Text) && !_isFocused)
                UpdatePlaceholderState();
            Invalidate();
        }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsPassword
    {
        get => _isPassword;
        set
        {
            _isPassword = value;
            if (!_showingPlaceholder)
                _textBox.UseSystemPasswordChar = value;
            Invalidate();
        }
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
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            _textBox.BackColor = value;
            Invalidate();
        }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor
    {
        get => _textColor;
        set
        {
            _textColor = value;
            if (!_showingPlaceholder)
                _textBox.ForeColor = value;
            Invalidate();
        }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PlaceholderColor
    {
        get => _placeholderColor;
        set
        {
            _placeholderColor = value;
            if (_showingPlaceholder)
                _textBox.ForeColor = value;
            Invalidate();
        }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AutoUpperCase
    {
        get => _autoUpperCase;
        set
        {
            _autoUpperCase = value;
            _textBox.CharacterCasing = value ? CharacterCasing.Upper : CharacterCasing.Normal;
            Invalidate();
        }
    }

    [Category("DrawGuess"), DefaultValue(32767)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MaxLength
    {
        get => _textBox.MaxLength;
        set { _textBox.MaxLength = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Multiline
    {
        get => _textBox.Multiline;
        set
        {
            _textBox.Multiline = value;
            UpdateTextBoxBounds();
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ActualText => _showingPlaceholder ? string.Empty : _textBox.Text;

    [Category("DrawGuess"), DefaultValue("")]
    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override string Text
    {
        get => ActualText;
        set
        {
            string val = value ?? string.Empty;
            _suppressTextChanged = true;
            try
            {
                if (string.IsNullOrEmpty(val) && !_isFocused && !string.IsNullOrEmpty(_placeholderText))
                {
                    ApplyPlaceholder();
                }
                else
                {
                    _showingPlaceholder = false;
                    _textBox.ForeColor = _textColor;
                    _textBox.UseSystemPasswordChar = _isPassword;
                    _textBox.Text = val;
                }
            }
            finally
            {
                _suppressTextChanged = false;
            }
            OnTextChanged(EventArgs.Empty);
            Invalidate();
        }
    }

    public new void Focus() => _textBox.Focus();

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        if (_textBox != null)
        {
            _textBox.Font = Font;
            UpdateTextBoxBounds();
        }
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (_textBox != null)
            _textBox.Enabled = Enabled;
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateTextBoxBounds();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _textBox.Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new RectangleF(1f, 1f, Math.Max(1, Width - 3f), Math.Max(1, Height - 3f));
        using var path = CreateRoundedPath(rect, _cornerRadius);

        Color bg = Enabled ? _fillColor : ControlPaint.Light(_fillColor, 0.25f);
        using (var fillBrush = new SolidBrush(bg))
            g.FillPath(fillBrush, path);

        Color border = _isFocused ? Color.FromArgb(91, 88, 201) : _borderColor;
        using var pen = new Pen(border, _isFocused ? 2f : 1.5f);
        g.DrawPath(pen, path);
    }

    private void TextBox_Enter(object? sender, EventArgs e)
    {
        _isFocused = true;
        if (_showingPlaceholder)
        {
            _suppressTextChanged = true;
            try
            {
                _showingPlaceholder = false;
                _textBox.Text = string.Empty;
                _textBox.ForeColor = _textColor;
                _textBox.UseSystemPasswordChar = _isPassword;
            }
            finally
            {
                _suppressTextChanged = false;
            }
        }
        Invalidate();
    }

    private void TextBox_Leave(object? sender, EventArgs e)
    {
        _isFocused = false;
        UpdatePlaceholderState();
        Invalidate();
    }

    private void TextBox_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressTextChanged || _showingPlaceholder) return;
        OnTextChanged(EventArgs.Empty);
    }

    private void UpdatePlaceholderState()
    {
        if (string.IsNullOrEmpty(_textBox.Text) && !_isFocused && !string.IsNullOrEmpty(_placeholderText))
        {
            ApplyPlaceholder();
        }
        else if (!_showingPlaceholder)
        {
            _textBox.ForeColor = _textColor;
            _textBox.UseSystemPasswordChar = _isPassword;
        }
    }

    private void ApplyPlaceholder()
    {
        _suppressTextChanged = true;
        try
        {
            _showingPlaceholder = true;
            _textBox.UseSystemPasswordChar = false;
            _textBox.ForeColor = _placeholderColor;
            _textBox.Text = _placeholderText;
        }
        finally
        {
            _suppressTextChanged = false;
        }
    }

    private void UpdateTextBoxBounds()
    {
        if (_textBox == null) return;
        int padX = Math.Max(10, Padding.Left);
        int padRight = Math.Max(10, Padding.Right);
        int innerW = Math.Max(20, Width - padX - padRight);

        if (_textBox.Multiline)
        {
            int padY = Math.Max(8, Padding.Top);
            _textBox.Location = new Point(padX, padY);
            _textBox.Size = new Size(innerW, Math.Max(18, Height - padY * 2));
        }
        else
        {
            int y = Math.Max(4, (Height - _textBox.Height) / 2);
            _textBox.Location = new Point(padX, y);
            _textBox.Width = innerW;
        }
    }

    private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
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
}
