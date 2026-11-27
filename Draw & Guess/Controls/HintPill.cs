using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

public enum HintMode
{
    DrawerPicking,
    GuesserHint,
    DrawerWord,
    Hidden
}

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class HintPill : RoundedPanel
{
    private string _drawerText = "Nhóm 6 đang vẽ…";
    private string _hintText = "___ ___";
    private HintMode _mode = HintMode.GuesserHint;

    public HintPill()
    {
        CornerRadius = 21;
        FillColor = Color.FromArgb(47, 46, 148);
        BorderColor = Color.FromArgb(201, 196, 255);
        BorderWidth = 1.5f;
        ForeColor = Color.White;
        Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
        Size = new Size(520, 42);
    }

    [Category("DrawGuess"), DefaultValue("Nhóm 6 đang vẽ…")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string DrawerText
    {
        get => _drawerText;
        set { _drawerText = value ?? string.Empty; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue("___ ___")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string HintText
    {
        get => _hintText;
        set { _hintText = value ?? string.Empty; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(HintMode.GuesserHint)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public HintMode Mode
    {
        get => _mode;
        set { _mode = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float pad = BorderWidth > 0 ? BorderWidth / 2f + 1f : 1f;
        float innerH = Math.Max(10f, Height - pad * 2f);
        float leftW = Math.Max(140f, Math.Min(Width * 0.44f, Width - 130f));

        // Left pink pill
        var leftRect = new RectangleF(pad, pad, leftW, innerH);
        using (var leftPath = CreateRoundedPath(leftRect, Math.Max(0f, CornerRadius - 1f)))
        using (var pinkBrush = new SolidBrush(Color.FromArgb(232, 139, 235)))
        {
            g.FillPath(pinkBrush, leftPath);
        }

        // Pen icon on left
        DrawPenIcon(g, pad + 14f, Height / 2f, Color.White);

        var leftTextRect = new Rectangle((int)pad + 34, (int)pad, Math.Max(20, (int)leftW - 42), (int)innerH);
        TextRenderer.DrawText(g, _drawerText, Font, leftTextRect, Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        // Right dark pill content
        float rightX = leftRect.Right + 10f;
        DrawBulbIcon(g, rightX + 8f, Height / 2f, Color.FromArgb(250, 204, 21));

        string rightText = _mode switch
        {
            HintMode.DrawerPicking => "Từ cần đoán",
            HintMode.GuesserHint => MaskNonLetters(_hintText),
            HintMode.DrawerWord => _hintText,
            HintMode.Hidden => "######",
            _ => "######"
        };

        var rightTextRect = new Rectangle((int)rightX + 24, (int)pad, Math.Max(20, Width - (int)rightX - 36), (int)innerH);
        TextRenderer.DrawText(g, rightText, Font, rightTextRect, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private static string MaskNonLetters(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        Span<char> chars = text.Length <= 128 ? stackalloc char[text.Length] : new char[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            chars[i] = char.IsWhiteSpace(c) ? c : '_';
        }
        return new string(chars);
    }

    private static void DrawPenIcon(Graphics g, float cx, float cy, Color color)
    {
        using var pen = new Pen(color, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLine(pen, cx - 5f, cy + 5f, cx + 4f, cy - 4f);
        g.DrawLine(pen, cx + 4f, cy - 4f, cx + 6f, cy - 2f);
        g.DrawLine(pen, cx - 6f, cy + 6f, cx - 3f, cy + 5f);
    }

    private static void DrawBulbIcon(Graphics g, float cx, float cy, Color color)
    {
        using var pen = new Pen(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawEllipse(pen, cx - 5.5f, cy - 7.5f, 11f, 11f);
        g.DrawLine(pen, cx - 2.5f, cy + 3.5f, cx - 2.5f, cy + 7f);
        g.DrawLine(pen, cx + 2.5f, cy + 3.5f, cx + 2.5f, cy + 7f);
        g.DrawLine(pen, cx - 2.5f, cy + 7f, cx + 2.5f, cy + 7f);
    }
}
