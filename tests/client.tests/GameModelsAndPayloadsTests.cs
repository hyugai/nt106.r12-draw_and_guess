using System.Drawing;
using System.Text.Json;
using Draw___Guess.Controls;
using Draw___Guess.Models;
using Draw___Guess.Services;

namespace client.tests;

public class GameModelsAndPayloadsTests
{
    [Fact]
    public void RoomSettings_HasExpectedDefaults()
    {
        var settings = new RoomSettings();

        Assert.Equal(8, settings.MaxPlayers);
        Assert.Equal("Tiếng Việt", settings.Language);
        Assert.Equal(80, settings.DrawTimeSeconds);
        Assert.Equal(3, settings.Rounds);
        Assert.Equal("Bình thường", settings.GameMode);
        Assert.Equal(3, settings.WordCount);
        Assert.Equal(2, settings.HintsCount);
        Assert.Equal(string.Empty, settings.CustomWords);
        Assert.False(settings.OnlyCustomWords);
    }

    [Fact]
    public void RoundStartPayloads_SerializeWithExpectedJsonPropertyNames()
    {
        var drawer = new DrawerRoundStartPayload { Word = "CON MÈO", HintDisplay = "CON MÈO" };
        var guesser = new GuesserRoundStartPayload { WordLength = [3, 3], HintDisplay = "_ _ _   _ _ _" };

        string drawerJson = JsonSerializer.Serialize(drawer);
        string guesserJson = JsonSerializer.Serialize(guesser);

        Assert.Contains("\"role\":\"drawer\"", drawerJson);
        Assert.Contains("\"word\":\"CON M\\u00C8O\"", drawerJson);
        Assert.Contains("\"hintDisplay\":\"CON M\\u00C8O\"", drawerJson);

        Assert.Contains("\"role\":\"guesser\"", guesserJson);
        Assert.Contains("\"wordLength\":[3,3]", guesserJson);
        Assert.Contains("\"hintDisplay\":\"_ _ _   _ _ _\"", guesserJson);
    }

    [Fact]
    public void DrawPayloadsAndModels_HaveExpectedDefaultsAndEnumValues()
    {
        Assert.Equal(0, (int)Draw___Guess.Models.DrawTool.Pen);
        Assert.Equal(1, (int)Draw___Guess.Models.DrawTool.Eraser);
        Assert.Equal(2, (int)Draw___Guess.Models.DrawTool.Fill);

        var strokePayload = new DrawStrokePayload();
        Assert.Equal(Draw___Guess.Models.DrawTool.Pen, strokePayload.Tool);

        var stroke = new Stroke();
        Assert.Equal(Draw___Guess.Controls.DrawTool.Pen, stroke.Tool);
        Assert.Equal(Color.Black, stroke.Color);
        Assert.Equal(4f, stroke.Size);
        Assert.Empty(stroke.Points);

        var roomInfo = new RoomInfo();
        Assert.Equal(string.Empty, roomInfo.RoomId);
        Assert.Equal(8, roomInfo.MaxPlayers);
        Assert.False(roomInfo.HasPassword);
        Assert.False(roomInfo.IsPlaying);

        var modelPlayer = new Draw___Guess.Models.PlayerInfo();
        Assert.Equal(string.Empty, modelPlayer.Id);
        Assert.Equal(0, modelPlayer.Score);
        Assert.False(modelPlayer.IsDrawer);
    }
}
