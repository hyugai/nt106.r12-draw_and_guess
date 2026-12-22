using auth.implementation;
using contracts.auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace auth.tests.integration;

[Collection(PostgresCollection.Name)]
[Trait("Category", "Integration")]
public sealed class AuthServiceTests(PostgresFixture postgres) : IAsyncLifetime
{
    private const string Password = "Abc123";
    private ServiceProvider _services = null!;

    public async Task InitializeAsync() =>
        _services = await postgres.CreateIsolatedServicesAsync();

    public Task DisposeAsync() => _services.DisposeAsync().AsTask();

    // A fresh scope per call mirrors one HTTP request = one DbContext.
    private async Task<T> WithAuth<T>(Func<IAuthService, Task<T>> action)
    {
        await using var scope = _services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<IAuthService>());
    }

    private async Task<User> LoadUserAsync(string username)
    {
        await using var scope = _services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        return await db.Users.AsNoTracking()
            .SingleAsync(u => u.NormalizedUsername == User.Normalize(username));
    }

    [Fact]
    public async Task Register_ValidInput_CreatesUserAndReturnsToken()
    {
        var result = await WithAuth(a =>
            a.RegisterAsync(new RegisterRequest("player01", Password, "p1@uit.edu.vn")));

        Assert.True(result.Succeeded);
        Assert.Equal("player01", result.Auth!.Username);
        Assert.False(string.IsNullOrEmpty(result.Auth.AccessToken));

        var stored = await LoadUserAsync("player01");
        Assert.Equal(result.Auth.UserId, stored.Id);
        Assert.Equal("p1@uit.edu.vn", stored.Email);
        Assert.Equal("p1@uit.edu.vn", result.Auth.Email);
    }

    [Fact]
    public async Task Register_DoesNotStorePlaintextPassword()
    {
        await WithAuth(a => a.RegisterAsync(new RegisterRequest("player01", Password)));

        var stored = await LoadUserAsync("player01");
        Assert.NotEqual(Password, stored.PasswordHash);
        Assert.DoesNotContain(Password, stored.PasswordHash);
    }

    [Theory]
    [InlineData("player01")]
    [InlineData("PLAYER01")] // usernames are unique case-insensitively
    public async Task Register_DuplicateUsername_ReturnsUsernameTaken(string duplicate)
    {
        await WithAuth(a => a.RegisterAsync(new RegisterRequest("player01", Password)));

        var result = await WithAuth(a =>
            a.RegisterAsync(new RegisterRequest(duplicate, Password)));

        Assert.False(result.Succeeded);
        Assert.Equal(RegisterError.UsernameTaken, result.Error);
        Assert.Null(result.Auth);
    }

    [Fact]
    public async Task Register_ConcurrentSameUsername_OnlyOneSucceeds()
    {
        const int attempts = 10;
        using var start = new ManualResetEventSlim(false);

        var tasks = Enumerable.Range(0, attempts).Select(_ => Task.Run(async () =>
        {
            start.Wait();
            return await WithAuth(a =>
                a.RegisterAsync(new RegisterRequest("racer", Password)));
        })).ToArray();

        start.Set();
        var results = await Task.WhenAll(tasks);

        Assert.Equal(1, results.Count(r => r.Succeeded));
        Assert.Equal(attempts - 1, results.Count(r => r.Error == RegisterError.UsernameTaken));
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenAndUpdatesLastLogin()
    {
        var registered = await WithAuth(a =>
            a.RegisterAsync(new RegisterRequest("player01", Password)));

        var result = await WithAuth(a =>
            a.LoginAsync(new LoginRequest("Player01", Password)));

        Assert.NotNull(result);
        Assert.Equal(registered.Auth!.UserId, result.UserId);
        Assert.Equal("player01", result.Username);
        Assert.Null(result.Email);
        Assert.False(string.IsNullOrEmpty(result.AccessToken));

        var stored = await LoadUserAsync("player01");
        Assert.NotNull(stored.LastLoginAt);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        await WithAuth(a => a.RegisterAsync(new RegisterRequest("player01", Password)));

        var result = await WithAuth(a =>
            a.LoginAsync(new LoginRequest("player01", "Wrong123")));

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_NonexistentUser_ReturnsNull()
    {
        var result = await WithAuth(a =>
            a.LoginAsync(new LoginRequest("ghost_user", Password)));

        Assert.Null(result);
    }
}
