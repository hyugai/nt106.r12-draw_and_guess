using Microsoft.AspNetCore.WebUtilities;
using Npgsql;

namespace server.configuration;

internal static class DatabaseConnection
{
    public static void Configure(ConfigurationManager configuration)
    {
        var configured = configuration.GetConnectionString("Default");
        var fromEnv = configuration["DATABASE_URL"];
        var source = !string.IsNullOrWhiteSpace(configured) ? configured : fromEnv;

        if (string.IsNullOrWhiteSpace(source))
            return;

        if (IsPostgresUri(source))
        {
            configuration["ConnectionStrings:Default"] = ConvertPostgresUri(source);
        }
        else if (string.IsNullOrWhiteSpace(configured))
        {
            configuration["ConnectionStrings:Default"] = source;
        }
    }

    internal static bool IsPostgresUri(string value) =>
        value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
        value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase);

    internal static string ConvertPostgresUri(string value)
    {
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri))
            throw new InvalidOperationException("DATABASE_URL is not a valid URI.");

        var userInfo = uri.UserInfo.Split(':', 2);
        var username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty;
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
        var database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = database,
            Username = username,
            Password = password
        };

        if (!string.IsNullOrEmpty(uri.Query))
        {
            var query = QueryHelpers.ParseQuery(uri.Query);
            if (query.TryGetValue("sslmode", out var sslMode) &&
                Enum.TryParse<SslMode>(sslMode.ToString(), ignoreCase: true, out var parsedSslMode))
            {
                builder.SslMode = parsedSslMode;
            }
        }

        return builder.ConnectionString;
    }
}
