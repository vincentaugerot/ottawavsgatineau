namespace OttawaVsGatineau.Domain.Sources;

// The authority of a source, set once per source in the registry (docs/architecture.md, D3).
public enum SourceAuthority
{
    // The body that sets the value: a law, a regulation, a schedule or a form of the CRA or Revenu Québec, a published rate.
    A = 1,

    // A public body that measures without setting: CMHC, Statistics Canada, Institut de la statistique du Québec.
    B = 2,

    // A recognised private source: a report of listed rents, the Insurance Bureau of Canada, CAA.
    C = 3,

    // Our own estimate, with its method written in docs/methods/.
    D = 4,
}
