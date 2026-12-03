using System.Drawing;
using System.Text;
using System.Text.Json;
using Draw___Guess.Controls;
using Draw___Guess.Models;
using Draw___Guess.Services;

namespace client.tests;

public class MockGameServiceTests
{
    [Fact]
    public void SendStroke_InvokesStrokeReceivedWithSameStroke()
    {
        var game = new MockGameService();
        Stroke? received = null;
        game.StrokeReceived += s => received = s;

        var stroke = new Stroke
        {
            Tool = Draw___Guess.Controls.DrawTool.Pen,
            Color = Color.Red,
            Size = 8f,
            Points = [new PointF(10, 20), new PointF(30, 40)]
        };

        game.SendStroke(stroke);

        Assert.Same(stroke, received);
    }

    [Fact]
    public async Task StartRoundAsync_AsDrawer_FiresDrawerRoundStartedOnly()
    {
        var game = new MockGameService();
        DrawerRoundStartPayload? drawerPayload = null;
        GuesserRoundStartPayload? guesserPayload = null;

        game.DrawerRoundStarted += p => drawerPayload = p;
        game.GuesserRoundStarted += p => guesserPayload = p;

        await game.StartRoundAsync(new RoomSettings(), "Alice", isLocalPlayerDrawer: true, selectedWord: "  con   mèo ");

        Assert.NotNull(drawerPayload);
        Assert.Null(guesserPayload);
        Assert.Equal("drawer", drawerPayload!.Role);
        Assert.Equal("CON MÈO", drawerPayload.Word);
        Assert.Equal("CON MÈO", drawerPayload.HintDisplay);
    }

    [Fact]
    public async Task StartRoundAsync_AsGuesser_FiresGuesserPayloadWithoutSecretWord()
    {
        var game = new MockGameService();
        DrawerRoundStartPayload? drawerPayload = null;
        GuesserRoundStartPayload? guesserPayload = null;

        game.DrawerRoundStarted += p => drawerPayload = p;
        game.GuesserRoundStarted += p => guesserPayload = p;

        var settings = new RoomSettings { HintsCount = 1 };
        await game.StartRoundAsync(settings, "Alice", isLocalPlayerDrawer: false, selectedWord: "CON MÈO");

        Assert.Null(drawerPayload);
        Assert.NotNull(guesserPayload);
        Assert.Equal("guesser", guesserPayload!.Role);
        Assert.Equal([3, 3], guesserPayload.WordLength);
        Assert.DoesNotContain("CON MÈO", guesserPayload.HintDisplay, StringComparison.OrdinalIgnoreCase);

        string json = JsonSerializer.Serialize(guesserPayload);
        Assert.DoesNotContain("CON MÈO", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateRoundStartPayloadForRole_ReturnsRoleSpecificPayload()
    {
        var game = new MockGameService();
        await game.StartRoundAsync(new RoomSettings { HintsCount = 0 }, "Alice", isLocalPlayerDrawer: false, selectedWord: "QUẢ TÁO");

        var drawerObj = Assert.IsType<DrawerRoundStartPayload>(game.CreateRoundStartPayloadForRole(isDrawer: true));
        var guesserObj = Assert.IsType<GuesserRoundStartPayload>(game.CreateRoundStartPayloadForRole(isDrawer: false));

        Assert.Equal("QUẢ TÁO", drawerObj.Word);
        Assert.Equal([3, 3], guesserObj.WordLength);
        Assert.Equal("_ _ _   _ _ _", guesserObj.HintDisplay);
    }

    [Fact]
    public async Task StartRoundAsync_OnlyCustomWords_PicksFromCustomPool()
    {
        var game = new MockGameService();
        DrawerRoundStartPayload? payload = null;
        game.DrawerRoundStarted += p => payload = p;

        var settings = new RoomSettings
        {
            OnlyCustomWords = true,
            CustomWords = "ALPHA, BETA ; GAMMA"
        };

        await game.StartRoundAsync(settings, "Host", isLocalPlayerDrawer: true);

        Assert.NotNull(payload);
        Assert.Contains(payload!.Word, new[] { "ALPHA", "BETA", "GAMMA" });
    }

    [Fact]
    public async Task SubmitGuessAsync_MatchesNormalizedCaseWhitespaceAndUnicode()
    {
        var game = new MockGameService();
        await game.StartRoundAsync(new RoomSettings(), "Drawer", isLocalPlayerDrawer: false, selectedWord: "CON MÈO");

        string formDGuess = "  con   mèo  ".Normalize(NormalizationForm.FormD);

        Assert.True(await game.SubmitGuessAsync("CON MÈO"));
        Assert.True(await game.SubmitGuessAsync(formDGuess));
        Assert.False(await game.SubmitGuessAsync("CON CHÓ"));
        Assert.False(await game.SubmitGuessAsync("   "));
    }
}
