using OttawaVsGatineau.Domain.Comparison;

namespace OttawaVsGatineau.Features.Comparison;

// The codes by which the API reads and writes the household of a comparison: the workplace of the adult, the city of the establishment
// of its employer, as data/reference-cases/README.md writes it in the household of a case (ottawa, gatineau).
public static class ComparisonNames
{
    public const string Ottawa = "ottawa";

    public const string Gatineau = "gatineau";

    // Every code of a workplace, in the order of the enumeration.
    public static readonly IReadOnlyList<string> Workplaces = [Ottawa, Gatineau];

    public static string NameOf(Workplace workplace) =>
        workplace switch
        {
            Workplace.Ottawa => Ottawa,
            Workplace.Gatineau => Gatineau,
            _ => throw new ArgumentOutOfRangeException(nameof(workplace), workplace, "Not a workplace."),
        };

    // The workplace of that code, exactly as written (lowercase); null for any other text.
    public static Workplace? WorkplaceOf(string? code) =>
        code switch
        {
            Ottawa => Workplace.Ottawa,
            Gatineau => Workplace.Gatineau,
            _ => null,
        };
}
