using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaWorkersBenefitTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var benefit = Workers();

        benefit.WorkingIncomeThreshold.ShouldBe(Dollars(3000m));
        benefit.PhaseInRate.ShouldBe(Percent(27m));
        benefit.Single.ShouldBe(new CanadaWorkersBenefitAmounts(Dollars(1600m), Dollars(25000m)));
        benefit.Family.ShouldBe(new CanadaWorkersBenefitAmounts(Dollars(2800m), Dollars(30000m)));
        benefit.ReductionRate.ShouldBe(Percent(15m));
        benefit.SecondEarnerExemption.ShouldBe(Dollars(15000m));
        benefit.ShouldBe(Workers());
    }

    [Theory]
    // 27 % of 2 000 $ above the threshold.
    [InlineData(5000, 540, 0, 540)]
    [InlineData(20000, 1600, 0, 1600)]
    // 15 % of 5 000 $ above the reduction threshold of a person alone.
    [InlineData(30000, 1600, 750, 850)]
    [InlineData(40000, 1600, 2250, 0)]
    public void A_person_alone_without_children_has_the_benefit_of_a_person_alone(decimal income, decimal phaseIn, decimal reduction, decimal benefit)
    {
        var amount = Workers().For([(Dollars(income), Dollars(income))], false);

        amount.WorkingIncome.ShouldBe(Dollars(income));
        amount.AdjustedNetIncome.ShouldBe(Dollars(income));
        amount.PhaseIn.ShouldBe(Dollars(phaseIn));
        amount.Reduction.ShouldBe(Dollars(reduction));
        amount.Benefit.ShouldBe(Dollars(benefit));
    }

    [Fact]
    public void A_parent_alone_has_the_benefit_of_a_family_on_its_net_income()
    {
        var amount = Workers().For([(Dollars(32000m), Dollars(33000m))], true);

        amount.WorkingIncome.ShouldBe(Dollars(33000m));
        amount.AdjustedNetIncome.ShouldBe(Dollars(32000m));
        amount.PhaseIn.ShouldBe(Dollars(2800m));
        amount.Reduction.ShouldBe(Dollars(300m));
        amount.Benefit.ShouldBe(Dollars(2500m));
    }

    [Fact]
    public void In_a_couple_the_spouse_of_the_lower_working_income_takes_off_its_exemption_never_below_zero()
    {
        // Adult 2 earns less: its 10 000 $ less its exemption, 10 000 $, leaves nothing.
        var amount = Workers().For([(Dollars(30000m), Dollars(30000m)), (Dollars(10000m), Dollars(10000m))], false);
        amount.WorkingIncome.ShouldBe(Dollars(40000m));
        amount.AdjustedNetIncome.ShouldBe(Dollars(30000m));
        amount.Benefit.ShouldBe(Dollars(2800m));

        // Adult 1 earns less: its 20 000 $ less 15 000 $, plus the 25 000 $ of adult 2.
        Workers().For([(Dollars(20000m), Dollars(18000m)), (Dollars(25000m), Dollars(25000m))], false).AdjustedNetIncome.ShouldBe(Dollars(30000m));

        // On a tie, adult 2 is the second earner: its 21 000 $ less 15 000 $, plus the 20 000 $ of adult 1.
        Workers().For([(Dollars(20000m), Dollars(20000m)), (Dollars(21000m), Dollars(20000m))], false).AdjustedNetIncome.ShouldBe(Dollars(26000m));
    }

    [Fact]
    public void Refuses_no_adult_more_than_two_and_a_missing_or_negative_income()
    {
        Should.Throw<DomainException>(() => Workers().For([], false));
        Should.Throw<DomainException>(() => Workers().For(null!, false));
        Should.Throw<DomainException>(() => Workers().For([(Dollars(1m), Dollars(1m)), (Dollars(1m), Dollars(1m)), (Dollars(1m), Dollars(1m))], false));
        Should.Throw<DomainException>(() => Workers().For([(Dollars(-1m), Dollars(1m))], false));
        Should.Throw<DomainException>(() => Workers().For([(Dollars(1m), null!)], false));
    }

    [Fact]
    public void Refuses_missing_or_negative_parameters()
    {
        var single = Workers().Single;
        Should.Throw<DomainException>(() => new CanadaWorkersBenefit(Dollars(-1m), Percent(27m), single, single, Percent(15m), Dollars(15000m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefit(Dollars(3000m), null!, single, single, Percent(15m), Dollars(15000m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefit(Dollars(3000m), Percent(27m), null!, single, Percent(15m), Dollars(15000m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefit(Dollars(3000m), Percent(27m), single, null!, Percent(15m), Dollars(15000m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefit(Dollars(3000m), Percent(27m), single, single, null!, Dollars(15000m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefit(Dollars(3000m), Percent(27m), single, single, Percent(15m), Dollars(-1m)));
    }
}
