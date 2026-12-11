namespace contracts.history;

public sealed record MatchDetails(
    Guid MatchId,
    Guid RoomId,
    DateTimeOffset CompletedAt,
    IReadOnlyList<MatchPlayerResult> Players
);
