using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

public class Stroke
{
    public DrawTool Tool { get; set; } = DrawTool.Pen;
    public Color Color { get; set; } = Color.Black;
    public float Size { get; set; } = 4f;
    public List<PointF> Points { get; set; } = new();
}

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class DrawingCanvas : Control
{
    private static readonly Size LogicalCanvasSize = new(1024, 768);
    private const float EraserSizeMultiplier = 4f;
    private static bool IsFreehandTool(DrawTool tool) => tool is DrawTool.Pen or DrawTool.Eraser;
    private readonly List<Stroke> _strokes = new();
    private readonly Stack<Stroke> _redoStack = new();
    private readonly List<Stroke> _pending = new();
    private Stroke? _current;
    private Bitmap? _backingBitmap;
    private bool _isReadOnly;
    private DrawTool _currentTool = DrawTool.Pen;
    private Color _brushColor = Color.Black;
    private float _brushSize = 4f;
    private int _cornerRadius = 20;

    public DrawingCanvas()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Cursor = Cursors.Cross;
        Size = new Size(480, 340);
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsReadOnly
    {
        get => _isReadOnly;
        set
        {
            if (_isReadOnly == value)
                return;

            _isReadOnly = value;
            Cursor = value ? Cursors.Default : Cursors.Cross;
            if (value)
                _current = null;
            ReadOnlyChanged?.Invoke();
            Invalidate();
        }
    }

    [Category("DrawGuess"), DefaultValue(DrawTool.Pen)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DrawTool CurrentTool
    {
        get => _currentTool;
        set { _currentTool = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BrushColor
    {
        get => _brushColor;
        set { _brushColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(4f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BrushSize
    {
        get => _brushSize;
        set { _brushSize = Math.Max(1f, value); Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(20)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    public event Action<Stroke>? StrokeCompleted;
    public event Action<Stroke>? RedoRequested;
    public event Action? ClearRequested;
    public event Action? UndoRequested;
    public event Action? HistoryChanged;
    public event Action? ReadOnlyChanged;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool UseServerDrawing { get; set; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CanUndo => _strokes.Count > 0;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CanRedo => _redoStack.Count > 0;

    public void ApplyRemoteStroke(Stroke s)
    {
        if (s == null) return;
        EnsureBackingBitmap();
        _strokes.Add(s);
        if (_backingBitmap != null)
        {
            using var g = Graphics.FromImage(_backingBitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RenderStrokeToGraphics(g, _backingBitmap, s);
        }
        HistoryChanged?.Invoke();
        Invalidate();
    }

    // Strokes sent to the server but not confirmed yet. They are only drawn on top,
    // so the drawer can keep drawing on a slow connection.
    internal int PendingCount => _pending.Count;

    internal void AddPending(Stroke stroke)
    {
        _pending.Add(stroke);
        Invalidate();
    }

    internal void RemovePending(Stroke stroke)
    {
        if (_pending.Remove(stroke))
            Invalidate();
    }

    // The server confirms strokes in the order they were sent.
    internal void ConfirmOldestPending()
    {
        if (_pending.Count == 0)
            return;
        _pending.RemoveAt(0);
        Invalidate();
    }

    public bool Undo()
    {
        if (_strokes.Count == 0) return false;
        var removed = _strokes[^1];
        _strokes.RemoveAt(_strokes.Count - 1);
        _redoStack.Push(removed);
        _current = null;
        RebuildBackingBitmap();
        HistoryChanged?.Invoke();
        Invalidate();
        return true;
    }

    public bool RequestUndo()
    {
        if (_isReadOnly || !CanUndo) return false;
        if (!UseServerDrawing)
            Undo();
        UndoRequested?.Invoke();
        return true;
    }

    public bool Redo()
    {
        if (_redoStack.Count == 0) return false;
        var stroke = _redoStack.Pop();
        ApplyRemoteStroke(stroke);
        return true;
    }

    public bool RequestRedo()
    {
        if (_isReadOnly || !CanRedo) return false;
        var stroke = _redoStack.Pop();
        if (!UseServerDrawing)
            ApplyRemoteStroke(stroke);
        else
            HistoryChanged?.Invoke();
        RedoRequested?.Invoke(stroke);
        return true;
    }

    public void Clear()
    {
        _strokes.Clear();
        _pending.Clear();
        _redoStack.Clear();
        _current = null;
        if (_backingBitmap != null)
        {
            using var g = Graphics.FromImage(_backingBitmap);
            g.Clear(Color.White);
        }
        HistoryChanged?.Invoke();
        Invalidate();
    }

    public void RequestClear()
    {
        if (_isReadOnly) return;
        if (!UseServerDrawing)
            Clear();
        ClearRequested?.Invoke();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _backingBitmap?.Dispose();
            _backingBitmap = null;
        }
        base.Dispose(disposing);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (!UseServerDrawing)
            RebuildBackingBitmap();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (_isReadOnly || e.Button != MouseButtons.Left || Width <= 0 || Height <= 0 ||
            (UseServerDrawing && !GetCanvasBounds().Contains(e.Location))) return;

        var norm = Normalize(e.Location);
        if (_currentTool == DrawTool.Fill)
        {
            var fillStroke = new Stroke
            {
                Tool = DrawTool.Fill,
                Color = _brushColor,
                Size = _brushSize,
                Points = new List<PointF> { norm }
            };
            _redoStack.Clear();
            if (!UseServerDrawing)
                ApplyRemoteStroke(fillStroke);
            else
                HistoryChanged?.Invoke();
            StrokeCompleted?.Invoke(fillStroke);
            return;
        }

        _current = new Stroke
        {
            Tool = _currentTool,
            Color = _currentTool == DrawTool.Eraser ? Color.White : _brushColor,
            Size = _currentTool == DrawTool.Eraser ? Math.Max(_brushSize * EraserSizeMultiplier, 18f) : _brushSize,
            Points = new List<PointF> { norm }
        };
        if (!IsFreehandTool(_currentTool))
            _current.Points.Add(norm);

        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_isReadOnly || _current == null || Width <= 0 || Height <= 0) return;

        var norm = Normalize(e.Location);
        if (IsFreehandTool(_current.Tool))
        {
            var last = _current.Points[^1];
            float dx = (norm.X - last.X) * Width;
            float dy = (norm.Y - last.Y) * Height;
            if (dx * dx + dy * dy >= 2.25f)
            {
                _current.Points.Add(norm);
                Invalidate();
            }
        }
        else
        {
            if (_current.Points.Count < 2)
                _current.Points.Add(norm);
            else
                _current.Points[1] = norm;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_isReadOnly || _current == null) return;

        var completed = _current;
        _current = null;
        _redoStack.Clear();
        if (UseServerDrawing)
        {
            var end = Normalize(e.Location);
            if (IsFreehandTool(completed.Tool))
            {
                if (completed.Points[^1] != end)
                    completed.Points.Add(end);
            }
            else
            {
                completed.Points[^1] = end;
            }
            HistoryChanged?.Invoke();
            Invalidate();
        }
        else
        {
            ApplyRemoteStroke(completed);
        }
        StrokeCompleted?.Invoke(completed);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new RectangleF(1f, 1f, Math.Max(1, Width - 3f), Math.Max(1, Height - 3f));
        using var clipPath = CreateRoundedPath(rect, _cornerRadius);

        var state = g.Save();
        g.SetClip(clipPath);
        g.Clear(Color.White);

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            DrawPreview(g);
        }
        else
        {
            EnsureBackingBitmap();
            if (UseServerDrawing)
            {
                var bounds = GetCanvasBounds();
                if (_backingBitmap != null)
                    g.DrawImage(_backingBitmap, bounds);

                g.TranslateTransform(bounds.X, bounds.Y);
                g.ScaleTransform(bounds.Width / LogicalCanvasSize.Width, bounds.Height / LogicalCanvasSize.Height);
                foreach (var stroke in _pending)
                {
                    if (stroke.Tool != DrawTool.Fill) // a fill depends on the confirmed picture
                        RenderStrokeShape(g, LogicalCanvasSize, stroke);
                }
                if (_current != null)
                    RenderStrokeShape(g, LogicalCanvasSize, _current);
            }
            else
            {
                if (_backingBitmap != null)
                    g.DrawImageUnscaled(_backingBitmap, 0, 0);

                if (_current != null)
                    RenderStrokeShape(g, ClientSize, _current);
            }
        }

        g.Restore(state);

        using var borderPen = new Pen(Color.FromArgb(201, 196, 255), 1.5f);
        g.DrawPath(borderPen, clipPath);
    }

    private void DrawPreview(Graphics g)
    {
        float cx = Width / 2f;
        float cy = Height / 2f + 10f;
        float r = Math.Min(Width, Height) * 0.24f;

        using var outline = new Pen(Color.FromArgb(42, 42, 122), 3f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var catFill = new SolidBrush(Color.FromArgb(254, 243, 199));
        using var earInner = new SolidBrush(Color.FromArgb(247, 168, 244));
        using var inkBrush = new SolidBrush(Color.FromArgb(42, 42, 122));

        // Left & right ears
        var leftEar = new[]
        {
            new PointF(cx - r * 0.85f, cy - r * 0.35f),
            new PointF(cx - r * 0.95f, cy - r * 1.25f),
            new PointF(cx - r * 0.25f, cy - r * 0.85f)
        };
        var rightEar = new[]
        {
            new PointF(cx + r * 0.85f, cy - r * 0.35f),
            new PointF(cx + r * 0.95f, cy - r * 1.25f),
            new PointF(cx + r * 0.25f, cy - r * 0.85f)
        };
        g.FillPolygon(catFill, leftEar);
        g.DrawPolygon(outline, leftEar);
        g.FillPolygon(catFill, rightEar);
        g.DrawPolygon(outline, rightEar);

        g.FillPolygon(earInner, new[]
        {
            new PointF(cx - r * 0.72f, cy - r * 0.50f),
            new PointF(cx - r * 0.80f, cy - r * 1.02f),
            new PointF(cx - r * 0.36f, cy - r * 0.76f)
        });
        g.FillPolygon(earInner, new[]
        {
            new PointF(cx + r * 0.72f, cy - r * 0.50f),
            new PointF(cx + r * 0.80f, cy - r * 1.02f),
            new PointF(cx + r * 0.36f, cy - r * 0.76f)
        });

        // Head
        var head = new RectangleF(cx - r, cy - r * 0.85f, r * 2f, r * 1.72f);
        g.FillEllipse(catFill, head);
        g.DrawEllipse(outline, head);

        // Eyes
        float eyeR = Math.Max(3f, r * 0.11f);
        g.FillEllipse(inkBrush, cx - r * 0.40f - eyeR, cy - r * 0.18f - eyeR, eyeR * 2f, eyeR * 2f);
        g.FillEllipse(inkBrush, cx + r * 0.40f - eyeR, cy - r * 0.18f - eyeR, eyeR * 2f, eyeR * 2f);

        // Nose & mouth
        var nose = new[]
        {
            new PointF(cx - r * 0.10f, cy + r * 0.04f),
            new PointF(cx + r * 0.10f, cy + r * 0.04f),
            new PointF(cx, cy + r * 0.16f)
        };
        g.FillPolygon(earInner, nose);
        g.DrawPolygon(outline, nose);

        g.DrawArc(outline, cx - r * 0.24f, cy + r * 0.10f, r * 0.24f, r * 0.22f, 0, 180);
        g.DrawArc(outline, cx, cy + r * 0.10f, r * 0.24f, r * 0.22f, 0, 180);

        // Whiskers
        g.DrawLine(outline, cx - r * 0.65f, cy + r * 0.04f, cx - r * 1.25f, cy - r * 0.06f);
        g.DrawLine(outline, cx - r * 0.65f, cy + r * 0.18f, cx - r * 1.25f, cy + r * 0.22f);
        g.DrawLine(outline, cx + r * 0.65f, cy + r * 0.04f, cx + r * 1.25f, cy - r * 0.06f);
        g.DrawLine(outline, cx + r * 0.65f, cy + r * 0.18f, cx + r * 1.25f, cy + r * 0.22f);
    }

    private PointF Normalize(Point p)
    {
        RectangleF bounds = UseServerDrawing ? GetCanvasBounds() : ClientRectangle;
        float nx = Math.Clamp((p.X - bounds.X) / Math.Max(1, bounds.Width), 0f, 1f);
        float ny = Math.Clamp((p.Y - bounds.Y) / Math.Max(1, bounds.Height), 0f, 1f);
        return new PointF(nx, ny);
    }

    private RectangleF GetCanvasBounds()
    {
        float scale = Math.Min(Math.Max(1, Width - 8) / (float)LogicalCanvasSize.Width,
            Math.Max(1, Height - 8) / (float)LogicalCanvasSize.Height);
        float width = LogicalCanvasSize.Width * scale;
        float height = LogicalCanvasSize.Height * scale;
        return new RectangleF((Width - width) / 2, (Height - height) / 2, width, height);
    }

    private Size BackingSize => UseServerDrawing ? LogicalCanvasSize
        : new Size(Math.Max(1, Width), Math.Max(1, Height));

    private static PointF Denormalize(PointF norm, Size size) =>
        new(norm.X * size.Width, norm.Y * size.Height);

    private void EnsureBackingBitmap()
    {
        if (_backingBitmap?.Size == BackingSize)
            return;
        RebuildBackingBitmap();
    }

    private void RebuildBackingBitmap()
    {
        var size = BackingSize;
        var next = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(next))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            foreach (var s in _strokes)
                RenderStrokeToGraphics(g, next, s);
        }
        _backingBitmap?.Dispose();
        _backingBitmap = next;
    }

    private static void RenderStrokeToGraphics(Graphics g, Bitmap bmp, Stroke s)
    {
        if (s.Points.Count == 0) return;

        if (s.Tool == DrawTool.Fill)
        {
            int px = Math.Clamp((int)Math.Round(s.Points[0].X * bmp.Width), 0, bmp.Width - 1);
            int py = Math.Clamp((int)Math.Round(s.Points[0].Y * bmp.Height), 0, bmp.Height - 1);
            FloodFillBitmap(bmp, new Point(px, py), s.Color);
            return;
        }

        RenderStrokeShape(g, bmp.Size, s);
    }

    private static void RenderStrokeShape(Graphics g, Size size, Stroke s)
    {
        if (s.Points.Count == 0) return;

        using var pen = new Pen(s.Color, Math.Max(1f, s.Size))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        if (IsFreehandTool(s.Tool))
        {
            if (s.Points.Count == 1)
            {
                var p = Denormalize(s.Points[0], size);
                using var br = new SolidBrush(s.Color);
                g.FillEllipse(br, p.X - s.Size / 2f, p.Y - s.Size / 2f, s.Size, s.Size);
            }
            else
            {
                var pts = new PointF[s.Points.Count];
                for (int i = 0; i < s.Points.Count; i++)
                    pts[i] = Denormalize(s.Points[i], size);
                g.DrawLines(pen, pts);
            }
            return;
        }

        var p1 = Denormalize(s.Points[0], size);
        var p2 = Denormalize(s.Points[^1], size);
        float rx = Math.Min(p1.X, p2.X);
        float ry = Math.Min(p1.Y, p2.Y);
        float rw = Math.Abs(p2.X - p1.X);
        float rh = Math.Abs(p2.Y - p1.Y);

        switch (s.Tool)
        {
            case DrawTool.Line:
                g.DrawLine(pen, p1, p2);
                break;
            case DrawTool.Ellipse:
                if (rw > 0.5f && rh > 0.5f)
                    g.DrawEllipse(pen, rx, ry, rw, rh);
                break;
            case DrawTool.Rect:
                if (rw > 0.5f && rh > 0.5f)
                    g.DrawRectangle(pen, rx, ry, rw, rh);
                break;
        }
    }

    private static void FloodFillBitmap(Bitmap bmp, Point start, Color fillColor)
    {
        int targetArgb = bmp.GetPixel(start.X, start.Y).ToArgb();
        int fillArgb = fillColor.ToArgb();
        if (targetArgb == fillArgb) return;

        int w = bmp.Width;
        int h = bmp.Height;
        var rect = new Rectangle(0, 0, w, h);
        var data = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        try
        {
            int[] pixels = new int[w * h];
            System.Runtime.InteropServices.Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);

            var stack = new Stack<int>();
            stack.Push(start.Y * w + start.X);

            while (stack.Count > 0)
            {
                int idx = stack.Pop();
                int x = idx % w;
                int y = idx / w;
                if (pixels[idx] != targetArgb) continue;

                int left = x;
                while (left > 0 && pixels[y * w + (left - 1)] == targetArgb)
                    left--;

                int right = x;
                while (right < w - 1 && pixels[y * w + (right + 1)] == targetArgb)
                    right++;

                bool spanAbove = false;
                bool spanBelow = false;
                for (int i = left; i <= right; i++)
                {
                    pixels[y * w + i] = fillArgb;

                    if (y > 0)
                    {
                        bool match = pixels[(y - 1) * w + i] == targetArgb;
                        if (!spanAbove && match)
                        {
                            stack.Push((y - 1) * w + i);
                            spanAbove = true;
                        }
                        else if (spanAbove && !match)
                        {
                            spanAbove = false;
                        }
                    }

                    if (y < h - 1)
                    {
                        bool match = pixels[(y + 1) * w + i] == targetArgb;
                        if (!spanBelow && match)
                        {
                            stack.Push((y + 1) * w + i);
                            spanBelow = true;
                        }
                        else if (spanBelow && !match)
                        {
                            spanBelow = false;
                        }
                    }
                }
            }

            System.Runtime.InteropServices.Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        }
        finally
        {
            bmp.UnlockBits(data);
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
