using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HealthPoc;

public class ExternalWeatherApiHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _factory;
    public ExternalWeatherApiHealthCheck(IHttpClientFactory factory) => _factory = factory;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = _factory.CreateClient();
            using var response = await client.GetAsync("https://httpbin.org/status/200", cancellationToken); // Demo: replace with actual weather API

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy("External API reachable")
                : HealthCheckResult.Degraded($"Status: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("External API unreachable", ex);
        }
    }
}
