using System.Collections.Concurrent;
using System.Security.Claims;
using System.Text;
using contracts.gameplay;
using contracts.rooms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace server.tests;

public sealed class GameHubHintTests
{
    private const string TestJwtKey = "test-signing-key-with-at-least-32-bytes-length!";
    private const string TestIssuer = "draw-and-guess-test";
    private const string TestAudience = "draw-and-guess-clients";

    [Fact]
    public async Task GameHub_CreateRoomWithInitialHints_StreamsRoundStartedAndProgressiveHintUpdatedOverSignalR()
    {
        var fakeTime = new FakeTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = TestJwtKey,
                    ["Jwt:Issuer"] = TestIssuer,
                    ["Jwt:Audience"] = TestAudience,
                    ["Jwt:ExpiresMinutes"] = "60"
                });
            });
            builder.ConfigureServices(services =>
            {
                services.Replace(ServiceDescriptor.Singleton<TimeProvider>(fakeTime));
            });
        });

        var p1 = (Id: Guid.NewGuid(), Name: "Host");
        var p2 = (Id: Guid.NewGuid(), Name: "Player2");
        var p3 = (Id: Guid.NewGuid(), Name: "Player3");

        await using var conn1 = CreateHubConnection(factory, CreateJwt(p1.Id, p1.Name, fakeTime));
        await using var conn2 = CreateHubConnection(factory, CreateJwt(p2.Id, p2.Name, fakeTime));
        await using var conn3 = CreateHubConnection(factory, CreateJwt(p3.Id, p3.Name, fakeTime));

        var roundStartedByPlayer = new ConcurrentDictionary<Guid, RoundStartedNotification>();
        var secretWordByPlayer = new ConcurrentDictionary<Guid, SecretWordAssignedNotification>();
        var hintsByPlayer = new ConcurrentDictionary<Guid, ConcurrentQueue<HintUpdatedNotification>>();

        void WireListeners(HubConnection conn, Guid playerId)
        {
            hintsByPlayer[playerId] = new ConcurrentQueue<HintUpdatedNotification>();
            conn.On<RoundStartedNotification>("RoundStarted", n => roundStartedByPlayer[playerId] = n);
            conn.On<SecretWordAssignedNotification>("SecretWordAssigned", n => secretWordByPlayer[playerId] = n);
            conn.On<HintUpdatedNotification>("HintUpdated", n => hintsByPlayer[playerId].Enqueue(n));
        }

        WireListeners(conn1, p1.Id);
        WireListeners(conn2, p2.Id);
        WireListeners(conn3, p3.Id);

        await conn1.StartAsync();
        await conn2.StartAsync();
        await conn3.StartAsync();

        var created = await conn1.InvokeAsync<RoomSnapshot>(
            "CreateRoom",
            new CreateRoomRequest("SignalR Hint Room", MaxPlayers: 4, RoundCount: 3, InitialHintCount: 1));
        Assert.Equal(1, created.InitialHintCount);

        await conn2.InvokeAsync<RoomSnapshot>("JoinRoom", created.RoomId);
        await conn3.InvokeAsync<RoomSnapshot>("JoinRoom", created.RoomId);

        await conn1.InvokeAsync("StartGame", created.RoomId);

        await WaitUntilAsync(() => roundStartedByPlayer.Count == 3 && secretWordByPlayer.Count == 1);

        // All 3 players see 1 initially revealed letter in RoundStarted.HintMask
        foreach (var playerId in new[] { p1.Id, p2.Id, p3.Id })
        {
            var initialMask = roundStartedByPlayer[playerId].HintMask;
            Assert.Equal(1, CountRevealedLetters(initialMask));
        }

        // Only the drawer received SecretWordAssigned
        var drawerId = roundStartedByPlayer[p1.Id].DrawerId;
        Assert.True(secretWordByPlayer.ContainsKey(drawerId));
        Assert.Single(secretWordByPlayer);

        // Advance 20s -> all 3 clients receive HintUpdated with 2 revealed letters
        fakeTime.Advance(TimeSpan.FromSeconds(20));
        await WaitUntilAsync(() => hintsByPlayer.Values.All(q => q.Count == 1));
        foreach (var playerId in new[] { p1.Id, p2.Id, p3.Id })
        {
            var hintAt20 = hintsByPlayer[playerId].ToArray()[0];
            Assert.Equal(created.RoomId, hintAt20.RoomId);
            Assert.Equal(1, hintAt20.RoundNumber);
            Assert.Equal(2, CountRevealedLetters(hintAt20.HintMask));
        }

        // Advance another 20s (40s total) -> all 3 clients receive HintUpdated with 3 revealed letters
        fakeTime.Advance(TimeSpan.FromSeconds(20));
        await WaitUntilAsync(() => hintsByPlayer.Values.All(q => q.Count == 2));
        foreach (var playerId in new[] { p1.Id, p2.Id, p3.Id })
        {
            var hintAt40 = hintsByPlayer[playerId].ToArray()[1];
            Assert.Equal(3, CountRevealedLetters(hintAt40.HintMask));
        }
    }

    [Fact]
    public async Task GameHub_TellsPlayersWhyACallFailedAndBlocksChatDuringAMatch()
    {
        var clock = new FakeTimeProvider(DateTimeOffset.UtcNow);
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = TestJwtKey,
                ["Jwt:Issuer"] = TestIssuer,
                ["Jwt:Audience"] = TestAudience
            }));
            builder.ConfigureServices(services => services.Replace(ServiceDescriptor.Singleton<TimeProvider>(clock)));
        });
        var players = new List<HubConnection>();
        try
        {
            for (var i = 1; i <= 4; i++)
            {
                var connection = CreateHubConnection(factory, CreateJwt(Guid.NewGuid(), $"Player{i}", clock));
                players.Add(connection);
                await connection.StartAsync();
            }

            async Task ExpectAsync(string message, Task call)
                => Assert.EndsWith($"HubException: {message}", (await Assert.ThrowsAsync<HubException>(() => call)).Message);

            var host = players[0];
            await ExpectAsync("Tên phòng tối đa 64 ký tự.",
                host.InvokeAsync("CreateRoom", new CreateRoomRequest(new string('x', 65), 3)));
            await ExpectAsync("Không tìm thấy phòng.", host.InvokeAsync("JoinRoom", Guid.NewGuid()));

            var room = await host.InvokeAsync<RoomSnapshot>("CreateRoom", new CreateRoomRequest("Phòng", 3));
            await players[1].InvokeAsync("JoinRoom", room.RoomId);
            await ExpectAsync("Cần ít nhất 3 người chơi để bắt đầu.", host.InvokeAsync("StartGame", room.RoomId));
            await players[2].InvokeAsync("JoinRoom", room.RoomId);
            await ExpectAsync("Phòng đã đầy.", players[3].InvokeAsync("JoinRoom", room.RoomId));

            await host.InvokeAsync("SendRoomChat", room.RoomId, "Chào mọi người");
            await host.InvokeAsync("StartGame", room.RoomId);
            await ExpectAsync("Trận đang diễn ra, chỉ có thể đoán từ.",
                host.InvokeAsync("SendRoomChat", room.RoomId, "đáp án là..."));
        }
        finally
        {
            foreach (var connection in players)
                await connection.DisposeAsync();
        }
    }

    private static HubConnection CreateHubConnection(WebApplicationFactory<Program> factory, string token)
        => new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, "hubs/game"), options =>
            {
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                options.Transports = HttpTransportType.LongPolling;
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
            })
            .Build();

    private static string CreateJwt(Guid userId, string username, TimeProvider clock)
    {
        var now = clock.GetUtcNow();
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = TestIssuer,
            Audience = TestAudience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = now.AddHours(1).UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestJwtKey)),
                SecurityAlgorithms.HmacSha256)
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private static int CountRevealedLetters(string hintMask)
        => hintMask.Count(c => !char.IsWhiteSpace(c) && c != '_');

    private static async Task WaitUntilAsync(Func<bool> predicate, int timeoutMs = 5000)
    {
        var deadline = Environment.TickCount64 + timeoutMs;
        while (!predicate())
        {
            if (Environment.TickCount64 > deadline)
                throw new TimeoutException("Condition was not met within the expected time.");
            await Task.Delay(10);
        }
    }
}
