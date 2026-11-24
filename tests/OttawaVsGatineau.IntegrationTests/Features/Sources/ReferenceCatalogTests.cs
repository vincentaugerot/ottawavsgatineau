using System.Net;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Features.Sources;

// The application starts on the real reference data of data/, embedded in the web project, and serves the catalog it read at
// startup: the same files, byte for byte, as those of the clone.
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
        var onDisk = DataFilesOfTheRepository();
        catalog.Files.ShouldBe(onDisk.Keys.Order(StringComparer.Ordinal));
        catalog.Edition.ShouldBe(new ReferenceEdition(catalog.Documents.Select(document => document.Year).Distinct(), ReferenceEdition.FingerprintOf(onDisk)));
    }

    // data/**/*.json of the clone, the captures and the reference cases left out, by their path in the repository.
    private static Dictionary<string, byte[]> DataFilesOfTheRepository()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "OttawaVsGatineau.slnx")))
            root = root.Parent ?? throw new InvalidOperationException($"No OttawaVsGatineau.slnx above {AppContext.BaseDirectory}.");

        return Directory.EnumerateFiles(Path.Combine(root.FullName, "data"), "*.json", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(root.FullName, file).Replace('\\', '/'))
            .Where(path => !path.StartsWith("data/captures/", StringComparison.Ordinal) && !path.StartsWith("data/reference-cases/", StringComparison.Ordinal))
            .ToDictionary(path => path, path => File.ReadAllBytes(Path.Combine(root.FullName, path)), StringComparer.Ordinal);
    }
}
