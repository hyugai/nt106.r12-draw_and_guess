using contracts.gameplay;
using Draw___Guess.Controls;
using Draw___Guess.Theme;
using ThemePalette = Draw___Guess.Theme.Theme;

namespace Draw___Guess.Room;

internal sealed class GameOverDialog : Form
{
    private static readonly Color GoldFill = ColorTranslator.FromHtml("#FFF7D6");
    private static readonly Color GoldBorder = ColorTranslator.FromHtml("#F59E0B");
    private static readonly Color GoldInk = ColorTranslator.FromHtml("#B45309");

    private static readonly Color SilverFill = ColorTranslator.FromHtml("#F3F4F6");
    private static readonly Color SilverBorder = ColorTranslator.FromHtml("#9CA3AF");
    private static readonly Color SilverInk = ColorTranslator.FromHtml("#4B5563");

    private static readonly Color BronzeFill = ColorTranslator.FromHtml("#FFEDD5");
    private static readonly Color BronzeBorder = ColorTranslator.FromHtml("#FB923C");
    private static readonly Color BronzeInk = ColorTranslator.FromHtml("#C2410C");

    private static readonly Color SelfFill = ColorTranslator.FromHtml("#E6E2FF");
    private static readonly Color SubtitleInk = ColorTranslator.FromHtml("#6662A8");

    internal sealed record RankedPlayer(int Rank, PlayerScore Player);

    public IReadOnlyList<RankedPlayer> Rankings { get; }

    public GameOverDialog(IReadOnlyList<PlayerScore> scores, Guid currentUserId)
    {
        Rankings = RankPlayers(scores);

        Text = "Kết quả trận đấu";
        Icon = ThemePalette.AppIcon;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        BackColor = ThemePalette.Bg;
        Padding = new Padding(14);
        ClientSize = new Size(500, Math.Clamp(220 + Rankings.Count * 68, 360, 580));

        var card = ThemePalette.CreateCard(ThemePalette.Lavender, 22, new Padding(18, 16, 18, 14));

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            BackColor = Color.Transparent
        };

        var title = new Label
        {
            Text = "KẾT THÚC TRẬN ĐẤU",
            Dock = DockStyle.Top,
            ForeColor = ThemePalette.Ink,
            Font = FontLoader.GetFont(15f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var subtitle = new Label
        {
            Text = "Bảng xếp hạng chung cuộc",
            Dock = DockStyle.Top,
            ForeColor = SubtitleInk,
            Font = FontLoader.GetFont(9.5f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Chiều cao theo font thực tế để không cắt mất dấu tiếng Việt khi DPI cao.
        title.Height = title.PreferredHeight;
        subtitle.Height = subtitle.PreferredHeight;
        headerPanel.Height = title.Height + subtitle.Height + 6;

        headerPanel.Controls.Add(subtitle);
        headerPanel.Controls.Add(title);

        var listPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 6)
        };

        var stack = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = Rankings.Count,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent
        };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        for (var i = 0; i < Rankings.Count; i++)
        {
            var entry = Rankings[i];
            var isSelf = entry.Player.UserId == currentUserId;
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 66f));
            stack.Controls.Add(CreatePlayerRow(entry, isSelf), 0, i);
        }

        listPanel.Controls.Add(stack);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };

        var closeButton = ThemePalette.CreatePrimaryButton("Đóng", 136);
        closeButton.DialogResult = DialogResult.OK;
        actions.Controls.Add(closeButton);
        actions.Resize += (_, _) =>
        {
            var left = Math.Max(0, (actions.ClientSize.Width - closeButton.Width) / 2);
            closeButton.Margin = new Padding(left, 0, 0, 0);
        };

        card.Controls.Add(listPanel);
        card.Controls.Add(actions);
        card.Controls.Add(headerPanel);
        Controls.Add(card);

        AcceptButton = closeButton;
        CancelButton = closeButton;
        FontLoader.ApplyFont(this);
    }

    internal static IReadOnlyList<RankedPlayer> RankPlayers(IReadOnlyList<PlayerScore> scores)
    {
        var ordered = scores
            .OrderByDescending(p => p.Score)
            .ThenBy(p => p.Username, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var result = new List<RankedPlayer>(ordered.Count);
        for (var i = 0; i < ordered.Count; i++)
        {
            var rank = i > 0 && ordered[i].Score == ordered[i - 1].Score
                ? result[i - 1].Rank
                : i + 1;
            result.Add(new RankedPlayer(rank, ordered[i]));
        }

        return result;
    }

    private static Control CreatePlayerRow(RankedPlayer entry, bool isSelf)
    {
        var (fill, border, rankInk) = entry.Rank switch
        {
            1 => (GoldFill, GoldBorder, GoldInk),
            2 => (SilverFill, SilverBorder, SilverInk),
            3 => (BronzeFill, BronzeBorder, BronzeInk),
            _ when isSelf => (SelfFill, ThemePalette.Pink, ThemePalette.Ink),
            _ => (ThemePalette.White, ThemePalette.Border, ThemePalette.Ink)
        };

        var row = new RoundedPanel
        {
            BackColor = Color.Transparent,
            FillColor = fill,
            BorderColor = border,
            BorderWidth = entry.Rank == 1 || isSelf ? 2f : 1.5f,
            CornerRadius = 14,
            DrawShadow = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(2, 0, 2, 8),
            Padding = new Padding(10, 6, 14, 6)
        };

        var grid = new TableLayoutPanel
        {
            ColumnCount = 4,
            RowCount = 1,
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        // Cột hạng và điểm tự giãn theo chữ để không bị xuống dòng khi Windows phóng to (DPI cao).
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var rankLabel = new Label
        {
            Text = $"#{entry.Rank}",
            AutoSize = true,
            MinimumSize = new Size(38, 0),
            Anchor = AnchorStyles.None,
            ForeColor = rankInk,
            Font = FontLoader.GetFont(13f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };

        var avatar = new AvatarBox
        {
            Size = new Size(40, 40),
            AvatarIndex = ThemePalette.AvatarIndexForUser(entry.Player.UserId),
            ShowCrown = entry.Rank == 1,
            BorderColor = entry.Rank == 1 ? GoldBorder : ThemePalette.White,
            BorderWidth = 2f,
            Anchor = AnchorStyles.None
        };

        var nameLabel = new Label
        {
            Text = isSelf ? $"{entry.Player.Username} (Bạn)" : entry.Player.Username,
            Dock = DockStyle.Fill,
            ForeColor = ThemePalette.Ink,
            Font = FontLoader.GetFont(11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Padding = new Padding(4, 0, 4, 0),
            BackColor = Color.Transparent
        };

        var scoreLabel = new Label
        {
            Text = $"{entry.Player.Score} điểm",
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            ForeColor = entry.Rank == 1 ? GoldInk : ThemePalette.BgDeep,
            Font = FontLoader.GetFont(11.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.Transparent
        };

        grid.Controls.Add(rankLabel, 0, 0);
        grid.Controls.Add(avatar, 1, 0);
        grid.Controls.Add(nameLabel, 2, 0);
        grid.Controls.Add(scoreLabel, 3, 0);
        row.Controls.Add(grid);

        return row;
    }
}
