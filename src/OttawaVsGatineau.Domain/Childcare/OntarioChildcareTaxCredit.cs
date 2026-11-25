using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The Ontario Childcare Access and Relief from Expenses (CARE) tax credit of one year (data/<year>/ontario/childcare.json,
// $.childcareTaxCredit; task 2.9): the rate of its tiers, by the adjusted family income, times the deduction for child care expenses
// of line 21400 (ON479-A, lines 6 to 8, then ON479, line 63050). A refundable credit, which the line "Garde des enfants" counts,
// outside the income taxes (decision of the maintainer, task 2.9).
public sealed record OntarioChildcareTaxCredit
{
    public OntarioChildcareTaxCredit(CreditRateSchedule rates)
    {
        Rates = rates ?? throw new DomainException("The Ontario credit for childcare expenses needs its rates.");
    }

    public CreditRateSchedule Rates { get; }

    // The credit of that adjusted family income (ON479-A, line 5: the net income of both spouses plus the deduction) on that deduction,
    // rounded to the cent.
    public Money For(Money familyIncome, Money deduction)
    {
        if (deduction is null || deduction < Money.Zero)
            throw new DomainException($"The deduction for child care expenses of the Ontario credit, {deduction}, is missing or negative.");

        return Rates.RateFor(familyIncome).Of(deduction);
    }
}
