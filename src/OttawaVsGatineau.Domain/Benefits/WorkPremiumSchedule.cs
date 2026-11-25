using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The work premium of Quebec of one situation, an adult alone or a couple (data/<year>/quebec/benefits.json, $.workPremium.oneAdult and
// .couple; schedule P of the TP-1; task 2.11): the work income above its exclusion, up to its reduction threshold, at the rate without
// or with a dependent child, up to the maximum of that rate; the same threshold starts its reduction on the family income.
public sealed record WorkPremiumSchedule
{
    public WorkPremiumSchedule(
        Money workIncomeExclusion,
        Money reductionThreshold,
        Rate rateWithoutChild,
        Rate rateWithChild,
        Money maximumWithoutChild,
        Money maximumWithChild)
    {
        if (workIncomeExclusion is null || workIncomeExclusion < Money.Zero)
            throw new DomainException($"The work income exclusion of the work premium, {workIncomeExclusion}, is missing or negative.");
        if (reductionThreshold is null || reductionThreshold <= workIncomeExclusion)
            throw new DomainException($"The reduction threshold of the work premium, {reductionThreshold}, is missing or not above its exclusion, {workIncomeExclusion}.");
        if (maximumWithoutChild is null || maximumWithoutChild <= Money.Zero)
            throw new DomainException($"The maximum of the work premium without a child, {maximumWithoutChild}, is missing or not positive.");
        if (maximumWithChild is null || maximumWithChild <= Money.Zero)
            throw new DomainException($"The maximum of the work premium with a child, {maximumWithChild}, is missing or not positive.");

        WorkIncomeExclusion = workIncomeExclusion;
        ReductionThreshold = reductionThreshold;
        RateWithoutChild = rateWithoutChild ?? throw new DomainException("The work premium needs its rate without a child.");
        RateWithChild = rateWithChild ?? throw new DomainException("The work premium needs its rate with a child.");
        MaximumWithoutChild = maximumWithoutChild;
        MaximumWithChild = maximumWithChild;
    }

    public Money WorkIncomeExclusion { get; }

    public Money ReductionThreshold { get; }

    public Rate RateWithoutChild { get; }

    public Rate RateWithChild { get; }

    public Money MaximumWithoutChild { get; }

    public Money MaximumWithChild { get; }

    // The premium before its reduction of that work income (schedule P, lines 64 to 76): the lower of the income and of the threshold,
    // less the exclusion, at the rate of the situation, up to its maximum; nil at or below the exclusion.
    public Money BeforeReduction(Money workIncome, bool withChild)
    {
        if (workIncome is null || workIncome < Money.Zero)
            throw new DomainException($"The work income of the work premium, {workIncome}, is missing or negative.");

        var (rate, maximum) = withChild ? (RateWithChild, MaximumWithChild) : (RateWithoutChild, MaximumWithoutChild);
        return Money.Min(maximum, rate.Of((Money.Min(workIncome, ReductionThreshold) - WorkIncomeExclusion).AtLeastZero()));
    }
}
