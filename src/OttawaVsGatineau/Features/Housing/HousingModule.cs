using FluentValidation;
using OttawaVsGatineau.Features.Housing.GetCities;
using OttawaVsGatineau.Features.Housing.GetNeighbourhoods;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.Features.Housing;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class HousingModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/housing";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The parameters of the housing are translated once, when the application starts (AddSingletonBuiltAtStart), from the reference
    // catalog of Sources, read from the provider: the order of the modules in Program.cs does not matter. Reference data that the domain
    // refuses throw a ReferenceDataException with their file and JSON path, and the application never starts. The comparison reads its
    // contract (task 3.6), GetNeighbourhoods lists the neighbourhoods of each side for the form of the site, with their rents (task 4.8),
    // and GetCities the average rents of each city (task 4.8).
    public static IServiceCollection AddHousingModule(this IServiceCollection services) =>
        services
            .AddSingletonBuiltAtStart(provider => HousingReference.From(provider.GetRequiredService<ReferenceCatalog>()))
            .AddScoped<IRequestHandler<GetNeighbourhoodsQuery, IReadOnlyList<NeighbourhoodDto>>, GetNeighbourhoodsHandler>()
            .AddScoped<IValidator<GetNeighbourhoodsQuery>, GetNeighbourhoodsValidator>()
            .AddScoped<IRequestHandler<GetCitiesQuery, IReadOnlyList<CityDto>>, GetCitiesHandler>()
            .AddScoped<IValidator<GetCitiesQuery>, GetCitiesValidator>();

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapHousingModule(this IEndpointRouteBuilder endpoints)
    {
        // Every endpoint of the module is under its tag in the OpenAPI document and answers 429 beyond the requests that one address may
        // send (Shared/Http).
        var group = endpoints.MapGroup(Route).WithTags("Housing").RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
        GetNeighbourhoodsEndpoint.Map(group);
        GetCitiesEndpoint.Map(group);
        return endpoints;
    }
}
