using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class TaxationModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/taxation";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The parameters of the domain are translated here from the reference catalog that AddSourcesModule loaded, while the application
    // registers its services: reference data that the domain refuses throw a ReferenceDataException, and the application never starts.
    public static IServiceCollection AddTaxationModule(this IServiceCollection services) =>
        services.AddSingleton(TaxationReference.From(RegisteredCatalog(services)));

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapTaxationModule(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(Route);
        return endpoints;
    }

    // The catalog instance that AddSourcesModule registered, which must come first in Program.cs.
    private static ReferenceCatalog RegisteredCatalog(IServiceCollection services) =>
        services.LastOrDefault(service => service.ServiceType == typeof(ReferenceCatalog))?.ImplementationInstance as ReferenceCatalog
        ?? throw new InvalidOperationException(
            $"{nameof(AddTaxationModule)} translates the reference catalog that AddSourcesModule registers: call AddSourcesModule first.");
}
