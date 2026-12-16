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
    private string _drawerText = "Đang chờ…";
    private string _hintText = "___ ___";
    private HintMode _mode = HintMode.GuesserHint;

    public HintPill()
    {
        CornerRadius = 21;
        FillColor = Color.FromArgb(47, 46, 148);
        BorderColor = Color.FromArgb(201, 196, 255);
        BorderWidth = 1.5f;
        ForeColor = Color.White;
        Font = Draw___Guess.Theme.FontLoader.GetFont(10f, FontStyle.Bold);
        Size = new Size(520, 42);
    }

    [Category("DrawGuess"), DefaultValue("Đang chờ…")]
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
        float innerW = Math.Max(40f, Width - pad * 2f);
        float innerH = Math.Max(10f, Height - pad * 2f);
        float leftW = innerW * 0.5f;

        // Left pink pill
        var leftRect = new RectangleF(pad, pad, leftW, innerH);
        using (var leftPath = CreateRoundedPath(leftRect, Math.Max(0f, CornerRadius - 1f)))
        using (var pinkBrush = new SolidBrush(Color.FromArgb(232, 139, 235)))
        {
            g.FillPath(pinkBrush, leftPath);
        }

        const TextFormatFlags textFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        const float iconSize = 16f;
        const float iconGap = 8f;
        const float sideMargin = 14f;

        // Pen icon + drawer text centered in left half
        float maxLeftTextW = Math.Max(20f, leftW - sideMargin * 2f - iconSize - iconGap);
        int leftTextW = Math.Min((int)maxLeftTextW, TextRenderer.MeasureText(g, _drawerText, Font, new Size((int)maxLeftTextW, (int)innerH), textFlags).Width);
        float leftGroupW = iconSize + iconGap + leftTextW;
        float leftStartX = leftRect.Left + (leftW - leftGroupW) / 2f;
        DrawPenIcon(g, leftStartX + iconSize / 2f, Height / 2f, Color.White);
        var leftTextRect = new Rectangle((int)(leftStartX + iconSize + iconGap), (int)pad, leftTextW + 4, (int)innerH);
        TextRenderer.DrawText(g, _drawerText, Font, leftTextRect, Color.White, textFlags);

        // Bulb icon + hint text centered in right half
        string rightText = _mode switch
        {
            HintMode.DrawerPicking => "Từ cần đoán",
            HintMode.GuesserHint => _hintText,
            HintMode.DrawerWord => _hintText,
            HintMode.Hidden => "######",
            _ => "######"
        };

        float rightW = innerW - leftW;
        float maxRightTextW = Math.Max(20f, rightW - sideMargin * 2f - iconSize - iconGap);
        int rightTextW = Math.Min((int)maxRightTextW, TextRenderer.MeasureText(g, rightText, Font, new Size((int)maxRightTextW, (int)innerH), textFlags).Width);
        float rightGroupW = iconSize + iconGap + rightTextW;
        float rightStartX = leftRect.Right + (rightW - rightGroupW) / 2f;
        DrawBulbIcon(g, rightStartX + iconSize / 2f, Height / 2f, Color.FromArgb(250, 204, 21));
        var rightTextRect = new Rectangle((int)(rightStartX + iconSize + iconGap), (int)pad, rightTextW + 4, (int)innerH);
        TextRenderer.DrawText(g, rightText, Font, rightTextRect, Color.White, textFlags);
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
