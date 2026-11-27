using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Waitlist;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The CORS policy of the application (task 4.3): a page of an allowed origin, such as the development server of the site, reads the
// responses of the API from a browser, a page of another origin does not, and a request without an Origin header, such as the build
// of the site, gets the response it always got.
public sealed class CrossOriginTests(PostgresDatabase database)
{
    private const string Site = "https://site.example";
    private const string Route = SourcesModule.Route + "?year=2026";

    [Fact]
    public async Task Lets_a_page_of_an_allowed_origin_read_a_response()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);

        var response = await instance.CreateClient().SendAsync(Get(Route, Site), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe([Site]);
    }

    // The site shows each 400 next to its field: the problem details of a validation error, written by the exception handler, carry
    // the headers too.
    [Fact]
    public async Task Lets_a_page_of_an_allowed_origin_read_a_validation_problem()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);

        var response = await instance.CreateClient().SendAsync(Get(ComparisonModule.Route + "?year=2025&income=55000", Site), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe([Site]);
    }

    [Fact]
    public async Task Refuses_a_page_of_another_origin_without_changing_the_response()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);
        var client = instance.CreateClient();

        var refused = await client.SendAsync(Get(Route, "https://other.example"), TestContext.Current.CancellationToken);
        var withoutOrigin = await client.GetAsync(Route, TestContext.Current.CancellationToken);

        refused.StatusCode.ShouldBe(HttpStatusCode.OK);
        refused.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
        withoutOrigin.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
        (await refused.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
            .ShouldBe(await withoutOrigin.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    // No origin is allowed by default: the configuration names the site, Development its development server.
    [Fact]
    public async Task Allows_no_origin_without_configuration()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().SendAsync(Get(Route, Site), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
    }

    [Fact]
    public async Task Answers_the_preflight_of_a_GET_with_the_methods_that_the_API_serves()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);

        var response = await instance.CreateClient().SendAsync(Preflight(ComparisonModule.Route, Site, "GET"), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        response.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe([Site]);
        response.Headers.GetValues("Access-Control-Allow-Methods").ShouldBe(["GET,POST"]);
    }

    // The form of the waitlist posts its JSON body (task 4.11): a type that a browser never sends without asking, so its page asks
    // first whether it may send Content-Type with a POST.
    [Fact]
    public async Task Answers_the_preflight_of_the_POST_of_the_waitlist_with_its_Content_Type()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);
        var preflight = Preflight(WaitlistModule.Route, Site, "POST");
        preflight.Headers.Add("Access-Control-Request-Headers", "content-type");

        var response = await instance.CreateClient().SendAsync(preflight, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        response.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe([Site]);
        response.Headers.GetValues("Access-Control-Allow-Methods").ShouldBe(["GET,POST"]);
        response.Headers.GetValues("Access-Control-Allow-Headers").ShouldBe(["Content-Type"]);
    }

    // A validation problem of the POST reaches the page that sent it, which shows each message under its field.
    [Fact]
    public async Task Lets_a_page_of_an_allowed_origin_read_the_validation_problem_of_a_POST()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);
        var request = new HttpRequestMessage(HttpMethod.Post, WaitlistModule.Route)
        {
            Content = JsonContent.Create(new { email = "jo", language = "fr" })
        };
        request.Headers.Add("Origin", Site);

        var response = await instance.CreateClient().SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe([Site]);
    }

    // A browser sends nothing else than a GET or the POST of the waitlist: a method or a header that the API does not serve is never
    // allowed.
    [Fact]
    public async Task Refuses_the_preflight_of_another_method_or_of_a_header_that_the_API_does_not_read()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site);
        var client = instance.CreateClient();

        var delete = await client.SendAsync(Preflight(ComparisonModule.Route, Site, "DELETE"), TestContext.Current.CancellationToken);
        var header = Preflight(ComparisonModule.Route, Site, "GET");
        header.Headers.Add("Access-Control-Request-Headers", "x-custom");
        var withHeader = await client.SendAsync(header, TestContext.Current.CancellationToken);
        var otherOrigin = await client.SendAsync(Preflight(ComparisonModule.Route, "https://other.example", "GET"), TestContext.Current.CancellationToken);

        delete.Headers.GetValues("Access-Control-Allow-Methods").ShouldNotContain("DELETE");
        // The preflight names the only header that the API reads, Content-Type, never the one asked: the browser then refuses it.
        withHeader.Headers.GetValues("Access-Control-Allow-Headers").ShouldBe(["Content-Type"]);
        otherOrigin.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
    }

    [Fact]
    public async Task Stops_the_start_on_an_allowed_origin_that_no_browser_sends()
    {
        await using var app = new AppFactory(database);
        using var instance = Allowing(app, Site + "/");

        var failure = instance.StartFailure<OptionsValidationException>();

        failure.Message.ShouldContain("Cors:AllowedOrigins must hold origins only");
    }

    internal static WebApplicationFactory<Program> Allowing(AppFactory app, string origin) =>
        app.WithWebHostBuilder(builder => builder.UseSetting("Cors:AllowedOrigins:0", origin));

    internal static HttpRequestMessage Get(string route, string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, route);
        request.Headers.Add("Origin", origin);
        return request;
    }

    private static HttpRequestMessage Preflight(string route, string origin, string method)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, route);
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", method);
        return request;
    }
}
