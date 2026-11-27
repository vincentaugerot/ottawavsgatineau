using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Persistence;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.Features.Transportation;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class TransportationModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/transportation";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The parameters of the transportation are translated once, when the application starts (AddSingletonBuiltAtStart), from the
    // reference catalog of Sources, read from the provider: the order of the modules in Program.cs does not matter. Reference data that
    // the domain refuses throw a ReferenceDataException with their file and JSON path, and the application never starts. The comparison
    // reads its contract (task 3.14); the module has no slice yet.
    public static IServiceCollection AddTransportationModule(this IServiceCollection services) =>
        services.AddSingletonBuiltAtStart(provider => TransportationReference.From(provider.GetRequiredService<ReferenceCatalog>()));

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapTransportationModule(this IEndpointRouteBuilder endpoints)
    {
        // Every endpoint of the module is under its tag in the OpenAPI document and answers 429 beyond the requests that one address may
        // send (Shared/Http).
        var group = endpoints.MapGroup(Route).WithTags("Transportation").RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
        return endpoints;
    }
}
