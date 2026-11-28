using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;

namespace OttawaVsGatineau.Shared.Http;

// Whether the API runs behind the edge of Railway (docs/architecture.md, D9, task 5.14), read from the section ForwardedHeaders of the
// configuration, such as "ForwardedHeaders": { "RailwayEdge": true }, or ForwardedHeaders__RailwayEdge in the environment. Off by
// default: in development, in the tests and in CI, the remote address of a request is that of its connection, and a header that a
// client writes never changes it.
// On Railway, every request reaches the container through the edge of Railway, and the connection comes from that edge: without this
// option, every visitor would share one window of the limit by address (RateLimitingServiceCollectionExtensions). The edge writes the
// address that connected to it in X-Forwarded-For and drops the value that a client sent (checked on the API of SideHub, on Railway,
// on 2026-10-07): the first address of the header is then the visitor, whatever the hops inside Railway. Railway publishes no address
// for its edge, so the trust rests on the path: the port of a service is reachable only through its edge. That holds only as long as
// nothing else sits in front of the API: a proxy of Cloudflare in front of api.ottawavsgatineau.com would make every visitor one of its
// addresses (D9, complement of 2026-11-28: the DNS alone, never a proxy, in front of the API).
public sealed class ForwardedHeadersSettings
{
    public const string Section = "ForwardedHeaders";

    public bool RailwayEdge { get; set; }
}

public static class ForwardedHeadersServiceCollectionExtensions
{
    public static IServiceCollection AddForwardedHeadersOfTheEdge(this IServiceCollection services)
    {
        services.AddOptions<ForwardedHeadersSettings>().BindConfiguration(ForwardedHeadersSettings.Section);
        services.AddOptions<ForwardedHeadersOptions>().Configure<IOptions<ForwardedHeadersSettings>>((options, settings) =>
        {
            // Only the address of the visitor: the API writes no link and no redirect, so the scheme and the host need no forwarding.
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
            if (!settings.Value.RailwayEdge)
                return;
            // Every address of the header, so that the first one, which the edge wrote, is the one that the API reads, and every
            // connection, since the edge has no address that Railway publishes (see above).
            options.ForwardLimit = null;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
        return services;
    }

    // First in the pipeline, before the rate limiter that reads the remote address. Without RailwayEdge, nothing is added: the default
    // options of ASP.NET Core would still trust a proxy on the loopback, which the API never has.
    public static IApplicationBuilder UseForwardedHeadersOfTheEdge(this IApplicationBuilder app)
    {
        var settings = app.ApplicationServices.GetRequiredService<IOptions<ForwardedHeadersSettings>>().Value;
        return settings.RailwayEdge ? app.UseForwardedHeaders() : app;
    }
}
