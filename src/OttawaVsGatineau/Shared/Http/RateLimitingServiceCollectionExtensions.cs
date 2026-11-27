using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace OttawaVsGatineau.Shared.Http;

// The requests that one address may send in a window, read from the section RateLimiting of the configuration, such as
// "RateLimiting": { "PermitLimit": 120, "WindowSeconds": 60 }, or RateLimiting__PermitLimit in the environment. A request beyond
// the limit is answered with 429 until the window ends. A limit or a window that is not positive stops the start of the application.
public sealed class RateLimitingOptions
{
    public const string Section = "RateLimiting";

    public int PermitLimit { get; set; } = 120;

    public int WindowSeconds { get; set; } = 60;
}

public static class RateLimitingServiceCollectionExtensions
{
    // The policy by address: a fixed window per remote IP address, without a queue. Each module requires it on its group, in
    // <Module>Module.cs (docs/rules/HS015.md), and Program.cs on its technical endpoints, such as the OpenAPI document.
    public const string PerAddressPolicy = "per-address";

    // The partition of the requests whose remote address is unknown, which share one window.
    internal const string UnknownAddress = "unknown";

    public static IServiceCollection AddRateLimitingPerAddress(this IServiceCollection services)
    {
        services.AddOptions<RateLimitingOptions>()
            .BindConfiguration(RateLimitingOptions.Section)
            .Validate(options => options.PermitLimit > 0, "RateLimiting:PermitLimit must be a positive number of requests.")
            .Validate(options => options.WindowSeconds > 0, "RateLimiting:WindowSeconds must be a positive number of seconds.")
            .ValidateOnStart();

        return services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.OnRejected = WriteRejectionAsync;
            limiter.AddPolicy(PerAddressPolicy, httpContext =>
            {
                var options = httpContext.RequestServices.GetRequiredService<IOptions<RateLimitingOptions>>().Value;
                return RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? UnknownAddress,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = options.PermitLimit,
                        Window = TimeSpan.FromSeconds(options.WindowSeconds),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });
        });
    }

    // The 429, with the seconds left in the window in Retry-After and the problem details that the other errors of the API write.
    private static async ValueTask WriteRejectionAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var httpContext = context.HttpContext;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            httpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

        // The status is the answer: a client whose Accept header refuses problem details still gets it, without a body.
        await httpContext.RequestServices.GetRequiredService<IProblemDetailsService>().TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = { Title = "Too many requests.", Detail = "This address sent too many requests: retry after the delay of Retry-After." }
        });
    }
}
