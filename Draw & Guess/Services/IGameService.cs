using System;
using System.Threading.Tasks;
using Draw___Guess.Controls;

namespace Draw___Guess.Services;

public interface IGameService
{
    event Action<Stroke>? StrokeReceived;
    void SendStroke(Stroke s);
    Task<bool> SubmitGuessAsync(string text);
}
