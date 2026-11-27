using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

/// <summary>
/// Panel nền vẽ họa tiết doodle trắng mờ lên nền #5B58C9.
/// </summary>
[DesignerCategory("Code")]
[ToolboxItem(true)]
public class DoodleBackgroundPanel : Panel
{
    private Color _bgColor = Color.FromArgb(91, 88, 201);
    private bool _showLogo;
    private string _headerTitle = string.Empty;

    public DoodleBackgroundPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer, true);
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BgColor
    {
        get => _bgColor;
        set { _bgColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowLogo
    {
        get => _showLogo;
        set { _showLogo = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string HeaderTitle
    {
        get => _headerTitle;
        set { _headerTitle = value ?? string.Empty; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using (var bgBrush = new SolidBrush(_bgColor))
            g.FillRectangle(bgBrush, ClientRectangle);

        DrawDoodles(g);

        if (_showLogo || !string.IsNullOrWhiteSpace(_headerTitle))
        {
            DrawHeaderOverlay(g);
        }
    }

    private void DrawHeaderOverlay(Graphics g)
    {
        int topY = 16;
        if (_showLogo)
        {
            using var logoFont = new Font("Segoe UI", 22f, FontStyle.Bold, GraphicsUnit.Point);
            var logoRect = new Rectangle(0, topY, Width, 38);
            TextRenderer.DrawText(g, "DRAW & GUESS", logoFont, logoRect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            topY += 38;
        }

        if (!string.IsNullOrWhiteSpace(_headerTitle))
        {
            using var titleFont = new Font("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point);
            var titleRect = new Rectangle(0, topY, Width, 30);
            TextRenderer.DrawText(g, _headerTitle, titleFont, titleRect, Color.FromArgb(238, 235, 255),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    private void DrawDoodles(Graphics g)
    {
        using var pen = new Pen(Color.FromArgb(40, 255, 255, 255), 2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var brush = new SolidBrush(Color.FromArgb(30, 255, 255, 255));
        using var qFont = new Font("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point);

        var rng = new Random(42);
        int cols = (Width / 120) + 2;
        int rows = (Height / 120) + 2;

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                float x = col * 120 + rng.Next(-18, 18);
                float y = row * 120 + rng.Next(-18, 18);
                int type = rng.Next(9);

                switch (type)
                {
                    case 0: DrawPencil(g, pen, x, y, rng); break;
                    case 1: DrawPalette(g, pen, brush, x, y); break;
                    case 2: DrawStopwatch(g, pen, x, y); break;
                    case 3: DrawLightBulb(g, pen, x, y); break;
                    case 4: DrawQuestionMarks(g, qFont, brush, x, y); break;
                    case 5: DrawNotebook(g, pen, x, y); break;
                    case 6: DrawStar(g, pen, x, y); break;
                    case 7: DrawHeart(g, pen, x, y); break;
                    case 8: DrawSquiggle(g, pen, x, y); break;
                }
            }
        }
    }

    private static void DrawPencil(Graphics g, Pen pen, float x, float y, Random rng)
    {
        float angle = rng.Next(-30, 30);
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.RotateTransform(angle);
        g.DrawRectangle(pen, -3, -15, 6, 24);
        g.DrawLine(pen, -3, 9, 0, 16);
        g.DrawLine(pen, 3, 9, 0, 16);
        g.Restore(state);
    }

    private static void DrawPalette(Graphics g, Pen pen, Brush brush, float x, float y)
    {
        g.DrawEllipse(pen, x - 14, y - 10, 28, 20);
        float[] offsets = [-6, 0, 6];
        foreach (float ox in offsets)
            g.FillEllipse(brush, x + ox - 2, y - 2, 5, 5);
    }

    private static void DrawStopwatch(Graphics g, Pen pen, float x, float y)
    {
        g.DrawEllipse(pen, x - 10, y - 9, 20, 20);
        g.DrawLine(pen, x - 3, y - 13, x + 3, y - 13);
        g.DrawLine(pen, x, y - 13, x, y - 9);
        g.DrawLine(pen, x, y + 1, x, y - 5);
        g.DrawLine(pen, x, y + 1, x + 5, y + 3);
    }

    private static void DrawLightBulb(Graphics g, Pen pen, float x, float y)
    {
        g.DrawEllipse(pen, x - 8, y - 12, 16, 16);
        g.DrawLine(pen, x - 4, y + 4, x - 4, y + 10);
        g.DrawLine(pen, x + 4, y + 4, x + 4, y + 10);
        g.DrawLine(pen, x - 4, y + 10, x + 4, y + 10);
        g.DrawLine(pen, x, y - 16, x, y - 20);
        g.DrawLine(pen, x - 12, y - 6, x - 16, y - 8);
        g.DrawLine(pen, x + 12, y - 6, x + 16, y - 8);
    }

    private static void DrawQuestionMarks(Graphics g, Font font, Brush brush, float x, float y)
    {
        g.DrawString("???", font, brush, x - 18, y - 10);
    }

    private static void DrawNotebook(Graphics g, Pen pen, float x, float y)
    {
        g.DrawRectangle(pen, x - 9, y - 12, 18, 24);
        g.DrawLine(pen, x - 5, y - 6, x + 5, y - 6);
        g.DrawLine(pen, x - 5, y, x + 5, y);
        g.DrawLine(pen, x - 5, y + 6, x + 3, y + 6);
    }

    private static void DrawStar(Graphics g, Pen pen, float x, float y)
    {
        var points = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            double angle = Math.PI / 2 + i * Math.PI / 5;
            float r = i % 2 == 0 ? 11 : 4.5f;
            points[i] = new PointF(
                x + (float)(r * Math.Cos(angle)),
                y - (float)(r * Math.Sin(angle)));
        }
        g.DrawPolygon(pen, points);
    }

    private static void DrawHeart(Graphics g, Pen pen, float x, float y)
    {
        g.DrawArc(pen, x - 10, y - 8, 10, 10, 180, 180);
        g.DrawArc(pen, x, y - 8, 10, 10, 180, 180);
        g.DrawLine(pen, x - 10, y - 3, x, y + 9);
        g.DrawLine(pen, x + 10, y - 3, x, y + 9);
    }

    private static void DrawSquiggle(Graphics g, Pen pen, float x, float y)
    {
        var pts = new[]
        {
            new PointF(x - 14, y),
            new PointF(x - 7, y - 6),
            new PointF(x, y + 6),
            new PointF(x + 7, y - 6),
            new PointF(x + 14, y)
        };
        g.DrawCurve(pen, pts);
    }
}
