using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Features.Sources;

// The application starts on the real reference data of data/, embedded in the web project, and serves the catalog it read at
// startup: the same files, byte for byte, as those of the clone. Invalid reference data stop its start, before any request.
public sealed class ReferenceCatalogTests(PostgresDatabase database)
{
    [Fact]
    public async Task Starts_with_the_reference_data_of_the_repository()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync($"/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var catalog = app.Services.GetRequiredService<ReferenceCatalog>();
        catalog.ShouldBeSameAs(app.Services.GetRequiredService<ReferenceCatalog>());
        catalog.Source("cra-taux-imposition-2026").Authority.ShouldBe(SourceAuthority.A);
        var onDisk = RepositoryData.Files();
        catalog.Files.ShouldBe(onDisk.Keys.Order(StringComparer.Ordinal));
        catalog.Edition.ShouldBe(new ReferenceEdition(catalog.Documents.Select(document => document.Year).Distinct(), ReferenceEdition.FingerprintOf(onDisk)));
    }

    // The catalog that AddSourcesModule builds at start is the one the provider gives: here, read from a copy of the files whose
    // registry is a list.
    [Fact]
    public void Stops_the_start_on_invalid_reference_data_naming_their_file_and_JSON_path()
    {
        var files = RepositoryData.Files();
        files[ReferenceCatalog.SourcesFile] = "[]"u8.ToArray();
        var failure = new StartFailure();
        using var app = new AppFactory(database).WithWebHostBuilder(builder => builder
            .ConfigureLogging(logging => logging.AddProvider(failure))
            .ConfigureTestServices(services => services.AddSingleton(_ => ReferenceCatalog.Load(files))));

        failure.Of<ReferenceDataException>(app).Errors.ShouldContain("data/sources.json: $: expected an object, found a list.");
    }
}
