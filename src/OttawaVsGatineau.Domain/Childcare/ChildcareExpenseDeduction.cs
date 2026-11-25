using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The federal deduction for child care expenses of one year (data/<year>/federal/childcare.json, $.childcareExpenseDeduction; task
// 2.9): the lesser of the fees paid, of its annual limit for each eligible child under 7 at the end of the year, and of a fraction of
// the earned income of the claimant, two thirds (Income Tax Act, s. 63; T778, part B, lines 1 to 7). In a couple, the spouse of the
// lower net income claims it (T778, page 1; s. 63(2)). It counts the fees of a subsidized place too, in Ontario as in Quebec. The
// limits of the children of 7 to 16 years and of the children with a disability are not in data/ (task 2.9): the v1 cares for the
// children of 0 to 5 years, and counts its limit for the children under 7 only.
public sealed record ChildcareExpenseDeduction
{
    // A child counts for the annual limit under this age at the end of the year.
    public const int AgeLimit = 7;

    public ChildcareExpenseDeduction(Money annualLimitUnder7, int earnedIncomeNumerator, int earnedIncomeDenominator)
    {
        if (annualLimitUnder7 is null || annualLimitUnder7 < Money.Zero)
            throw new DomainException($"The annual limit of the deduction for child care expenses of a child under 7, {annualLimitUnder7}, is missing or negative.");
        if (earnedIncomeNumerator <= 0 || earnedIncomeDenominator <= 0 || earnedIncomeNumerator > earnedIncomeDenominator)
            throw new DomainException($"The limit of the deduction for child care expenses on the earned income, {earnedIncomeNumerator}/{earnedIncomeDenominator}, is not a fraction above 0 and at most 1.");

        AnnualLimitUnder7 = annualLimitUnder7;
        EarnedIncomeNumerator = earnedIncomeNumerator;
        EarnedIncomeDenominator = earnedIncomeDenominator;
    }

    public Money AnnualLimitUnder7 { get; }

    public int EarnedIncomeNumerator { get; }

    public int EarnedIncomeDenominator { get; }

    // Line 21400 of the claimant: the lesser of the fees paid (line 5), of the annual limit times its eligible children under 7 (lines 1
    // and 4), and of the fraction of its earned income, rounded to the cent (line 6), the lesser of the three (line 7), without any
    // amount of the other spouse (lines 8 and 9, nil when the spouse of the lower net income claims it).
    public Money For(Money fees, int childrenUnder7, Money earnedIncome)
    {
        if (fees is null || fees < Money.Zero)
            throw new DomainException($"The child care expenses paid, {fees}, are missing or negative.");
        if (childrenUnder7 < 0)
            throw new DomainException($"The eligible children under 7 of the deduction for child care expenses, {childrenUnder7}, are negative.");
        if (earnedIncome is null || earnedIncome < Money.Zero)
            throw new DomainException($"The earned income of the claimant of the deduction for child care expenses, {earnedIncome}, is missing or negative.");

        var limit = new Money(AnnualLimitUnder7.Amount * childrenUnder7);
        var earnedIncomeLimit = Money.RoundedToCentHalfUp(earnedIncome.Amount * EarnedIncomeNumerator / EarnedIncomeDenominator);
        return Money.Min(fees, Money.Min(limit, earnedIncomeLimit));
    }
}
