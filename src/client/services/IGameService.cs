using System;
using System.Threading.Tasks;
using Draw___Guess.Controls;

namespace Draw___Guess.Services;

public interface IGameService
{
    event Action<Stroke>? StrokeReceived;
    event Action<DrawerRoundStartPayload>? DrawerRoundStarted;
    event Action<GuesserRoundStartPayload>? GuesserRoundStarted;

    void SendStroke(Stroke s);
    Task StartRoundAsync(RoomSettings settings, string drawerName, bool isLocalPlayerDrawer, string? selectedWord = null);
    Task<bool> SubmitGuessAsync(string text);
}
