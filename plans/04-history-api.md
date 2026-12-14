# Phase 4 — History API

## Step 17. Define public contracts

Under `src/contracts/history/`, create separate files `match-summary.cs`, `match-details.cs`, `i-history-service.cs` (each with the namespace below).
```csharp
namespace contracts.history;
public sealed record MatchSummary(Guid MatchId, Guid RoomId, DateTimeOffset CompletedAt,
    int PlayerCount, int PersonalScore);
public sealed record MatchDetails(Guid MatchId, Guid RoomId, DateTimeOffset CompletedAt,
    IReadOnlyList<MatchPlayerResult> Players);
public interface IHistoryService
{
    Task<IReadOnlyList<MatchSummary>> GetUserMatchesAsync(Guid userId, int page,
        int pageSize, CancellationToken ct = default);
    Task<MatchDetails?> GetMatchAsync(Guid userId, Guid matchId, CancellationToken ct = default);
}
```

## Step 18. Implement `src/modules/history/implementation/history-service.cs`

```csharp
using contracts.history;
using Microsoft.EntityFrameworkCore;
namespace history.implementation;
internal sealed class HistoryService(HistoryDbContext db) : IHistoryService
{
    public async Task<IReadOnlyList<MatchSummary>> GetUserMatchesAsync(Guid userId,
        int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Clamp(page, 1, 10000);
        pageSize = Math.Clamp(pageSize, 1, 100);
        return await db.MatchPlayers.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Match.CompletedAt).ThenBy(p => p.MatchId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new MatchSummary(p.MatchId, p.Match.RoomId,
                p.Match.CompletedAt, p.Match.Players.Count, p.FinalScore)).ToListAsync(ct);
    }
    public async Task<MatchDetails?> GetMatchAsync(Guid userId, Guid matchId,
        CancellationToken ct = default)
    {
        return await db.Matches.AsNoTracking()
            .Where(m => m.Id == matchId && m.Players.Any(p => p.UserId == userId))
            .Select(m => new MatchDetails(m.Id, m.RoomId, m.CompletedAt,
                m.Players.OrderByDescending(p => p.FinalScore).ThenBy(p => p.UserId)
                .Select(p => new MatchPlayerResult(p.UserId, p.Username, p.FinalScore)).ToList()))
            .FirstOrDefaultAsync(ct);
    }
}
```
In `history-module.cs` register `services.AddScoped<IHistoryService, HistoryService>();`.
Read-only projections avoid exposing entities; filters enforce ownership; pagination limits query size.

## Step 19. Implement REST endpoints

`src/server/endpoints/history-endpoints.cs`:
```csharp
using System.Security.Claims;
using contracts.history;
namespace server.endpoints;
public static class HistoryEndpoints
{
    public static IEndpointRouteBuilder MapHistoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/history").RequireAuthorization();
        group.MapGet("/matches", async (ClaimsPrincipal user, IHistoryService history,
            CancellationToken ct, int page = 1, int pageSize = 20) =>
        {
            if (!TryGetUserId(user, out var userId)) return Results.Unauthorized();
            return Results.Ok(await history.GetUserMatchesAsync(userId, page, pageSize, ct));
        });
        group.MapGet("/matches/{matchId:guid}", async (Guid matchId, ClaimsPrincipal user,
            IHistoryService history, CancellationToken ct) =>
        {
            if (!TryGetUserId(user, out var userId)) return Results.Unauthorized();
            var match = await history.GetMatchAsync(userId, matchId, ct);
            return match is null ? Results.NotFound() : Results.Ok(match);
        });
        return app;
    }
    private static bool TryGetUserId(ClaimsPrincipal user, out Guid userId) =>
        Guid.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? user.FindFirst("sub")?.Value, out userId);
}
```
The current server registers authorization services. JWT authentication wiring and History routes are pending. Once Hoàng Anh registers JWT authentication, import `server.endpoints` in `src/server/Program.cs` and add the middleware and route mapping before `app.Run()`.
```csharp
app.UseAuthentication();
app.UseAuthorization();
app.MapHistoryEndpoints();
```
Agree on the JWT identifier claim and ensure authentication is registered.

## Step 20. Document and test API

| Method | Endpoint | Auth |
|---|---|---|
| GET | /api/history/matches?page=1&pageSize=20 | JWT |
| GET | /api/history/matches/{matchId} | JWT |

```bash
curl -H "Authorization: Bearer $TOKEN" \
  'http://localhost:8080/api/history/matches?page=1&pageSize=20'
```
Example response:
```json
[{"matchId":"6a93d407-e579-4531-aa50-17013f409eee","roomId":"0d542c67-0969-496b-80df-52d29ce71071","completedAt":"2026-12-06T05:00:00Z","playerCount":4,"personalScore":250}]
```
No public endpoint for inserting match history; Gameplay publishes events instead.

Acceptance: authenticated users see only their own matches; unrelated match details are unavailable.
