using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace auth.tests.support;

// Minimal in-memory web host wired like the server: AddAuthModule() +
// MapAuthEndpoints(), plus two protected routes standing in for the hub.
internal sealed class AuthTestHost : IAsyncDisposable
{
    private readonly WebApplication _app;

    public HttpClient Client { get; }

    private AuthTestHost(WebApplication app)
    {
        _app = app;
        Client = app.GetTestClient();
    }

    public static async Task<AuthTestHost> StartAsync(
        string connectionString, string? jwtKey = TestSettings.JwtKey)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(
            TestSettings.Configuration(connectionString, jwtKey));

        builder.Services.AddAuthorization();
        builder.Services.AddAuthModule();

        var app = builder.Build();

        app.MapGet("/health", () => Results.Ok());
        app.MapAuthEndpoints();

        static IResult WhoAmI(ClaimsPrincipal user) =>
            Results.Ok(user.Identity?.Name);

        app.MapGet("/protected", WhoAmI).RequireAuthorization();
        app.MapGet("/hubs/test", WhoAmI).RequireAuthorization();

        await app.StartAsync();
        return new AuthTestHost(app);
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _app.StopAsync();
        await _app.DisposeAsync();
    }
}
