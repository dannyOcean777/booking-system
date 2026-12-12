using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace BookingSystem.Infrastructure.Tests;

// Spins up a real, throwaway Postgres 16 container per test class, independent of the
// docker-compose databases used for local development. Slower than mocking, but it
// actually exercises Npgsql/EF Core instead of assuming they behave as expected.
public class PostgresContainerFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}

public class WriteDbContextTests : IClassFixture<PostgresContainerFixture>
{
    private readonly PostgresContainerFixture _fixture;

    public WriteDbContextTests(PostgresContainerFixture fixture)
    {
        _fixture = fixture;
    }

    private WriteDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<WriteDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        return new WriteDbContext(options);
    }

    [Fact]
    public async Task CanConnect_ToAFreshlyProvisionedPostgresContainer()
    {
        using var context = CreateContext();

        var canConnect = await context.Database.CanConnectAsync();

        Assert.True(canConnect);
    }

    [Fact]
    public void OnModelCreating_DoesNotThrow_WithNoDomainEntitiesYet()
    {
        using var context = CreateContext();

        // Forces model building.
        var model = context.Model;

        Assert.NotNull(model);
    }
}
