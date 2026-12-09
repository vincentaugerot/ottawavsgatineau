using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The address of the visitor behind the edge of Railway (task 5.14): with ForwardedHeaders:RailwayEdge, the limit by address counts the
// first address of X-Forwarded-For, which the edge writes; without it, the header that a client writes never changes the address that
// the limit counts. TestServer gives every request the same connection, as the edge does on Railway.
public sealed class ForwardedHeadersTests(PostgresDatabase database)
{
    [Fact]
    public async Task Counts_each_visitor_apart_behind_the_edge_of_Railway()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, railwayEdge: true);
        var client = instance.CreateClient();

        var first = await client.SendAsync(Forwarded("203.0.113.1"), TestContext.Current.CancellationToken);
        var limited = await client.SendAsync(Forwarded("203.0.113.1"), TestContext.Current.CancellationToken);
        var other = await client.SendAsync(Forwarded("203.0.113.2"), TestContext.Current.CancellationToken);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        other.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    // The edge writes the visitor first, then the hops inside Railway: the first address is the one counted, whatever follows it.
    [Fact]
    public async Task Reads_the_first_address_of_the_header_behind_the_edge_of_Railway()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, railwayEdge: true);
        var client = instance.CreateClient();

        var first = await client.SendAsync(Forwarded("203.0.113.1, 10.0.0.1"), TestContext.Current.CancellationToken);
        var sameVisitor = await client.SendAsync(Forwarded("203.0.113.1, 10.0.0.2"), TestContext.Current.CancellationToken);
        var otherVisitor = await client.SendAsync(Forwarded("203.0.113.2, 10.0.0.1"), TestContext.Current.CancellationToken);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        sameVisitor.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        otherVisitor.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    // Anywhere else, a client that writes the header would get a window of its own at each request.
    [Fact]
    public async Task Ignores_the_header_of_a_client_by_default()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, railwayEdge: false);
        var client = instance.CreateClient();

        var first = await client.SendAsync(Forwarded("203.0.113.1"), TestContext.Current.CancellationToken);
        var otherHeader = await client.SendAsync(Forwarded("203.0.113.2"), TestContext.Current.CancellationToken);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        otherHeader.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    // An instance whose window of an hour lets one request of an address through.
    private static WebApplicationFactory<Program> Limited(AppFactory app, bool railwayEdge) =>
        app.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("RateLimiting:PermitLimit", "1");
            builder.UseSetting("RateLimiting:WindowSeconds", "3600");
            if (railwayEdge)
                builder.UseSetting("ForwardedHeaders:RailwayEdge", "true");
        });

    private static HttpRequestMessage Forwarded(string addresses)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, SourcesModule.Route + "?year=2026");
        request.Headers.Add("X-Forwarded-For", addresses);
        return request;
    }
}
