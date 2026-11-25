using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The work premium of Quebec of a tax year (data/<year>/quebec/benefits.json, $.workPremium; schedule P of the TP-1; task 2.11): the
// premium of the situation of the household, an adult alone or a couple, on the work income of its adults, less its reduction rate on
// the family income above the threshold of the situation. The adapted premium and the supplement are out of the v1.
public sealed record WorkPremium
{
    public WorkPremium(WorkPremiumSchedule oneAdult, WorkPremiumSchedule couple, Rate reductionRate)
    {
        OneAdult = oneAdult ?? throw new DomainException("The work premium needs the schedule of an adult alone.");
        Couple = couple ?? throw new DomainException("The work premium needs the schedule of a couple.");
        ReductionRate = reductionRate ?? throw new DomainException("The work premium needs its reduction rate.");
    }

    public WorkPremiumSchedule OneAdult { get; }

    public WorkPremiumSchedule Couple { get; }

    public Rate ReductionRate { get; }

    // The premium of a couple or of an adult alone, with a dependent child or not, on the work income of its adults (their employment
    // income, schedule P, part A) and on its family income (line 275 of both spouses).
    public WorkPremiumAmount For(bool couple, bool withChild, Money workIncome, Money familyIncome)
    {
        if (familyIncome is null || familyIncome < Money.Zero)
            throw new DomainException($"The family income of the work premium, {familyIncome}, is missing or negative.");

        var schedule = couple ? Couple : OneAdult;
        return new WorkPremiumAmount(
            couple,
            workIncome,
            schedule.BeforeReduction(workIncome, withChild),
            ReductionRate.Of((familyIncome - schedule.ReductionThreshold).AtLeastZero()));
    }
}
