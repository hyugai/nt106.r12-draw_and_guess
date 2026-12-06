using auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace auth.tests.support;

internal static class TestSettings
{
    public const string JwtKey = "unit-test-signing-key-0123456789-abcdef";
    public const string Issuer = "DrawGuess.Server";
    public const string Audience = "DrawGuess.Client";

    public static JwtOptions Jwt(string key = JwtKey) => new()
    {
        Key = key,
        Issuer = Issuer,
        Audience = Audience,
        ExpiresMinutes = 60
    };

    // Builds the real Auth module wiring, as the server does.
    public static ServiceProvider BuildServices(
        string connectionString,
        TimeProvider? clock = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = connectionString,
                ["Jwt:Key"] = JwtKey,
                ["Jwt:Issuer"] = Issuer,
                ["Jwt:Audience"] = Audience,
                ["Jwt:ExpiresMinutes"] = "60"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        if (clock is not null)
            services.AddSingleton(clock);
        services.AddAuthModule(configuration);

        return services.BuildServiceProvider(validateScopes: true);
    }

    public static IOptions<JwtOptions> JwtOptionsFor(string key = JwtKey) =>
        Options.Create(Jwt(key));
}
