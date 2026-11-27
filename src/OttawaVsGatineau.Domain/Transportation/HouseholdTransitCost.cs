using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What public transit costs a household in a year (data/reference-cases/README.md, transit.*): that of each of its adults, in their
// order, null for an adult who does not go to work by public transit, at least one who does. The trace of one adult holds its lines
// without prefix; in a couple, each adult who goes by transit under its prefix (adult-1.transit.total), then transit.total of the
// couple, the sum of theirs, as total.*.
public sealed record HouseholdTransitCost
{
    public HouseholdTransitCost(IEnumerable<AdultTransitCost?> adults)
    {
        if (adults is null)
            throw new DomainException("Adults cannot be missing.");
        var all = adults.ToList();
        if (all.Count is 0 or > 2)
            throw new DomainException($"The public transit of a household is that of its one or two adults, not {all.Count}.");
        if (all.All(adult => adult is null))
            throw new DomainException("The public transit of a household needs one adult at least who goes to work by public transit.");

        Adults = all.AsReadOnly();
    }

    public IReadOnlyList<AdultTransitCost?> Adults { get; }

    public Money Total => Adults.Aggregate(Money.Zero, (total, adult) => total + (adult?.Total ?? Money.Zero));

    public ComputationTrace Trace =>
        Adults.Count == 1
            ? Adults[0]!.Trace
            : Adults
                .Select((adult, index) => adult?.Trace.OfAdult(index + 1) ?? ComputationTrace.Empty)
                .Aggregate(ComputationTrace.Empty, (all, next) => all.Then(next))
                .Then(new ComputationTrace([new ComputationStep(AdultTransitCost.TotalLine, AdultTransitCost.TotalLabel, null, null, Total)]));

    // A record compares a list by reference: HouseholdTransitCost compares the elements of its lists, in their order, so that two
    // HouseholdTransitCost built from equal lists are equal.
    public bool Equals(HouseholdTransitCost? other) =>
        other is not null
        && Adults.SequenceEqual(other.Adults);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Adults)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
