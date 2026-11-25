using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The fee of a place in Ottawa for one year (data/<year>/ontario/childcare.json, $.cwelccBaseFee; task 2.9): a licensee of the
// Canada-wide early learning and child care system charges at most its daily maximum for a child up to the last day of the month of
// its sixth birthday (O. Reg. 137/15, s. 77.2). The v1 compares no other licensed place in Ottawa, mostly those of private schools
// (docs/product/spec.md, section 3): every place of a child of 0 to 5 years is at that fee, subsidized or not.
public sealed record OntarioChildcareFee
{
    public OntarioChildcareFee(Money dailyMaximum)
    {
        if (dailyMaximum is null || dailyMaximum <= Money.Zero)
            throw new DomainException($"The daily maximum of the base fee of a place in Ontario, {dailyMaximum}, is missing or not positive.");

        DailyMaximum = dailyMaximum;
    }

    public Money DailyMaximum { get; }

    // The fees of the year of a place: the daily maximum for each day of care (T778, part A, line 67950).
    public Money FeesFor(ChildcareNeed need, int year)
    {
        if (need is null)
            throw new DomainException("The fees of a place in Ontario need the childcare of the child.");

        return new Money(DailyMaximum.Amount * need.DaysIn(year));
    }
}
