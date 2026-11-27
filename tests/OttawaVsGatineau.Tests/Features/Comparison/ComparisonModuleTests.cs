using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The registration of the module: its household budgets built from the parameters of Taxation, of Childcare, of Benefits and of
// Housing, of Transportation and the edition of the catalog of Sources when the server starts (it resolves its startup filters), whatever
// the order of the seven modules, then its household archetypes from its budgets (task 4.2), and the points beyond money of Sources
// (task 4.4): nine services built at start.
public sealed class ComparisonModuleTests
{
    [Fact]
    public void Builds_the_household_budgets_at_start_from_the_modules_registered_after_it()
    {
        var services = new ServiceCollection().AddComparisonModule().AddTransportationModule().AddHousingModule().AddBenefitsModule().AddChildcareModule().AddTaxationModule().AddSourcesModule().AddSingleton(TimeProvider.System);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        provider.GetServices<IStartupFilter>().Count().ShouldBe(9);
        provider.GetRequiredService<HouseholdArchetypes>().Years.ShouldBe([2026]);

        var reference = provider.GetRequiredService<ComparisonReference>();
        reference.Years.ShouldBe([2026]);
        reference.Budget(2026).Edition.ShouldBe(provider.GetRequiredService<ReferenceCatalog>().Edition);
    }
}
