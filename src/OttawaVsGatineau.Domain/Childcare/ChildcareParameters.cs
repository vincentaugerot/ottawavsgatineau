using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The childcare of one year on both sides of the river (task 2.14), from the three files of task 2.9: the federal deduction for child
// care expenses (data/<year>/federal/childcare.json), the capped fee of a place in Ottawa and the Ontario CARE credit
// (data/<year>/ontario/childcare.json), the reduced contribution of a subsidized place in Gatineau and the Quebec credit for childcare
// expenses (data/<year>/quebec/childcare.json). It computes the fees of the children of a household on each side, the deduction of its
// claimant, and the cost of each side once the income taxes give the family income.
public sealed record ChildcareParameters
{
    public ChildcareParameters(
        int year,
        ChildcareExpenseDeduction deduction,
        OntarioChildcareFee ontarioFee,
        OntarioChildcareTaxCredit ontarioCredit,
        QuebecReducedContribution quebecContribution,
        QuebecChildcareTaxCredit quebecCredit)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of the childcare is not between 2000 and 2099.");

        Year = year;
        Deduction = deduction ?? throw new DomainException($"The parameters of the childcare of {year} need the federal deduction for child care expenses.");
        OntarioFee = ontarioFee ?? throw new DomainException($"The parameters of the childcare of {year} need the fee of a place in Ontario.");
        OntarioCredit = ontarioCredit ?? throw new DomainException($"The parameters of the childcare of {year} need the Ontario credit for childcare expenses.");
        QuebecContribution = quebecContribution ?? throw new DomainException($"The parameters of the childcare of {year} need the reduced contribution of Quebec.");
        QuebecCredit = quebecCredit ?? throw new DomainException($"The parameters of the childcare of {year} need the Quebec credit for childcare expenses.");
    }

    public int Year { get; }

    public ChildcareExpenseDeduction Deduction { get; }

    public OntarioChildcareFee OntarioFee { get; }

    public OntarioChildcareTaxCredit OntarioCredit { get; }

    public QuebecReducedContribution QuebecContribution { get; }

    public QuebecChildcareTaxCredit QuebecCredit { get; }

    // The fees of the year in Ottawa of these places: each one at the capped fee, for each of its days.
    public Money OttawaFees(IEnumerable<ChildcareNeed> needs) =>
        Needs(needs).Aggregate(Money.Zero, (sum, need) => sum + OntarioFee.FeesFor(need, Year));

    // The fees of the year in Gatineau of these places: the reduced contribution of a subsidized place, the daily rate of the household
    // for the others, for each of its days.
    public Money GatineauFees(IEnumerable<ChildcareNeed> needs) =>
        Needs(needs).Aggregate(Money.Zero, (sum, need) => sum + GatineauFeesOf(need));

    // Line 21400 of the claimant, for these fees, the children under 7 of the household and its earned income.
    public Money DeductionFor(Money fees, int childrenUnder7, Money claimantEarnedIncome) =>
        Deduction.For(fees, childrenUnder7, claimantEarnedIncome);

    // The cost in Ottawa: the fees, then the CARE credit of the adjusted family income (the net income of both spouses plus the
    // deduction) on the deduction.
    public OntarioChildcareCost OttawaCost(Money fees, Money familyIncome, Money deduction) =>
        new(fees, familyIncome, OntarioCredit.For(familyIncome, deduction));

    // The cost in Gatineau of these places: their fees, then the Quebec credit of the family income (line 275 of both spouses) on the
    // fees of the places that are not subsidized, up to the limit of their children.
    public QuebecChildcareCost GatineauCost(IEnumerable<ChildcareNeed> needs, Money familyIncome)
    {
        var all = Needs(needs);
        var unsubsidized = all.Where(need => !need.Subsidized).ToArray();
        var eligibleExpenses = QuebecCredit.EligibleExpenses(
            unsubsidized.Aggregate(Money.Zero, (sum, need) => sum + GatineauFeesOf(need)), unsubsidized.Length);
        return new QuebecChildcareCost(GatineauFees(all), eligibleExpenses, familyIncome, QuebecCredit.For(familyIncome, eligibleExpenses));
    }

    private Money GatineauFeesOf(ChildcareNeed need) =>
        need.DailyRate is { } dailyRate
            ? new Money(dailyRate.Amount * need.DaysIn(Year))
            : QuebecContribution.FeesFor(need.DaysIn(Year));

    private static ChildcareNeed[] Needs(IEnumerable<ChildcareNeed> needs)
    {
        var all = needs?.ToArray() ?? throw new DomainException("The childcare of a household needs its places, even none.");
        if (all.Any(need => need is null))
            throw new DomainException("A place of the childcare of a household is missing.");
        return all;
    }
}
