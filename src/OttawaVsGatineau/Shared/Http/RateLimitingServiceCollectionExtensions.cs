using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace OttawaVsGatineau.Shared.Http;

// The requests that one address may send in a window, on the whole API, read from the section RateLimiting of the configuration, such
// as "RateLimiting": { "PermitLimit": 120, "WindowSeconds": 60 } in appsettings.json, or RateLimiting__PermitLimit in the environment.
// A request beyond the limit is answered with 429 until the window ends. A limit or a window that is not positive stops the start of
// the application.
// The writes, such as a sign-up to the waitlist (task 4.11), have a limit of their own, much lower: a person fills a form a few
// times, a script that fills the table thousands of times an hour. Several people behind the same address, such as the network of
// an office, share it: 10 by 10 minutes leaves each of them room to correct a typo.
public sealed class RateLimitingOptions
{
    public const string Section = "RateLimiting";

    public int PermitLimit { get; set; } = 120;

    public int WindowSeconds { get; set; } = 60;

    public int WritePermitLimit { get; set; } = 10;

    public int WriteWindowSeconds { get; set; } = 600;
}

public static class RateLimitingServiceCollectionExtensions
{
    // The policy of the writes by address: a fixed window per remote IP address, stricter than the global limit, which an endpoint
    // that writes requires on itself, in its slice (docs/rules/HS015.md). A write passes both limits, so it counts in the window of
    // the reads of its address too.
    public const string PerAddressWritesPolicy = "per-address-writes";

    // The partition of the requests whose remote address is unknown, which share one window.
    internal const string UnknownAddress = "unknown";

    // The global limiter of the application, applied by app.UseRateLimiter() in Program.cs to every request, before any endpoint runs:
    // a fixed window per remote address, without a queue, answered with 429 (HardSlice 0.3.0-preview.4). It is the counterpart of the
    // FallbackPolicy of authorization (docs/rules/HS015.md): a module, the next one included, is covered without a line on its group,
    // and so are the OpenAPI document, the health checks and a route that no module maps.
    // Behind the edge of Railway, the remote address is that of the edge until the forwarded headers are read, before the rate limiter
    // (ForwardedHeadersServiceCollectionExtensions): otherwise every visitor shares one window.
    public static IServiceCollection AddRateLimitingPerAddress(this IServiceCollection services)
    {
        services.AddOptions<RateLimitingOptions>()
            .BindConfiguration(RateLimitingOptions.Section)
            .Validate(options => options.PermitLimit > 0, "RateLimiting:PermitLimit must be a positive number of requests.")
            .Validate(options => options.WindowSeconds > 0, "RateLimiting:WindowSeconds must be a positive number of seconds.")
            .Validate(options => options.WritePermitLimit > 0, "RateLimiting:WritePermitLimit must be a positive number of requests.")
            .Validate(options => options.WriteWindowSeconds > 0, "RateLimiting:WriteWindowSeconds must be a positive number of seconds.")
            .ValidateOnStart();

        return services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.OnRejected = WriteRejectionAsync;
            limiter.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                var options = httpContext.RequestServices.GetRequiredService<IOptions<RateLimitingOptions>>().Value;
                return ByAddress(httpContext, options.PermitLimit, options.WindowSeconds);
            });
            limiter.AddPolicy(PerAddressWritesPolicy, httpContext =>
            {
                var options = httpContext.RequestServices.GetRequiredService<IOptions<RateLimitingOptions>>().Value;
                return ByAddress(httpContext, options.WritePermitLimit, options.WriteWindowSeconds);
            });
        });
    }

    private static RateLimitPartition<string> ByAddress(HttpContext httpContext, int permitLimit, int windowSeconds) =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? UnknownAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromSeconds(windowSeconds),
                QueueLimit = 0,
                AutoReplenishment = true
            });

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
