using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using contracts.history;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace history.tests;

[Collection(HistoryDatabaseCollection.Name)]
public sealed class HistoryEndpointTests(HistoryDatabase database)
{
    private const string MatchesRoute = "/api/history/matches";
    private const string Issuer = "DrawGuess.History.Tests";
    private const string Audience = "DrawGuess.History.Tests.Client";

    [Fact]
    public async Task HistoryRoutes_RequireAuthentication()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var list = await client.GetAsync(MatchesRoute);
        using var details = await client.GetAsync($"{MatchesRoute}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, details.StatusCode);
    }

    [HistoryDatabaseFact]
    public async Task MatchDetails_ReturnsNotFoundForUnknownAndUnrelatedMatches()
    {
        var player = new MatchPlayerResult(Guid.NewGuid(), "player", 150);
        var ownMatch = HistoryDatabase.CreateMatch(DateTimeOffset.UtcNow, player);
        var unrelatedMatch = HistoryDatabase.CreateMatch(DateTimeOffset.UtcNow,
            new MatchPlayerResult(Guid.NewGuid(), "other_player", 200));
        await database.InsertMatchesAsync(ownMatch, unrelatedMatch);

        try
        {
            var key = RandomNumberGenerator.GetHexString(64);
            await using var factory = new WebApplicationFactory<Program>();
            await using var configured = factory.WithWebHostBuilder(builder =>
                builder.ConfigureAppConfiguration((_, configuration) =>
                    configuration.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:Default"] = HistoryDatabase.ConnectionString,
                        ["Jwt:Key"] = key,
                        ["Jwt:Issuer"] = Issuer,
                        ["Jwt:Audience"] = Audience
                    })));
            using var client = configured.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", CreateToken(player.UserId, key));

            var ownDetails = await client.GetFromJsonAsync<MatchDetails>($"{MatchesRoute}/{ownMatch.Id}");
            using var unrelated = await client.GetAsync($"{MatchesRoute}/{unrelatedMatch.Id}");
            using var unknown = await client.GetAsync($"{MatchesRoute}/{Guid.NewGuid()}");

            Assert.NotNull(ownDetails);
            Assert.Equal(player, Assert.Single(ownDetails.Players));
            Assert.Equal(HttpStatusCode.NotFound, unrelated.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        }
        finally
        {
            await database.DeleteMatchesAsync(ownMatch.Id, unrelatedMatch.Id);
        }
    }

    private static string CreateToken(Guid userId, string key) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Expires = DateTime.UtcNow.AddMinutes(5),
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId.ToString())]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)
        });
}
