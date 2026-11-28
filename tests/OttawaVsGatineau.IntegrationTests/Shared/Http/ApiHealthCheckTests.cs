using System.Net;
using Microsoft.AspNetCore.Hosting;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The health check that Railway calls before it routes traffic to a deployment (task 5.14).
public sealed class ApiHealthCheckTests(PostgresDatabase database)
{
    [Fact]
    public async Task Answers_healthy_once_the_application_has_started()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(ApiHealthCheckServiceCollectionExtensions.HealthPath, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldBe("Healthy");
    }

    // The API computes without its database (D2): a database out of reach never makes it unhealthy, so Railway never restarts it for that.
    [Fact]
    public async Task Answers_healthy_without_a_reachable_database()
    {
        await using var app = new AppFactory(database);
        using var instance = app.WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:Database", "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=1"));

        var response = await instance.CreateClient().GetAsync(ApiHealthCheckServiceCollectionExtensions.HealthPath, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    // Railway and the verification after a deployment call it, never the site: it stays out of the document that the site reads.
    [Fact]
    public async Task Leaves_the_health_check_out_of_the_OpenAPI_document()
    {
        await using var app = new AppFactory(database);

        var document = await app.CreateClient().GetStringAsync(ApiDocumentServiceCollectionExtensions.DocumentPath, TestContext.Current.CancellationToken);

        document.ShouldNotContain(ApiHealthCheckServiceCollectionExtensions.HealthPath);
    }
}
