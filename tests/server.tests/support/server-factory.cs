using System.Security.Claims;
using auth;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace server.tests.support;

// In-memory server with test JWT settings. No database: enough for /health and
// hub authorization. DatabaseServerFactory adds a real PostgreSQL.
public class ServerFactory : WebApplicationFactory<Program>
{
    public const string JwtKey = "server-test-signing-key-0123456789-abcd";
    public const string Issuer = "DrawGuess.Server";
    public const string Audience = "DrawGuess.Client";

    protected virtual string? ConnectionString => null;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Jwt:Key", JwtKey);
        builder.UseSetting("Jwt:Issuer", Issuer);
        builder.UseSetting("Jwt:Audience", Audience);

        if (ConnectionString is not null)
        {
            builder.UseSetting("ConnectionStrings:Default", ConnectionString);
            builder.UseSetting("Database:MigrateOnStartup", "true");
        }
    }

    // Mints a token the way the Auth module does, with a chosen key/lifetime.
    public static string CreateToken(
        Guid userId,
        string username,
        DateTime? expiresUtc = null,
        string key = JwtKey)
    {
        var expires = expiresUtc ?? DateTime.UtcNow.AddMinutes(30);

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            NotBefore = expires.AddHours(-1),
            IssuedAt = expires.AddHours(-1),
            Expires = expires,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, username)
            ]),
            SigningCredentials = new SigningCredentials(
                JwtOptions.CreateSigningKey(key), SecurityAlgorithms.HmacSha256)
        });
    }

    public HubConnection CreateHubConnection(string? accessToken)
    {
        return new HubConnectionBuilder()
            .WithUrl(new Uri(Server.BaseAddress, "hubs/game"), options =>
            {
                options.HttpMessageHandlerFactory = _ => Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
                if (accessToken is not null)
                    options.AccessTokenProvider = () => Task.FromResult<string?>(accessToken);
            })
            .Build();
    }
}
