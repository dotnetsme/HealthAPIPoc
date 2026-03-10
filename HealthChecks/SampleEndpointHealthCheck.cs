using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HealthPoc;

public class SampleEndpointHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _factory;

    public SampleEndpointHealthCheck(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = _factory.CreateClient();
            // Call the internal sample endpoint
            var response = await client.GetAsync("http://localhost:5228/api/sample/health", cancellationToken); // Adjust port if needed

            if (response.IsSuccessStatusCode)
            {
                return HealthCheckResult.Healthy("Sample endpoint is healthy");
            }
            else
            {
                return HealthCheckResult.Unhealthy($"Sample endpoint returned {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Sample endpoint check failed", ex);
        }
    }
}