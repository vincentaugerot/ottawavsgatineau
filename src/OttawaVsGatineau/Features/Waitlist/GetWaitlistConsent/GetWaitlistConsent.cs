using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Waitlist.GetWaitlistConsent;

// The text of consent of the waitlist that the form of the site shows today, and its version, which the site sends with a sign-up
// (JoinWaitlist) once the box is checked: the text that a person agrees to and the version that the API records come from one place,
// the contract of the module (WaitlistConsent).
public sealed record GetWaitlistConsentQuery : IQuery<WaitlistConsentDto>;

// Values only: never an entity, not even in a property. The current version and its text in each language of the waitlist, in the
// order of WaitlistNames (fr, then en).
public sealed record WaitlistConsentDto(string Version, IReadOnlyList<ConsentTextDto> Texts);

// The text of a version in one language, by its code (fr, en).
public sealed record ConsentTextDto(string Language, string Text);

// Computes the DTO from the contract of the module: it reads no database, never saves, and runs outside any transaction, so that the
// site builds its form without a reachable database (D2).
internal sealed class GetWaitlistConsentHandler : IRequestHandler<GetWaitlistConsentQuery, WaitlistConsentDto>
{
    public Task<WaitlistConsentDto> Handle(GetWaitlistConsentQuery query, CancellationToken cancellationToken) =>
        Task.FromResult(new WaitlistConsentDto(
            WaitlistConsent.CurrentVersion,
            [.. WaitlistNames.AllLanguages.Select(language => new ConsentTextDto(language, WaitlistConsent.TextOf(WaitlistConsent.CurrentVersion, language)))]));
}

internal static class GetWaitlistConsentEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/consent", async (IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(new GetWaitlistConsentQuery(), cancellationToken)));
}
