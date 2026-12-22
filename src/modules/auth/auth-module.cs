using auth.implementation;
using contracts.auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace auth;

public static class AuthModule
{
    public static IServiceCollection AddAuthModule(
        this IServiceCollection services)
    {
        // Validated when the first token is issued, not at startup, so a
        // missing Jwt:Key does not stop the server or unrelated tests.
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .Validate(o => o.HasUsableKey,
                $"Jwt:Key must be at least {JwtOptions.MinKeyBytes} bytes.");

        services.AddDbContext<AuthDbContext>((sp, options) =>
        {
            var connectionString =
                sp.GetRequiredService<IConfiguration>().GetConnectionString("Default")
                ?? throw new InvalidOperationException(
                    "Connection string 'Default' is missing.");

            options.UseNpgsql(connectionString, ConfigureNpgsql);
        });

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddSingleton<JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddOptions<GoogleOptions>()
            .BindConfiguration(GoogleOptions.SectionName);
        services.AddHttpClient(GoogleTokenClient.HttpClientName,
            http => http.Timeout = TimeSpan.FromSeconds(15))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddSingleton<GoogleTokenClient>();
        services.AddScoped<IGoogleAuthService, GoogleAuthService>();

        AddJwtAuthentication(services);

        // Opt-in: set Database__MigrateOnStartup=true to create auth tables.
        services.AddHostedService<AuthMigrationService>();

        return services;
    }

    // Validates bearer tokens issued by this module. ASP.NET Core adds the
    // authentication/authorization middleware automatically once these
    // services exist, so no Program.cs change is required. Routes stay
    // anonymous unless they call RequireAuthorization().
    private static void AddJwtAuthentication(IServiceCollection services)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IConfiguration>((bearer, configuration) =>
            {
                // Read raw (unvalidated) settings: a missing key must only
                // reject tokens, never crash the request pipeline.
                var jwt = configuration.GetSection(JwtOptions.SectionName)
                    .Get<JwtOptions>() ?? new JwtOptions();

                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = jwt.CreateValidationParameters();

                // SignalR WebSockets cannot send headers: token comes as ?access_token=
                bearer.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(token) &&
                            context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        {
                            context.Token = token;
                        }

                        return Task.CompletedTask;
                    }
                };
            });
    }

    // Applies pending Auth migrations (schema "auth").
    public static async Task MigrateAuthDatabaseAsync(
        this IServiceProvider services,
        CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        await db.Database.MigrateAsync(ct);
    }

    internal static void ConfigureNpgsql(NpgsqlDbContextOptionsBuilder npgsql) =>
        // Separate history table so Auth and History migrations never collide.
        npgsql.MigrationsHistoryTable("__EFMigrationsHistory", AuthDbContext.Schema);
}
