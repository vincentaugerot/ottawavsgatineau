using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Housing;

// The registration of the module: its parameters translated from the catalog of Sources when the server starts (it resolves its
// startup filters), whatever the order of the modules, and a value that the domain refuses stops the start.
public sealed class HousingModuleTests
{
    [Fact]
    public void Builds_the_parameters_at_start_from_the_catalog_of_the_sources_registered_after_it()
    {
        var services = new ServiceCollection().AddHousingModule().AddSourcesModule().AddSingleton(TimeProvider.System);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        provider.GetServices<IStartupFilter>().Count().ShouldBe(3);

        provider.GetRequiredService<HousingReference>().Years.ShouldBe([2026]);
    }

    [Fact]
    public void Stops_the_start_on_a_value_that_the_domain_refuses_naming_its_file_and_JSON_path()
    {
        var services = new ServiceCollection().AddHousingModule();
        services.AddSingleton(_ => HousingData.Catalog((HousingData.OttawaElectricity, HousingData.Change(HousingReference.TotalLossFactor[2..], 0.9m))));
        using var provider = services.BuildServiceProvider();

        Should.Throw<ReferenceDataException>(() => provider.GetServices<IStartupFilter>().ToList()).Errors
            .ShouldContain(error => error.StartsWith($"{HousingData.OttawaElectricity}: {HousingReference.Periods}: ", StringComparison.Ordinal)
                && error.Contains("loss factor", StringComparison.Ordinal));
    }
}
