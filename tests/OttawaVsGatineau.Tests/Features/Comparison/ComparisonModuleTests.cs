using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The registration of the module: its household budgets built from the parameters of Taxation and the edition of the catalog of
// Sources when the server starts (it resolves its startup filters), whatever the order of the three modules.
public sealed class ComparisonModuleTests
{
    [Fact]
    public void Builds_the_household_budgets_at_start_from_the_modules_registered_after_it()
    {
        var services = new ServiceCollection().AddComparisonModule().AddTaxationModule().AddSourcesModule().AddSingleton(TimeProvider.System);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        provider.GetServices<IStartupFilter>().Count().ShouldBe(3);

        var reference = provider.GetRequiredService<ComparisonReference>();
        reference.Years.ShouldBe([2026]);
        reference.Budget(2026).Edition.ShouldBe(provider.GetRequiredService<ReferenceCatalog>().Edition);
    }
}
