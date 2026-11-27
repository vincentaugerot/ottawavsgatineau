using System.Text;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Features.Sources;

// The application starts on the points beyond money of data/beyond-money/, embedded in the web project apart from the catalog, and
// keeps the edition of the catalog alone. Invalid points stop its start, before any request, naming their file and JSON path.
public sealed class BeyondMoneyCatalogTests(PostgresDatabase database)
{
    private const string File2026 = "data/beyond-money/2026.json";

    [Fact]
    public async Task Starts_with_the_points_of_the_repository_outside_the_edition_of_the_catalog()
    {
        await using var app = new AppFactory(database);

        var points = app.Services.GetRequiredService<BeyondMoneyCatalog>();

        points.ShouldBeSameAs(app.Services.GetRequiredService<BeyondMoneyCatalog>());
        points.Years.ShouldBe([2026]);
        var catalog = app.Services.GetRequiredService<ReferenceCatalog>();
        points.Of(2026).ShouldBe(BeyondMoneyCatalog.Load(RepositoryData.BeyondMoneyFiles(), catalog).Of(2026));
        points.Of(2026).Count.ShouldBe(13);
        catalog.Files.ShouldNotContain(file => file.StartsWith(BeyondMoneyCatalog.Folder, StringComparison.Ordinal));
        catalog.Edition.Fingerprint.ShouldBe(Domain.Sources.ReferenceEdition.FingerprintOf(RepositoryData.Files()));
    }

    // The points that AddSourcesModule builds at start are those the provider gives: here, read from a copy of the file of the
    // repository whose first point has an id out of kebab case.
    [Fact]
    public void Stops_the_start_on_invalid_points_naming_their_file_and_JSON_path()
    {
        var files = RepositoryData.BeyondMoneyFiles();
        var points = Encoding.UTF8.GetString(files[File2026]);
        points.Split("\"id\": \"school-language\"").Length.ShouldBe(2, $"{File2026} has the point school-language once.");
        files[File2026] = Encoding.UTF8.GetBytes(points.Replace("\"id\": \"school-language\"", "\"id\": \"School language\"", StringComparison.Ordinal));
        using var app = new AppFactory(database).WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton(provider => BeyondMoneyCatalog.Load(files, provider.GetRequiredService<ReferenceCatalog>()))));

        app.StartFailure<ReferenceDataException>().Errors.ShouldBe(
            [$"{File2026}: $.points[0]: The id 'School language' of a point beyond money is not words in lowercase letters and digits separated by a hyphen."]);
    }
}
