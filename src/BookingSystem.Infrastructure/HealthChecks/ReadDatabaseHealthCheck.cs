using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace BookingSystem.Infrastructure.HealthChecks;

public class ReadDatabaseHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public ReadDatabaseHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var connectionString = _configuration.GetConnectionString("ReadDb");
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1";
            await command.ExecuteScalarAsync(cancellationToken);

            return HealthCheckResult.Healthy("Read database reachable.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Read database not reachable.", ex);
        }
    }
}
