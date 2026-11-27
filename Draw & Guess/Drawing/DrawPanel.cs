using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.ComponentModel;
using Draw___Guess.Models;

namespace Draw___Guess.Drawing;

/// <summary>
/// A WinForms canvas that keeps a fixed logical bitmap and emits normalized drawing operations.
/// Add it to a form, subscribe to its events, and pass remote operations to the ApplyRemote methods.
/// </summary>
public class DrawPanel : UserControl
{
    private const int CanvasWidth = 800;
    private const int CanvasHeight = 600;
    private readonly ToolStrip _toolbar;
    private readonly ToolStripButton _penButton;
    private readonly ToolStripButton _eraserButton;
    private readonly ToolStripButton _fillButton;
    private readonly TrackBar _widthSlider;
    private Bitmap _backBuffer = null!;
    private Graphics _graphics = null!;
    private Point _lastPoint;
    private bool _isDrawing;
    private bool _isDrawer;
    private Color _currentColor = Color.Black;
    private float _brushSize = 3f;
    private DrawTool _currentTool = DrawTool.Pen;

    public DrawPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        MinimumSize = new Size(200, 160);
        CreateBackBuffer();

        _toolbar = new ToolStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden };
        _penButton = CreateToolButton("Bút", DrawTool.Pen);
        _eraserButton = CreateToolButton("Tẩy", DrawTool.Eraser);
        _fillButton = CreateToolButton("Tô", DrawTool.Fill);
        var clearButton = new ToolStripButton("Xóa") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        clearButton.Click += (_, _) => ClearCanvas();
        _widthSlider = new TrackBar { Minimum = 1, Maximum = 30, Value = 3, Width = 100, AutoSize = false, Height = 22 };
        _widthSlider.ValueChanged += (_, _) => BrushSize = _widthSlider.Value;

        _toolbar.Items.AddRange([
            _penButton, _eraserButton, _fillButton,
            new ToolStripSeparator(),
            CreateColorButton(Color.Black), CreateColorButton(Color.Red), CreateColorButton(Color.Blue),
            CreateColorButton(Color.Green), CreateColorButton(Color.Goldenrod),
            new ToolStripSeparator(), new ToolStripLabel("Nét"), new ToolStripControlHost(_widthSlider),
            new ToolStripSeparator(), clearButton
        ]);
        Controls.Add(_toolbar);
        IsDrawer = true;
        CurrentTool = DrawTool.Pen;
    }

    public event Action<DrawStrokePayload>? OnStrokeDrawn;
    public event Action? OnClearRequested;
    public event Action<DrawFillPayload>? OnFillRequested;

    [DefaultValue(false)]
    public bool IsDrawer
    {
        get => _isDrawer;
        set
        {
            _isDrawer = value;
            _toolbar.Visible = value;
            if (!value)
                _isDrawing = false;
            PerformLayout();
            Invalidate();
        }
    }

    [DefaultValue(typeof(Color), "Black")]
    public Color CurrentColor
    {
        get => _currentColor;
        set => _currentColor = value;
    }

    [DefaultValue(3f)]
    public float BrushSize
    {
        get => _brushSize;
        set => _brushSize = Math.Clamp(value, 1f, 30f);
    }

    [DefaultValue(DrawTool.Pen)]
    public DrawTool CurrentTool
    {
        get => _currentTool;
        set
        {
            _currentTool = value;
            _penButton.Checked = value == DrawTool.Pen;
            _eraserButton.Checked = value == DrawTool.Eraser;
            _fillButton.Checked = value == DrawTool.Fill;
        }
    }

    public void ApplyRemoteStroke(DrawStrokePayload stroke)
    {
        ArgumentNullException.ThrowIfNull(stroke);
        Point start = FromNormalized(stroke.X1, stroke.Y1);
        Point end = FromNormalized(stroke.X2, stroke.Y2);
        DrawLine(start, end, Color.FromArgb(stroke.Tool == DrawTool.Eraser ? Color.White.ToArgb() : stroke.ColorArgb), stroke.Width);
        Invalidate();
    }

    public void ApplyRemoteClear() => ClearCanvas(notify: false);

    public void ApplyRemoteFill(DrawFillPayload fill)
    {
        ArgumentNullException.ThrowIfNull(fill);
        FloodFill.Apply(_backBuffer, FromNormalized(fill.X, fill.Y), Color.FromArgb(fill.ColorArgb));
        Invalidate();
    }

    /// <summary>Clears the canvas and notifies the caller so it can broadcast a DrawClear packet.</summary>
    public void ClearCanvas() => ClearCanvas(notify: true);

    public byte[] ExportSnapshot()
    {
        using var memory = new MemoryStream();
        _backBuffer.Save(memory, ImageFormat.Png);
        return memory.ToArray();
    }

    public void LoadSnapshot(byte[] pngData)
    {
        ArgumentNullException.ThrowIfNull(pngData);
        using var memory = new MemoryStream(pngData);
        using var image = Image.FromStream(memory);
        using var source = new Bitmap(image);
        using var resized = new Bitmap(CanvasWidth, CanvasHeight, PixelFormat.Format32bppArgb);
        using (Graphics graphics = Graphics.FromImage(resized))
            graphics.DrawImage(source, new Rectangle(0, 0, CanvasWidth, CanvasHeight));

        ReplaceBackBuffer((Bitmap)resized.Clone());
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Rectangle canvas = CanvasBounds;
        if (canvas.Width <= 0 || canvas.Height <= 0)
            return;

        e.Graphics.Clear(BackColor);
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        e.Graphics.DrawImage(_backBuffer, canvas);
        e.Graphics.DrawRectangle(Pens.Black, canvas.X, canvas.Y, canvas.Width - 1, canvas.Height - 1);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!IsDrawer || !CanvasBounds.Contains(e.Location) || e.Button != MouseButtons.Left)
            return;

        Point point = ToBufferPoint(e.Location);
        if (CurrentTool == DrawTool.Fill)
        {
            var fill = new DrawFillPayload { X = NormalizeX(point.X), Y = NormalizeY(point.Y), ColorArgb = CurrentColor.ToArgb() };
            ApplyRemoteFill(fill);
            OnFillRequested?.Invoke(fill);
            return;
        }

        _lastPoint = point;
        _isDrawing = true;
        Capture = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!IsDrawer || !_isDrawing || CurrentTool == DrawTool.Fill || (e.Button & MouseButtons.Left) == 0)
            return;

        Point point = ToBufferPoint(e.Location);
        var stroke = new DrawStrokePayload
        {
            X1 = NormalizeX(_lastPoint.X), Y1 = NormalizeY(_lastPoint.Y),
            X2 = NormalizeX(point.X), Y2 = NormalizeY(point.Y),
            ColorArgb = CurrentColor.ToArgb(), Width = BrushSize, Tool = CurrentTool
        };
        ApplyRemoteStroke(stroke);
        OnStrokeDrawn?.Invoke(stroke);
        _lastPoint = point;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left)
        {
            _isDrawing = false;
            Capture = false;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _graphics?.Dispose();
            _backBuffer?.Dispose();
        }
        base.Dispose(disposing);
    }

    private Rectangle CanvasBounds => new(0, _toolbar.Visible ? _toolbar.Bottom : 0, ClientSize.Width, ClientSize.Height - (_toolbar.Visible ? _toolbar.Height : 0));

    private ToolStripButton CreateToolButton(string text, DrawTool tool)
    {
        var button = new ToolStripButton(text) { CheckOnClick = true, DisplayStyle = ToolStripItemDisplayStyle.Text };
        button.Click += (_, _) => CurrentTool = tool;
        return button;
    }

    private ToolStripButton CreateColorButton(Color color)
    {
        var button = new ToolStripButton { BackColor = color, DisplayStyle = ToolStripItemDisplayStyle.ImageAndText, Width = 22, ToolTipText = color.Name };
        button.Click += (_, _) => CurrentColor = color;
        return button;
    }

    private void CreateBackBuffer()
    {
        _backBuffer = new Bitmap(CanvasWidth, CanvasHeight, PixelFormat.Format32bppArgb);
        _graphics = Graphics.FromImage(_backBuffer);
        _graphics.SmoothingMode = SmoothingMode.AntiAlias;
        _graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        _graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        _graphics.Clear(Color.White);
    }

    private void ReplaceBackBuffer(Bitmap replacement)
    {
        _graphics.Dispose();
        _backBuffer.Dispose();
        _backBuffer = replacement;
        _graphics = Graphics.FromImage(_backBuffer);
        _graphics.SmoothingMode = SmoothingMode.AntiAlias;
        _graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        _graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

    private void ClearCanvas(bool notify)
    {
        _graphics.Clear(Color.White);
        Invalidate();
        if (notify)
            OnClearRequested?.Invoke();
    }

    private void DrawLine(Point start, Point end, Color color, float width)
    {
        using var pen = new Pen(color, Math.Clamp(width, 1f, 30f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        _graphics.DrawLine(pen, start, end);
    }

    private Point ToBufferPoint(Point point)
    {
        Rectangle canvas = CanvasBounds;
        int x = (int)Math.Round((point.X - canvas.X) * (CanvasWidth - 1d) / Math.Max(1, canvas.Width - 1));
        int y = (int)Math.Round((point.Y - canvas.Y) * (CanvasHeight - 1d) / Math.Max(1, canvas.Height - 1));
        return new Point(Math.Clamp(x, 0, CanvasWidth - 1), Math.Clamp(y, 0, CanvasHeight - 1));
    }

    private Point FromNormalized(float x, float y) => new(
        (int)Math.Round(Math.Clamp(x, 0f, 1f) * (CanvasWidth - 1)),
        (int)Math.Round(Math.Clamp(y, 0f, 1f) * (CanvasHeight - 1)));

    private static float NormalizeX(int x) => x / (CanvasWidth - 1f);
    private static float NormalizeY(int y) => y / (CanvasHeight - 1f);
}
