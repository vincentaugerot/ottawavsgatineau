using OttawaVsGatineau.Domain.Comparison;

namespace OttawaVsGatineau.Features.Comparison;

// The codes by which the API reads and writes the household of a comparison: the workplace of the adult, the city of the establishment
// of its employer, as data/reference-cases/README.md writes it in the household of a case (ottawa, gatineau), and the direction of a
// line, whether the household pays it or receives it (paid, received; task 2.15).
public static class ComparisonNames
{
    public const string Paid = "paid";

    public const string Received = "received";

    // Every code of a direction, in the order of the enumeration.
    public static readonly IReadOnlyList<string> Directions = [Paid, Received];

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

    public static string NameOf(LineDirection direction) =>
        direction switch
        {
            LineDirection.Paid => Paid,
            LineDirection.Received => Received,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Not a direction of a line."),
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
