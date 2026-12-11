using System.Text;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using server.endpoints;
using server.hubs;
using auth;
using rooms;
using gameplay;
using history;

var builder = WebApplication.CreateBuilder(args);

// transport
builder.Services.AddSignalR();

// The Auth module's default scheme takes precedence when it registers one.
const string historyBearerScheme = "HistoryBearer";
builder.Services.AddAuthentication(options => options.DefaultScheme ??= historyBearerScheme)
    .AddJwtBearer(historyBearerScheme, options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");
        var key = jwt["Key"];
        byte[] keyBytes = string.IsNullOrWhiteSpace(key) ? [] : Encoding.UTF8.GetBytes(key);

        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = keyBytes.Length >= 32 ? new SymmetricSecurityKey(keyBytes) : null,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

// modules
builder.Services.AddAuthModule();
builder.Services.AddRoomsModule();
builder.Services.AddGameplayModule();
builder.Services.AddHistoryModule(builder.Configuration);

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapHistoryEndpoints();

// application health check
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTimeOffset.UtcNow
}));

// database health check
if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async (
        IConfiguration config,
        CancellationToken ct) =>
    {
        var connectionString =
            config.GetConnectionString("Default");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return Results.Problem(
                "Connection string is missing.");
        }

        var settings = new NpgsqlConnectionStringBuilder(
            connectionString);

        // Debug configuration without exposing credentials
        Console.WriteLine($"Host: {settings.Host}");
        Console.WriteLine($"Database: {settings.Database}");
        Console.WriteLine($"Username: {settings.Username}");
        Console.WriteLine(
            $"Password provided: {!string.IsNullOrEmpty(settings.Password)}");

        if (string.IsNullOrEmpty(settings.Password))
        {
            return Results.Problem(
                "Database password is missing.");
        }

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync(ct);

        await using var command =
            new NpgsqlCommand("SELECT 1", connection);

        var result = await command.ExecuteScalarAsync(ct);

        return Results.Ok(new
        {
            Database = "Connected",
            Result = result
        });
    });
}

// game hub
app.MapHub<GameHub>("/hubs/game");

//
app.Run();

//public partial class Program { }
