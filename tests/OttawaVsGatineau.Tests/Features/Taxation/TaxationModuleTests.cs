using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The registration of the module: its parameters translated from the catalog of AddSourcesModule while the services are registered.
public sealed class TaxationModuleTests
{
    [Fact]
    public void Registers_the_parameters_translated_from_the_catalog_of_the_sources()
    {
        var services = new ServiceCollection().AddSourcesModule().AddTaxationModule();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<TaxationReference>().FederalPayrollYears.ShouldBe([2026]);
    }

    [Fact]
    public void Refuses_to_register_without_the_catalog_of_the_sources()
    {
        Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddTaxationModule())
            .Message.ShouldContain("call AddSourcesModule first");
    }
}
