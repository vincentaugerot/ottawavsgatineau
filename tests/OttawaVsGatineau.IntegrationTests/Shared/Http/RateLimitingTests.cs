using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Waitlist;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The limit of requests by address (task 4.3, a global limiter since HardSlice 0.3.0-preview.4, task 5.H): beyond the requests that
// one address may send in a window, the API answers 429 until the window ends, to that address alone, on every route, a route that no
// module maps included, without a line on the group of a module. Each write requires the stricter policy of the writes on its endpoint
// (task 4.11). AppFactory lifts the limit of the reads, unless the test keeps it with KeepRateLimits().
public sealed class RateLimitingTests(PostgresDatabase database)
{
    private static readonly IPAddress Client = IPAddress.Parse("203.0.113.1");
    private static readonly IPAddress OtherClient = IPAddress.Parse("203.0.113.2");

    [Fact]
    public async Task Answers_429_beyond_the_limit_of_an_address_with_the_delay_left_in_its_window()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 2);
        var client = instance.CreateClientFrom(Client);

        var first = await GetAsync(client, SourcesModule.Route + "?year=2026");
        var second = await GetAsync(client, HousingModule.Route + "/neighbourhoods?year=2026");
        var third = await GetAsync(client, ComparisonModule.Route + "/archetypes?year=2026");

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        second.StatusCode.ShouldBe(HttpStatusCode.OK);
        third.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        var retryAfter = int.Parse(third.Headers.GetValues("Retry-After").Single());
        retryAfter.ShouldBeInRange(1, 3600);
        third.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        var problem = await third.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe(StatusCodes.Status429TooManyRequests);
        problem.Title.ShouldBe("Too many requests.");
    }

    [Fact]
    public async Task Counts_the_requests_of_each_address_apart()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 1);

        var first = await GetAsync(instance.CreateClientFrom(Client), SourcesModule.Route);
        var limited = await GetAsync(instance.CreateClientFrom(Client), SourcesModule.Route);
        var other = await GetAsync(instance.CreateClientFrom(OtherClient), SourcesModule.Route);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        other.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    // A page of the site reads the 429 as it reads any response, and can wait before it asks again.
    [Fact]
    public async Task Answers_the_429_to_an_allowed_origin_with_its_CORS_headers()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 1, builder => builder.UseSetting("Cors:AllowedOrigins:0", "https://site.example"));
        var client = instance.CreateClientFrom(Client);

        await GetAsync(client, SourcesModule.Route);
        var request = new HttpRequestMessage(HttpMethod.Get, SourcesModule.Route);
        request.Headers.Add("Origin", "https://site.example");
        var limited = await client.SendAsync(request, TestContext.Current.CancellationToken);

        limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        limited.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe(["https://site.example"]);
        // Retry-After is no header that a browser shows a page of another origin without being told (task 4.11).
        limited.Headers.GetValues("Access-Control-Expose-Headers").ShouldBe(["Retry-After"]);
        limited.Headers.Contains("Retry-After").ShouldBeTrue();
    }

    // The global limiter covers what no module maps: the OpenAPI document, the health checks, and a route that does not exist.
    [Theory]
    [InlineData(ApiDocumentServiceCollectionExtensions.DocumentPath)]
    [InlineData(ApiHealthCheckServiceCollectionExtensions.HealthPath)]
    [InlineData("/no-such-route")]
    public async Task Limits_every_route_without_a_line_on_its_group(string route)
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 1);
        var client = instance.CreateClientFrom(Client);

        await GetAsync(client, route);
        var limited = await GetAsync(client, route);

        limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    // A write left without the policy of the writes would only meet the limit of the reads, twelve times higher.
    [Fact]
    public async Task Requires_the_policy_of_the_writes_on_every_write()
    {
        await using var app = new AppFactory(database).KeepRateLimits();

        var writes = app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Where(endpoint => endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods.Any(method => method != HttpMethods.Get) == true)
            .ToList();

        writes.ShouldNotBeEmpty();
        writes
            .Where(endpoint => endpoint.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName != RateLimitingServiceCollectionExtensions.PerAddressWritesPolicy)
            .Select(endpoint => endpoint.DisplayName)
            .ShouldBeEmpty("Require the policy of the writes on the endpoint, in its slice: .RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressWritesPolicy).");
    }

    // The writes of an address have a window of their own, much lower: once they are limited, the reads of the same address still go
    // through. A write passes both limits, so it counts in the window of the reads too.
    [Fact]
    public async Task Limits_the_writes_of_an_address_apart_from_its_reads()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 10, builder =>
        {
            builder.UseSetting("RateLimiting:WritePermitLimit", "1");
            builder.UseSetting("RateLimiting:WriteWindowSeconds", "3600");
        });
        var client = instance.CreateClientFrom(Client);

        var read = await GetAsync(client, SourcesModule.Route);
        var write = await PostAsync(client);
        var limitedWrite = await PostAsync(client);
        var otherAddress = await PostAsync(instance.CreateClientFrom(OtherClient));
        var secondRead = await GetAsync(client, SourcesModule.Route);

        read.StatusCode.ShouldBe(HttpStatusCode.OK);
        // A write that the validator refuses counts as any other: the limit is reached before the validation.
        write.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        limitedWrite.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        int.Parse(limitedWrite.Headers.GetValues("Retry-After").Single()).ShouldBeInRange(1, 3600);
        otherAddress.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        secondRead.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Is_lifted_by_AppFactory_unless_the_test_keeps_it()
    {
        await using var app = new AppFactory(database);
        using var instance = app.WithWebHostBuilder(builder => builder.UseSetting("RateLimiting:PermitLimit", "1"));
        var client = instance.CreateClientFrom(Client);

        for (var request = 0; request < 3; request++)
            (await GetAsync(client, SourcesModule.Route)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Gives_each_address_the_limit_of_the_configuration_by_default()
    {
        await using var app = new AppFactory(database).KeepRateLimits();

        var options = app.Services.GetRequiredService<IOptions<RateLimitingOptions>>().Value;

        options.PermitLimit.ShouldBe(120);
        options.WindowSeconds.ShouldBe(60);
        options.WritePermitLimit.ShouldBe(10);
        options.WriteWindowSeconds.ShouldBe(600);
    }

    [Theory]
    [InlineData("RateLimiting:PermitLimit", "RateLimiting:PermitLimit must be a positive number of requests.")]
    [InlineData("RateLimiting:WindowSeconds", "RateLimiting:WindowSeconds must be a positive number of seconds.")]
    [InlineData("RateLimiting:WritePermitLimit", "RateLimiting:WritePermitLimit must be a positive number of requests.")]
    [InlineData("RateLimiting:WriteWindowSeconds", "RateLimiting:WriteWindowSeconds must be a positive number of seconds.")]
    public async Task Stops_the_start_on_a_limit_or_a_window_that_is_not_positive(string setting, string message)
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = app.WithWebHostBuilder(builder => builder.UseSetting(setting, "0"));

        var failure = instance.StartFailure<OptionsValidationException>();

        failure.Message.ShouldContain(message);
    }

    // An instance whose window of an hour, which no test outlasts, lets <permitLimit> requests of an address through.
    private static WebApplicationFactory<Program> Limited(AppFactory app, int permitLimit, Action<IWebHostBuilder>? configure = null) =>
        app.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("RateLimiting:PermitLimit", permitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture));
            builder.UseSetting("RateLimiting:WindowSeconds", "3600");
            configure?.Invoke(builder);
        });

    private static Task<HttpResponseMessage> GetAsync(HttpClient client, string route) =>
        client.GetAsync(route, TestContext.Current.CancellationToken);

    // A sign-up that the validator refuses, so that the test writes no row: the limit counts it all the same.
    private static Task<HttpResponseMessage> PostAsync(HttpClient client) =>
        client.PostAsync(WaitlistModule.Route, JsonContent.Create(new { email = "jo" }), TestContext.Current.CancellationToken);
}
