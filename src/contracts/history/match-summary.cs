namespace contracts.history;

public sealed record MatchSummary(
    Guid MatchId,
    Guid RoomId,
    DateTimeOffset CompletedAt,
    int PlayerCount,
    int PersonalScore
);
