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

public sealed record GameStartedNotification(
    Guid MatchId,
    Guid RoomId,
    int TotalRounds,
    IReadOnlyList<PlayerScore> Scores
);

public sealed record RoundStartedNotification(
    Guid RoomId,
    int RoundNumber,
    int TotalRounds,
    Guid DrawerId,
    string DrawerUsername,
    string HintMask
);

public sealed record SecretWordAssignedNotification(
    Guid RoomId,
    int RoundNumber,
    string SecretWord
);

public sealed record GuessReceivedNotification(
    Guid RoomId,
    Guid SenderId,
    string SenderUsername,
    string Text,
    bool IsCorrect
);

public sealed record RoundEndedNotification(
    Guid RoomId,
    int RoundNumber,
    string RevealedWord,
    IReadOnlyList<PlayerScore> Scores
);

public interface IGameNotifier
{
    Task NotifyGameStartedAsync(
        GameStartedNotification notification,
        CancellationToken ct = default);

    Task NotifyRoundStartedAsync(
        RoundStartedNotification notification,
        CancellationToken ct = default);

    Task NotifySecretWordAssignedAsync(
        Guid drawerId,
        SecretWordAssignedNotification notification,
        CancellationToken ct = default);

    Task NotifyDrawingReceivedAsync(
        Guid roomId,
        Guid drawerId,
        DrawingStroke stroke,
        CancellationToken ct = default);

    Task NotifyGuessReceivedAsync(
        GuessReceivedNotification notification,
        CancellationToken ct = default);

    Task NotifyScoreUpdatedAsync(
        Guid roomId,
        IReadOnlyList<PlayerScore> scores,
        CancellationToken ct = default);

    Task NotifyRoundEndedAsync(
        RoundEndedNotification notification,
        CancellationToken ct = default);

    Task NotifyGameOverAsync(
        GameOverResult result,
        CancellationToken ct = default);
}
