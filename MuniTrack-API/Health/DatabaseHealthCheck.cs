using Infrastructure;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MuniTrack_API.Health;

public sealed class DatabaseHealthCheck(MuniDbContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext healthCheckContext,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("SQLite disponible.")
                : HealthCheckResult.Unhealthy("SQLite no está disponible.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("No se pudo consultar SQLite.", exception);
        }
    }
}
