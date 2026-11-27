using FluentValidation;
using OttawaVsGatineau.Features.Waitlist.GetWaitlistConsent;
using OttawaVsGatineau.Features.Waitlist.JoinWaitlist;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Waitlist;

// The public contract of the module: Program.cs registers and maps it, other modules use only the types of this namespace (HS012).
// The waitlist of the detailed report (spec, section 5): the only writes of the application, the only module that reads PostgreSQL
// (D2). The rest of the API starts and computes without a reachable database.
public static class WaitlistModule
{
    // The route of the group that maps the endpoints of the module: the integration tests of its slices call theirs under it.
    public const string Route = "/waitlist";

    // Handlers are registered by their contract only: endpoints reach them through IMediator, never directly.
    // JoinWaitlist records a sign-up and its consent, without sending any e-mail; GetWaitlistConsent serves the text of consent that
    // the form shows, and its version.
    public static IServiceCollection AddWaitlistModule(this IServiceCollection services) =>
        services
            .AddScoped<IRequestHandler<JoinWaitlistCommand, WaitlistReceiptDto>, JoinWaitlistHandler>()
            .AddScoped<IValidator<JoinWaitlistCommand>, JoinWaitlistValidator>()
            .AddScoped<IRequestHandler<GetWaitlistConsentQuery, WaitlistConsentDto>, GetWaitlistConsentHandler>();

    // Each slice maps its endpoint on the group of the module: <Slice>Endpoint.Map(group).
    public static IEndpointRouteBuilder MapWaitlistModule(this IEndpointRouteBuilder endpoints)
    {
        // Every endpoint of the module is under its tag in the OpenAPI document and answers 429 beyond the requests that one address may
        // send (Shared/Http).
        var group = endpoints.MapGroup(Route).WithTags("Waitlist").RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
        JoinWaitlistEndpoint.Map(group);
        GetWaitlistConsentEndpoint.Map(group);
        return endpoints;
    }
}
