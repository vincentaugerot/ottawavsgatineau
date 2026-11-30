using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class BenefitsParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var parameters = Parameters();

        parameters.Year.ShouldBe(2026);
        parameters.CanadaChild.ShouldBe(CanadaChild());
        parameters.Groceries.ShouldBe(Groceries());
        parameters.Workers.ShouldBe(Workers());
        parameters.OntarioChild.ShouldBe(OntarioChild());
        parameters.OntarioSalesTax.ShouldBe(OntarioSalesTax());
        parameters.OntarioEnergyProperty.ShouldBe(OntarioEnergyProperty());
        parameters.SchoolSupplies.ShouldBe(SchoolSupplies());
        parameters.Solidarity.ShouldBe(Solidarity());
        parameters.WorkPremium.ShouldBe(WorkPremium());
        parameters.ShouldBe(Parameters());
        parameters.ShouldNotBe(Parameters(2027));
    }

    [Fact]
    public void In_Ottawa_a_parent_alone_with_a_rent_has_every_benefit_on_its_net_income()
    {
        var benefits = Parameters().InOttawa([(Dollars(32000m), Dollars(33000m))], [3, 8], Dollars(18000m));

        benefits.AdjustedFamilyNetIncome.ShouldBe(Dollars(32000m));
        benefits.CanadaChild.ShouldBe(CanadaChild().For([3, 8], Dollars(32000m)));
        benefits.Groceries.ShouldBe(Groceries().For(false, 2, Dollars(32000m)));
        benefits.Workers.ShouldBe(Workers().For([(Dollars(32000m), Dollars(33000m))], true));
        benefits.OntarioChild.ShouldBe(OntarioChild().For(2, Dollars(32000m)));
        // A family of three persons, on the threshold of a family.
        benefits.OntarioSalesTax.ShouldBe(OntarioSalesTax().For(3, true, Dollars(32000m)));
        benefits.OntarioEnergyProperty.ShouldBe(OntarioEnergyProperty().For(Dollars(18000m), true, Dollars(32000m)));
    }

    [Fact]
    public void In_Ottawa_an_owner_has_the_energy_and_property_tax_credit_on_its_property_tax_and_never_with_a_rent_too()
    {
        var benefits = Parameters().InOttawa([(Dollars(32000m), Dollars(33000m))], [], null, Dollars(4800m));

        benefits.OntarioEnergyProperty.ShouldBe(OntarioEnergyProperty().ForPropertyTax(Dollars(4800m), false, Dollars(32000m)));
        Should.Throw<DomainException>(() => Parameters().InOttawa([(Dollars(32000m), Dollars(33000m))], [], Dollars(18000m), Dollars(4800m)))
            .Message.ShouldContain("not both");
    }

    [Fact]
    public void In_Ottawa_a_couple_adds_the_net_incomes_of_both_and_a_household_without_rent_has_no_energy_and_property_tax_credit()
    {
        var benefits = Parameters().InOttawa([(Dollars(30000m), Dollars(30000m)), (Dollars(10000m), Dollars(10000m))], [], null);

        benefits.AdjustedFamilyNetIncome.ShouldBe(Dollars(40000m));
        benefits.CanadaChild.ShouldBeNull();
        benefits.OntarioChild.ShouldBeNull();
        benefits.Groceries.ShouldBe(Groceries().For(true, 0, Dollars(40000m)));
        benefits.Workers.ShouldBe(Workers().For([(Dollars(30000m), Dollars(30000m)), (Dollars(10000m), Dollars(10000m))], false));
        benefits.OntarioSalesTax.ShouldBe(OntarioSalesTax().For(2, true, Dollars(40000m)));
        benefits.OntarioEnergyProperty.ShouldBeNull();
        Parameters().InOttawa([(Dollars(20000m), Dollars(20000m))], [], null).OntarioSalesTax.ShouldBe(OntarioSalesTax().For(1, false, Dollars(20000m)));
    }

    [Fact]
    public void In_Gatineau_reads_the_federal_net_income_for_the_federal_benefits_and_the_family_income_for_those_of_Quebec()
    {
        var benefits = Parameters().InGatineau(
            [(Dollars(26000m), Dollars(25000m), Dollars(30000m)), (Dollars(26000m), Dollars(25000m), Dollars(0m))], [3, 17]);

        benefits.AdjustedFamilyNetIncome.ShouldBe(Dollars(52000m));
        benefits.QuebecFamilyIncome.ShouldBe(Dollars(50000m));
        benefits.CanadaChild.ShouldBe(CanadaChild().For([3, 17], Dollars(52000m)));
        benefits.Groceries.ShouldBe(Groceries().For(true, 2, Dollars(52000m)));
        benefits.Solidarity.ShouldBe(Solidarity().For(true, 2, Dollars(50000m)));
        benefits.WorkPremium.ShouldBe(WorkPremium().For(true, true, Dollars(30000m), Dollars(50000m)));
        benefits.SchoolSupplies.ShouldBeNull();
        Parameters().InGatineau([(Dollars(1m), Dollars(1m), Dollars(1m))], [10]).SchoolSupplies.ShouldBe(Dollars(120m));
    }

    [Fact]
    public void Refuses_no_adult_more_than_two_missing_ages_and_missing_incomes()
    {
        Should.Throw<DomainException>(() => Parameters().InOttawa([], [], null)).Message.ShouldContain("one or two adults");
        Should.Throw<DomainException>(() => Parameters().InOttawa(null!, [], null));
        Should.Throw<DomainException>(() => Parameters().InOttawa([(Dollars(1m), Dollars(1m))], null!, null)).Message.ShouldContain("even none");
        Should.Throw<DomainException>(() => Parameters().InOttawa([(null!, Dollars(1m))], [], null));
        Should.Throw<DomainException>(() => Parameters().InGatineau(
            [(Dollars(1m), Dollars(1m), Dollars(1m)), (Dollars(1m), Dollars(1m), Dollars(1m)), (Dollars(1m), Dollars(1m), Dollars(1m))], []));
        Should.Throw<DomainException>(() => Parameters().InGatineau([(Dollars(1m), null!, Dollars(1m))], []));
    }

    [Fact]
    public void Refuses_a_year_outside_2000_to_2099_and_a_missing_benefit()
    {
        Should.Throw<DomainException>(() => Parameters(1999));
        Should.Throw<DomainException>(() => Parameters(2100));
        Should.Throw<DomainException>(() => new BenefitsParameters(
            2026, null!, Groceries(), Workers(), OntarioChild(), OntarioSalesTax(), OntarioEnergyProperty(), SchoolSupplies(), Solidarity(), WorkPremium()))
            .Message.ShouldContain("Canada child benefit");
        Should.Throw<DomainException>(() => new BenefitsParameters(
            2026, CanadaChild(), Groceries(), Workers(), OntarioChild(), OntarioSalesTax(), null!, SchoolSupplies(), Solidarity(), WorkPremium()))
            .Message.ShouldContain("energy and property");
        Should.Throw<DomainException>(() => new BenefitsParameters(
            2026, CanadaChild(), Groceries(), Workers(), OntarioChild(), OntarioSalesTax(), OntarioEnergyProperty(), SchoolSupplies(), Solidarity(), null!))
            .Message.ShouldContain("work premium");
    }
}
