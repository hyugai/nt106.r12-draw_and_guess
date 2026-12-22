using System.Net;
using System.Net.Http.Json;
using System.Threading.Channels;
using System.Web;
using auth.tests.support;
using contracts.auth;
using contracts.gameplay;
using Draw___Guess.Networking;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace server.tests;

public sealed class GoogleSignInFlowTests
{
    [Fact]
    public async Task RemoteHttp_DisablesGoogleBeforeSendingAnything()
    {
        using var api = new ServerApi("http://game.example:8080");
        Assert.Null(await api.GetGoogleClientIdAsync());
        await Assert.ThrowsAsync<ServerRequestException>(() =>
            api.LoginWithGoogleAsync(new("unused", "unused", "http://127.0.0.1:12345/", "unused")));
    }

    [Fact]
    public async Task RemoteHttp_ServerHidesClientIdAndRefusesExchange()
    {
        var google = new FakeGoogle();
        await using var app = CreateServer(google, "Host=localhost;Database=unused", migrate: false);
        using var http = app.CreateClient();
        http.DefaultRequestHeaders.Host = "game.example";
        var config = await http.GetFromJsonAsync<GoogleSignInConfig>("/api/auth/google/config");
        Assert.Null(config!.ClientId);
        using var result = await http.PostAsJsonAsync("/api/auth/google/login",
            new GoogleLoginRequest("code", "verifier", "http://127.0.0.1:12345/", FakeGoogle.Nonce));
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        Assert.Empty(google.LastTokenRequest);
        var secure = await http.GetFromJsonAsync<GoogleSignInConfig>("https://game.example/api/auth/google/config");
        Assert.Equal(FakeGoogle.ClientId, secure!.ClientId);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ReturningGooglePlayer_CanReadMatchPlayedWithPasswordUsers()
    {
        await using var postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();
        await postgres.StartAsync();
        var google = new FakeGoogle();
        await using var app = CreateServer(google, postgres.GetConnectionString(), migrate: true);
        app.UseKestrel(0);
        using var client = app.CreateClient();
        Assert.True(client.BaseAddress!.IsLoopback);
        using var api = new ServerApi(client.BaseAddress.AbsoluteUri);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        var ct = timeout.Token;

        var first = await SignInAsync(api, google, ct);
        var other = await api.RegisterAsync("player02", "Example123", null);
        var third = await api.RegisterAsync("player03", "Example123", null);
        var result = await PlayMatchAsync(api.BaseAddress, first, other, third, ct);

        google.Claims["name"] = "Changed profile name";
        var returning = await SignInAsync(api, google, ct);
        Assert.Equal(first.UserId, returning.UserId);
        Assert.Equal(first.Username, returning.Username);

        // The history worker persists the completed match asynchronously.
        while ((await api.GetMatchesAsync(returning, 1, 10)).Length == 0)
            await Task.Delay(100, ct);
        var match = await api.GetMatchAsync(returning, result.MatchId);
        Assert.Equal(3, match.Players.Count);
        foreach (var score in result.Scores)
            Assert.Contains(match.Players, p => p.UserId == score.UserId && p.FinalScore == score.Score);

        google.Claims["sub"] = "another-google-account";
        var outsider = await SignInAsync(api, google, ct);
        Assert.NotEqual(first.UserId, outsider.UserId);
        Assert.Empty(await api.GetMatchesAsync(outsider, 1, 10));
    }

    private static WebApplicationFactory<Program> CreateServer(FakeGoogle google, string database, bool migrate)
        => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, cfg) => cfg.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Default"] = database,
                    ["Database:MigrateOnStartup"] = migrate.ToString(),
                    ["Jwt:Key"] = "test-only-signing-key-at-least-32-bytes-long",
                    ["Jwt:Issuer"] = "DrawGuess.Server",
                    ["Jwt:Audience"] = "DrawGuess.Client",
                    ["Google:ClientId"] = FakeGoogle.ClientId,
                    ["Google:ClientSecret"] = FakeGoogle.ClientSecret
                }));
            builder.ConfigureServices(services => services.AddHttpClient("google")
                .ConfigurePrimaryHttpMessageHandler(() => google));
        });

    private static async Task<AuthResult> SignInAsync(ServerApi api, FakeGoogle google, CancellationToken ct)
    {
        var id = await api.GetGoogleClientIdAsync();
        Assert.NotNull(id);
        Assert.Equal(FakeGoogle.ClientId, id);
        Uri? opened = null;
        var login = GoogleSignIn.AuthorizeAsync(id, url => opened = url, ct);
        Assert.NotNull(opened);
        var query = HttpUtility.ParseQueryString(opened.Query);
        google.Claims["nonce"] = query["nonce"]!;
        var callback = new Uri(query["redirect_uri"] + "?code=test&state=" + query["state"]);
        Assert.True(callback.IsLoopback);
        using var browser = new HttpClient();
        using var reply = await browser.GetAsync(callback, ct);
        Assert.Equal(HttpStatusCode.OK, reply.StatusCode);
        var request = await login;
        var result = await api.LoginWithGoogleAsync(request);
        Assert.Equal(request.CodeVerifier, google.LastTokenRequest["code_verifier"]);
        Assert.Equal(request.RedirectUri, google.LastTokenRequest["redirect_uri"]);
        return result;
    }

    private static async Task<GameOverResult> PlayMatchAsync(
        Uri server, AuthResult host, AuthResult second, AuthResult third, CancellationToken ct)
    {
        var ui = new SynchronizationContext();
        await using var owner = new GameConnection(server, host, ui);
        await using var guest = new GameConnection(server, second, ui);
        await using var player = new GameConnection(server, third, ui);
        GameConnection[] players = [owner, guest, player];
        var started = new TaskCompletionSource<Guid>(TaskCreationOptions.RunContinuationsAsynchronously);
        var finished = new TaskCompletionSource<GameOverResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var words = Channel.CreateUnbounded<(Guid Drawer, SecretWordAssignedNotification Word)>();
        foreach (var connection in players)
        {
            connection.Notification += message =>
            {
                if (message is GameStartedNotification start) started.TrySetResult(start.MatchId);
                if (message is GameOverResult result) finished.TrySetResult(result);
                if (message is SecretWordAssignedNotification word)
                    words.Writer.TryWrite((connection.Session.UserId, word));
            };
            await connection.ConnectAsync(ct);
        }

        var room = await owner.CreateRoomAsync(new("Google and password", 3, 3));
        Assert.Equal(host.UserId, room.HostId);
        await guest.JoinRoomAsync(room.RoomId);
        await player.JoinRoomAsync(room.RoomId);
        await owner.StartGameAsync(room.RoomId);
        var matchId = await started.Task.WaitAsync(ct);
        for (int round = 1; round <= 3; round++)
        {
            var (drawer, word) = await words.Reader.ReadAsync(ct);
            Assert.Equal(round, word.RoundNumber);
            foreach (var guesser in players.Where(p => p.Session.UserId != drawer))
                await guesser.GuessAsync(room.RoomId, matchId, round, word.SecretWord);
        }
        return await finished.Task.WaitAsync(ct);
    }
}
