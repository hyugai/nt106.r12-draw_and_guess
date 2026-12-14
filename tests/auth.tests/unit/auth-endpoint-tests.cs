using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using auth.implementation;
using auth.tests.support;
using contracts.auth;
using Microsoft.Extensions.Time.Testing;

namespace auth.tests.unit;

// HTTP behaviour that needs no database: input rejection and JWT validation.
public sealed class AuthEndpointTests : IAsyncLifetime
{
    private AuthTestHost _host = null!;

    public async Task InitializeAsync() =>
        _host = await AuthTestHost.StartAsync(TestSettings.UnreachableDatabase);

    public async Task DisposeAsync() => await _host.DisposeAsync();

    private static string Token(
        TimeProvider? clock = null, string key = TestSettings.JwtKey)
    {
        var service = new JwtTokenService(TestSettings.JwtOptionsFor(key), clock ?? TimeProvider.System);
        var (token, _) = service.CreateToken(new User { Id = Guid.NewGuid(), Username = "player01" });
        return token;
    }

    private Task<HttpResponseMessage> GetProtected(string? token, string path = "/protected")
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _host.Client.SendAsync(request);
    }

    [Fact]
    public async Task Register_InvalidInput_Returns400()
    {
        var response = await _host.Client.PostAsJsonAsync(
            "/api/auth/register", new RegisterRequest("ab", "weak"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_NullBody_Returns400()
    {
        var response = await _host.Client.PostAsync("/api/auth/register",
            new StringContent("null", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_EmptyCredentials_Returns401()
    {
        var response = await _host.Client.PostAsJsonAsync(
            "/api/auth/login", new LoginRequest("", ""));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedRoute_WithoutToken_Returns401()
    {
        var response = await GetProtected(token: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedRoute_WithValidToken_ReturnsUsername()
    {
        var response = await GetProtected(Token());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("player01", await response.Content.ReadFromJsonAsync<string>());
    }

    [Fact]
    public async Task ProtectedRoute_WithExpiredToken_Returns401()
    {
        var past = new FakeTimeProvider(DateTimeOffset.UtcNow.AddHours(-2));

        var response = await GetProtected(Token(past));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedRoute_WithTokenFromAnotherKey_Returns401()
    {
        var response = await GetProtected(Token(key: "attacker-signing-key-0123456789-abcdef"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedRoute_WithTamperedToken_Returns401()
    {
        // Keep the signature, swap in the payload of another token (new jti).
        var parts = Token().Split('.');
        var otherPayload = Token().Split('.')[1];
        Assert.NotEqual(parts[1], otherPayload);
        parts[1] = otherPayload;

        var response = await GetProtected(string.Join('.', parts));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task HubPath_AcceptsTokenFromQueryString()
    {
        // SignalR WebSockets send the token as ?access_token=
        var response = await _host.Client.GetAsync($"/hubs/test?access_token={Token()}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task NonHubPath_IgnoresTokenFromQueryString()
    {
        var response = await _host.Client.GetAsync($"/protected?access_token={Token()}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

// Without Jwt:Key the server must still start and serve anonymous routes
// (e.g. /health in server.tests), while rejecting every token.
public sealed class MissingJwtKeyTests
{
    [Fact]
    public async Task AnonymousRoute_StillWorks_AndTokensAreRejected()
    {
        await using var host = await AuthTestHost.StartAsync(
            TestSettings.UnreachableDatabase, jwtKey: null);

        var health = await host.Client.GetAsync("/health");

        var request = new HttpRequestMessage(HttpMethod.Get, "/protected");
        var token = new JwtTokenService(TestSettings.JwtOptionsFor(), TimeProvider.System)
            .CreateToken(new User { Id = Guid.NewGuid(), Username = "player01" }).Token;
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var protectedResponse = await host.Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, protectedResponse.StatusCode);
    }
}
