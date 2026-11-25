using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class OntarioChildcareTaxCreditTests
{
    [Fact]
    public void Holds_its_rates_and_equals_another_with_the_same()
    {
        OntarioCredit().Rates.ShouldBe(OntarioRates());
        OntarioCredit().ShouldBe(OntarioCredit());
        Should.Throw<DomainException>(() => new OntarioChildcareTaxCredit(null!)).Message.ShouldContain("needs its rates");
    }

    // ON479-A, lines 6 to 8: the rate of the adjusted family income times the deduction, rounded to the cent.
    [Theory]
    [InlineData(15000, 5000, 3750)]
    [InlineData(21000, 5742, 4191.66)]
    [InlineData(50000, 8000, 0)]
    public void Is_the_rate_of_the_family_income_times_the_deduction(decimal income, decimal deduction, decimal expected)
    {
        OntarioCredit().For(Dollars(income), Dollars(deduction)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_deduction()
    {
        Should.Throw<DomainException>(() => OntarioCredit().For(Dollars(15000m), Dollars(-1m))).Message.ShouldContain("deduction");
    }
}
