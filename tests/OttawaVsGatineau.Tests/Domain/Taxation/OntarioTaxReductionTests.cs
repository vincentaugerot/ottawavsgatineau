using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioTaxReductionTests
{
    [Fact]
    public void Holds_its_basic_amount_and_its_multiplier_and_equals_another_with_the_same()
    {
        var reduction = TaxReduction();

        reduction.BasicAmount.ShouldBe(Dollars(300m));
        reduction.Multiplier.ShouldBe(2m);
        reduction.ShouldBe(TaxReduction());
        reduction.ShouldNotBe(new OntarioTaxReduction(Dollars(300m), 3m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_basic_amount_and_a_multiplier_that_is_not_positive()
    {
        Should.Throw<DomainException>(() => new OntarioTaxReduction(Dollars(-1m), 2m));
        Should.Throw<DomainException>(() => new OntarioTaxReduction(null!, 2m));
        Should.Throw<DomainException>(() => new OntarioTaxReduction(Dollars(300m), 0m));
        Should.Throw<DomainException>(() => new OntarioTaxReduction(Dollars(300m), -2m));
    }

    [Fact]
    public void Multiplies_its_basic_amount_rounded_to_the_cent()
    {
        TaxReduction().Amount.ShouldBe(Dollars(600m));
        new OntarioTaxReduction(Dollars(0.05m), 1.5m).Amount.ShouldBe(Dollars(0.08m));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(200, 200)]
    [InlineData(300, 300)]
    [InlineData(400, 200)]
    [InlineData(600, 0)]
    [InlineData(754.74, 0)]
    public void Reduces_the_tax_by_the_amount_less_the_tax_never_negative_nor_above_the_tax(decimal tax, decimal expected)
    {
        TaxReduction().For(Dollars(tax)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_negative_tax()
    {
        Should.Throw<DomainException>(() => TaxReduction().For(Dollars(-1m)));
    }

    // ON428, lines 75 to 78: the part for the dependent children added to the basic amount before the multiplier.
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 400, 200)]
    [InlineData(554, 1000, 708)]
    [InlineData(1108, 1000, 1000)]
    [InlineData(554, 1708, 0)]
    public void Adds_the_part_for_the_dependent_children_to_the_basic_amount(decimal children, decimal tax, decimal expected)
    {
        // (300 $ + part) × 2: 600 $ without children, 1 708 $ with 554 $, 2 816 $ with 1 108 $.
        TaxReduction().For(Dollars(tax), Dollars(children)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_negative_tax_or_part_for_the_children()
    {
        Should.Throw<DomainException>(() => TaxReduction().For(Dollars(-1m), Money.Zero));
        Should.Throw<DomainException>(() => TaxReduction().For(Money.Zero, Dollars(-1m)));
    }
}
