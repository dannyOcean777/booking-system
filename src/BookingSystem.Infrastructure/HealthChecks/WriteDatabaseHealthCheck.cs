using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace BookingSystem.Infrastructure.HealthChecks;

// Raw Npgsql connection, not WriteDbContext: a plain "can I reach Postgres" check
// shouldn't depend on EF's model build.
public class WriteDatabaseHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public WriteDatabaseHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var connectionString = _configuration.GetConnectionString("WriteDb");
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1";
            await command.ExecuteScalarAsync(cancellationToken);

            return HealthCheckResult.Healthy("Write database reachable.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Write database not reachable.", ex);
        }
    }
}
