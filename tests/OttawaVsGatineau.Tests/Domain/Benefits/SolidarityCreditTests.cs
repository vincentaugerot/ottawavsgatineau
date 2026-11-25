using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class SolidarityCreditTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var credit = Solidarity();

        credit.QstBaseAmount.ShouldBe(Dollars(350m));
        credit.QstSpouseAmount.ShouldBe(Dollars(350m));
        credit.QstLivingAloneAmount.ShouldBe(Dollars(170m));
        credit.HousingCoupleAmount.ShouldBe(Dollars(900m));
        credit.HousingSingleAmount.ShouldBe(Dollars(750m));
        credit.HousingAmountPerChild.ShouldBe(Dollars(150m));
        credit.ReductionThreshold.ShouldBe(Dollars(40000m));
        credit.ReductionRate.ShouldBe(Percent(6m));
        credit.SingleComponentReductionRate.ShouldBe(Percent(3m));
        credit.ShouldBe(Solidarity());
    }

    [Fact]
    public void A_person_who_lives_alone_has_the_amount_of_a_person_living_alone_and_the_housing_of_a_person_alone()
    {
        var amount = Solidarity().For(false, 0, Dollars(30000m));

        amount.Couple.ShouldBeFalse();
        amount.QstComponent.ShouldBe(Dollars(520m));
        amount.HousingComponent.ShouldBe(Dollars(750m));
        amount.Reduction.ShouldBe(Dollars(0m));
        amount.Credit.ShouldBe(Dollars(1270m));
    }

    [Fact]
    public void A_couple_with_children_has_the_amount_of_the_spouse_and_the_housing_of_each_child_less_the_reduction()
    {
        var amount = Solidarity().For(true, 2, Dollars(50000m));

        amount.Couple.ShouldBeTrue();
        amount.QstComponent.ShouldBe(Dollars(700m));
        amount.HousingComponent.ShouldBe(Dollars(1200m));
        // 6 % of 10 000 $ above the threshold.
        amount.Reduction.ShouldBe(Dollars(600m));
        amount.Credit.ShouldBe(Dollars(1300m));
        Solidarity().For(false, 0, Dollars(70000m)).Credit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Keeps_at_least_the_QST_component_reduced_at_the_rate_of_a_single_component()
    {
        // 620 $ less 6 % of 10 000 $ is 20 $; 520 $ less 3 % of 10 000 $ is 220 $.
        var amount = Solidarity(housingSingleAmount: 100m).For(false, 0, Dollars(50000m));

        amount.Reduction.ShouldBe(Dollars(600m));
        amount.Credit.ShouldBe(Dollars(220m));
    }

    [Fact]
    public void Refuses_a_negative_number_of_children_a_missing_or_negative_income_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => Solidarity().For(false, -1, Dollars(1m)));
        Should.Throw<DomainException>(() => Solidarity().For(false, 0, null!));
        Should.Throw<DomainException>(() => Solidarity().For(false, 0, Dollars(-1m)));
        Should.Throw<DomainException>(() => Solidarity(housingSingleAmount: 0m)).Message.ShouldContain("housing component");
        Should.Throw<DomainException>(() => new SolidarityCredit(
            Dollars(350m), Dollars(350m), Dollars(170m), Dollars(900m), Dollars(750m), Dollars(150m), Dollars(40000m), null!, Percent(3m)));
        Should.Throw<DomainException>(() => new SolidarityCredit(
            Dollars(350m), Dollars(350m), Dollars(170m), Dollars(900m), Dollars(750m), Dollars(150m), Dollars(40000m), Percent(6m), null!));
        Should.Throw<DomainException>(() => new SolidarityCredit(
            Dollars(350m), Dollars(350m), Dollars(170m), Dollars(900m), Dollars(750m), Dollars(150m), Dollars(40000m), Percent(3m), Percent(6m)))
            .Message.ShouldContain("single component");
    }
}
