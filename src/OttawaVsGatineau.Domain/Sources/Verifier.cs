namespace OttawaVsGatineau.Domain.Sources;

// Who set the status of a verification: an agent only ever captures, the maintainer alone cross-checks, reviews or disputes.
public enum Verifier
{
    Agent = 1,
    Maintainer = 2,
}
