using FluentValidation;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Comparison;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class ComparisonModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/comparisons";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The household budget of each year is built here from the parameters that AddTaxationModule translated and the edition of the
    // catalog that AddSourcesModule loaded, both of which must come first in Program.cs.
    public static IServiceCollection AddComparisonModule(this IServiceCollection services) =>
        services
            .AddSingleton(ComparisonReference.From(Registered<TaxationReference>(services, "AddTaxationModule"), Registered<ReferenceCatalog>(services, "AddSourcesModule").Edition))
            .AddScoped<IRequestHandler<CompareHouseholdsQuery, ComparisonDto>, CompareHouseholdsHandler>()
            .AddScoped<IValidator<CompareHouseholdsQuery>, CompareHouseholdsValidator>();

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapComparisonModule(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(Route);
        CompareHouseholdsEndpoint.Map(group);
        return endpoints;
    }

    // The instance that another module registered, which must come first in Program.cs.
    private static T Registered<T>(IServiceCollection services, string registration) where T : class =>
        services.LastOrDefault(service => service.ServiceType == typeof(T))?.ImplementationInstance as T
        ?? throw new InvalidOperationException(
            $"{nameof(AddComparisonModule)} composes the {typeof(T).Name} that {registration} registers: call {registration} first.");
}
