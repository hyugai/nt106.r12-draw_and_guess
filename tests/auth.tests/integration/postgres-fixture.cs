using auth.tests.support;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;

namespace auth.tests.integration;

// One disposable PostgreSQL container for the whole collection (needs Docker).
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:17-alpine").Build();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    // Each test gets its own freshly migrated database, so tests are isolated.
    public async Task<string> CreateMigratedDatabaseAsync()
    {
        var connectionString = new NpgsqlConnectionStringBuilder(_container.GetConnectionString())
        {
            Database = $"auth_test_{Guid.NewGuid():N}"
        }.ConnectionString;

        await using var services = TestSettings.BuildServices(connectionString);
        await services.MigrateAuthDatabaseAsync();
        return connectionString;
    }

    internal async Task<ServiceProvider> CreateIsolatedServicesAsync() =>
        TestSettings.BuildServices(await CreateMigratedDatabaseAsync());
}

[CollectionDefinition(Name)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "postgres";
}
