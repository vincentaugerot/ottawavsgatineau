using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The basic Canada workers benefit of a tax year outside Quebec (data/<year>/federal/benefits.json, $.canadaWorkersBenefit; schedule 6
// of the T1; task 2.10): its phase-in rate on the working income of the family above its threshold, up to the maximum of the situation,
// less its reduction rate on the adjusted net income of the family above the threshold of the situation; in a couple, the spouse of the
// lower working income, adult 2 on a tie, takes off its net income the lower of its working income and of the second earner exemption
// (paragraph 122.7(1.3)), never below zero. One basic benefit per family. A resident of Quebec has parameters of its own, not published
// for 2026 (decision of the maintainer of 2026-11-25): the side of Gatineau computes none.
public sealed record CanadaWorkersBenefit
{
    public CanadaWorkersBenefit(
        Money workingIncomeThreshold,
        Rate phaseInRate,
        CanadaWorkersBenefitAmounts single,
        CanadaWorkersBenefitAmounts family,
        Rate reductionRate,
        Money secondEarnerExemption)
    {
        if (workingIncomeThreshold is null || workingIncomeThreshold < Money.Zero)
            throw new DomainException($"The working income threshold of the Canada workers benefit, {workingIncomeThreshold}, is missing or negative.");
        if (secondEarnerExemption is null || secondEarnerExemption < Money.Zero)
            throw new DomainException($"The second earner exemption of the Canada workers benefit, {secondEarnerExemption}, is missing or negative.");

        WorkingIncomeThreshold = workingIncomeThreshold;
        PhaseInRate = phaseInRate ?? throw new DomainException("The Canada workers benefit needs its phase-in rate.");
        Single = single ?? throw new DomainException("The Canada workers benefit needs the amounts of a person alone.");
        Family = family ?? throw new DomainException("The Canada workers benefit needs the amounts of a family.");
        ReductionRate = reductionRate ?? throw new DomainException("The Canada workers benefit needs its reduction rate.");
        SecondEarnerExemption = secondEarnerExemption;
    }

    public Money WorkingIncomeThreshold { get; }

    public Rate PhaseInRate { get; }

    public CanadaWorkersBenefitAmounts Single { get; }

    public CanadaWorkersBenefitAmounts Family { get; }

    public Rate ReductionRate { get; }

    public Money SecondEarnerExemption { get; }

    // The benefit of the adults of a household, adult 1 first, each with its net income (line 23600) and its working income, and of its
    // children: a family when it is a couple or has children.
    public CanadaWorkersBenefitAmount For(IReadOnlyList<(Money NetIncome, Money WorkingIncome)> adults, bool hasChildren)
    {
        if (adults is null || adults.Count is < 1 or > 2)
            throw new DomainException("The Canada workers benefit needs the one or two adults of the household.");
        if (adults.Any(adult => adult.NetIncome is null || adult.WorkingIncome is null || adult.NetIncome < Money.Zero || adult.WorkingIncome < Money.Zero))
            throw new DomainException("The Canada workers benefit needs the net income and the working income of each adult, neither negative.");

        var workingIncome = adults.Aggregate(Money.Zero, (sum, adult) => sum + adult.WorkingIncome);
        var adjustedNetIncome = adults.Count == 1 ? adults[0].NetIncome : CoupleAdjustedNetIncome(adults[0], adults[1]);
        var amounts = adults.Count == 2 || hasChildren ? Family : Single;
        var phaseIn = Money.Min(amounts.Maximum, PhaseInRate.Of((workingIncome - WorkingIncomeThreshold).AtLeastZero()));
        var reduction = ReductionRate.Of((adjustedNetIncome - amounts.ReductionThreshold).AtLeastZero());
        return new CanadaWorkersBenefitAmount(workingIncome, adjustedNetIncome, phaseIn, reduction);
    }

    // The adjusted net income of a couple (schedule 6, lines 12 to 15): the spouse of the lower working income, adult 2 on a tie, less
    // its exemption, never below zero, plus the other.
    private Money CoupleAdjustedNetIncome((Money NetIncome, Money WorkingIncome) first, (Money NetIncome, Money WorkingIncome) second)
    {
        var (earner, secondEarner) = first.WorkingIncome < second.WorkingIncome ? (second, first) : (first, second);
        var exempted = (secondEarner.NetIncome - Money.Min(secondEarner.WorkingIncome, SecondEarnerExemption)).AtLeastZero();
        return earner.NetIncome + exempted;
    }
}
