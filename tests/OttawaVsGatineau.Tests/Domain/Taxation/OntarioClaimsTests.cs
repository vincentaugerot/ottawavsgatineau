using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioClaimsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new OntarioClaims(Dollars(1000m), Dollars(90000m), null, Dollars(500m));

        value.SpouseAmount.ShouldBe(Dollars(1000m));
        value.FamilyAdjustedNetIncome.ShouldBe(Dollars(90000m));
        value.EligibleDependantAmount.ShouldBeNull();
        value.DependantChildrenAmount.ShouldBe(Dollars(500m));
        value.OfACouple.ShouldBeTrue();
        value.ShouldBe(new OntarioClaims(Dollars(1000m), Dollars(90000m), null, Dollars(500m)));
    }

    [Fact]
    public void A_person_alone_without_children_has_no_line()
    {
        OntarioClaims.Alone.ShouldBe(new OntarioClaims(null, null, null, null));
        OntarioClaims.Alone.OfACouple.ShouldBeFalse();
    }

    [Fact]
    public void Refuses_a_negative_amount()
    {
        Should.Throw<DomainException>(() => new OntarioClaims(Dollars(-1m), Money.Zero, null, null)).Message.ShouldContain("amount for a spouse");
        Should.Throw<DomainException>(() => new OntarioClaims(Money.Zero, Dollars(-1m), null, null)).Message.ShouldContain("adjusted net income of the family");
        Should.Throw<DomainException>(() => new OntarioClaims(null, null, Dollars(-1m), null)).Message.ShouldContain("amount for an eligible dependant");
        Should.Throw<DomainException>(() => new OntarioClaims(null, null, null, Dollars(-1m))).Message.ShouldContain("dependent children");
    }

    [Fact]
    public void Refuses_a_couple_without_both_of_its_lines_and_an_eligible_dependant_in_a_couple()
    {
        Should.Throw<DomainException>(() => new OntarioClaims(Money.Zero, null, null, null)).Message.ShouldContain("needs both");
        Should.Throw<DomainException>(() => new OntarioClaims(null, Money.Zero, null, null)).Message.ShouldContain("needs both");
        Should.Throw<DomainException>(() => new OntarioClaims(Money.Zero, Money.Zero, Money.Zero, null)).Message.ShouldContain("never both");
    }
}
