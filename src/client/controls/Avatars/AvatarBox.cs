using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class AvatarBox : Control
{
    public const int IconPoolCount = 16;

    private static readonly Color[] Palette =
    [
        Color.FromArgb(239, 68, 68),   // 0: Red angry
        Color.FromArgb(249, 115, 22),  // 1: Orange neutral
        Color.FromArgb(250, 204, 21),  // 2: Yellow sad
        Color.FromArgb(34, 197, 94),   // 3: Green happy
        Color.FromArgb(6, 182, 212),   // 4: Cyan cheerful
        Color.FromArgb(59, 130, 246),  // 5: Blue with crown
        Color.FromArgb(139, 92, 246),  // 6: Purple calm
        Color.FromArgb(236, 72, 153),  // 7: Pink happy
        Color.FromArgb(244, 63, 94),   // 8: Rose wink
        Color.FromArgb(20, 184, 166),  // 9: Teal surprised
        Color.FromArgb(99, 102, 241),  // 10: Indigo shades
        Color.FromArgb(132, 204, 22),  // 11: Lime sleepy
        Color.FromArgb(245, 158, 11),  // 12: Amber tongue-out
        Color.FromArgb(14, 165, 233),  // 13: Sky starry
        Color.FromArgb(16, 185, 129),  // 14: Emerald cat
        Color.FromArgb(168, 85, 247)   // 15: Violet smug
    ];

    private int _avatarIndex;
    private bool _showCrown;
    private Color _borderColor = Color.White;
    private float _borderWidth = 2f;
    private Image? _avatarImage;
    private Color? _avatarBgColor;

    public AvatarBox()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Size = new Size(44, 44);
    }

    [Category("DrawGuess"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int AvatarIndex
    {
        get => _avatarIndex;
        set { _avatarIndex = ((value % IconPoolCount) + IconPoolCount) % IconPoolCount; Invalidate(); }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? AvatarBgColor
    {
        get => _avatarBgColor;
        set { _avatarBgColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowCrown
    {
        get => _showCrown;
        set { _showCrown = value; Invalidate(); }
    }

    [Category("DrawGuess")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(2f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderWidth
    {
        get => _borderWidth;
        set { _borderWidth = Math.Max(0f, value); Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(null)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Image? AvatarImage
    {
        get => _avatarImage;
        set { _avatarImage = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float crownReserve = _showCrown ? Height * 0.22f : 0f;
        float size = Math.Max(8f, Math.Min(Width - 4f, Height - 4f - crownReserve));
        float x = (Width - size) / 2f;
        float y = crownReserve + (Height - crownReserve - size) / 2f;
        var circle = new RectangleF(x, y, size, size);

        if (_avatarImage != null)
        {
            using var clip = new GraphicsPath();
            clip.AddEllipse(circle);
            var state = g.Save();
            g.SetClip(clip);
            g.DrawImage(_avatarImage, circle);
            g.Restore(state);

            if (_borderWidth > 0)
            {
                using var pen = new Pen(_borderColor, _borderWidth);
                g.DrawEllipse(pen, circle);
            }

            if (_showCrown)
                DrawCrown(g, circle);
        }
        else
        {
            DrawAvatar(g, circle, _avatarIndex, _showCrown, _borderColor, _borderWidth, _avatarBgColor);
        }
    }

    private static readonly Image?[] SpriteCache = LoadSprites();

    private static Image?[] LoadSprites()
    {
        var sprites = new Image?[8];
        var asm = typeof(AvatarBox).Assembly;
        for (int i = 0; i < 8; i++)
        {
            string resName = $"Draw___Guess.assets.Avatars.avatar_{i}.png";
            using var stream = asm.GetManifestResourceStream(resName)
                ?? asm.GetManifestResourceStream($"Draw___Guess.Assets.Avatars.avatar_{i}.png");
            if (stream != null)
            {
                sprites[i] = Image.FromStream(stream);
            }
        }
        return sprites;
    }

    public static void DrawAvatar(Graphics g, RectangleF circle, int avatarIndex, bool showCrown, Color borderColor, float borderWidth = 2f, Color? fallbackBgColor = null)
    {
        int idx = ((avatarIndex % IconPoolCount) + IconPoolCount) % IconPoolCount;
        var sprite = idx < SpriteCache.Length ? SpriteCache[idx] : null;
        if (sprite != null)
        {
            if (fallbackBgColor.HasValue)
            {
                using var fallbackBrush = new SolidBrush(fallbackBgColor.Value);
                g.FillEllipse(fallbackBrush, circle);
            }

            var prevInterp = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            RectangleF spriteCircle = fallbackBgColor.HasValue
                ? RectangleF.Inflate(circle, -circle.Width * 0.12f, -circle.Height * 0.12f)
                : circle;
            RectangleF drawRect = idx == 5
                ? new RectangleF(spriteCircle.X, spriteCircle.Y - spriteCircle.Height * 0.24f, spriteCircle.Width, spriteCircle.Height * 1.24f)
                : spriteCircle;
            g.DrawImage(sprite, drawRect);
            g.InterpolationMode = prevInterp;

            if (fallbackBgColor.HasValue && borderWidth > 0)
            {
                using var borderPen = new Pen(borderColor, borderWidth);
                g.DrawEllipse(borderPen, circle);
            }

            if (showCrown)
                DrawCrown(g, circle);
            return;
        }

        Color fill = fallbackBgColor ?? Palette[idx];

        using (var bgBrush = new SolidBrush(fill))
            g.FillEllipse(bgBrush, circle);

        // Subtle top highlight
        var highlightRect = new RectangleF(circle.X + circle.Width * 0.16f, circle.Y + circle.Height * 0.08f,
            circle.Width * 0.68f, circle.Height * 0.34f);
        using (var hiBrush = new SolidBrush(Color.FromArgb(42, 255, 255, 255)))
            g.FillEllipse(hiBrush, highlightRect);

        DrawEmotionFace(g, circle, idx);

        if (borderWidth > 0)
        {
            using var borderPen = new Pen(borderColor, borderWidth);
            g.DrawEllipse(borderPen, circle);
        }

        if (showCrown)
            DrawCrown(g, circle);
    }

    private static void DrawEmotionFace(Graphics g, RectangleF c, int idx)
    {
        float cx = c.X + c.Width / 2f;
        float cy = c.Y + c.Height / 2f;
        float s = c.Width;

        Color ink = Color.FromArgb(35, 30, 75);
        float eyeR = Math.Max(1.8f, s * 0.065f);
        float eyeDx = s * 0.17f;
        float eyeY = cy - s * 0.06f;

        using var inkBrush = new SolidBrush(ink);
        using var inkPen = new Pen(ink, Math.Max(1.4f, s * 0.055f))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        // Eyes
        if (idx == 4 || idx == 7)
        {
            // Cheerful / Pink happy: curved ^ ^ eyes
            float arcW = s * 0.16f;
            float arcH = s * 0.12f;
            g.DrawArc(inkPen, cx - eyeDx - arcW / 2f, eyeY - arcH / 2f, arcW, arcH, 190, 160);
            g.DrawArc(inkPen, cx + eyeDx - arcW / 2f, eyeY - arcH / 2f, arcW, arcH, 190, 160);
        }
        else if (idx == 6 || idx == 11)
        {
            // Purple calm / Lime sleepy: relaxed half-closed lines
            g.DrawLine(inkPen, cx - eyeDx - eyeR, eyeY, cx - eyeDx + eyeR, eyeY);
            g.DrawLine(inkPen, cx + eyeDx - eyeR, eyeY, cx + eyeDx + eyeR, eyeY);
        }
        else if (idx == 8)
        {
            // Rose wink: curved ^ left eye, dot right eye
            float arcW = s * 0.16f;
            float arcH = s * 0.12f;
            g.DrawArc(inkPen, cx - eyeDx - arcW / 2f, eyeY - arcH / 2f, arcW, arcH, 190, 160);
            g.FillEllipse(inkBrush, cx + eyeDx - eyeR, eyeY - eyeR, eyeR * 2f, eyeR * 2f);
        }
        else if (idx == 9)
        {
            // Teal surprised: open O eyes
            float ringR = eyeR * 1.35f;
            g.DrawEllipse(inkPen, cx - eyeDx - ringR, eyeY - ringR, ringR * 2f, ringR * 2f);
            g.DrawEllipse(inkPen, cx + eyeDx - ringR, eyeY - ringR, ringR * 2f, ringR * 2f);
        }
        else if (idx == 10)
        {
            // Indigo cool shades
            float glassW = s * 0.23f;
            float glassH = s * 0.15f;
            g.FillRectangle(inkBrush, cx - eyeDx - glassW / 2f, eyeY - glassH / 2f, glassW, glassH);
            g.FillRectangle(inkBrush, cx + eyeDx - glassW / 2f, eyeY - glassH / 2f, glassW, glassH);
            g.DrawLine(inkPen, cx - eyeDx + glassW / 2f, eyeY, cx + eyeDx - glassW / 2f, eyeY);
        }
        else if (idx == 13)
        {
            // Sky starry: + + eyes
            float starR = eyeR * 1.4f;
            g.DrawLine(inkPen, cx - eyeDx - starR, eyeY, cx - eyeDx + starR, eyeY);
            g.DrawLine(inkPen, cx - eyeDx, eyeY - starR, cx - eyeDx, eyeY + starR);
            g.DrawLine(inkPen, cx + eyeDx - starR, eyeY, cx + eyeDx + starR, eyeY);
            g.DrawLine(inkPen, cx + eyeDx, eyeY - starR, cx + eyeDx, eyeY + starR);
        }
        else
        {
            g.FillEllipse(inkBrush, cx - eyeDx - eyeR, eyeY - eyeR, eyeR * 2f, eyeR * 2f);
            g.FillEllipse(inkBrush, cx + eyeDx - eyeR, eyeY - eyeR, eyeR * 2f, eyeR * 2f);
        }

        // Eyebrows for angry / neutral / sad / smug
        if (idx == 0 || idx == 15)
        {
            // Furrowed / smug brows
            g.DrawLine(inkPen, cx - eyeDx - eyeR * 1.4f, eyeY - s * 0.15f, cx - eyeDx + eyeR * 1.2f, eyeY - s * 0.08f);
            g.DrawLine(inkPen, cx + eyeDx + eyeR * 1.4f, eyeY - s * 0.15f, cx + eyeDx - eyeR * 1.2f, eyeY - s * 0.08f);
        }
        else if (idx == 1)
        {
            // Orange neutral: flat brows
            g.DrawLine(inkPen, cx - eyeDx - eyeR * 1.2f, eyeY - s * 0.13f, cx - eyeDx + eyeR * 1.2f, eyeY - s * 0.13f);
            g.DrawLine(inkPen, cx + eyeDx - eyeR * 1.2f, eyeY - s * 0.13f, cx + eyeDx + eyeR * 1.2f, eyeY - s * 0.13f);
        }
        else if (idx == 2)
        {
            // Yellow sad: upturned inner brows
            g.DrawLine(inkPen, cx - eyeDx - eyeR * 1.3f, eyeY - s * 0.09f, cx - eyeDx + eyeR * 1.1f, eyeY - s * 0.16f);
            g.DrawLine(inkPen, cx + eyeDx + eyeR * 1.3f, eyeY - s * 0.09f, cx + eyeDx - eyeR * 1.1f, eyeY - s * 0.16f);
        }

        // Rosy cheeks for cheerful / pink happy / cat
        if (idx == 3 || idx == 7 || idx == 14)
        {
            using var cheekBrush = new SolidBrush(Color.FromArgb(95, 255, 255, 255));
            float cr = s * 0.07f;
            g.FillEllipse(cheekBrush, cx - eyeDx - cr * 1.5f, cy + s * 0.03f, cr * 2f, cr * 1.4f);
            g.FillEllipse(cheekBrush, cx + eyeDx - cr * 0.5f, cy + s * 0.03f, cr * 2f, cr * 1.4f);
        }

        // Mouth
        float mouthW = s * 0.30f;
        float mouthY = cy + s * 0.13f;
        switch (idx)
        {
            case 0:
            case 2:
                // Frown
                g.DrawArc(inkPen, cx - mouthW / 2f, mouthY + s * 0.02f, mouthW, s * 0.18f, 200, 140);
                break;
            case 1:
                // Straight neutral mouth
                g.DrawLine(inkPen, cx - mouthW * 0.4f, mouthY + s * 0.04f, cx + mouthW * 0.4f, mouthY + s * 0.04f);
                break;
            case 4:
            case 13:
                // Open cheerful grin
                var grinRect = new RectangleF(cx - mouthW * 0.55f, mouthY - s * 0.02f, mouthW * 1.1f, s * 0.19f);
                g.FillPie(inkBrush, grinRect.X, grinRect.Y, grinRect.Width, grinRect.Height, 0, 180);
                break;
            case 9:
            case 11:
                // Surprised / sleepy small O mouth
                float mr = s * 0.065f;
                g.DrawEllipse(inkPen, cx - mr, mouthY - mr * 0.3f, mr * 2f, mr * 2f);
                break;
            case 12:
                // Cheeky tongue-out :P
                g.DrawArc(inkPen, cx - mouthW / 2f, mouthY - s * 0.06f, mouthW, s * 0.16f, 15, 150);
                using (var tongueBrush = new SolidBrush(Color.FromArgb(244, 114, 182)))
                    g.FillPie(tongueBrush, cx - s * 0.055f, mouthY + s * 0.02f, s * 0.11f, s * 0.14f, 0, 180);
                break;
            case 14:
                // Cat :3 mouth + whiskers
                g.DrawArc(inkPen, cx - mouthW * 0.45f, mouthY - s * 0.02f, mouthW * 0.45f, s * 0.11f, 10, 160);
                g.DrawArc(inkPen, cx, mouthY - s * 0.02f, mouthW * 0.45f, s * 0.11f, 10, 160);
                g.DrawLine(inkPen, cx - s * 0.34f, cy + s * 0.05f, cx - s * 0.20f, cy + s * 0.07f);
                g.DrawLine(inkPen, cx + s * 0.20f, cy + s * 0.07f, cx + s * 0.34f, cy + s * 0.05f);
                break;
            default:
                // Happy / calm / wink / smug smile
                g.DrawArc(inkPen, cx - mouthW / 2f, mouthY - s * 0.06f, mouthW, s * 0.18f, 15, 150);
                break;
        }
    }

    private static void DrawCrown(Graphics g, RectangleF circle)
    {
        float cw = circle.Width * 0.58f;
        float ch = circle.Height * 0.30f;
        float x = circle.X + (circle.Width - cw) / 2f;
        float y = circle.Y - ch * 0.72f;

        var pts = new[]
        {
            new PointF(x, y + ch),
            new PointF(x - cw * 0.06f, y + ch * 0.25f),
            new PointF(x + cw * 0.25f, y + ch * 0.55f),
            new PointF(x + cw * 0.50f, y),
            new PointF(x + cw * 0.75f, y + ch * 0.55f),
            new PointF(x + cw * 1.06f, y + ch * 0.25f),
            new PointF(x + cw, y + ch)
        };

        using var crownBrush = new SolidBrush(Color.FromArgb(250, 204, 21));
        using var crownPen = new Pen(Color.FromArgb(180, 110, 10), Math.Max(1.2f, circle.Width * 0.04f))
        {
            LineJoin = LineJoin.Round
        };
        g.FillPolygon(crownBrush, pts);
        g.DrawPolygon(crownPen, pts);
    }
}
