using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Shared.Behaviors;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison;

// The order of the modules in Program.cs does not matter: each builds its services when the application starts, from the provider
// (AddSingletonBuiltAtStart). Here, an application built as Program.cs builds it, but with Comparison, Transportation, Housing, Benefits,
// Childcare, Taxation then Sources, the reverse of Program.cs, and a connection string that points to no server: it starts and computes a comparison.
public sealed class ComparisonModuleTests
{
    [Fact]
    public async Task Starts_and_compares_with_the_seven_modules_registered_in_the_reverse_order()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = AppFactory.TestEnvironment });
        builder.WebHost.UseTestServer();
        builder.Host.UseDefaultServiceProvider(options => options.ValidateScopes = options.ValidateOnBuild = true);
        builder.Configuration[$"ConnectionStrings:{PersistenceServiceCollectionExtensions.ConnectionStringName}"] =
            "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=1";
        builder.Services.AddProblemDetails();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddPersistence(builder.Configuration);
        builder.Services.AddMediator();
        builder.Services.AddPipelineBehaviors();
        builder.Services.AddOutbox();
        builder.Services.AddComparisonModule();
        builder.Services.AddTransportationModule();
        builder.Services.AddHousingModule();
        builder.Services.AddBenefitsModule();
        builder.Services.AddChildcareModule();
        builder.Services.AddTaxationModule();
        builder.Services.AddSourcesModule();
        await using var app = builder.Build();
        app.MapComparisonModule();
        app.MapTransportationModule();
        app.MapHousingModule();
        app.MapBenefitsModule();
        app.MapChildcareModule();
        app.MapTaxationModule();
        app.MapSourcesModule();

        await app.StartAsync(TestContext.Current.CancellationToken);
        var response = await app.GetTestClient().GetAsync(ComparisonModule.Route + "?year=2026&income=85000&workplace=ottawa&child=3,5&bedrooms=two-bedrooms&car=15000&transitTeleworkDays=2", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var comparison = await response.Content.ReadFromJsonAsync<ComparisonDto>(TestContext.Current.CancellationToken);
        comparison.ShouldNotBeNull().Lines.Select(line => line.Id).ShouldBe(["taxes-and-contributions", "childcare", "benefits", "rent", "electricity-and-heating", "sales-tax", "car", "transit"]);
        comparison.Edition.Fingerprint.ShouldBe(app.Services.GetRequiredService<ReferenceCatalog>().Edition.Fingerprint);
        app.Services.GetRequiredService<TaxationReference>().TaxesAndContributionsYears.ShouldBe([2026]);
        app.Services.GetRequiredService<TaxationReference>().SalesTaxYears.ShouldBe([2026]);
        app.Services.GetRequiredService<ChildcareReference>().Years.ShouldBe([2026]);
        app.Services.GetRequiredService<BenefitsReference>().Years.ShouldBe([2026]);
        app.Services.GetRequiredService<HousingReference>().Years.ShouldBe([2026]);
        app.Services.GetRequiredService<TransportationReference>().Years.ShouldBe([2026]);
        await app.StopAsync(TestContext.Current.CancellationToken);
    }
}
