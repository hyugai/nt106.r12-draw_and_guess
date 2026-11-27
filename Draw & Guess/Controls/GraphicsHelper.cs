using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw___Guess.Controls;

/// <summary>
/// Helper GDI+ – tạo GraphicsPath bo góc, đổ bóng, v.v.
/// </summary>
public static class GraphicsHelper
{
    /// <summary>Tạo GraphicsPath hình chữ nhật bo 4 góc.</summary>
    public static GraphicsPath CreateRoundedRectPath(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        float d = radius * 2;
        var arc = new RectangleF(rect.Location, new SizeF(d, d));

        // Top-left
        path.AddArc(arc, 180, 90);
        // Top-right
        arc.X = rect.Right - d;
        path.AddArc(arc, 270, 90);
        // Bottom-right
        arc.Y = rect.Bottom - d;
        path.AddArc(arc, 0, 90);
        // Bottom-left
        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }

    /// <summary>Vẽ bóng đổ (drop shadow) cho một vùng bo góc.</summary>
    public static void DrawShadow(Graphics g, RectangleF rect, float radius,
                                   int shadowDepth = 5, int shadowAlpha = 40)
    {
        for (int i = shadowDepth; i >= 1; i--)
        {
            var shadowRect = new RectangleF(
                rect.X + i, rect.Y + i, rect.Width, rect.Height);
            using var path = CreateRoundedRectPath(shadowRect, radius);
            int alpha = shadowAlpha - (i * (shadowAlpha / (shadowDepth + 1)));
            if (alpha < 0) alpha = 0;
            using var brush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
            g.FillPath(brush, path);
        }
    }

    /// <summary>Cấu hình Graphics cho chất lượng cao.</summary>
    public static void SetHighQuality(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    }
}
