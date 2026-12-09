namespace OttawaVsGatineau.Domain.Sources;

// Where the verification of a citation stands, who set it and when (docs/architecture.md, D3, complement of 2026-12-09). A
// cross-check, a review or a dispute is a second reading of the source, by the maintainer or by an agent other than the one that
// captured the value: an agent names itself in its note. A dispute says, in its note, what the second reading did not find; any
// other status may carry a note too, such as a remark on a review.
public sealed record Verification
{
    public Verification(VerificationStatus status, Verifier by, DateOnly on, string? note = null)
    {
        if (!Enum.IsDefined(status))
            throw new DomainException($"The verification status {(int)status} is unknown.");
        if (!Enum.IsDefined(by))
            throw new DomainException($"The verifier {(int)by} is unknown.");
        if (note is not null && string.IsNullOrWhiteSpace(note))
            throw new DomainException("The note of a verification cannot be blank: leave it out instead.");
        if (status != VerificationStatus.Captured && by == Verifier.Agent && note is null)
            throw new DomainException(
                $"An agent that sets the verification status {status} names itself in its note: never the agent that captured the value.");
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

    // What the second reading noted when setting the status, required for a dispute and for any status but captured set by an
    // agent; null otherwise.
    public string? Note { get; }

    // Whether a second reading found the value again or accepted it: a captured or disputed citation is not.
    public bool IsConfirmed =>
        Status is VerificationStatus.CounterChecked or VerificationStatus.Reviewed;
}
