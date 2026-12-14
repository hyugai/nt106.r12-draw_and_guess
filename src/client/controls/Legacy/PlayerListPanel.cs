using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Draw___Guess.Models;

namespace Draw___Guess.Controls;

/// <summary>
/// Control hiển thị danh sách người chơi theo style thiết kế:
/// avatar mặt cười bo tròn, tên, điểm, icon bút cho drawer.
/// </summary>
public class PlayerListPanel : UserControl
{
    private List<PlayerInfo> _players = [];
    private int _maxPlayers = 8;
    private string _headerText = "Người chơi";

    private static readonly Color[] AvatarColors =
    [
        Color.Red, Color.OrangeRed, Color.Gold,
        Color.LimeGreen, Color.DodgerBlue, Color.DarkViolet,
        Color.HotPink, Color.Coral
    ];

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string HeaderText
    {
        get => _headerText;
        set { _headerText = value; Invalidate(); }
    }

    public PlayerListPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
        MinimumSize = new Size(120, 200);
    }

    public void UpdatePlayers(IEnumerable<PlayerInfo> players, int maxPlayers = 8)
    {
        _players = new List<PlayerInfo>(players);
        _maxPlayers = maxPlayers;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        GraphicsHelper.SetHighQuality(g);

        // ── Background panel bo góc ──
        var panelRect = new RectangleF(2, 2, Width - 4, Height - 4);
        using var panelPath = GraphicsHelper.CreateRoundedRectPath(panelRect, 18);
        using var panelBrush = new SolidBrush(Color.FromArgb(60, 255, 255, 255));
        g.FillPath(panelBrush, panelPath);

        // ── Header: "Người chơi (3/8)" ──
        float y = 12;
        using var headerFont = ThemeColors.GetFont(10f, FontStyle.Bold);
        using var headerBrush = new SolidBrush(ThemeColors.TextWhite);
        string headerStr = $"{_headerText}\n({_players.Count}/{_maxPlayers})";
        g.DrawString(headerStr, headerFont, headerBrush, 12, y);

        y += 50;

        // ── Danh sách người chơi ──
        using var nameFont = ThemeColors.GetFont(9.5f, FontStyle.Bold);
        using var nameBrush = new SolidBrush(ThemeColors.TextWhite);
        using var scoreBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
        using var scoreFont = ThemeColors.GetFont(8f);

        for (int i = 0; i < _players.Count; i++)
        {
            var player = _players[i];
            float itemY = y + i * 52;
            if (itemY + 48 > Height) break;

            // Item background bo góc
            var itemRect = new RectangleF(8, itemY, Width - 16, 46);
            using var itemPath = GraphicsHelper.CreateRoundedRectPath(itemRect, 12);
            using var itemBg = new SolidBrush(Color.FromArgb(50, 255, 255, 255));
            g.FillPath(itemBg, itemPath);

            // Avatar mặt cười
            Color avatarColor = AvatarColors[i % AvatarColors.Length];
            AvatarIcon.DrawSmallAvatar(g, avatarColor, 14, itemY + 5, 34);

            // Tên
            g.DrawString(player.Username, nameFont, nameBrush, 54, itemY + 6);

            // Điểm / Nhóm
            string scoreStr = player.IsHost ? "Nhóm " + (i + 1).ToString() : player.Score.ToString();
            g.DrawString(scoreStr, scoreFont, scoreBrush, 54, itemY + 25);

            // Icon bút nếu đang vẽ
            if (player.IsDrawer)
            {
                using var penDraw = new Pen(Color.Gold, 2f);
                float px = Width - 28;
                g.DrawLine(penDraw, px, itemY + 14, px + 10, itemY + 24);
                g.DrawLine(penDraw, px + 10, itemY + 24, px + 12, itemY + 28);
            }
        }
    }
}
