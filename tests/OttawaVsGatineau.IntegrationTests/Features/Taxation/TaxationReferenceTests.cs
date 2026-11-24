using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.IntegrationTests.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Features.Taxation;

// AddTaxationModule translates the catalog of Sources when the application starts: a value that the domain refuses stops the start,
// before any request, with its file and its JSON path.
public sealed class TaxationReferenceTests(PostgresDatabase database)
{
    private const string PayrollFile = "data/2026/federal/payroll.json";

    [Fact]
    public void Stops_the_start_on_a_value_that_the_domain_refuses_naming_its_file_and_JSON_path()
    {
        var files = RepositoryData.Files();
        var payroll = Encoding.UTF8.GetString(files[PayrollFile]);
        payroll.Split("\"value\": 0.0163,").Length.ShouldBe(2, $"{PayrollFile} holds $.ei.employeeRate once, at 0.0163.");
        files[PayrollFile] = Encoding.UTF8.GetBytes(payroll.Replace("\"value\": 0.0163,", "\"value\": 1.63,", StringComparison.Ordinal));
        var failure = new StartFailure();
        using var app = new AppFactory(database).WithWebHostBuilder(builder => builder
            .ConfigureLogging(logging => logging.AddProvider(failure))
            .ConfigureTestServices(services => services.AddSingleton(_ => ReferenceCatalog.Load(files))));

        failure.Of<ReferenceDataException>(app).Errors
            .ShouldContain(error => error.StartsWith($"{PayrollFile}: $.ei.employeeRate: The rate 1.63 is not a fraction between 0 and 1.", StringComparison.Ordinal));
    }
}
