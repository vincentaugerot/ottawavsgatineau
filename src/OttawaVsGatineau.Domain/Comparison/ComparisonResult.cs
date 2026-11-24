using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The result of a comparison (docs/product/spec.md, section 3): the gross income of the household, each line on both sides, what
// is left once every line is paid, per year and per month on each side and the gap between them, and the edition of the reference
// data it was computed on (docs/architecture.md, D7).
public sealed record ComparisonResult
{
    public const int MonthsPerYear = 12;

    public ComparisonResult(Household household, IEnumerable<LineItem> lines, ReferenceEdition edition)
    {
        Household = household ?? throw new DomainException("A comparison result needs its household.");
        var all = lines?.ToArray() ?? throw new DomainException("A comparison result needs its lines.");
        if (all.Length == 0)
            throw new DomainException("A comparison result needs at least one line.");
        if (all.Any(line => line is null))
            throw new DomainException("A line of a comparison result is missing.");
        if (all.GroupBy(line => line.Id, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated)
            throw new DomainException($"The line {repeated.Key} appears twice in a comparison result.");
        Edition = edition ?? throw new DomainException("A comparison result needs the edition of the reference data it was computed on.");
        if (!edition.Years.Contains(household.Year))
            throw new DomainException($"The edition of the reference data has no year {household.Year}, the year of the household.");

        Lines = Array.AsReadOnly(all);
    }

    public Household Household { get; }

    // The gross annual income of the household, the same on both sides.
    public Money GrossIncome => Household.EmploymentIncome;

    // The lines in the order the site shows them.
    public IReadOnlyList<LineItem> Lines { get; }

    public ReferenceEdition Edition { get; }

    // What is left in a year in Ottawa: the gross income less every line.
    public Money OttawaRemaining => Lines.Aggregate(GrossIncome, (remaining, line) => remaining - line.Ottawa);

    // What is left in a year in Gatineau: the gross income less every line.
    public Money GatineauRemaining => Lines.Aggregate(GrossIncome, (remaining, line) => remaining - line.Gatineau);

    // What is left in Gatineau less what is left in Ottawa: positive when more is left in Gatineau.
    public Money RemainingGap => GatineauRemaining - OttawaRemaining;

    // What is left per month in Ottawa: the year divided by twelve, rounded to the cent, its half up.
    public Money OttawaMonthlyRemaining => Monthly(OttawaRemaining);

    public Money GatineauMonthlyRemaining => Monthly(GatineauRemaining);

    // The gap of the two monthly amounts as the site shows them, each rounded first.
    public Money MonthlyRemainingGap => GatineauMonthlyRemaining - OttawaMonthlyRemaining;

    public bool Equals(ComparisonResult? other) =>
        other is not null && Household == other.Household && Edition == other.Edition && Lines.SequenceEqual(other.Lines);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Household);
        hash.Add(Edition);
        foreach (var line in Lines)
            hash.Add(line);
        return hash.ToHashCode();
    }

    private static Money Monthly(Money annual) => Money.RoundedToCentHalfUp(annual.Amount / MonthsPerYear);
}
