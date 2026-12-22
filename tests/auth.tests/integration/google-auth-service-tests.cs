using auth.implementation;
using auth.tests.support;
using contracts.auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace auth.tests.integration;

[Collection(PostgresCollection.Name)]
[Trait("Category", "Integration")]
public sealed class GoogleAuthServiceTests(PostgresFixture postgres) : IAsyncLifetime
{
    private static readonly GoogleLoginRequest Request =
        new("code", "verifier", "http://127.0.0.1:5000/", FakeGoogle.Nonce);

    private readonly FakeGoogle _google = new();
    private ServiceProvider _services = null!;

    public async Task InitializeAsync() =>
        _services = TestSettings.BuildServices(
            await postgres.CreateMigratedDatabaseAsync(), google: _google);

    public Task DisposeAsync() => _services.DisposeAsync().AsTask();

    private async Task<T> With<TService, T>(Func<TService, Task<T>> action)
        where TService : notnull
    {
        await using var scope = _services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private async Task<AuthResult> GoogleLoginAsync()
    {
        var result = await With<IGoogleAuthService, GoogleLoginResult>(g => g.LoginAsync(Request));
        Assert.Equal(GoogleLoginError.None, result.Error);
        return result.Auth!;
    }

    [Fact]
    public async Task FirstLogin_CreatesAccount_AndLaterLoginsReuseIt()
    {
        var first = await GoogleLoginAsync();
        _google.Claims["name"] = "Renamed Person";
        var second = await GoogleLoginAsync();

        Assert.Equal("Nguyen_Hoang_Anh", first.Username);
        Assert.Equal("player@gmail.com", first.Email);
        Assert.Equal(first.Email, second.Email);
        Assert.False(string.IsNullOrEmpty(first.AccessToken));
        Assert.Equal(first.UserId, second.UserId);
        Assert.Equal(first.Username, second.Username);
    }

    [Fact]
    public async Task SameName_DifferentGoogleAccounts_GetDifferentUsers()
    {
        var first = await GoogleLoginAsync();
        _google.Claims["sub"] = "google-2";
        var second = await GoogleLoginAsync();

        Assert.NotEqual(first.UserId, second.UserId);
        Assert.NotEqual(first.Username, second.Username);
        Assert.Null(AuthValidator.ValidateUsername(second.Username));
    }

    [Fact]
    public async Task ExistingPasswordAccountWithSameEmail_IsNotTakenOver()
    {
        var registered = await With<IAuthService, RegisterResult>(a =>
            a.RegisterAsync(new RegisterRequest("player01", "Abc123", "player@gmail.com")));

        var google = await GoogleLoginAsync();

        Assert.NotEqual(registered.Auth!.UserId, google.UserId);
    }

    [Fact]
    public async Task GoogleAccount_CannotLogInWithAPassword()
    {
        var google = await GoogleLoginAsync();

        var result = await With<IAuthService, AuthResult?>(a =>
            a.LoginAsync(new LoginRequest(google.Username, "Abc123")));

        Assert.Null(result);
    }

    [Fact]
    public async Task ConcurrentFirstLogins_CreateOneAccount()
    {
        var results = await Task.WhenAll(
            Enumerable.Range(0, 8).Select(_ => GoogleLoginAsync()));

        Assert.Single(results.Select(r => r.UserId).Distinct());
        Assert.Equal(1, await With<AuthDbContext, int>(db => db.Users.CountAsync()));
    }
}
