using System.Windows.Forms;
using contracts.gameplay;
using Draw___Guess.Controls;
using Draw___Guess.Room;
using ThemePalette = Draw___Guess.Theme.Theme;

namespace client.tests;

public sealed class GameOverDialogTests
{
    private static void RunOnSta(Action action)
    {
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                captured = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (captured is not null)
            throw new InvalidOperationException("STA UI test failed.", captured);
    }

    private static IEnumerable<T> Descendants<T>(Control root) where T : Control
    {
        foreach (Control child in root.Controls)
        {
            if (child is T match)
                yield return match;

            foreach (var nested in Descendants<T>(child))
                yield return nested;
        }
    }

    [Fact]
    public void RankPlayers_SortsByScoreDescending_AndHandlesTies()
    {
        var alice = new PlayerScore(Guid.NewGuid(), "alice", 250);
        var bob = new PlayerScore(Guid.NewGuid(), "bob", 250);
        var carol = new PlayerScore(Guid.NewGuid(), "carol", 120);
        var dave = new PlayerScore(Guid.NewGuid(), "dave", 80);

        var ranked = GameOverDialog.RankPlayers([dave, bob, carol, alice]);

        Assert.Equal([1, 1, 3, 4], ranked.Select(r => r.Rank).ToArray());
        Assert.Equal(["alice", "bob", "carol", "dave"], ranked.Select(r => r.Player.Username).ToArray());
    }

    [Fact]
    public void GameOverDialog_RendersAvatarsCrownsNamesAndScores()
    {
        var p1 = new PlayerScore(Guid.Parse("01000000-0000-0000-0000-000000000001"), "moimimimoi", 250);
        var p2 = new PlayerScore(Guid.Parse("02000000-0000-0000-0000-000000000002"), "test", 230);
        var p3 = new PlayerScore(Guid.Parse("03000000-0000-0000-0000-000000000003"), "test2", 210);

        RunOnSta(() =>
        {
            using var dialog = new GameOverDialog([p3, p1, p2], p2.UserId);

            Assert.Equal("Kết quả trận đấu", dialog.Text);
            Assert.Equal(3, dialog.Rankings.Count);

            var avatars = Descendants<AvatarBox>(dialog).ToList();
            Assert.Equal(3, avatars.Count);
            Assert.Equal(ThemePalette.AvatarIndexForUser(p1.UserId), avatars[0].AvatarIndex);
            Assert.True(avatars[0].ShowCrown);
            Assert.Equal(ThemePalette.AvatarIndexForUser(p2.UserId), avatars[1].AvatarIndex);
            Assert.False(avatars[1].ShowCrown);
            Assert.Equal(ThemePalette.AvatarIndexForUser(p3.UserId), avatars[2].AvatarIndex);
            Assert.False(avatars[2].ShowCrown);

            var labels = Descendants<Label>(dialog).Select(l => l.Text).ToList();
            Assert.Contains("KẾT THÚC TRẬN ĐẤU", labels);
            Assert.Contains("#1", labels);
            Assert.Contains("#2", labels);
            Assert.Contains("#3", labels);
            Assert.Contains("moimimimoi", labels);
            Assert.Contains("test (Bạn)", labels);
            Assert.Contains("test2", labels);
            Assert.Contains("250 điểm", labels);
            Assert.Contains("230 điểm", labels);
            Assert.Contains("210 điểm", labels);
        });
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(1.25f)]
    [InlineData(1.5f)]
    public void GameOverDialog_RankAndScoreFitOnOneLine_WhenTextIsScaled(float scale)
    {
        RunOnSta(() =>
        {
            using var dialog = new GameOverDialog(
                [new PlayerScore(Guid.NewGuid(), "Anh_Nguyen_Hoang", 1200), new PlayerScore(Guid.NewGuid(), "test1", 105)],
                Guid.NewGuid());
            var labels = Descendants<Label>(dialog)
                .Where(l => l.Text.StartsWith('#') || l.Text.EndsWith(" điểm"))
                .ToList();
            Assert.Equal(4, labels.Count);

            foreach (var label in labels)
                label.Font = new System.Drawing.Font(label.Font.FontFamily, label.Font.Size * scale, label.Font.Style);
            dialog.CreateControl();
            dialog.PerformLayout();

            foreach (var label in labels)
            {
                var needed = TextRenderer.MeasureText(label.Text, label.Font, System.Drawing.Size.Empty, TextFormatFlags.NoPadding);
                Assert.True(label.Width >= needed.Width, $"'{label.Text}': {label.Width} < {needed.Width}");
                Assert.True(label.Parent!.ClientRectangle.Contains(label.Bounds), $"'{label.Text}' bị cắt");
            }
        });
    }
}
