namespace OttawaVsGatineau.Domain.Sources;

// Where the verification of a citation stands, who set it and when (docs/architecture.md, D3). An agent only ever captures:
// a cross-check, a review or a dispute is the maintainer's. A dispute says, in its note, what the maintainer did not find; any
// other status may carry a note too, such as a remark on a review.
public sealed record Verification
{
    public Verification(VerificationStatus status, Verifier by, DateOnly on, string? note = null)
    {
        if (!Enum.IsDefined(status))
            throw new DomainException($"The verification status {(int)status} is unknown.");
        if (!Enum.IsDefined(by))
            throw new DomainException($"The verifier {(int)by} is unknown.");
        if (status != VerificationStatus.Captured && by != Verifier.Maintainer)
            throw new DomainException($"Only the maintainer can set the verification status {status}.");
        if (note is not null && string.IsNullOrWhiteSpace(note))
            throw new DomainException("The note of a verification cannot be blank: leave it out instead.");
        if (status == VerificationStatus.Disputed && note is null)
            throw new DomainException("A disputed citation needs a note that says what was not found in the source.");

        Status = status;
        By = by;
        On = on;
        Note = note;
    }

    public VerificationStatus Status { get; }

    public Verifier By { get; }

    public DateOnly On { get; }

    // What the maintainer noted when setting the status, required for a dispute; null otherwise.
    public string? Note { get; }

    // Whether the maintainer found the value again or accepted it: a captured or disputed citation is not.
    public bool IsConfirmedByMaintainer =>
        Status is VerificationStatus.CounterChecked or VerificationStatus.Reviewed;
}
