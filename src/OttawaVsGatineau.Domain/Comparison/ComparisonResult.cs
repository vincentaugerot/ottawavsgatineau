using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The result of a comparison (docs/product/spec.md, section 3): the gross income of the household, each line on both sides, what
// is left once every line is paid, per year and per month on each side and the gap between them, and the edition of the reference
// data it was computed on (docs/architecture.md, D7), with the assumptions it makes about the household, such as the employer of
// each side when the household gives no workplace, and, with a workplace, the cash flow of the side where the adult would live across the
// river from it, apart from the lines (task 2.5): null when the household gives no workplace.
public sealed record ComparisonResult
{
    public const int MonthsPerYear = 12;

    public ComparisonResult(
        Household household,
        IEnumerable<LineItem> lines,
        IEnumerable<Assumption> assumptions,
        ReferenceEdition edition,
        CashFlow? cashFlow = null)
    {
        Household = household ?? throw new DomainException("A comparison result needs its household.");
        var all = lines?.ToArray() ?? throw new DomainException("A comparison result needs its lines.");
        if (all.Length == 0)
            throw new DomainException("A comparison result needs at least one line.");
        if (all.Any(line => line is null))
            throw new DomainException("A line of a comparison result is missing.");
        if (all.GroupBy(line => line.Id, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated)
            throw new DomainException($"The line {repeated.Key} appears twice in a comparison result.");
        var made = assumptions?.ToArray() ?? throw new DomainException("A comparison result needs its assumptions, none when it makes none.");
        if (made.Any(assumption => assumption is null))
            throw new DomainException("An assumption of a comparison result is missing.");
        if (made.GroupBy(assumption => assumption.Id, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } twice)
            throw new DomainException($"The assumption {twice.Key} appears twice in a comparison result.");
        Edition = edition ?? throw new DomainException("A comparison result needs the edition of the reference data it was computed on.");
        if (!edition.Years.Contains(household.Year))
            throw new DomainException($"The edition of the reference data has no year {household.Year}, the year of the household.");

        if (cashFlow is not null && household.Workplace is null)
            throw new DomainException("A comparison without a workplace has no cash flow: no adult works on the other side of its residence.");
        Lines = Array.AsReadOnly(all);
        Assumptions = Array.AsReadOnly(made);
        CashFlow = cashFlow;
    }

    public Household Household { get; }

    // The gross annual income of the household, the same on both sides.
    public Money GrossIncome => Household.EmploymentIncome;

    // The lines in the order the site shows them.
    public IReadOnlyList<LineItem> Lines { get; }

    // The assumptions about the household that the comparison makes, in the order the site shows them.
    public IReadOnlyList<Assumption> Assumptions { get; }

    public ReferenceEdition Edition { get; }

    // The cash flow of the adult who works on the other side of its residence, null otherwise. What is left never reads it.
    public CashFlow? CashFlow { get; }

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
        other is not null && Household == other.Household && Edition == other.Edition && Lines.SequenceEqual(other.Lines)
        && Assumptions.SequenceEqual(other.Assumptions) && CashFlow == other.CashFlow;

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Household);
        hash.Add(Edition);
        foreach (var line in Lines)
            hash.Add(line);
        foreach (var assumption in Assumptions)
            hash.Add(assumption);
        hash.Add(CashFlow);
        return hash.ToHashCode();
    }

    private static Money Monthly(Money annual) => Money.RoundedToCentHalfUp(annual.Amount / MonthsPerYear);
}
