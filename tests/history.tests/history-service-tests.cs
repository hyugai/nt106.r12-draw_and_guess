using contracts.history;
using Microsoft.Extensions.DependencyInjection;

namespace history.tests;

[Collection(HistoryDatabaseCollection.Name)]
public sealed class HistoryServiceTests(HistoryDatabase database)
{
    [HistoryDatabaseFact]
    public async Task GetUserMatchesAsync_FiltersMembershipAndKeepsPageOrderStable()
    {
        var user = new MatchPlayerResult(Guid.NewGuid(), "player", 200);
        var other = new MatchPlayerResult(Guid.NewGuid(), "other_player", 100);
        var completedAt = DateTimeOffset.UtcNow;
        var tiedFirst = HistoryDatabase.CreateMatch(completedAt, user, other);
        var tiedSecond = HistoryDatabase.CreateMatch(completedAt, user with { FinalScore = 250 });
        var older = HistoryDatabase.CreateMatch(completedAt.AddDays(-1), user);
        var unrelated = HistoryDatabase.CreateMatch(completedAt.AddDays(1), other);
        await database.InsertMatchesAsync(tiedFirst, tiedSecond, older, unrelated);

        try
        {
            await using var scope = database.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IHistoryService>();
            var orderedIds = new[] { tiedFirst.Id, tiedSecond.Id }.Order().Append(older.Id).ToArray();

            var all = await service.GetUserMatchesAsync(user.UserId, page: 1, pageSize: 20);
            var firstPage = await service.GetUserMatchesAsync(user.UserId, page: 1, pageSize: 2);
            var secondPage = await service.GetUserMatchesAsync(user.UserId, page: 2, pageSize: 2);
            var emptyPage = await service.GetUserMatchesAsync(user.UserId, page: 3, pageSize: 2);

            Assert.Equal(orderedIds, all.Select(match => match.MatchId));
            Assert.Equal(orderedIds[..2], firstPage.Select(match => match.MatchId));
            Assert.Equal(older.Id, Assert.Single(secondPage).MatchId);
            Assert.Empty(emptyPage);
            var shared = Assert.Single(all, match => match.MatchId == tiedFirst.Id);
            Assert.Equal(2, shared.PlayerCount);
            Assert.Equal(200, shared.PersonalScore);
        }
        finally
        {
            await database.DeleteMatchesAsync(tiedFirst.Id, tiedSecond.Id, older.Id, unrelated.Id);
        }
    }

    [HistoryDatabaseFact]
    public async Task GetMatchAsync_ReturnsRankedPlayersOnlyToParticipants()
    {
        var lowerScore = new MatchPlayerResult(Guid.NewGuid(), "player", 100);
        var higherScore = new MatchPlayerResult(Guid.NewGuid(), "winner", 300);
        var match = HistoryDatabase.CreateMatch(DateTimeOffset.UtcNow, lowerScore, higherScore);
        await database.InsertMatchesAsync(match);

        try
        {
            await using var scope = database.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IHistoryService>();

            var details = await service.GetMatchAsync(lowerScore.UserId, match.Id);
            Assert.NotNull(details);
            Assert.Equal(match.Id, details.MatchId);
            Assert.Equal(match.RoomId, details.RoomId);
            Assert.Equal(new[] { higherScore, lowerScore }, details.Players.ToArray());
            Assert.Null(await service.GetMatchAsync(Guid.NewGuid(), match.Id));
            Assert.Null(await service.GetMatchAsync(lowerScore.UserId, Guid.NewGuid()));
        }
        finally
        {
            await database.DeleteMatchesAsync(match.Id);
        }
    }
}
