using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Canada child benefit of a payment period, from July of the year to June of the next (data/<year>/federal/benefits.json,
// $.canadaChildBenefit; task 2.10): for each child under 18, the maximum of its age, under 6 or from 6 to 17, less a reduction on the
// adjusted family net income above the first threshold, at the rates of the number of children (one, two, three, then four or more).
// The same benefit on both sides of the river. The age of each child at December 31 of the year holds for the whole period, as the
// reference cases assume.
public sealed record CanadaChildBenefit
{
    // The age from which a child has the second maximum, and the age at which it has none.
    public const int SecondMaximumAge = 6;
    public const int AgeLimit = 18;

    public CanadaChildBenefit(
        Money maximumPerChildUnder6,
        Money maximumPerChild6To17,
        Money firstReductionThreshold,
        Money secondReductionThreshold,
        CanadaChildBenefitReduction oneChild,
        CanadaChildBenefitReduction twoChildren,
        CanadaChildBenefitReduction threeChildren,
        CanadaChildBenefitReduction fourOrMoreChildren)
    {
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
        OneChild = oneChild ?? throw new DomainException("The Canada child benefit needs the reduction of one child.");
        TwoChildren = twoChildren ?? throw new DomainException("The Canada child benefit needs the reduction of two children.");
        ThreeChildren = threeChildren ?? throw new DomainException("The Canada child benefit needs the reduction of three children.");
        FourOrMoreChildren = fourOrMoreChildren ?? throw new DomainException("The Canada child benefit needs the reduction of four children or more.");
    }

    public Money MaximumPerChildUnder6 { get; }

    public Money MaximumPerChild6To17 { get; }

    public Money FirstReductionThreshold { get; }

    public Money SecondReductionThreshold { get; }

    public CanadaChildBenefitReduction OneChild { get; }

    public CanadaChildBenefitReduction TwoChildren { get; }

    public CanadaChildBenefitReduction ThreeChildren { get; }

    public CanadaChildBenefitReduction FourOrMoreChildren { get; }

    // The reduction of that number of children, at least one.
    public CanadaChildBenefitReduction ReductionFor(int children) => children switch
    {
        < 1 => throw new DomainException($"The Canada child benefit needs at least one child, not {children}."),
        1 => OneChild,
        2 => TwoChildren,
        3 => ThreeChildren,
        _ => FourOrMoreChildren,
    };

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
}
