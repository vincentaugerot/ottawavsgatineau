using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Ontario child benefit of a payment period, from July of the year to June of the next (data/<year>/ontario/benefits.json,
// $.ontarioChildBenefit; task 2.10): its maximum for each child under 18, less its rate on the adjusted family net income above its
// threshold, whatever the number of children (section 104 (5) of the Taxation Act, 2007).
public sealed record OntarioChildBenefit
{
    public OntarioChildBenefit(Money maximumPerChild, Money reductionThreshold, Rate reductionRate)
    {
        if (maximumPerChild is null || maximumPerChild <= Money.Zero)
            throw new DomainException($"The maximum of the Ontario child benefit for a child, {maximumPerChild}, is missing or not positive.");
        if (reductionThreshold is null || reductionThreshold <= Money.Zero)
            throw new DomainException($"The reduction threshold of the Ontario child benefit, {reductionThreshold}, is missing or not positive.");

        MaximumPerChild = maximumPerChild;
        ReductionThreshold = reductionThreshold;
        ReductionRate = reductionRate ?? throw new DomainException("The Ontario child benefit needs its reduction rate.");
    }

    public Money MaximumPerChild { get; }

    public Money ReductionThreshold { get; }

    public Rate ReductionRate { get; }

    // The benefit of that number of children under 18, at least one, on that adjusted family net income.
    public OntarioChildBenefitAmount For(int children, Money adjustedFamilyNetIncome)
    {
        if (children < 1)
            throw new DomainException($"The Ontario child benefit needs at least one child, not {children}.");
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the Ontario child benefit, {adjustedFamilyNetIncome}, is missing or negative.");

        return new OntarioChildBenefitAmount(
            new Money(MaximumPerChild.Amount * children),
            ReductionRate.Of((adjustedFamilyNetIncome - ReductionThreshold).AtLeastZero()));
    }
}
