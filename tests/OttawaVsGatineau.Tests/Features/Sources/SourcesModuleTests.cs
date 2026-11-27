using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The registration of the module: the reference catalog, then the points beyond money on the sources of the catalog of the provider,
// both built when the server starts (it resolves its startup filters). A point whose source the catalog of the provider lacks stops the
// start, naming its file and its JSON path.
public sealed class SourcesModuleTests
{
    [Fact]
    public void Builds_the_catalog_and_the_points_beyond_money_at_start()
    {
        var services = new ServiceCollection().AddSourcesModule().AddSingleton(TimeProvider.System);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        provider.GetServices<IStartupFilter>().Count().ShouldBe(2);

        provider.GetRequiredService<ReferenceCatalog>().Years.ShouldBe([2026]);
        provider.GetRequiredService<BeyondMoneyCatalog>().Years.ShouldBe([2026]);
    }

    [Fact]
    public void Stops_the_start_on_a_point_whose_source_the_catalog_of_the_provider_lacks()
    {
        var files = Repository.EmbeddedDataFiles();
        files[ReferenceCatalog.SourcesFile] = Encoding.UTF8.GetBytes("""{ "sources": [] }""");
        foreach (var file in files.Keys.Where(file => file != ReferenceCatalog.SourcesFile).ToList())
            files.Remove(file);
        var services = new ServiceCollection().AddSourcesModule();
        services.AddSingleton(_ => ReferenceCatalog.Load(files));
        using var provider = services.BuildServiceProvider();

        Should.Throw<ReferenceDataException>(() => provider.GetServices<IStartupFilter>().ToList()).Errors
            .ShouldContain("data/beyond-money/2026.json: $.points[0].ottawa.citations[0].source: unknown source 'ontario-admission-conseils-scolaires': declare it in data/sources.json.");
    }
}
