using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The Quebec refundable tax credit for childcare expenses of one year (data/<year>/quebec/childcare.json, $.childcareTaxCredit; task
// 2.9): the rate of its tiers, by the family income (line 275 of both spouses), times the lesser of the childcare expenses that give
// right to it, those of a place that is not subsidized, and of its limit for each child under 7 of those places (schedule C, lines 39 to
// 50, 85 to 98, then TP-1, line 455). The spouses share it as they wish (line 96): the line "Garde des enfants" counts it for the
// household. Quebec has no deduction for childcare expenses.
public sealed record QuebecChildcareTaxCredit
{
    public QuebecChildcareTaxCredit(Money expenseLimitUnder7, CreditRateSchedule rates)
    {
        if (expenseLimitUnder7 is null || expenseLimitUnder7 < Money.Zero)
            throw new DomainException($"The limit of the childcare expenses of a child under 7 of the Quebec credit, {expenseLimitUnder7}, is missing or negative.");

        ExpenseLimitUnder7 = expenseLimitUnder7;
        Rates = rates ?? throw new DomainException("The Quebec credit for childcare expenses needs its rates.");
    }

    public Money ExpenseLimitUnder7 { get; }

    public CreditRateSchedule Rates { get; }

    // Line 85: the lesser of the expenses that give right to the credit (line 41) and of the limit of its children (lines 44, 45 and 50),
    // the children of the places that are not subsidized, all under 7 in the v1.
    public Money EligibleExpenses(Money expenses, int children)
    {
        if (expenses is null || expenses < Money.Zero)
            throw new DomainException($"The childcare expenses of the Quebec credit, {expenses}, are missing or negative.");
        if (children < 0)
            throw new DomainException($"The children of the Quebec credit for childcare expenses, {children}, are negative.");

        return Money.Min(expenses, new Money(ExpenseLimitUnder7.Amount * children));
    }

    // Lines 92 and 94: the rate of the family income (line 80) times the eligible expenses, rounded to the cent.
    public Money For(Money familyIncome, Money eligibleExpenses)
    {
        if (eligibleExpenses is null || eligibleExpenses < Money.Zero)
            throw new DomainException($"The eligible expenses of the Quebec credit, {eligibleExpenses}, are missing or negative.");

        return Rates.RateFor(familyIncome).Of(eligibleExpenses);
    }
}
