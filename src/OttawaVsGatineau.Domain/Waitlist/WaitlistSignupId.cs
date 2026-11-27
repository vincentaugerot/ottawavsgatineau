namespace OttawaVsGatineau.Domain.Waitlist;

// The identifier of the aggregate WaitlistSignup: other aggregates hold it, never the WaitlistSignup itself (HS008).
public readonly record struct WaitlistSignupId(Guid Value)
{
    public static WaitlistSignupId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
