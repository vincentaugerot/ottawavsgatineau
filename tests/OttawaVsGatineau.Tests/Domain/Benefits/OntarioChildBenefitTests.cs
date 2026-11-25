using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OntarioChildBenefitTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var benefit = OntarioChild();

        benefit.MaximumPerChild.ShouldBe(Dollars(1700m));
        benefit.ReductionThreshold.ShouldBe(Dollars(25000m));
        benefit.ReductionRate.ShouldBe(Percent(8m));
        benefit.ShouldBe(OntarioChild());
    }

    [Theory]
    [InlineData(1, 20000, 1700, 0)]
    // 8 % of 5 000 $ above the threshold, whatever the number of children.
    [InlineData(2, 30000, 3400, 400)]
    [InlineData(1, 60000, 1700, 2800)]
    public void Gives_the_maximum_of_each_child_less_its_rate_on_the_family_income(int children, decimal income, decimal baseAmount, decimal reduction)
    {
        var amount = OntarioChild().For(children, Dollars(income));

        amount.BaseAmount.ShouldBe(Dollars(baseAmount));
        amount.Reduction.ShouldBe(Dollars(reduction));
        amount.Benefit.ShouldBe((Dollars(baseAmount) - Dollars(reduction)).AtLeastZero());
    }

    [Fact]
    public void Refuses_no_child_a_missing_or_negative_income_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => OntarioChild().For(0, Dollars(1m)));
        Should.Throw<DomainException>(() => OntarioChild().For(1, null!));
        Should.Throw<DomainException>(() => OntarioChild().For(1, Dollars(-1m)));
        Should.Throw<DomainException>(() => new OntarioChildBenefit(Dollars(0m), Dollars(25000m), Percent(8m)));
        Should.Throw<DomainException>(() => new OntarioChildBenefit(Dollars(1700m), null!, Percent(8m)));
        Should.Throw<DomainException>(() => new OntarioChildBenefit(Dollars(1700m), Dollars(25000m), null!));
    }
}
