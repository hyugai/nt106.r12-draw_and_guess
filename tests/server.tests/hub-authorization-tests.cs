using Microsoft.AspNetCore.SignalR.Client;
using System.Net;
using server.tests.support;

namespace server.tests;

// The game hub must reject unauthenticated callers. No database needed:
// tokens are minted with the test signing key.
public sealed class HubAuthorizationTests(ServerFactory factory)
    : IClassFixture<ServerFactory>
{
    [Fact]
    public async Task Connect_WithoutToken_IsRejected()
    {
        await using var connection = factory.CreateHubConnection(accessToken: null);

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }

    [Fact]
    public async Task Connect_WithValidToken_CanInvokeHub()
    {
        var token = ServerFactory.CreateToken(Guid.NewGuid(), "player01");
        await using var connection = factory.CreateHubConnection(token);

        await connection.StartAsync();
        var response = await connection.InvokeAsync<string>("Ping");

        Assert.Equal("Pong", response);
    }

    [Fact]
    public async Task Connect_WithExpiredToken_IsRejected()
    {
        var token = ServerFactory.CreateToken(
            Guid.NewGuid(), "player01", expiresUtc: DateTime.UtcNow.AddMinutes(-5));
        await using var connection = factory.CreateHubConnection(token);

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }

    [Fact]
    public async Task Connect_WithTokenSignedByAnotherKey_IsRejected()
    {
        var token = ServerFactory.CreateToken(
            Guid.NewGuid(), "player01", key: "attacker-signing-key-0123456789-abcdef");
        await using var connection = factory.CreateHubConnection(token);

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }

    [Fact]
    public async Task Connect_WithTamperedToken_IsRejected()
    {
        var token = ServerFactory.CreateToken(Guid.NewGuid(), "player01");
        var forged = ServerFactory.CreateToken(Guid.NewGuid(), "admin");
        var parts = token.Split('.');
        parts[1] = forged.Split('.')[1]; // swap payload, keep old signature
        await using var connection = factory.CreateHubConnection(string.Join('.', parts));

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
    }
}
