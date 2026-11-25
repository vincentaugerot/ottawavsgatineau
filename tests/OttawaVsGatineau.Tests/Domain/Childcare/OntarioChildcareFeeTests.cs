using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class OntarioChildcareFeeTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        OntarioFee().DailyMaximum.ShouldBe(Dollars(20m));
        OntarioFee().ShouldBe(OntarioFee());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Refuses_a_daily_maximum_that_is_not_positive(decimal maximum)
    {
        Should.Throw<DomainException>(() => new OntarioChildcareFee(Dollars(maximum))).Message.ShouldContain("daily maximum");
        Should.Throw<DomainException>(() => new OntarioChildcareFee(null!)).Message.ShouldContain("daily maximum");
    }

    [Fact]
    public void Charges_the_daily_maximum_for_each_day_whatever_the_place()
    {
        OntarioFee().FeesFor(Subsidized(), 2026).ShouldBe(Dollars(5220m));
        OntarioFee().FeesFor(Unsubsidized(64m), 2026).ShouldBe(Dollars(5220m));
        OntarioFee().FeesFor(Subsidized(1), 2026).ShouldBe(Dollars(1040m));
        Should.Throw<DomainException>(() => OntarioFee().FeesFor(null!, 2026)).Message.ShouldContain("childcare of the child");
    }
}
