using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

/// <summary>
/// Nút avatar tròn hiển thị icon mặt cười với màu sắc.
/// Dùng cho header bar và player list.
/// </summary>
public class AvatarIcon : Control
{
    private Color _avatarColor = Color.Gold;
    private bool _isDrawer;
    private bool _showCrown;
    private int _score;
    private string _playerName = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AvatarColor
    {
        get => _avatarColor;
        set { _avatarColor = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsDrawer
    {
        get => _isDrawer;
        set { _isDrawer = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowCrown
    {
        get => _showCrown;
        set { _showCrown = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Score
    {
        get => _score;
        set { _score = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PlayerName
    {
        get => _playerName;
        set { _playerName = value; Invalidate(); }
    }

    public AvatarIcon()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(36, 36);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        GraphicsHelper.SetHighQuality(g);

        float size = Math.Min(Width, Height) - 2;
        float x = (Width - size) / 2f;
        float y = (Height - size) / 2f;

        // Vòng tròn avatar
        using var brush = new SolidBrush(_avatarColor);
        g.FillEllipse(brush, x, y, size, size);

        // Mắt
        float eyeY = y + size * 0.32f;
        float eyeSize = size * 0.16f;
        float pupilSize = eyeSize * 0.55f;

        using var eyeBrush = new SolidBrush(Color.White);
        g.FillEllipse(eyeBrush, x + size * 0.25f, eyeY, eyeSize, eyeSize * 1.2f);
        g.FillEllipse(eyeBrush, x + size * 0.58f, eyeY, eyeSize, eyeSize * 1.2f);

        using var pupilBrush = new SolidBrush(Color.Black);
        g.FillEllipse(pupilBrush, x + size * 0.28f, eyeY + eyeSize * 0.25f, pupilSize, pupilSize);
        g.FillEllipse(pupilBrush, x + size * 0.61f, eyeY + eyeSize * 0.25f, pupilSize, pupilSize);

        // Miệng
        using var mouthPen = new Pen(Color.White, size * 0.06f);
        g.DrawArc(mouthPen, x + size * 0.25f, y + size * 0.45f, size * 0.5f, size * 0.3f, 0, 180);

        // Drawer indicator (bút chì)
        if (_isDrawer)
        {
            using var penIcon = new Pen(Color.White, 2f);
            float px = x + size - 4;
            float py = y + size - 4;
            g.DrawLine(penIcon, px - 6, py, px, py - 6);
            g.DrawLine(penIcon, px, py - 6, px - 2, py - 8);
        }
    }

    /// <summary>Vẽ avatar nhỏ inline (static helper cho danh sách).</summary>
    public static void DrawSmallAvatar(Graphics g, Color color, float x, float y, float size)
    {
        using var brush = new SolidBrush(color);
        g.FillEllipse(brush, x, y, size, size);

        float eyeY = y + size * 0.32f;
        float eyeSize = size * 0.16f;
        float pupilSize = eyeSize * 0.5f;

        using var eyeBrush = new SolidBrush(Color.White);
        g.FillEllipse(eyeBrush, x + size * 0.25f, eyeY, eyeSize, eyeSize * 1.2f);
        g.FillEllipse(eyeBrush, x + size * 0.58f, eyeY, eyeSize, eyeSize * 1.2f);

        using var pupilBrush = new SolidBrush(Color.Black);
        g.FillEllipse(pupilBrush, x + size * 0.28f, eyeY + eyeSize * 0.2f, pupilSize, pupilSize);
        g.FillEllipse(pupilBrush, x + size * 0.61f, eyeY + eyeSize * 0.2f, pupilSize, pupilSize);

        using var mouthPen = new Pen(Color.White, size * 0.05f);
        g.DrawArc(mouthPen, x + size * 0.25f, y + size * 0.45f, size * 0.5f, size * 0.3f, 0, 180);
    }
}
