using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

/// <summary>
/// Header cho các màn hình Auth: logo, tiêu đề "☆ DRAW & GUESS", 8 avatar mặt cười, dấu "???".
/// </summary>
public class AuthHeader : UserControl
{
    private string _title = "☆ DRAW & GUESS";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title
    {
        get => _title;
        set { _title = value; Invalidate(); }
    }

    public AuthHeader()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Height = 110;
        Dock = DockStyle.Top;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        GraphicsHelper.SetHighQuality(g);

        using var whiteBrush = new SolidBrush(Color.White);

        // 1. Logo "Draw and Guess" (bên trái góc trên)
        float logoX = 24, logoY = 12;
        using var fontDraw = ThemeColors.GetFont(15f, FontStyle.Bold | FontStyle.Italic);
        using var fontAnd = ThemeColors.GetFont(9f, FontStyle.Italic);
        using var fontGuess = ThemeColors.GetFont(15f, FontStyle.Bold | FontStyle.Italic);

        g.DrawString("Draw", fontDraw, whiteBrush, logoX, logoY);
        g.DrawString("and", fontAnd, whiteBrush, logoX + 16, logoY + 22);
        g.DrawString("Guess", fontGuess, whiteBrush, logoX, logoY + 38);

        // 2. Tiêu đề chính "☆ DRAW & GUESS"
        if (!string.IsNullOrEmpty(_title))
        {
            using var titleFont = ThemeColors.GetFont(20f, FontStyle.Bold);
            var titleSize = g.MeasureString(_title, titleFont);
            float titleX = (Width - titleSize.Width) / 2;
            g.DrawString(_title, titleFont, whiteBrush, titleX, 14);

            // 3. 8 Avatars mặt cười bên dưới tiêu đề
            DrawEightAvatars(g, (Width - 280) / 2f, 54);
        }

        // 4. "???" bên phải
        using var qqFont = ThemeColors.GetFont(26f, FontStyle.Bold);
        using var qqBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
        g.DrawString("???", qqFont, qqBrush, Width - 90, 16);
    }

    private static void DrawEightAvatars(Graphics g, float startX, float y)
    {
        Color[] colors =
        [
            Color.FromArgb(235, 50, 40),   // 1. Đỏ giận dữ
            Color.FromArgb(245, 130, 32),  // 2. Cam
            Color.FromArgb(245, 205, 30),  // 3. Vàng
            Color.FromArgb(60, 195, 80),   // 4. Xanh lá
            Color.FromArgb(40, 185, 230),  // 5. Cyan
            Color.FromArgb(45, 105, 225),  // 6. Xanh dương (vương miện)
            Color.FromArgb(160, 70, 205),  // 7. Tím
            Color.FromArgb(245, 140, 190)  // 8. Hồng
        ];

        float size = 28, gap = 6;

        for (int i = 0; i < colors.Length; i++)
        {
            float cx = startX + i * (size + gap);

            // Nền avatar
            using var brush = new SolidBrush(colors[i]);
            g.FillEllipse(brush, cx, y, size, size);

            // Mắt
            using var eyeBrush = new SolidBrush(Color.White);
            g.FillEllipse(eyeBrush, cx + 6, y + 9, 5, 6);
            g.FillEllipse(eyeBrush, cx + 17, y + 9, 5, 6);

            using var pupil = new SolidBrush(Color.Black);
            g.FillEllipse(pupil, cx + 7, y + 11, 3, 3);
            g.FillEllipse(pupil, cx + 18, y + 11, 3, 3);

            // Miệng
            using var mouthPen = new Pen(Color.White, 1.8f);
            if (i == 0 || i == 1) // Giận dữ -> miệng chúc xuống
            {
                g.DrawArc(mouthPen, cx + 7, y + 18, 14, 6, 180, 180);
            }
            else // Cười -> miệng cong lên
            {
                g.DrawArc(mouthPen, cx + 7, y + 15, 14, 8, 0, 180);
            }

            // Vương miện cho avatar thứ 6 (index 5)
            if (i == 5)
            {
                DrawCrown(g, cx + size / 2 - 8, y - 9);
            }
        }
    }

    private static void DrawCrown(Graphics g, float x, float y)
    {
        using var brush = new SolidBrush(Color.Gold);
        var points = new PointF[]
        {
            new(x, y + 9), new(x + 2, y + 3), new(x + 5, y + 6),
            new(x + 8, y), new(x + 11, y + 6), new(x + 14, y + 3),
            new(x + 16, y + 9)
        };
        g.FillPolygon(brush, points);
    }
}
