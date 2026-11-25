using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class ChildcareParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Parameters();

        value.Year.ShouldBe(2026);
        value.Deduction.ShouldBe(Deduction());
        value.OntarioFee.ShouldBe(OntarioFee());
        value.OntarioCredit.ShouldBe(OntarioCredit());
        value.QuebecContribution.ShouldBe(QuebecContribution());
        value.QuebecCredit.ShouldBe(QuebecCredit());
        value.ShouldBe(Parameters());
    }

    [Fact]
    public void Refuses_a_year_outside_the_century_and_a_missing_parameter()
    {
        Should.Throw<DomainException>(() => new ChildcareParameters(1999, Deduction(), OntarioFee(), OntarioCredit(), QuebecContribution(), QuebecCredit())).Message.ShouldContain("1999");
        Should.Throw<DomainException>(() => new ChildcareParameters(2026, null!, OntarioFee(), OntarioCredit(), QuebecContribution(), QuebecCredit())).Message.ShouldContain("deduction");
        Should.Throw<DomainException>(() => new ChildcareParameters(2026, Deduction(), null!, OntarioCredit(), QuebecContribution(), QuebecCredit())).Message.ShouldContain("fee");
        Should.Throw<DomainException>(() => new ChildcareParameters(2026, Deduction(), OntarioFee(), null!, QuebecContribution(), QuebecCredit())).Message.ShouldContain("Ontario credit");
        Should.Throw<DomainException>(() => new ChildcareParameters(2026, Deduction(), OntarioFee(), OntarioCredit(), null!, QuebecCredit())).Message.ShouldContain("reduced contribution");
        Should.Throw<DomainException>(() => new ChildcareParameters(2026, Deduction(), OntarioFee(), OntarioCredit(), QuebecContribution(), null!)).Message.ShouldContain("Quebec credit");
    }

    [Fact]
    public void Charges_every_place_of_ottawa_at_the_capped_fee_and_each_place_of_gatineau_at_its_own()
    {
        ChildcareNeed[] places = [Subsidized(), Unsubsidized(50m), Unsubsidized(40m, 3)];

        // Ottawa: 20 $ × (261 + 261 + 156) days. Gatineau: 10 $ × 261 + 50 $ × 261 + 40 $ × 156.
        Parameters().OttawaFees(places).ShouldBe(Dollars(13560m));
        Parameters().GatineauFees(places).ShouldBe(Dollars(21900m));
        Parameters().OttawaFees([]).ShouldBe(Money.Zero);
        Should.Throw<DomainException>(() => Parameters().OttawaFees([null!])).Message.ShouldContain("missing");
    }

    [Fact]
    public void Costs_ottawa_the_fees_less_the_credit_on_the_deduction()
    {
        var cost = Parameters().OttawaCost(Dollars(5220m), Dollars(21000m), Dollars(5220m));

        cost.Credit.ShouldBe(Dollars(3810.60m));
        cost.Total.ShouldBe(Dollars(1409.40m));
        Parameters().DeductionFor(Dollars(30000m), 2, Dollars(30000m)).ShouldBe(Dollars(16000m));
    }

    [Fact]
    public void Costs_gatineau_the_fees_less_the_credit_on_the_places_that_are_not_subsidized_up_to_the_limit_of_their_children()
    {
        // Fees 2 610 $ + 13 050 $; eligible the 13 050 $ of the place at 50 $, up to 12 000 $ for its child; 70 % of 12 000 $.
        var cost = Parameters().GatineauCost([Subsidized(), Unsubsidized(50m)], Dollars(60000m));

        cost.Fees.ShouldBe(Dollars(15660m));
        cost.EligibleExpenses.ShouldBe(Dollars(12000m));
        cost.FamilyIncome.ShouldBe(Dollars(60000m));
        cost.Credit.ShouldBe(Dollars(8400m));
        cost.Total.ShouldBe(Dollars(7260m));
        Parameters().GatineauCost([Subsidized()], Dollars(60000m)).Credit.ShouldBe(Money.Zero);
    }
}
