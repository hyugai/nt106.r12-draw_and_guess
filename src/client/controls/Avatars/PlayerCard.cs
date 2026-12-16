using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Draw___Guess.Controls;

[DesignerCategory("Code")]
[ToolboxItem(true)]
public class PlayerCard : RoundedPanel
{
    private string _playerName = "Nhóm 6";
    private int _avatarIndex = 5;
    private bool _isDrawing;
    private bool _isSelf;
    private bool _isHost;
    private int _score;
    private bool _hasGuessed;
    private bool _showScore;
    private Color? _avatarBgColor;

    public PlayerCard()
    {
        CornerRadius = 16;
        FillColor = Color.FromArgb(47, 46, 148);
        BorderColor = Color.FromArgb(201, 196, 255);
        BorderWidth = 1.5f;
        ForeColor = Color.White;
        Font = Draw___Guess.Theme.FontLoader.GetFont(9.5f, FontStyle.Bold);
        Size = new Size(172, 50);
    }

    [Category("DrawGuess"), DefaultValue("Nhóm 6")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string PlayerName
    {
        get => _playerName;
        set { _playerName = value ?? string.Empty; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(5)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int AvatarIndex
    {
        get => _avatarIndex;
        set { _avatarIndex = ((value % AvatarBox.IconPoolCount) + AvatarBox.IconPoolCount) % AvatarBox.IconPoolCount; Invalidate(); }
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
    public bool IsDrawing
    {
        get => _isDrawing;
        set
        {
            _isDrawing = value;
            FillColor = value ? Color.FromArgb(232, 139, 235) : Color.FromArgb(47, 46, 148);
            BorderColor = value ? Color.White : Color.FromArgb(201, 196, 255);
            Invalidate();
        }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsSelf
    {
        get => _isSelf;
        set { _isSelf = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsHost
    {
        get => _isHost;
        set { _isHost = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Score
    {
        get => _score;
        set { _score = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool HasGuessed
    {
        get => _hasGuessed;
        set { _hasGuessed = value; Invalidate(); }
    }

    [Category("DrawGuess"), DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowScore
    {
        get => _showScore;
        set { _showScore = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int avatarSize = Math.Max(22, Math.Min(34, Height - 14));
        var avatarRect = new RectangleF(10f, (Height - avatarSize) / 2f, avatarSize, avatarSize);
        AvatarBox.DrawAvatar(g, avatarRect, _avatarIndex, _isHost, Color.White, 1.5f, _avatarBgColor);

        int rightReserve = _hasGuessed ? 28 : 8;
        int textX = (int)avatarRect.Right + 9;
        int textW = Math.Max(20, Width - textX - rightReserve);

        string displayName = _isSelf ? $"{_playerName} (Bạn)" : _playerName;

        if (_showScore)
        {
            var nameRect = new Rectangle(textX, 6, textW, (Height - 12) / 2 + 2);
            TextRenderer.DrawText(g, displayName, Font, nameRect, Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            using var scoreFont = new Font(Font.FontFamily, Math.Max(7.5f, Font.Size - 1.5f), FontStyle.Regular, GraphicsUnit.Point);
            var scoreRect = new Rectangle(textX, Height / 2 - 1, textW, (Height - 10) / 2);
            Color scoreColor = _isDrawing ? Color.White : Color.FromArgb(201, 196, 255);
            TextRenderer.DrawText(g, $"{_score} điểm", scoreFont, scoreRect, scoreColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        else
        {
            var nameRect = new Rectangle(textX, 0, textW, Height);
            TextRenderer.DrawText(g, displayName, Font, nameRect, Color.White,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        if (_hasGuessed)
        {
            float badgeSize = 18f;
            float bx = Width - badgeSize - 9f;
            float by = (Height - badgeSize) / 2f;
            using (var greenBrush = new SolidBrush(Color.FromArgb(34, 197, 94)))
                g.FillEllipse(greenBrush, bx, by, badgeSize, badgeSize);

            using var checkPen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(checkPen, new[]
            {
                new PointF(bx + 4.5f, by + badgeSize * 0.52f),
                new PointF(bx + badgeSize * 0.42f, by + badgeSize * 0.72f),
                new PointF(bx + badgeSize - 4.2f, by + badgeSize * 0.30f)
            });
        }
    }
}
