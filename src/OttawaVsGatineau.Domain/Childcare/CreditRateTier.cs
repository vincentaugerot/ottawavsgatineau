using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// One tier of the rates of a credit for childcare expenses, by family income (data/<year>/ontario/childcare.json and
// data/<year>/quebec/childcare.json, $.childcareTaxCredit.rates[n]; task 2.9): the rate of the family incomes up to its ceiling, from
// the ceiling of the tier below, or from zero for the first; the last tier has no ceiling. A tier of Ontario lowers its rate by steps:
// its reduction for each step of family income, or part of one, above its floor.
public sealed record CreditRateTier
{
    public CreditRateTier(Money? upTo, Rate rate, Rate? reductionPerStep, Money? stepSize)
    {
        if (upTo is not null && upTo <= Money.Zero)
            throw new DomainException($"The ceiling of a tier of a credit for childcare expenses, {upTo}, is not positive.");
        if ((reductionPerStep is null) != (stepSize is null))
            throw new DomainException("A tier of a credit for childcare expenses that lowers its rate by steps needs both its reduction per step and the size of a step.");
        if (stepSize is not null && stepSize <= Money.Zero)
            throw new DomainException($"The size of a step of a tier of a credit for childcare expenses, {stepSize}, is not positive.");

        UpTo = upTo;
        Rate = rate ?? throw new DomainException("A tier of a credit for childcare expenses needs its rate.");
        ReductionPerStep = reductionPerStep;
        StepSize = stepSize;
    }

    // The highest family income of the tier; null for the last tier, which has no ceiling.
    public Money? UpTo { get; }

    // The rate of the tier, at its floor for a tier that lowers it by steps.
    public Rate Rate { get; }

    // The reduction of the rate for each step above the floor; null for a tier of one rate.
    public Rate? ReductionPerStep { get; }

    // The size of a step of family income; null for a tier of one rate.
    public Money? StepSize { get; }

    // The rate of a family income of the tier, above the floor of the tier: its rate less its reduction for each step of income, a part of
    // a step counting as a whole step, never below zero (ON479-A of 2025: 73 % from 20 000 $ to 22 500 $).
    public Rate RateFor(Money familyIncome, Money floor)
    {
        if (familyIncome is null || floor is null || familyIncome < floor)
            throw new DomainException($"The family income of a tier of a credit for childcare expenses, {familyIncome}, is below the floor of the tier, {floor}.");
        if (ReductionPerStep is not { } reduction || StepSize is not { } step)
            return Rate;

        var steps = decimal.Ceiling((familyIncome - floor).Amount / step.Amount);
        return new Rate(Math.Max(0m, Rate.Fraction - reduction.Fraction * steps));
    }
}
