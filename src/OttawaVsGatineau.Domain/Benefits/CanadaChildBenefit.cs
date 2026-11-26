using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Canada child benefit of a payment period, from July of the year to June of the next (data/<year>/federal/benefits.json,
// $.canadaChildBenefit; task 2.10): for each child under 18, the maximum of its age, under 6 or from 6 to 17, less a reduction on the
// adjusted family net income above the first threshold, at the rates of the number of children: the reduction of one child first,
// then of two, and so on, the last one for its number of children or more (one, two, three, then four or more in 2026). The same
// benefit on both sides of the river. The age of each child at December 31 of the year holds for the whole period, as the reference
// cases assume.
public sealed record CanadaChildBenefit
{
    // The age from which a child has the second maximum, and the age at which it has none.
    public const int SecondMaximumAge = 6;
    public const int AgeLimit = 18;

    public CanadaChildBenefit(Money maximumPerChildUnder6, Money maximumPerChild6To17, Money firstReductionThreshold, Money secondReductionThreshold, IEnumerable<CanadaChildBenefitReduction> reductions)
    {
        if (reductions is null)
            throw new DomainException("Reductions cannot be missing.");
        if (reductions.Contains(default!))
            throw new DomainException("Reductions cannot hold a missing value.");
        if (!reductions.Any())
            throw new DomainException("The Canada child benefit needs the reduction of one child at least.");
        if (maximumPerChildUnder6 is null || maximumPerChildUnder6 <= Money.Zero)
            throw new DomainException($"The maximum of the Canada child benefit for a child under 6, {maximumPerChildUnder6}, is missing or not positive.");
        if (maximumPerChild6To17 is null || maximumPerChild6To17 <= Money.Zero)
            throw new DomainException($"The maximum of the Canada child benefit for a child of 6 to 17, {maximumPerChild6To17}, is missing or not positive.");
        if (firstReductionThreshold is null || firstReductionThreshold <= Money.Zero)
            throw new DomainException($"The first reduction threshold of the Canada child benefit, {firstReductionThreshold}, is missing or not positive.");
        if (secondReductionThreshold is null || secondReductionThreshold <= firstReductionThreshold)
            throw new DomainException($"The second reduction threshold of the Canada child benefit, {secondReductionThreshold}, is missing or not above the first, {firstReductionThreshold}.");

        MaximumPerChildUnder6 = maximumPerChildUnder6;
        MaximumPerChild6To17 = maximumPerChild6To17;
        FirstReductionThreshold = firstReductionThreshold;
        SecondReductionThreshold = secondReductionThreshold;
        Reductions = reductions.ToList().AsReadOnly();
    }

    public Money MaximumPerChildUnder6 { get; }
    public Money MaximumPerChild6To17 { get; }
    public Money FirstReductionThreshold { get; }
    public Money SecondReductionThreshold { get; }
    // The reduction of one child, then of two, and so on: the last one holds for its number of children or more.
    public IReadOnlyList<CanadaChildBenefitReduction> Reductions { get; }

    // The reduction of that number of children, at least one.
    public CanadaChildBenefitReduction ReductionFor(int children) => children < 1
        ? throw new DomainException($"The Canada child benefit needs at least one child, not {children}.")
        : Reductions[Math.Min(children, Reductions.Count) - 1];

    // The benefit of the children of those ages at December 31, each under 18, on that adjusted family net income.
    public CanadaChildBenefitAmount For(IEnumerable<int> childAges, Money adjustedFamilyNetIncome)
    {
        var ages = childAges?.ToArray() ?? throw new DomainException("The Canada child benefit needs the ages of the children.");
        if (ages.Any(age => age is < 0 or >= AgeLimit))
            throw new DomainException($"The Canada child benefit is paid for a child under {AgeLimit}: ages {string.Join(", ", ages)}.");
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the Canada child benefit, {adjustedFamilyNetIncome}, is missing or negative.");

        var reduction = ReductionFor(ages.Length);
        var baseAmount = ages.Aggregate(Money.Zero, (sum, age) => sum + (age < SecondMaximumAge ? MaximumPerChildUnder6 : MaximumPerChild6To17));
        var reduced = adjustedFamilyNetIncome <= FirstReductionThreshold
            ? Money.Zero
            : adjustedFamilyNetIncome <= SecondReductionThreshold
                ? reduction.FirstRate.Of(adjustedFamilyNetIncome - FirstReductionThreshold)
                : reduction.SecondBaseAmount + reduction.SecondRate.Of(adjustedFamilyNetIncome - SecondReductionThreshold);
        return new CanadaChildBenefitAmount(baseAmount, reduced);
    }

    // A record compares a list by reference: CanadaChildBenefit compares the elements of its lists, in their order, so that two
    // CanadaChildBenefit built from equal lists are equal.
    public bool Equals(CanadaChildBenefit? other) =>
        other is not null
        && Equals(MaximumPerChildUnder6, other.MaximumPerChildUnder6)
        && Equals(MaximumPerChild6To17, other.MaximumPerChild6To17)
        && Equals(FirstReductionThreshold, other.FirstReductionThreshold)
        && Equals(SecondReductionThreshold, other.SecondReductionThreshold)
        && Reductions.SequenceEqual(other.Reductions);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(MaximumPerChildUnder6);
        hash.Add(MaximumPerChild6To17);
        hash.Add(FirstReductionThreshold);
        hash.Add(SecondReductionThreshold);
        foreach (var item in Reductions)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
