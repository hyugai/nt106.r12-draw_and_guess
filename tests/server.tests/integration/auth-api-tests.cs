using Microsoft.AspNetCore.SignalR.Client;
using System.Net;
using System.Net.Http.Json;
using contracts.auth;
using server.tests.support;

namespace server.tests.integration;

[Trait("Category", "Integration")]
public sealed class AuthApiTests(DatabaseServerFactory factory)
    : IClassFixture<DatabaseServerFactory>
{
    private const string Password = "Abc123";
    private readonly HttpClient _client = factory.CreateClient();

    // Unique per test because the class shares one database.
    private static string NewUsername() => "u_" + Guid.NewGuid().ToString("N")[..12];

    private Task<HttpResponseMessage> RegisterAsync(string username, string password = Password) =>
        _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(username, password));

    private Task<HttpResponseMessage> LoginAsync(string username, string password = Password) =>
        _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

    [Fact]
    public async Task Register_Valid_Returns200WithToken()
    {
        var username = NewUsername();

        var response = await RegisterAsync(username);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResult>();
        Assert.Equal(username, body!.Username);
        Assert.False(string.IsNullOrEmpty(body.AccessToken));
    }

    [Fact]
    public async Task Register_InvalidInput_Returns400()
    {
        var response = await RegisterAsync("ab", "weak");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_Duplicate_Returns409()
    {
        var username = NewUsername();
        await RegisterAsync(username);

        var response = await RegisterAsync(username);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Login_Valid_Returns200WithToken()
    {
        var username = NewUsername();
        await RegisterAsync(username);

        var response = await LoginAsync(username);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResult>();
        Assert.False(string.IsNullOrEmpty(body!.AccessToken));
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401WithoutToken()
    {
        var username = NewUsername();
        await RegisterAsync(username);

        var response = await LoginAsync(username, "Wrong123");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.DoesNotContain("accessToken", await response.Content.ReadAsStringAsync(),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_NonexistentUser_Returns401()
    {
        var response = await LoginAsync(NewUsername());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task RegisterLoginAndConnectToHub_EndToEnd()
    {
        var username = NewUsername();
        await RegisterAsync(username);
        var login = await (await LoginAsync(username)).Content.ReadFromJsonAsync<AuthResult>();

        await using var connection = factory.CreateHubConnection(login!.AccessToken);
        await connection.StartAsync();

        Assert.Equal("Pong", await connection.InvokeAsync<string>("Ping"));
    }
}
