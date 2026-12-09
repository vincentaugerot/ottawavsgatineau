using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OttawaVsGatineau.Domain.Waitlist;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.Features.Waitlist.JoinWaitlist;

// The fields of the use case, each nullable: the validator refuses a command without one of them, naming it. ConsentVersion is the
// version of the text of consent that the person agreed to by checking the box of the form (GET /waitlist/consent): the site sends
// it only when the box is checked.
public sealed record JoinWaitlistCommand(string? Email, string? Language, string? ConsentVersion) : ICommand<WaitlistReceiptDto>;

// Values only: never an entity, not even in a property (HS005). What the waitlist noted, as the domain reads the request: the
// address trimmed and in lowercase, the code of the language and the version of the consent. The same answer whether the address
// was new or already on the list, so that it never tells a third party that an address is registered.
public sealed record WaitlistReceiptDto(string Email, string Language, string ConsentVersion);

// Checks the shape of the input only: business rules stay in the aggregate. Each message is written in French for the person who
// fills the form of the site, under its field (task 4.6a), one per field.
internal sealed class JoinWaitlistValidator : AbstractValidator<JoinWaitlistCommand>
{
    public JoinWaitlistValidator()
    {
        RuleFor(command => command.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Le courriel manque : écrivez votre adresse, comme nom@exemple.ca.")
            .Must(EmailAddress.IsWellFormed)
            .WithMessage("Ce courriel n'est pas une adresse qu'un serveur de courriel livre : écrivez-la comme nom@exemple.ca, sans espace ni accent.");

        RuleFor(command => command.Language)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage($"La langue manque : l'un de ces codes, {string.Join(", ", WaitlistNames.AllLanguages)}.")
            .Must(WaitlistNames.IsLanguage)
            .WithMessage($"La langue doit être l'un de ces codes : {string.Join(", ", WaitlistNames.AllLanguages)}.");

        RuleFor(command => command.ConsentVersion)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Cochez la case du consentement : sans lui, la liste d'attente ne garde pas votre courriel.")
            .Must(WaitlistConsent.IsVersion)
            .WithMessage($"Ce consentement n'est pas une version de son texte : {string.Join(", ", WaitlistConsent.AllVersions)}. Rechargez la page pour lire le texte d'aujourd'hui.");
    }
}

// Changes the aggregate only: TransactionBehavior saves and commits it, and publishes its domain events before. No e-mail is sent:
// the waitlist has no mechanism for it in v1 (docs/architecture.md, D11), and the sign-up raises no event.
internal sealed class JoinWaitlistHandler(AppDbContext db, TimeProvider clock) : IRequestHandler<JoinWaitlistCommand, WaitlistReceiptDto>
{
    // The class of the transaction locks of the waitlist, the first key of pg_advisory_xact_lock(int, int), the second being the
    // hash of the address: two sign-ups of the same address wait for each other, those of two addresses never do.
    private const int SignupLockClass = 0x57414954; // "WAIT"

    public async Task<WaitlistReceiptDto> Handle(JoinWaitlistCommand command, CancellationToken cancellationToken)
    {
        var email = new EmailAddress(command.Email!);
        var language = WaitlistNames.LanguageOf(command.Language!);
        var receipt = new WaitlistReceiptDto(email.Value, WaitlistNames.CodeOf(language), command.ConsentVersion!.Trim());

        // An address already on the list keeps its first sign-up, and its consent, as they are: the answer is the same as for a new
        // one, so that it never tells a third party that the address is registered, and a third party never changes the language of
        // someone else. The person changes or withdraws it through the contact of the privacy policy. The lock, released by the
        // commit or the rollback of the command, makes two sign-ups of the same address at the same time read one after the other:
        // the second finds the first instead of breaking the unique index of the addresses with a 409 that would tell.
        await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock({SignupLockClass}, hashtext({email.Value}))", cancellationToken);
        if (await db.Set<WaitlistSignup>().AnyAsync(signup => signup.Email == email, cancellationToken))
            return receipt;

        db.Set<WaitlistSignup>().Add(WaitlistSignup.Join(email, language, receipt.ConsentVersion, clock.GetUtcNow()));
        return receipt;
    }
}

// A write: the limit of the writes by address, stricter than the global limit of the reads, which it passes too (Shared/Http).
// Its 400 is in the OpenAPI document (ProducesValidationProblem).
internal static class JoinWaitlistEndpoint
{
    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/", async (JoinWaitlistCommand command, IMediator mediator, CancellationToken cancellationToken) =>
                TypedResults.Ok(await mediator.Send(command, cancellationToken)))
            .ProducesValidationProblem()
            .RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressWritesPolicy);
}
