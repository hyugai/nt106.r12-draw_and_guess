using System.Reflection;
using System.Windows.Forms;
using contracts.auth;
using contracts.gameplay;
using contracts.rooms;
using Draw___Guess.Controls;
using Draw___Guess.Home;
using Draw___Guess.Networking;
using Draw___Guess.Room;

namespace client.tests;

public sealed class RoomHintUiTests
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
            throw captured;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void CreateRoomDialog_SelectingHintOption_SetsRequestInitialHintCount(int expectedHintCount)
    {
        RunOnSta(() =>
        {
            using var dialog = new CreateRoomDialog("Tester");
            dialog.CreateControl();
            dialog.PerformLayout();

            var comboBoxes = GetAllControls(dialog).OfType<ComboBox>().ToList();
            Assert.Equal(3, comboBoxes.Count);
            var hintsCombo = comboBoxes[1];
            Assert.Equal(4, hintsCombo.Items.Count);
            Assert.Equal(0, hintsCombo.SelectedIndex);

            hintsCombo.SelectedIndex = expectedHintCount;

            Assert.NotNull(dialog.AcceptButton);
            var onClick = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!;
            onClick.Invoke(dialog.AcceptButton, [EventArgs.Empty]);

            Assert.NotNull(dialog.Request);
            Assert.Equal(expectedHintCount, dialog.Request!.InitialHintCount);
        });
    }

    [Fact]
    public void CreateRoomDialog_HintComboItems_FitWithoutTruncationAndRowsFitInsideCard()
    {
        RunOnSta(() =>
        {
            using var dialog = new CreateRoomDialog("Tester");
            dialog.CreateControl();
            dialog.PerformLayout();

            var layout = GetAllControls(dialog).OfType<TableLayoutPanel>().Single();
            Assert.True(layout.Height >= 186, $"TableLayoutPanel height {layout.Height} is too small for 4 rows + padding (needs >= 186).");

            var comboBoxes = GetAllControls(dialog).OfType<ComboBox>().ToList();
            var hintsCombo = comboBoxes[1];
            Assert.True(hintsCombo.ClientSize.Width >= 200, $"Expected hints ComboBox width >= 200px, got {hintsCombo.ClientSize.Width}px.");
            int availableTextWidth = hintsCombo.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 12;

            foreach (var item in hintsCombo.Items)
            {
                string text = hintsCombo.GetItemText(item) ?? string.Empty;
                var measured = TextRenderer.MeasureText(text, hintsCombo.Font);
                Assert.True(
                    measured.Width <= availableTextWidth,
                    $"ComboBox item '{text}' measures {measured.Width}px which exceeds available width {availableTextWidth}px (combo width {hintsCombo.ClientSize.Width}px).");
            }
        });
    }

    [Fact]
    public void FormRoom_HintUpdatedNotification_UpdatesGuesserAndIgnoresDrawerAndStaleRounds()
    {
        RunOnSta(() =>
        {
            var roomId = Guid.NewGuid();
            var matchId = Guid.NewGuid();
            var drawerId = Guid.NewGuid();
            var guesserId = Guid.NewGuid();
            var room = new RoomSnapshot(
                roomId,
                "Test Room",
                drawerId,
                8,
                [new RoomPlayer(drawerId, "Drawer"), new RoomPlayer(guesserId, "Guesser"), new RoomPlayer(Guid.NewGuid(), "P3")],
                IsPlaying: false,
                RoundCount: 3,
                InitialHintCount: 1);

            using var syncContext = new WindowsFormsSynchronizationContext();
            var onNotification = typeof(FormRoom).GetMethod("OnNotification", BindingFlags.Instance | BindingFlags.NonPublic)!;

            // Guesser perspective
            {
                var session = new AuthResult(guesserId, "Guesser", "token", DateTimeOffset.UtcNow.AddHours(1));
                var connection = new GameConnection(new Uri("http://localhost:5000"), session, syncContext);
                using var form = new FormRoom(connection, room, []);
                form.CreateControl();

                var board = GetAllControls(form).OfType<UcGameBoard>().Single();

                onNotification.Invoke(form, [new GameStartedNotification(matchId, roomId, 3, [])]);
                onNotification.Invoke(form, [new RoundStartedNotification(roomId, 1, 3, drawerId, "Drawer", "A _ _ _ _", DateTimeOffset.UtcNow.AddSeconds(60))]);

                Assert.Equal(HintMode.GuesserHint, board.HintBar.Mode);
                Assert.Equal("A _ _ _ _", board.HintBar.HintText);

                // Valid progressive hint update for active round
                onNotification.Invoke(form, [new HintUpdatedNotification(roomId, 1, "A _ P _ _")]);
                Assert.Equal(HintMode.GuesserHint, board.HintBar.Mode);
                Assert.Equal("A _ P _ _", board.HintBar.HintText);

                // Wrong round number is ignored
                onNotification.Invoke(form, [new HintUpdatedNotification(roomId, 2, "A P P L E")]);
                Assert.Equal("A _ P _ _", board.HintBar.HintText);

                // Wrong room is ignored
                onNotification.Invoke(form, [new HintUpdatedNotification(Guid.NewGuid(), 1, "X X X X X")]);
                Assert.Equal("A _ P _ _", board.HintBar.HintText);

                // After round ends, late hint update is ignored
                onNotification.Invoke(form, [new RoundEndedNotification(roomId, 1, "APPLE", [])]);
                Assert.Equal(HintMode.Hidden, board.HintBar.Mode);
                onNotification.Invoke(form, [new HintUpdatedNotification(roomId, 1, "A P P _ _")]);
                Assert.Equal(HintMode.Hidden, board.HintBar.Mode);
            }

            // Drawer perspective
            {
                var session = new AuthResult(drawerId, "Drawer", "token", DateTimeOffset.UtcNow.AddHours(1));
                var connection = new GameConnection(new Uri("http://localhost:5000"), session, syncContext);
                using var form = new FormRoom(connection, room, []);
                form.CreateControl();

                var board = GetAllControls(form).OfType<UcGameBoard>().Single();

                onNotification.Invoke(form, [new GameStartedNotification(matchId, roomId, 3, [])]);
                onNotification.Invoke(form, [new RoundStartedNotification(roomId, 1, 3, drawerId, "Drawer", "A _ _ _ _", DateTimeOffset.UtcNow.AddSeconds(60))]);
                onNotification.Invoke(form, [new SecretWordAssignedNotification(roomId, 1, "APPLE")]);

                Assert.Equal(HintMode.DrawerWord, board.HintBar.Mode);
                Assert.Equal("APPLE", board.HintBar.HintText);
                Assert.False(board.Canvas.IsReadOnly);

                // Drawer must ignore HintUpdatedNotification
                onNotification.Invoke(form, [new HintUpdatedNotification(roomId, 1, "A _ P _ _")]);
                Assert.Equal(HintMode.DrawerWord, board.HintBar.Mode);
                Assert.Equal("APPLE", board.HintBar.HintText);
                Assert.False(board.Canvas.IsReadOnly);
            }
        });
    }

    private static IEnumerable<Control> GetAllControls(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var grandChild in GetAllControls(child))
                yield return grandChild;
        }
    }
}
