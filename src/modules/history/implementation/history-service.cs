using contracts.history;
using Microsoft.EntityFrameworkCore;

namespace history.implementation;

internal sealed class HistoryService(HistoryDbContext db) : IHistoryService
{
    public async Task<IReadOnlyList<MatchSummary>> GetUserMatchesAsync(
        Guid userId,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        page = Math.Clamp(page, 1, 10000);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await db.MatchPlayers.AsNoTracking()
            .Where(player => player.UserId == userId)
            .OrderByDescending(player => player.Match.CompletedAt)
            .ThenBy(player => player.MatchId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(player => new MatchSummary(
                player.MatchId,
                player.Match.RoomId,
                player.Match.CompletedAt,
                player.Match.Players.Count,
                player.FinalScore))
            .ToListAsync(ct);
    }

    public Task<MatchDetails?> GetMatchAsync(
        Guid userId,
        Guid matchId,
        CancellationToken ct = default)
    {
        return db.Matches.AsNoTracking()
            .Where(match => match.Id == matchId && match.Players.Any(player => player.UserId == userId))
            .Select(match => new MatchDetails(
                match.Id,
                match.RoomId,
                match.CompletedAt,
                match.Players.OrderByDescending(player => player.FinalScore)
                    .ThenBy(player => player.UserId)
                    .Select(player => new MatchPlayerResult(
                        player.UserId,
                        player.Username,
                        player.FinalScore))
                    .ToList()))
            .FirstOrDefaultAsync(ct);
    }
}
