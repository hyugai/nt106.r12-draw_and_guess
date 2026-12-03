namespace draw_and_guess.contracts.history;

public sealed record MatchPlayerResult(
    Guid UserId,
    string Username,
    int FinalScore
);

public sealed record MatchCompletedEvent(
    Guid MatchId,
    Guid RoomId,
    DateTimeOffset CompletedAt,
    IReadOnlyList<MatchPlayerResult> Players
);

public interface IMatchEventPublisher
{
    ValueTask PublishAsync(
        MatchCompletedEvent match,
        CancellationToken ct = default);
}
