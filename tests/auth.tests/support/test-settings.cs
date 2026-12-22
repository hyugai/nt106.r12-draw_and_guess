using auth;
using auth.implementation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace auth.tests.support;

internal static class TestSettings
{
    public const string JwtKey = "unit-test-signing-key-0123456789-abcdef";
    public const string Issuer = "DrawGuess.Server";
    public const string Audience = "DrawGuess.Client";

    // Points nowhere: tests using it prove no database access happens.
    public const string UnreachableDatabase =
        "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=1";

    public static JwtOptions Jwt(string key = JwtKey) => new()
    {
        Key = key,
        Issuer = Issuer,
        Audience = Audience,
        ExpiresMinutes = 60
    };

    public static IOptions<JwtOptions> JwtOptionsFor(string key = JwtKey) =>
        Options.Create(Jwt(key));

    public static Dictionary<string, string?> Configuration(
        string connectionString, string? jwtKey = JwtKey) => new()
    {
        ["ConnectionStrings:Default"] = connectionString,
        ["Jwt:Key"] = jwtKey,
        ["Jwt:Issuer"] = Issuer,
        ["Jwt:Audience"] = Audience,
        ["Jwt:ExpiresMinutes"] = "60"
    };

    // Builds the real Auth module wiring, as the server does.
    public static ServiceProvider BuildServices(
        string connectionString,
        TimeProvider? clock = null,
        FakeGoogle? google = null)
    {
        var settings = Configuration(connectionString);
        if (google is not null)
        {
            settings["Google:ClientId"] = FakeGoogle.ClientId;
            settings["Google:ClientSecret"] = FakeGoogle.ClientSecret;
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        if (clock is not null)
            services.AddSingleton(clock);
        services.AddAuthModule();
        if (google is not null)
            services.AddHttpClient(GoogleTokenClient.HttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => google);

        return services.BuildServiceProvider(validateScopes: true);
    }
}
