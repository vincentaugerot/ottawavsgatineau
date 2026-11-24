using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The registration of the module: its parameters translated from the catalog of Sources when the server starts (it resolves its
// startup filters), whatever the order of the modules, and a value that the domain refuses stops the start.
public sealed class TaxationModuleTests
{
    [Fact]
    public void Builds_the_parameters_at_start_from_the_catalog_of_the_sources_registered_after_it()
    {
        var services = new ServiceCollection().AddTaxationModule().AddSourcesModule().AddSingleton(TimeProvider.System);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        provider.GetServices<IStartupFilter>().Count().ShouldBe(2);

        provider.GetRequiredService<TaxationReference>().FederalPayrollYears.ShouldBe([2026]);
    }

    [Fact]
    public void Stops_the_start_on_a_value_that_the_domain_refuses_naming_its_file_and_JSON_path()
    {
        var services = new ServiceCollection().AddTaxationModule();
        services.AddSingleton(_ => TaxationFiles.Catalog((TaxationFiles.PayrollFile, TaxationFiles.Payroll(changed: ("ei.employeeRate", 1.63m)))));
        using var provider = services.BuildServiceProvider();

        Should.Throw<ReferenceDataException>(() => provider.GetServices<IStartupFilter>().ToList()).Errors
            .ShouldContain(error => error.StartsWith($"{TaxationFiles.PayrollFile}: $.ei.employeeRate: The rate 1.63 is not a fraction between 0 and 1.", StringComparison.Ordinal));
    }
}
