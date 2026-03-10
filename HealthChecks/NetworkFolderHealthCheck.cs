using System.IO;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HealthPoc;

public class NetworkFolderHealthCheck : IHealthCheck
{
    private readonly string _networkPath;

    public NetworkFolderHealthCheck(IOptions<NetworkFolderSettings> settings)
    {
        _networkPath = settings.Value.Path;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            if (Directory.Exists(_networkPath))
            {
                return Task.FromResult(HealthCheckResult.Healthy($"Network folder '{_networkPath}' is accessible"));
            }
            else
            {
                return Task.FromResult(HealthCheckResult.Unhealthy($"Network folder '{_networkPath}' is not accessible"));
            }
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy($"Error accessing network folder '{_networkPath}': {ex.Message}"));
        }
    }
}