using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;
using HealthPoc.Services;
using HealthPoc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnection")));  // Switch to SQL in prod

builder.Services.AddHttpClient();

// Email service
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddSingleton<IEmailService, EmailService>();

builder.Services.Configure<NetworkFolderSettings>(builder.Configuration.GetSection("NetworkFolder"));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<TodoDbContext>(name: "ef-core", tags: new[] { "ready" })
    .AddSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")!, name: "sql-server", failureStatus: HealthStatus.Unhealthy, tags: new[] { "db", "ready" })
    .AddCheck<ExternalWeatherApiHealthCheck>("external-weather-api", failureStatus: HealthStatus.Degraded, tags: new[] { "external" })
    .AddCheck<NetworkFolderHealthCheck>("network-folder", failureStatus: HealthStatus.Unhealthy, tags: new[] { "storage" })
    .AddDiskStorageHealthCheck(options => options.AddDrive("C:\\", 1024), name: "disk-storage", tags: new[] { "system" })
    .AddPrivateMemoryHealthCheck(100 * 1024 * 1024, name: "private-memory", tags: new[] { "system" })
    .AddUrlGroup(new Uri("https://httpbin.org/status/200"), name: "sample-external-uri", tags: new[] { "external" })
    .AddCheck<SampleEndpointHealthCheck>("sample-endpoint", failureStatus: HealthStatus.Unhealthy, tags: new[] { "custom" });
//.AddRedis(builder.Configuration.GetConnectionString("Redis")!, name: "redis", tags: new[] { "cache" })

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HealthChecks UI with SQL Storage + Webhooks (Teams + Email)
builder.Services.AddHealthChecksUI(options =>
{
    options.SetEvaluationTimeInSeconds(10); // Check health every 10 seconds

    options.MaximumHistoryEntriesPerEndpoint(120);
    options.AddHealthCheckEndpoint("Todo API - Full", "/health");
    options.AddHealthCheckEndpoint("Todo API - Readiness", "/health/ready");
    options.AddHealthCheckEndpoint("Sample Endpoint", "/health/sample");

    // Teams Webhook
    var teamsUri = builder.Configuration["Webhooks:Teams"];
    if (!string.IsNullOrEmpty(teamsUri))
    {
        options.AddWebhookNotification(
            name: "teams",
            uri: teamsUri,
            payload: """
            {
              "@context": "http://schema.org/extensions",
              "@type": "MessageCard",
              "themeColor": "FF0000",
              "title": "🚨 [[LIVENESS]] has failed!",
              "text": "[[FAILURE]]. Click **Learn More** to go to HealthChecks UI!",
              "potentialAction": [
                {
                  "@type": "OpenUri",
                  "name": "Learn More",
                  "targets": [ { "os": "default", "uri": "http://localhost:5000/healthchecks-ui" } ]
                }
              ]
            }
            """,
            restorePayload: """
            {
              "@context": "http://schema.org/extensions",
              "@type": "MessageCard",
              "themeColor": "00CC00",
              "title": "✅ [[LIVENESS]] has recovered!",
              "text": "All health checks are now healthy again."
            }
            """
        );
    }

    // Email Webhook (internal endpoint)
    options.AddWebhookNotification(
        name: "email",
        uri: "/api/notifications/email",
        payload: """
        {
          "subject": "🚨 Health Check ALERT: [[LIVENESS]] is [[STATUS]]",
          "body": "<strong>Failure:</strong> [[FAILURE]]<br><br><strong>Details:</strong><br>[[DESCRIPTIONS]]<br><br><strong>Total duration:</strong> [[TOTAL]]<br><strong>Time:</strong> [[DATE]]"
        }
        """,
        restorePayload: """
        {
          "subject": "✅ Health Check RECOVERED: [[LIVENESS]]",
          "body": "All health checks are back to Healthy."
        }
        """
    );
})
.AddSqliteStorage(builder.Configuration.GetConnectionString("SqliteConnection")!);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,
    ResultStatusCodes = { [HealthStatus.Healthy] = StatusCodes.Status200OK, [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable }
});

app.UseHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = WriteDetailedJsonResponse,
    ResultStatusCodes = { [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable }
});

app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = WriteDetailedJsonResponse,
    ResultStatusCodes = { [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable }
});

app.UseHealthChecks("/health/sample", new HealthCheckOptions
{
    Predicate = check => check.Name == "sample-endpoint",
    ResponseWriter = WriteDetailedJsonResponse,
    ResultStatusCodes = { [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable }
});

app.UseHealthChecksUI(options =>
{
    options.UIPath = "/healthchecks-ui";
    options.ApiPath = "/healthchecks-api";
});

app.MapControllers();

app.Run();

static Task WriteDetailedJsonResponse(HttpContext httpContext, HealthReport report)
{
    httpContext.Response.ContentType = "application/json; charset=utf-8";

    var response = new
    {
        status = report.Status.ToString(),
        totalDuration = report.TotalDuration,
        entries = report.Entries.ToDictionary(e => e.Key, e => new
        {
            status = e.Value.Status.ToString(),
            description = e.Value.Description,
            duration = e.Value.Duration,
            data = e.Value.Data,
            exception = e.Value.Exception?.Message
        })
    };

    return httpContext.Response.WriteAsync(
        JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true }));
}
