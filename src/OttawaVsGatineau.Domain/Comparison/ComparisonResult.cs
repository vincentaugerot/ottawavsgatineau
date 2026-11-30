using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The result of a comparison (docs/product/spec.md, section 3): the gross income of the household, each line on both sides, what
// is left once every line paid is taken off and every line received is added (task 2.15), per year and per month on each side and the gap between them, and the edition of the reference
// data it was computed on (docs/architecture.md, D7), with the assumptions it makes about the household, such as the employer of
// each side when the household gives no workplace, and the cash flow of each adult who works on the other side of the river from one of
// its two residences, apart from the lines (task 2.5): one for each adult who gives a workplace (task 2.8), on the side where it would
// live across the river from it, none when no adult gives one. The purchase of the house of an owner (task 5.20) is a section apart too:
// what it costs once on each side, never in what is left.
public sealed record ComparisonResult
{
    public const int MonthsPerYear = 12;

    public ComparisonResult(
        Household household,
        IEnumerable<LineItem> lines,
        IEnumerable<Assumption> assumptions,
        ReferenceEdition edition,
        IEnumerable<CashFlow>? cashFlows = null,
        LineItem? purchase = null)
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
        // Each assumption about the household concerns at least one line of the result, which the site shows it under (task 4.6a).
        if (made.FirstOrDefault(assumption => assumption.Lines.Count == 0) is { } unattached)
            throw new DomainException($"The assumption {unattached.Id} names no line of the comparison: only a note of the cash flow concerns none.");
        if (purchase is not null && (purchase.Id != LineItem.Purchase || household.Home is null))
            throw new DomainException($"The purchase section {purchase.Id} belongs only to a household that owns its house, under {LineItem.Purchase}.");
        if (household.Home is not null && purchase is null)
            throw new DomainException("A household that owns its house has the section of its purchase.");
        if (all.Any(line => line.Id == LineItem.Purchase))
            throw new DomainException($"The purchase is a section apart, never a line of {LineItem.Purchase}.");
        if (made.SelectMany(assumption => assumption.Lines.Select(line => (assumption.Id, Line: line)))
                .FirstOrDefault(pair => all.All(line => line.Id != pair.Line) && pair.Line != purchase?.Id) is { Id: not null } stray)
            throw new DomainException($"The assumption {stray.Id} concerns the line {stray.Line}, which the comparison does not have.");
        Edition = edition ?? throw new DomainException("A comparison result needs the edition of the reference data it was computed on.");
        if (!edition.Years.Contains(household.Year))
            throw new DomainException($"The edition of the reference data has no year {household.Year}, the year of the household.");

        var flows = cashFlows?.ToArray() ?? [];
        if (flows.Any(flow => flow is null))
            throw new DomainException("A cash flow of a comparison result is missing.");
        foreach (var flow in flows)
        {
            if (flow.Adult > household.Adults.Count)
                throw new DomainException($"The cash flow of the adult {flow.Adult} belongs to no adult of a household of {household.Adults.Count}.");
            if (household.Adults[flow.Adult - 1].Workplace is null)
                throw new DomainException($"The adult {flow.Adult} gives no workplace: it has no cash flow, it works on the other side of none of its residences.");
        }

        if (flows.GroupBy(flow => flow.Adult).FirstOrDefault(group => group.Count() > 1) is { } repeatedAdult)
            throw new DomainException($"The adult {repeatedAdult.Key} has two cash flows in a comparison result.");
        Lines = Array.AsReadOnly(all);
        Assumptions = Array.AsReadOnly(made);
        CashFlows = Array.AsReadOnly([.. flows.OrderBy(flow => flow.Adult)]);
        Purchase = purchase;
    }

    public Household Household { get; }

    // The gross annual income of the household, the same on both sides.
    public Money GrossIncome => Household.EmploymentIncome;

    // The lines in the order the site shows them.
    public IReadOnlyList<LineItem> Lines { get; }

    // The assumptions about the household that the comparison makes, in the order the site shows them.
    public IReadOnlyList<Assumption> Assumptions { get; }

    public ReferenceEdition Edition { get; }

    // The cash flow of each adult who works on the other side of one of its residences, by adult, none otherwise. What is left never
    // reads them.
    public IReadOnlyList<CashFlow> CashFlows { get; }

    // What the purchase of the house costs once on each side, for a household that owns its house; null otherwise. What is left never
    // reads it.
    public LineItem? Purchase { get; }

    // What is left in a year in Ottawa: the gross income less every line paid, plus every line received.
    public Money OttawaRemaining => Lines.Aggregate(GrossIncome, (remaining, line) => remaining + line.OttawaEffect);

    // What is left in a year in Gatineau: the gross income less every line paid, plus every line received.
    public Money GatineauRemaining => Lines.Aggregate(GrossIncome, (remaining, line) => remaining + line.GatineauEffect);

    // What is left in Gatineau less what is left in Ottawa: positive when more is left in Gatineau.
    public Money RemainingGap => GatineauRemaining - OttawaRemaining;

    // What is left per month in Ottawa: the year divided by twelve, rounded to the cent, its half up.
    public Money OttawaMonthlyRemaining => Monthly(OttawaRemaining);

    public Money GatineauMonthlyRemaining => Monthly(GatineauRemaining);

    // The gap of the two monthly amounts as the site shows them, each rounded first.
    public Money MonthlyRemainingGap => GatineauMonthlyRemaining - OttawaMonthlyRemaining;

    public bool Equals(ComparisonResult? other) =>
        other is not null && Household == other.Household && Edition == other.Edition && Lines.SequenceEqual(other.Lines)
        && Assumptions.SequenceEqual(other.Assumptions) && CashFlows.SequenceEqual(other.CashFlows) && Purchase == other.Purchase;

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Household);
        hash.Add(Edition);
        foreach (var line in Lines)
            hash.Add(line);
        foreach (var assumption in Assumptions)
            hash.Add(assumption);
        foreach (var cashFlow in CashFlows)
            hash.Add(cashFlow);
        hash.Add(Purchase);
        return hash.ToHashCode();
    }

    private static Money Monthly(Money annual) => Money.RoundedToCentHalfUp(annual.Amount / MonthsPerYear);
}
