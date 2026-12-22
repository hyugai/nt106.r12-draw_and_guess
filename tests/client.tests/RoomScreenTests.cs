using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using contracts.auth;
using contracts.gameplay;
using contracts.rooms;
using Draw___Guess.Controls;
using Draw___Guess.Networking;
using Draw___Guess.Room;
using Draw___Guess.Services;
using Microsoft.AspNetCore.SignalR;

namespace client.tests;

public sealed class RoomScreenTests
{
    private static readonly Guid Me = Guid.NewGuid();

    private static void RunOnSta(Action action)
    {
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception exception) { captured = exception; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (captured is not null)
            throw new InvalidOperationException("STA UI test failed.", captured);
    }

    private static T Find<T>(Control root, string name) where T : Control
        => (T)root.Controls.Find(name, searchAllChildren: true).Single();

    private static Stroke Line() => new()
    {
        Tool = DrawTool.Pen, Color = Color.Black, Size = 4f,
        Points = [new PointF(0.1f, 0.1f), new PointF(0.5f, 0.5f)]
    };

    [Theory]
    [InlineData(700, 1)] // room for one column
    [InlineData(330, 2)] // the smallest window
    public void ToolPalette_ShowsEveryButton(int height, int columns)
    {
        RunOnSta(() =>
        {
            using var board = new UcGameBoard { Size = new Size(560, height) };
            board.CreateControl();
            board.SetState(HintMode.DrawerWord, "CAT", isDrawer: true);
            board.PerformLayout();

            var palette = Find<Control>(board, "pnlTools");
            var controls = palette.Controls.Cast<Control>().ToArray();
            Assert.All(controls, control => Assert.True(palette.ClientRectangle.Contains(control.Bounds),
                $"{control.Name} {control.Bounds} is outside {palette.ClientRectangle}"));
            for (var i = 0; i < controls.Length; i++)
                for (var j = i + 1; j < controls.Length; j++)
                    Assert.False(controls[i].Bounds.IntersectsWith(controls[j].Bounds),
                        $"{controls[i].Name} overlaps {controls[j].Name}");
            Assert.Equal(columns, controls.OfType<ToolButton>().Select(button => button.Left).Distinct().Count());
            Assert.All(controls.OfType<ToolButton>(), button => Assert.False(string.IsNullOrEmpty(button.AccessibleName)));
        });
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void ClearButton_AsksFirst(bool answer, int expectedRequests)
    {
        RunOnSta(() =>
        {
            using var board = new UcGameBoard { ConfirmClear = () => answer };
            board.Canvas.UseServerDrawing = true;
            board.SetState(HintMode.DrawerWord, "CAT", isDrawer: true);
            var requests = 0;
            board.Canvas.ClearRequested += () => requests++;

            typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(Find<ToolButton>(board, "btnClear"), [EventArgs.Empty]);

            Assert.Equal(expectedRequests, requests);
        });
    }

    [Theory]
    [InlineData(1536, 864)]
    [InlineData(1024, 615)]
    [InlineData(900, 520)]
    public void TopBar_NothingOverlapsInLobby(int width, int height)
    {
        RunOnSta(() =>
        {
            using var ui = new WindowsFormsSynchronizationContext();
            var connection = new GameConnection(new Uri("http://localhost:5"),
                new AuthResult(Me, "Nguyen_Thi_Thanh_Huy", "token", DateTimeOffset.UtcNow.AddHours(1)), ui);
            var room = new RoomSnapshot(Guid.NewGuid(), "Phòng của Nguyen_Thi_Thanh_Huy", Me, 8,
                [new(Me, "Nguyen_Thi_Thanh_Huy")], false, 3);
            using var form = new FormRoom(connection, room, [])
            {
                StartPosition = FormStartPosition.Manual, Location = new Point(-9000, 0), ShowInTaskbar = false
            };
            form.Show();
            form.WindowState = FormWindowState.Normal;
            form.Location = new Point(-9000, 0);
            form.Size = form.LogicalToDeviceUnits(new Size(width, height));

            var bar = Find<Control>(form, "pnlTop");
            var parts = bar.Controls.Cast<Control>().OrderBy(control => control.Left).ToArray();
            Assert.Equal(4, parts.Length);
            for (var i = 1; i < parts.Length; i++)
                Assert.True(parts[i - 1].Right <= parts[i].Left,
                    $"{parts[i - 1].Name} {parts[i - 1].Bounds} covers {parts[i].Name} {parts[i].Bounds}");
            Assert.True(parts[^1].Right <= bar.ClientSize.Width);

            var info = Find<Control>(form, "pnlRoomInfo");
            Assert.True(Find<Control>(form, "lblRound").Right <= info.Width);
            Assert.True(Find<Control>(form, "lblPlayers").Right <= Find<Control>(form, "lblTime").Left);
        });
    }

    [Fact]
    public void PendingStrokes_AreConfirmedInOrderAndDroppedOnClear()
    {
        using var canvas = new DrawingCanvas { UseServerDrawing = true };
        Stroke first = Line(), second = Line(), third = Line();
        canvas.AddPending(first);
        canvas.AddPending(second);
        canvas.AddPending(third);
        Assert.False(canvas.CanUndo); // only confirmed strokes can be undone

        canvas.ConfirmOldestPending();
        canvas.RemovePending(first); // already confirmed: no effect
        Assert.Equal(2, canvas.PendingCount);
        canvas.RemovePending(third); // rejected by the server
        Assert.Equal(1, canvas.PendingCount);

        canvas.Clear();
        Assert.Equal(0, canvas.PendingCount);
        canvas.ConfirmOldestPending();
        Assert.Equal(0, canvas.PendingCount);
    }

    [Theory]
    [InlineData("An unexpected error occurred invoking 'JoinRoom' on the server. HubException: Phòng đã đầy.", "Phòng đã đầy.")]
    [InlineData("An unexpected error occurred invoking 'JoinRoom' on the server.", "Không thể hoàn tất yêu cầu tới máy chủ. Vui lòng thử lại.")]
    public void HubErrors_AreShownWithoutTheEnglishPrefix(string message, string expected)
        => Assert.Equal(expected, ServerRequestException.Describe(new HubException(message)));

    [Fact]
    public void RoundSummary_ShowsAnswerAndTopThree()
    {
        PlayerScore Score(string name, int points) => new(Guid.NewGuid(), name, points);
        var ended = new RoundEndedNotification(Guid.NewGuid(), 2, "CON MÈO",
            [Score("An", 50), Score("Binh", 180), Score("Chi", 100), Score("Dung", 0)]);

        Assert.Equal("Hết vòng 2. Đáp án: CON MÈO. Dẫn đầu: Binh 180, Chi 100, An 50", FormRoom.DescribeRound(ended));
    }

    [Fact]
    public void RememberedAccount_SavesOnlyWhileWanted()
    {
        var folder = Path.Combine(Path.GetTempPath(), $"draw-guess-{Guid.NewGuid():N}");
        var account = new RememberedAccount(Path.Combine(folder, "account.txt"));
        try
        {
            Assert.Null(account.Load());
            account.Save(" Hoang_Anh ");
            Assert.Equal("Hoang_Anh", account.Load());
            account.Save(null);
            Assert.Null(account.Load());
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
