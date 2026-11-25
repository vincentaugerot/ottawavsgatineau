using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

// The childcare parameters of the tests (task 2.14), simpler than those of data/ so that each figure is checked by hand.
internal static class ChildcareSamples
{
    public static Money Dollars(decimal amount) => new(amount);

    // 8 000 $ per child under 7, two thirds of the earned income.
    public static ChildcareExpenseDeduction Deduction() => new(Dollars(8000m), 2, 3);

    // 20 $ a day in Ottawa.
    public static OntarioChildcareFee OntarioFee() => new(Dollars(20m));

    // 10 $ a day in Gatineau, at most 261 days a year.
    public static QuebecReducedContribution QuebecContribution() => new(Dollars(10m), 261);

    // 75 % up to 20 000 $, then 2 % less for each step of 2 500 $ up to 40 000 $, then nothing.
    public static CreditRateSchedule OntarioRates() => new(
    [
        new CreditRateTier(Dollars(20000m), new Rate(0.75m), null, null),
        new CreditRateTier(Dollars(40000m), new Rate(0.75m), new Rate(0.02m), Dollars(2500m)),
        new CreditRateTier(null, new Rate(0m), null, null),
    ]);

    // 78 % up to 25 000 $, 70 % up to 100 000 $, then 67 %.
    public static CreditRateSchedule QuebecRates() => new(
    [
        new CreditRateTier(Dollars(25000m), new Rate(0.78m), null, null),
        new CreditRateTier(Dollars(100000m), new Rate(0.70m), null, null),
        new CreditRateTier(null, new Rate(0.67m), null, null),
    ]);

    public static OntarioChildcareTaxCredit OntarioCredit() => new(OntarioRates());

    // 12 000 $ per child under 7.
    public static QuebecChildcareTaxCredit QuebecCredit() => new(Dollars(12000m), QuebecRates());

    public static ChildcareParameters Parameters() =>
        new(2026, Deduction(), OntarioFee(), OntarioCredit(), QuebecContribution(), QuebecCredit());

    // Five days a week of a subsidized place, and of a place at that daily rate.
    public static ChildcareNeed Subsidized(int days = 5) => new(days, true, null);

    public static ChildcareNeed Unsubsidized(decimal dailyRate, int days = 5) => new(days, false, Dollars(dailyRate));
}
