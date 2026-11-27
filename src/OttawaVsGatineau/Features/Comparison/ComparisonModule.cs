using FluentValidation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Comparison.GetHouseholdArchetypes;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.Features.Comparison;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class ComparisonModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/comparisons";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The household budget of each year is built once, when the application starts (AddSingletonBuiltAtStart), from the parameters of
    // Taxation, those of Childcare, those of Benefits, those of Housing, those of Transportation and the edition of the catalog of Sources, read from the provider: the order of the modules in Program.cs does not matter.
    // The household archetypes of each year (task 4.2) are built at start too, from the household budgets of the module, read from the
    // provider, for each year that a comparison covers; GetHouseholdArchetypes lists them.
    public static IServiceCollection AddComparisonModule(this IServiceCollection services) =>
        services
            .AddSingletonBuiltAtStart(provider => ComparisonReference.From(
                provider.GetRequiredService<TaxationReference>(),
                provider.GetRequiredService<ChildcareReference>(),
                provider.GetRequiredService<BenefitsReference>(),
                provider.GetRequiredService<HousingReference>(),
                provider.GetRequiredService<TransportationReference>(),
                provider.GetRequiredService<ReferenceCatalog>().Edition))
            .AddSingletonBuiltAtStart(provider => HouseholdArchetypes.From(provider.GetRequiredService<ComparisonReference>()))
            .AddScoped<IRequestHandler<CompareHouseholdsQuery, ComparisonDto>, CompareHouseholdsHandler>()
            .AddScoped<IValidator<CompareHouseholdsQuery>, CompareHouseholdsValidator>()
            .AddScoped<IRequestHandler<GetHouseholdArchetypesQuery, IReadOnlyList<HouseholdArchetypeDto>>, GetHouseholdArchetypesHandler>()
            .AddScoped<IValidator<GetHouseholdArchetypesQuery>, GetHouseholdArchetypesValidator>();

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapComparisonModule(this IEndpointRouteBuilder endpoints)
    {
        // Every endpoint of the module is under its tag in the OpenAPI document and answers 429 beyond the requests that one address may
        // send (Shared/Http).
        var group = endpoints.MapGroup(Route).WithTags("Comparison").RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
        CompareHouseholdsEndpoint.Map(group);
        GetHouseholdArchetypesEndpoint.Map(group);
        return endpoints;
    }
}
