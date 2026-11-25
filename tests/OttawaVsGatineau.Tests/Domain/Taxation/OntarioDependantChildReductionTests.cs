using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioDependantChildReductionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OntarioDependantChildReduction();

        value.AmountPerChild.ShouldBe(Dollars(500m));
        value.ShouldBe(OntarioDependantChildReduction());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount_per_child()
    {
        Should.Throw<DomainException>(() => new OntarioDependantChildReduction(null!)).Message.ShouldContain("amount per dependent child");
        Should.Throw<DomainException>(() => new OntarioDependantChildReduction(Dollars(-1m))).Message.ShouldContain("amount per dependent child");
    }

    // ON428, line 75: the amount per child times the dependent children.
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 500)]
    [InlineData(3, 1500)]
    public void Is_the_amount_per_child_times_the_children(int children, decimal expected)
    {
        OntarioDependantChildReduction().For(children).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_negative_number_of_children()
    {
        Should.Throw<DomainException>(() => OntarioDependantChildReduction().For(-1)).Message.ShouldContain("negative");
    }
}
