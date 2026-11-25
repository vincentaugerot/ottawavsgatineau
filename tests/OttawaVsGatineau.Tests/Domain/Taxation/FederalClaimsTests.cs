using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalClaimsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new FederalClaims(Dollars(1000m), Dollars(2000m), null);

        value.SpouseAmount.ShouldBe(Dollars(1000m));
        value.ChildcareExpenseDeduction.ShouldBe(Dollars(2000m));
        value.EligibleDependantAmount.ShouldBeNull();
        value.OfACouple.ShouldBeTrue();
        value.ShouldBe(new FederalClaims(Dollars(1000m), Dollars(2000m), null));
    }

    [Fact]
    public void A_person_alone_without_children_has_no_line()
    {
        FederalClaims.Alone.ShouldBe(new FederalClaims(null, null, null));
        FederalClaims.Alone.OfACouple.ShouldBeFalse();
    }

    [Fact]
    public void Refuses_a_negative_amount()
    {
        Should.Throw<DomainException>(() => new FederalClaims(Dollars(-1m), null, null)).Message.ShouldContain("amount for a spouse");
        Should.Throw<DomainException>(() => new FederalClaims(null, Dollars(-1m), null)).Message.ShouldContain("deduction for child care expenses");
        Should.Throw<DomainException>(() => new FederalClaims(null, null, Dollars(-1m))).Message.ShouldContain("amount for an eligible dependant");
    }

    [Fact]
    public void Refuses_the_amount_for_a_spouse_with_the_amount_for_an_eligible_dependant()
    {
        Should.Throw<DomainException>(() => new FederalClaims(Money.Zero, null, Money.Zero)).Message.ShouldContain("never both");
    }
}
