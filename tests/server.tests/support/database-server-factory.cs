using Testcontainers.PostgreSql;

namespace server.tests.support;

// Server backed by a disposable PostgreSQL container (needs Docker).
public sealed class DatabaseServerFactory : ServerFactory, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder("postgres:17-alpine").Build();

    protected override string? ConnectionString => _postgres.GetConnectionString();

    public Task InitializeAsync() => _postgres.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
