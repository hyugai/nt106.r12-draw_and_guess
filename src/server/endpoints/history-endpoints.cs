using System.Security.Claims;
using contracts.history;

namespace server.endpoints;

public static class HistoryEndpoints
{
    public static IEndpointRouteBuilder MapHistoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/history").RequireAuthorization();

        group.MapGet("/matches", async (
            ClaimsPrincipal user,
            IHistoryService history,
            CancellationToken ct,
            int page = 1,
            int pageSize = 20) =>
        {
            if (!TryGetUserId(user, out var userId))
            {
                return Results.Unauthorized();
            }

            var matches = await history.GetUserMatchesAsync(userId, page, pageSize, ct);
            return Results.Ok(matches);
        });

        group.MapGet("/matches/{matchId:guid}", async (
            Guid matchId,
            ClaimsPrincipal user,
            IHistoryService history,
            CancellationToken ct) =>
        {
            if (!TryGetUserId(user, out var userId))
            {
                return Results.Unauthorized();
            }

            var match = await history.GetMatchAsync(userId, matchId, ct);
            return match is null ? Results.NotFound() : Results.Ok(match);
        });

        return app;
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out Guid userId) =>
        Guid.TryParse(
            user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            out userId);
}
