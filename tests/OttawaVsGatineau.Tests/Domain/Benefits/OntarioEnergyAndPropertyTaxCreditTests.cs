using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OntarioEnergyAndPropertyTaxCreditTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var credit = OntarioEnergyProperty();

        credit.RentOccupancyCostRate.ShouldBe(Percent(20m));
        credit.EnergyComponentMaximum.ShouldBe(Dollars(300m));
        credit.PropertyTaxOccupancyCostRate.ShouldBe(Percent(10m));
        credit.PropertyTaxOccupancyCostMaximum.ShouldBe(Dollars(900m));
        credit.PropertyTaxBaseAmount.ShouldBe(Dollars(70m));
        credit.SingleReductionThreshold.ShouldBe(Dollars(30000m));
        credit.FamilyReductionThreshold.ShouldBe(Dollars(36000m));
        credit.ReductionRate.ShouldBe(Percent(2m));
        credit.ShouldBe(OntarioEnergyProperty());
    }

    [Fact]
    public void Takes_its_components_on_a_share_of_the_rent_less_its_rate_above_the_threshold_of_the_situation()
    {
        // 20 % of 18 000 $; the energy maximum; 70 $ plus 10 % of 3 600 $; 2 % of 5 000 $ above 30 000 $.
        var amount = OntarioEnergyProperty().For(Dollars(18000m), false, Dollars(35000m));

        amount.OccupancyCost.ShouldBe(Dollars(3600m));
        amount.EnergyComponent.ShouldBe(Dollars(300m));
        amount.PropertyTaxComponent.ShouldBe(Dollars(430m));
        amount.Reduction.ShouldBe(Dollars(100m));
        amount.Credit.ShouldBe(Dollars(630m));
    }

    [Fact]
    public void Each_component_is_at_most_the_occupancy_cost_and_the_share_of_the_property_tax_at_most_its_maximum()
    {
        // 20 % of 1 000 $: both components stop at 200 $, and 70 $ plus 10 % of 200 $ is 90 $.
        var small = OntarioEnergyProperty().For(Dollars(1000m), true, Dollars(30000m));
        small.EnergyComponent.ShouldBe(Dollars(200m));
        small.PropertyTaxComponent.ShouldBe(Dollars(90m));
        small.Credit.ShouldBe(Dollars(290m));

        // 20 % of 60 000 $ is 12 000 $: 10 % of it, 1 200 $, stops at 900 $.
        OntarioEnergyProperty().For(Dollars(60000m), true, Dollars(0m)).PropertyTaxComponent.ShouldBe(Dollars(970m));
        OntarioEnergyProperty().For(Dollars(0m), true, Dollars(0m)).Credit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Takes_the_property_tax_of_an_owner_as_its_occupancy_cost_without_the_share_of_the_rent()
    {
        // 4 800 $ of property tax: the energy maximum; 70 $ plus 10 % of 4 800 $; 2 % of 5 000 $ above 30 000 $.
        var amount = OntarioEnergyProperty().ForPropertyTax(Dollars(4800m), false, Dollars(35000m));

        amount.OccupancyCost.ShouldBe(Dollars(4800m));
        amount.EnergyComponent.ShouldBe(Dollars(300m));
        amount.PropertyTaxComponent.ShouldBe(Dollars(550m));
        amount.Reduction.ShouldBe(Dollars(100m));
        amount.Credit.ShouldBe(Dollars(750m));
        Should.Throw<DomainException>(() => OntarioEnergyProperty().ForPropertyTax(Dollars(-1m), false, Dollars(1m)));
        Should.Throw<DomainException>(() => OntarioEnergyProperty().ForPropertyTax(null!, false, Dollars(1m)));
        Should.Throw<DomainException>(() => OntarioEnergyProperty().ForPropertyTax(Dollars(1m), false, Dollars(-1m)));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_rent_or_income_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => OntarioEnergyProperty().For(null!, false, Dollars(1m)));
        Should.Throw<DomainException>(() => OntarioEnergyProperty().For(Dollars(-1m), false, Dollars(1m)));
        Should.Throw<DomainException>(() => OntarioEnergyProperty().For(Dollars(1m), false, Dollars(-1m)));
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCredit(
            null!, Dollars(300m), Percent(10m), Dollars(900m), Dollars(70m), Dollars(30000m), Dollars(36000m), Percent(2m)));
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCredit(
            Percent(20m), Dollars(0m), Percent(10m), Dollars(900m), Dollars(70m), Dollars(30000m), Dollars(36000m), Percent(2m)))
            .Message.ShouldContain("energy component");
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCredit(
            Percent(20m), Dollars(300m), Percent(10m), Dollars(900m), Dollars(70m), Dollars(30000m), Dollars(36000m), null!));
    }
}
