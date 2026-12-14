namespace contracts.history;

public interface IHistoryService
{
    Task<IReadOnlyList<MatchSummary>> GetUserMatchesAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken ct = default);

    Task<MatchDetails?> GetMatchAsync(
        Guid userId,
        Guid matchId,
        CancellationToken ct = default);
}
