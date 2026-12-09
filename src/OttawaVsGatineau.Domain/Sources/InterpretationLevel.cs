namespace OttawaVsGatineau.Domain.Sources;

// How far a cited value is from the text of its source (docs/architecture.md, D3).
public enum InterpretationLevel
{
    // 1: the value is read as it stands, such as a rate, a threshold or a price.
    ReadAsIs = 1,

    // 2: the value is derived by a simple, written computation, such as a proration or a monthly amount made annual.
    Derived = 2,

    // 3: the value is a rule interpreted from a text, which a second reading must review.
    Interpreted = 3,
}
