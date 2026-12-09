using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace OttawaVsGatineau.Shared.Http;

// The health check of the API (task 5.14), which Railway calls before it routes traffic to a new deployment and the verification after
// a deployment reads: 200 and "Healthy" once the application has started. The API starts only with valid reference data (D1), so a
// started API computes; it never checks the database, which only the waitlist needs (D2): a database out of reach leaves the API up.
// The health check of the outbox, GET /health/outbox (HardSlice 0.3.0-preview.5), has a path of its own, for a monitor to alert on:
// 200 while it is Healthy, 503 with its description while it is Degraded, such as a message that failed for good (OutboxHealthCheck).
// GET /health leaves it out, so that Railway never restarts the API for the outbox.
public static class ApiHealthCheckServiceCollectionExtensions
{
    public const string HealthPath = "/health";

    public const string OutboxHealthPath = "/health/outbox";

    public static IServiceCollection AddHealthCheckOfTheApi(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<OutboxHealthCheck>(OutboxHealthCheck.Name, tags: [OutboxHealthCheck.Name]);
        return services;
    }

    // Limited by address as every endpoint of the API, and left out of the OpenAPI document, which describes what the site reads.
    public static IEndpointConventionBuilder MapHealthCheckOfTheApi(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks(OutboxHealthPath, new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains(OutboxHealthCheck.Name),
                ResultStatusCodes =
                {
                    [HealthStatus.Healthy] = StatusCodes.Status200OK,
                    [HealthStatus.Degraded] = StatusCodes.Status503ServiceUnavailable,
                    [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
                },
                ResponseWriter = WriteStatusAndDescriptions,
            })
            .RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy)
            .ExcludeFromDescription();
        return endpoints.MapHealthChecks(HealthPath, new HealthCheckOptions { Predicate = check => !check.Tags.Contains(OutboxHealthCheck.Name) })
            .RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy)
            .ExcludeFromDescription();
    }

    // "Degraded: 1 messages failed for good, ...", in plain text.
    private static Task WriteStatusAndDescriptions(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        var descriptions = report.Entries.Values.Select(entry => entry.Description).Where(description => !string.IsNullOrEmpty(description));
        return context.Response.WriteAsync($"{report.Status}: {string.Join(" ", descriptions)}");
    }
}
