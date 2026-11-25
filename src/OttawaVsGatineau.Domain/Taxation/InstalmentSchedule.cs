namespace OttawaVsGatineau.Domain.Taxation;

// The instalments of the income tax of one year for a taxpayer in an established situation, the current-year method (TP-1026, part 3.1;
// CRA page "Qui doit en payer"): the net tax payable above which instalments are required, both of the previous years assumed above it
// too (decision of the maintainer, task 2.5), and their due dates in the year (data/<year>/<jurisdiction>/settlement.json,
// $.instalments), one equal instalment each.
public sealed record InstalmentSchedule
{
    public InstalmentSchedule(Money threshold, IEnumerable<DateOnly> dueDates)
    {
        if (threshold is null || threshold < Money.Zero)
            throw new DomainException($"The threshold of the instalments, {threshold}, is missing or negative.");
        var all = dueDates?.ToArray() ?? throw new DomainException("The instalments need their due dates.");
        if (all.Length == 0)
            throw new DomainException("The instalments need one due date at least.");
        for (var index = 1; index < all.Length; index++)
        {
            if (all[index] <= all[index - 1])
                throw new DomainException($"The due date {index + 1} of the instalments, {all[index]:yyyy-MM-dd}, is not after the one before, {all[index - 1]:yyyy-MM-dd}.");
        }

        if (all.Any(date => date.Year != all[0].Year))
            throw new DomainException("The due dates of the instalments are not all in the same year.");

        Threshold = threshold;
        DueDates = Array.AsReadOnly(all);
    }

    public Money Threshold { get; }

    // The due dates, in their order, such as March 15, June 15, September 15 and December 15.
    public IReadOnlyList<DateOnly> DueDates { get; }

    // Whether this net tax payable requires instalments: strictly above the threshold.
    public bool AreRequiredFor(Money netTaxPayable)
    {
        if (netTaxPayable is null)
            throw new DomainException("The instalments need the net tax payable.");
        return netTaxPayable > Threshold;
    }

    // Each instalment for this net tax payable: its share for each due date, rounded to the cent, its half up (TP-1026, line 52: line 51
    // divided by 4), when it requires instalments; zero otherwise.
    public Money EachFor(Money netTaxPayable) =>
        AreRequiredFor(netTaxPayable) ? Money.RoundedToCentHalfUp(netTaxPayable.Amount / DueDates.Count) : Money.Zero;

    // What the instalments of the year pay in all for this net tax payable: each one times the number of due dates.
    public Money TotalFor(Money netTaxPayable) => new(EachFor(netTaxPayable).Amount * DueDates.Count);

    public bool Equals(InstalmentSchedule? other) =>
        other is not null && Threshold == other.Threshold && DueDates.SequenceEqual(other.DueDates);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Threshold);
        foreach (var date in DueDates)
            hash.Add(date);
        return hash.ToHashCode();
    }
}
