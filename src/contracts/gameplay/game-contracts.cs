namespace drawandguess.contracts.gameplay;

public sealed record DrawingPoint(
    float X,
    float Y
);

public sealed record DrawingStroke(
    DrawingPoint Start,
    DrawingPoint End,
    string Color,
    float Width
);

public sealed record PlayerScore(
    Guid UserId,
    string Username,
    int Score
);

public sealed record GameOverResult(
    Guid MatchId,
    Guid RoomId,
    IReadOnlyList<PlayerScore> Scores
);

public interface IGameService
{
    Task StartGameAsync(
        Guid roomId,
        Guid callerId,
        CancellationToken ct = default);

    Task SubmitGuessAsync(
        Guid roomId,
        Guid callerId,
        string guess,
        CancellationToken ct = default);

    Task SubmitDrawingAsync(
        Guid roomId,
        Guid callerId,
        DrawingStroke stroke,
        CancellationToken ct = default);
}
