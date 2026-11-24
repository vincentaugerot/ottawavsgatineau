namespace OttawaVsGatineau.Domain.Sources;

// The confidence level the site shows, computed by the domain and never written by hand (docs/architecture.md, D3). Ordered
// from the strongest to the weakest: a greater value is a weaker level, so the weakest of several levels is their maximum.
public enum ConfidenceLevel
{
    Official = 1,
    Estimate = 2,
    ToConfirm = 3,
}
