using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OntarioSalesTaxCreditTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var credit = OntarioSalesTax();

        credit.AmountPerPerson.ShouldBe(Dollars(400m));
        credit.SingleReductionThreshold.ShouldBe(Dollars(30000m));
        credit.FamilyReductionThreshold.ShouldBe(Dollars(36000m));
        credit.ReductionRate.ShouldBe(Percent(4m));
        credit.ShouldBe(OntarioSalesTax());
    }

    [Fact]
    public void Gives_the_amount_of_each_person_less_its_rate_above_the_threshold_of_the_situation()
    {
        // A person alone: 4 % of 5 000 $ above 30 000 $.
        var alone = OntarioSalesTax().For(1, false, Dollars(35000m));
        alone.BaseAmount.ShouldBe(Dollars(400m));
        alone.Reduction.ShouldBe(Dollars(200m));
        alone.Credit.ShouldBe(Dollars(200m));

        // A family of three: 4 % of 4 000 $ above 36 000 $.
        var family = OntarioSalesTax().For(3, true, Dollars(40000m));
        family.BaseAmount.ShouldBe(Dollars(1200m));
        family.Reduction.ShouldBe(Dollars(160m));
        family.Credit.ShouldBe(Dollars(1040m));

        OntarioSalesTax().For(1, false, Dollars(100000m)).Credit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_no_person_a_missing_or_negative_income_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => OntarioSalesTax().For(0, false, Dollars(1m)));
        Should.Throw<DomainException>(() => OntarioSalesTax().For(1, false, null!));
        Should.Throw<DomainException>(() => OntarioSalesTax().For(1, false, Dollars(-1m)));
        Should.Throw<DomainException>(() => new OntarioSalesTaxCredit(Dollars(0m), Dollars(30000m), Dollars(36000m), Percent(4m)));
        Should.Throw<DomainException>(() => new OntarioSalesTaxCredit(Dollars(400m), null!, Dollars(36000m), Percent(4m)));
        Should.Throw<DomainException>(() => new OntarioSalesTaxCredit(Dollars(400m), Dollars(30000m), Dollars(0m), Percent(4m)));
        Should.Throw<DomainException>(() => new OntarioSalesTaxCredit(Dollars(400m), Dollars(30000m), Dollars(36000m), null!));
    }
}
