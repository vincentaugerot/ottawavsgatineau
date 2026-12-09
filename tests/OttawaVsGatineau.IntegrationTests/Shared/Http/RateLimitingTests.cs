using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Waitlist;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The limit of requests by address (task 4.3): beyond the requests that one address may send in a window, the API answers 429 until
// the window ends, to that address alone. Each module requires the policy on its group (docs/rules/HS015.md), and each write the
// stricter policy of the writes on its endpoint (task 4.11).
public sealed class RateLimitingTests(PostgresDatabase database)
{
    // The header by which a test gives the remote address of its request, which TestServer leaves unknown.
    private const string AddressHeader = "X-Test-Remote-Address";

    [Fact]
    public async Task Answers_429_beyond_the_limit_of_an_address_with_the_delay_left_in_its_window()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 2);
        var client = instance.CreateClient();

        var first = await client.SendAsync(From("203.0.113.1", SourcesModule.Route + "?year=2026"), TestContext.Current.CancellationToken);
        var second = await client.SendAsync(From("203.0.113.1", HousingModule.Route + "/neighbourhoods?year=2026"), TestContext.Current.CancellationToken);
        var third = await client.SendAsync(From("203.0.113.1", ComparisonModule.Route + "/archetypes?year=2026"), TestContext.Current.CancellationToken);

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
        var client = instance.CreateClient();

        var first = await client.SendAsync(From("203.0.113.1", SourcesModule.Route), TestContext.Current.CancellationToken);
        var limited = await client.SendAsync(From("203.0.113.1", SourcesModule.Route), TestContext.Current.CancellationToken);
        var other = await client.SendAsync(From("203.0.113.2", SourcesModule.Route), TestContext.Current.CancellationToken);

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
        var client = instance.CreateClient();

        await client.SendAsync(From("203.0.113.1", SourcesModule.Route), TestContext.Current.CancellationToken);
        var request = From("203.0.113.1", SourcesModule.Route);
        request.Headers.Add("Origin", "https://site.example");
        var limited = await client.SendAsync(request, TestContext.Current.CancellationToken);

        limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        limited.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe(["https://site.example"]);
        // Retry-After is no header that a browser shows a page of another origin without being told (task 4.11).
        limited.Headers.GetValues("Access-Control-Expose-Headers").ShouldBe(["Retry-After"]);
        limited.Headers.Contains("Retry-After").ShouldBeTrue();
    }

    [Fact]
    public async Task Limits_the_OpenAPI_document_too()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 1);
        var client = instance.CreateClient();

        await client.SendAsync(From("203.0.113.1", ApiDocumentServiceCollectionExtensions.DocumentPath), TestContext.Current.CancellationToken);
        var limited = await client.SendAsync(From("203.0.113.1", ApiDocumentServiceCollectionExtensions.DocumentPath), TestContext.Current.CancellationToken);

        limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    // A module whose group forgets the policy would leave its endpoints without a limit: every read of the application requires the
    // policy by address, and every write the policy of the writes, which replaces that of its group (task 4.11).
    [Fact]
    public async Task Requires_the_policy_by_address_on_every_read_and_that_of_the_writes_on_every_write()
    {
        await using var app = new AppFactory(database).KeepRateLimits();

        var endpoints = app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToList();
        static bool IsWrite(RouteEndpoint endpoint) =>
            endpoint.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods.Any(method => method != HttpMethods.Get) == true;

        endpoints.ShouldNotBeEmpty();
        endpoints.Where(IsWrite).ShouldNotBeEmpty();
        endpoints
            .Where(endpoint => !IsWrite(endpoint))
            .Where(endpoint => endpoint.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName != RateLimitingServiceCollectionExtensions.PerAddressPolicy)
            .Select(endpoint => endpoint.DisplayName)
            .ShouldBeEmpty("Require the policy on the group of the module: MapGroup(Route).RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy).");
        endpoints
            .Where(IsWrite)
            .Where(endpoint => endpoint.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName != RateLimitingServiceCollectionExtensions.PerAddressWritesPolicy)
            .Select(endpoint => endpoint.DisplayName)
            .ShouldBeEmpty("Require the policy of the writes on the endpoint, in its slice: .RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressWritesPolicy).");
    }

    // The writes of an address have a window of their own: the reads of the same address do not use it, and once the writes are
    // limited, its reads still go through.
    [Fact]
    public async Task Counts_the_writes_of_an_address_apart_from_its_reads()
    {
        await using var app = new AppFactory(database).KeepRateLimits();
        using var instance = Limited(app, permitLimit: 2, builder =>
        {
            builder.UseSetting("RateLimiting:WritePermitLimit", "1");
            builder.UseSetting("RateLimiting:WriteWindowSeconds", "3600");
        });
        var client = instance.CreateClient();

        var read = await client.SendAsync(From("203.0.113.1", SourcesModule.Route), TestContext.Current.CancellationToken);
        var write = await client.SendAsync(Post("203.0.113.1"), TestContext.Current.CancellationToken);
        var limitedWrite = await client.SendAsync(Post("203.0.113.1"), TestContext.Current.CancellationToken);
        var otherAddress = await client.SendAsync(Post("203.0.113.2"), TestContext.Current.CancellationToken);
        var secondRead = await client.SendAsync(From("203.0.113.1", SourcesModule.Route), TestContext.Current.CancellationToken);

        read.StatusCode.ShouldBe(HttpStatusCode.OK);
        // A write that the validator refuses counts as any other: the limit is reached before the validation.
        write.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        limitedWrite.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        int.Parse(limitedWrite.Headers.GetValues("Retry-After").Single()).ShouldBeInRange(1, 3600);
        otherAddress.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        secondRead.StatusCode.ShouldBe(HttpStatusCode.OK);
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

    // An instance whose window of an hour lets <permitLimit> requests of an address through, and that reads the remote address of a
    // request from AddressHeader.
    private static WebApplicationFactory<Program> Limited(AppFactory app, int permitLimit, Action<IWebHostBuilder>? configure = null) =>
        app.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("RateLimiting:PermitLimit", permitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture));
            builder.UseSetting("RateLimiting:WindowSeconds", "3600");
            builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter, RemoteAddressFromHeader>());
            configure?.Invoke(builder);
        });

    private static HttpRequestMessage From(string address, string route)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, route);
        request.Headers.Add(AddressHeader, address);
        return request;
    }

    // A sign-up that the validator refuses, so that the test writes no row: the limit counts it all the same.
    private static HttpRequestMessage Post(string address)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, WaitlistModule.Route) { Content = JsonContent.Create(new { email = "jo" }) };
        request.Headers.Add(AddressHeader, address);
        return request;
    }

    // Runs before the middleware of the application: the rate limiter reads the address that the test gave.
    private sealed class RemoteAddressFromHeader : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, nextMiddleware) =>
            {
                if (context.Request.Headers.TryGetValue(AddressHeader, out var address))
                    context.Connection.RemoteIpAddress = IPAddress.Parse(address.ToString());
                return nextMiddleware(context);
            });
            next(app);
        };
    }
}
