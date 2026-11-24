using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The registration of the module: its household budgets built from the parameters of AddTaxationModule and the edition of the catalog
// of AddSourcesModule while the services are registered.
public sealed class ComparisonModuleTests
{
    [Fact]
    public void Registers_the_household_budgets_built_from_the_modules_registered_before_it()
    {
        var services = new ServiceCollection().AddSourcesModule().AddTaxationModule().AddComparisonModule();

        using var provider = services.BuildServiceProvider();
        var reference = provider.GetRequiredService<ComparisonReference>();
        reference.Years.ShouldBe([2026]);
        reference.Budget(2026).Edition.ShouldBe(provider.GetRequiredService<ReferenceCatalog>().Edition);
    }

    [Fact]
    public void Refuses_to_register_without_the_parameters_of_Taxation()
    {
        Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddSourcesModule().AddComparisonModule())
            .Message.ShouldContain("call AddTaxationModule first");
    }
}
