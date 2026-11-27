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
    private static readonly Color[] Palette =
    [
        Color.FromArgb(239, 68, 68),   // 0: Red angry
        Color.FromArgb(249, 115, 22),  // 1: Orange neutral
        Color.FromArgb(250, 204, 21),  // 2: Yellow sad
        Color.FromArgb(34, 197, 94),   // 3: Green happy
        Color.FromArgb(6, 182, 212),   // 4: Cyan cheerful
        Color.FromArgb(59, 130, 246),  // 5: Blue with crown
        Color.FromArgb(139, 92, 246),  // 6: Purple calm
        Color.FromArgb(236, 72, 153)   // 7: Pink happy
    ];

    private int _avatarIndex;
    private bool _showCrown;
    private Color _borderColor = Color.White;
    private float _borderWidth = 2f;
    private Image? _avatarImage;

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
        set { _avatarIndex = ((value % 8) + 8) % 8; Invalidate(); }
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
            DrawAvatar(g, circle, _avatarIndex, _showCrown, _borderColor, _borderWidth);
        }
    }

    private static readonly Image?[] SpriteCache = LoadSprites();

    private static Image?[] LoadSprites()
    {
        var sprites = new Image?[8];
        var asm = typeof(AvatarBox).Assembly;
        for (int i = 0; i < 8; i++)
        {
            string resName = $"Draw___Guess.Assets.Avatars.avatar_{i}.png";
            using var stream = asm.GetManifestResourceStream(resName);
            if (stream != null)
            {
                sprites[i] = Image.FromStream(stream);
            }
        }
        return sprites;
    }

    public static void DrawAvatar(Graphics g, RectangleF circle, int avatarIndex, bool showCrown, Color borderColor, float borderWidth = 2f)
    {
        int idx = ((avatarIndex % 8) + 8) % 8;
        var sprite = SpriteCache[idx];
        if (sprite != null)
        {
            var prevInterp = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            RectangleF drawRect = idx == 5
                ? new RectangleF(circle.X, circle.Y - circle.Height * 0.24f, circle.Width, circle.Height * 1.24f)
                : circle;
            g.DrawImage(sprite, drawRect);
            g.InterpolationMode = prevInterp;
            return;
        }

        Color fill = Palette[idx];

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
        else if (idx == 6)
        {
            // Purple calm: relaxed half-closed lines
            g.DrawLine(inkPen, cx - eyeDx - eyeR, eyeY, cx - eyeDx + eyeR, eyeY);
            g.DrawLine(inkPen, cx + eyeDx - eyeR, eyeY, cx + eyeDx + eyeR, eyeY);
        }
        else
        {
            g.FillEllipse(inkBrush, cx - eyeDx - eyeR, eyeY - eyeR, eyeR * 2f, eyeR * 2f);
            g.FillEllipse(inkBrush, cx + eyeDx - eyeR, eyeY - eyeR, eyeR * 2f, eyeR * 2f);
        }

        // Eyebrows for angry / neutral / sad
        if (idx == 0)
        {
            // Red angry: furrowed brows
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

        // Rosy cheeks for cheerful / pink happy
        if (idx == 3 || idx == 7)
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
                // Open cheerful grin
                var grinRect = new RectangleF(cx - mouthW * 0.55f, mouthY - s * 0.02f, mouthW * 1.1f, s * 0.19f);
                g.FillPie(inkBrush, grinRect.X, grinRect.Y, grinRect.Width, grinRect.Height, 0, 180);
                break;
            default:
                // Happy / calm smile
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
