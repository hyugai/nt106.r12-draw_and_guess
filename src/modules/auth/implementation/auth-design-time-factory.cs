using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace auth.implementation;

// Used only by `dotnet ef` so migrations can be created from this project
// without starting the server. Never used at runtime.
internal sealed class AuthDesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Host=localhost;Port=5432;Database=design_time;Username=design;Password=design";

        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseNpgsql(connectionString, AuthModule.ConfigureNpgsql)
            .Options;

        return new AuthDbContext(options);
    }
}
