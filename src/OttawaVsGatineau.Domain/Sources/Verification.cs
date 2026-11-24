namespace OttawaVsGatineau.Domain.Sources;

// Where the verification of a citation stands, who set it and when (docs/architecture.md, D3). An agent only ever captures:
// a cross-check, a review or a dispute is the maintainer's.
public sealed record Verification
{
    public Verification(VerificationStatus status, Verifier by, DateOnly on)
    {
        if (!Enum.IsDefined(status))
            throw new DomainException($"The verification status {(int)status} is unknown.");
        if (!Enum.IsDefined(by))
            throw new DomainException($"The verifier {(int)by} is unknown.");
        if (status != VerificationStatus.Captured && by != Verifier.Maintainer)
            throw new DomainException($"Only the maintainer can set the verification status {status}.");

        Status = status;
        By = by;
        On = on;
    }

    public VerificationStatus Status { get; }

    public Verifier By { get; }

    public DateOnly On { get; }

    // Whether the maintainer found the value again or accepted it: a captured or disputed citation is not.
    public bool IsConfirmedByMaintainer =>
        Status is VerificationStatus.CounterChecked or VerificationStatus.Reviewed;
}
