using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Persistence;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.Features.Childcare;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class ChildcareModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/childcare";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The parameters of the childcare are translated once, when the application starts (AddSingletonBuiltAtStart), from the reference
    // catalog of Sources, read from the provider: the order of the modules in Program.cs does not matter. Reference data that the domain
    // refuses throw a ReferenceDataException with their file and JSON path, and the application never starts. The module has no slice
    // yet: the comparison reads its contract (task 2.14).
    public static IServiceCollection AddChildcareModule(this IServiceCollection services) =>
        services.AddSingletonBuiltAtStart(provider => ChildcareReference.From(provider.GetRequiredService<ReferenceCatalog>()));

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapChildcareModule(this IEndpointRouteBuilder endpoints)
    {
        // Every endpoint of the module is under its tag in the OpenAPI document and answers 429 beyond the requests that one address may
        // send (Shared/Http).
        var group = endpoints.MapGroup(Route).WithTags("Childcare").RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
        return endpoints;
    }
}
