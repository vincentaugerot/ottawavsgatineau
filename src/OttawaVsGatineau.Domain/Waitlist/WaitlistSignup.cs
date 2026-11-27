namespace OttawaVsGatineau.Domain.Waitlist;

// A person on the waitlist of the detailed report (spec, section 5): the address, the language in which to tell them, the version
// of the text of the consent they gave, and the instant the API received it. Nothing is sent to the address in v1. The consent is
// explicit: a sign-up exists only with the version of the text that the person agreed to, which the contract of the module keeps.
// Never changed once written: no method changes its state, and its rows are its record of consent.
public sealed class WaitlistSignup : IAggregateRoot
{
    // The longest version of a text of consent, such as 1 or 2026-11-27.
    public const int MaximumConsentVersionLength = 32;

    private readonly List<IDomainEvent> _domainEvents = [];

    private WaitlistSignup(WaitlistSignupId id, EmailAddress email, WaitlistLanguage language, string consentVersion, DateTimeOffset receivedAt)
    {
        Id = id;
        Email = email;
        Language = language;
        ConsentVersion = consentVersion;
        ReceivedAt = receivedAt;
    }

    // Rehydration only: persistence restores the state of the stored aggregate. Business code calls Join.
    private WaitlistSignup()
    {
        Email = null!;
        ConsentVersion = null!;
    }

    public WaitlistSignupId Id { get; }

    public EmailAddress Email { get; }

    public WaitlistLanguage Language { get; }

    public string ConsentVersion { get; }

    // In UTC, as PostgreSQL stores it.
    public DateTimeOffset ReceivedAt { get; }

    // Events raised and not yet published. Not persisted: a reloaded aggregate has none.
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // A person joins the waitlist with their address, their language and the version of the text of consent they agreed to, at the
    // instant the API received it, which the handler reads from its TimeProvider (HS010). No event: no e-mail is sent in v1, and its
    // first one, the confirmation, waits for an outbox (docs/architecture.md, D6 and D11).
    public static WaitlistSignup Join(EmailAddress email, WaitlistLanguage language, string consentVersion, DateTimeOffset receivedAt)
    {
        ArgumentNullException.ThrowIfNull(email);
        if (!Enum.IsDefined(language))
            throw new DomainException($"The language {(int)language} of a sign-up is neither French nor English.");
        if (string.IsNullOrWhiteSpace(consentVersion))
            throw new DomainException("A sign-up to the waitlist needs the version of the text of consent that the person agreed to.");
        if (consentVersion.Trim().Length > MaximumConsentVersionLength)
            throw new DomainException($"The version of a text of consent has at most {MaximumConsentVersionLength} characters.");
        if (receivedAt == default)
            throw new DomainException("A sign-up to the waitlist needs the instant it was received.");

        return new(WaitlistSignupId.New(), email, language, consentVersion.Trim(), receivedAt.ToUniversalTime());
    }

    public IReadOnlyList<IDomainEvent> DequeueDomainEvents()
    {
        var domainEvents = _domainEvents.ToArray();
        _domainEvents.Clear();
        return domainEvents;
    }
}
