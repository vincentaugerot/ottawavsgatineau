namespace OttawaVsGatineau.Domain.Sources;

// Where the verification of a citation stands (docs/architecture.md, D3).
public enum VerificationStatus
{
    // Recorded by an agent with the capture tool (D4).
    Captured = 1,

    // Found again by the maintainer from the source, without starting from the first capture.
    CounterChecked = 2,

    // An interpretation read and accepted by the maintainer.
    Reviewed = 3,

    // The maintainer did not find the value again: it stays to confirm until a new capture.
    Disputed = 4,
}
