using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using auth.tests.support;
using contracts.auth;

namespace auth.tests.integration;

// Full HTTP flow against PostgreSQL: register -> login -> use the token.
[Collection(PostgresCollection.Name)]
[Trait("Category", "Integration")]
public sealed class AuthApiTests(PostgresFixture postgres) : IAsyncLifetime
{
    private const string Password = "Abc123";
    private AuthTestHost _host = null!;

    public async Task InitializeAsync() =>
        _host = await AuthTestHost.StartAsync(await postgres.CreateMigratedDatabaseAsync());

    public async Task DisposeAsync() => await _host.DisposeAsync();

    private Task<HttpResponseMessage> RegisterAsync(string username, string password = Password) =>
        _host.Client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(username, password));

    private Task<HttpResponseMessage> LoginAsync(string username, string password = Password) =>
        _host.Client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

    [Fact]
    public async Task Register_Valid_Returns200WithToken()
    {
        var response = await RegisterAsync("player01");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResult>();
        Assert.Equal("player01", body!.Username);
        Assert.False(string.IsNullOrEmpty(body.AccessToken));
    }

    [Fact]
    public async Task Register_Duplicate_Returns409()
    {
        await RegisterAsync("player01");

        var response = await RegisterAsync("player01");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401WithoutToken()
    {
        await RegisterAsync("player01");

        var response = await LoginAsync("player01", "Wrong123");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.DoesNotContain("accessToken", await response.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_NonexistentUser_Returns401()
    {
        var response = await LoginAsync("ghost_user");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RegisterLoginAndCallProtectedRoute_EndToEnd()
    {
        await RegisterAsync("player01");
        var login = await LoginAsync("player01");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var auth = await login.Content.ReadFromJsonAsync<AuthResult>();

        var request = new HttpRequestMessage(HttpMethod.Get, "/protected");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        var response = await _host.Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("player01", await response.Content.ReadFromJsonAsync<string>());
    }
}
