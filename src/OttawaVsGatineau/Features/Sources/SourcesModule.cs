using FluentValidation;
using OttawaVsGatineau.Features.Sources.GetBeyondMoney;
using OttawaVsGatineau.Features.Sources.GetSources;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.Features.Sources;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
public static class SourcesModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/sources";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // The reference catalog is read once, when the application starts and before its first request (AddSingletonBuiltAtStart):
    // invalid reference data throw a ReferenceDataException that lists every error with its file and JSON path, and the application
    // never starts on them. The points beyond money are a store of their own, outside the catalog and its edition, whose citations name
    // the sources of the catalog of the provider: read and checked when the application starts too (task 4.4).
    public static IServiceCollection AddSourcesModule(this IServiceCollection services) =>
        services
            .AddSingletonBuiltAtStart(_ => ReferenceCatalog.LoadEmbedded())
            .AddSingletonBuiltAtStart(provider => BeyondMoneyCatalog.LoadEmbedded(provider.GetRequiredService<ReferenceCatalog>()))
            .AddScoped<IRequestHandler<GetSourcesQuery, IReadOnlyList<SourceDto>>, GetSourcesHandler>()
            .AddScoped<IValidator<GetSourcesQuery>, GetSourcesValidator>()
            .AddScoped<IRequestHandler<GetBeyondMoneyQuery, IReadOnlyList<BeyondMoneyPointDto>>, GetBeyondMoneyHandler>()
            .AddScoped<IValidator<GetBeyondMoneyQuery>, GetBeyondMoneyValidator>();

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapSourcesModule(this IEndpointRouteBuilder endpoints)
    {
        // Every endpoint of the module is under its tag in the OpenAPI document and answers 429 beyond the requests that one address may
        // send (Shared/Http).
        var group = endpoints.MapGroup(Route).WithTags("Sources").RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
        GetSourcesEndpoint.Map(group);
        GetBeyondMoneyEndpoint.Map(group);
        return endpoints;
    }
}
