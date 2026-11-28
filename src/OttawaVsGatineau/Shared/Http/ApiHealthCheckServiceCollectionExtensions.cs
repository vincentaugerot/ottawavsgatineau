namespace OttawaVsGatineau.Shared.Http;

// The health check of the API (task 5.14), which Railway calls before it routes traffic to a new deployment and the verification after
// a deployment reads: 200 and "Healthy" once the application has started. The API starts only with valid reference data (D1), so a
// started API computes; it never checks the database, which only the waitlist needs (D2): a database out of reach leaves the API up.
public static class ApiHealthCheckServiceCollectionExtensions
{
    public const string HealthPath = "/health";

    public static IServiceCollection AddHealthCheckOfTheApi(this IServiceCollection services)
    {
        services.AddHealthChecks();
        return services;
    }

    // Limited by address as every endpoint of the API, and left out of the OpenAPI document, which describes what the site reads.
    public static IEndpointConventionBuilder MapHealthCheckOfTheApi(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapHealthChecks(HealthPath)
            .RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy)
            .ExcludeFromDescription();
}
