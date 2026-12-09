namespace OttawaVsGatineau.Domain.Sources;

// Who set the status of a verification: an agent captures; the second reading that cross-checks, reviews or disputes is the
// maintainer's or that of another agent (docs/architecture.md, D3, complement of 2026-12-09).
public enum Verifier
{
    Agent = 1,
    Maintainer = 2,
}
