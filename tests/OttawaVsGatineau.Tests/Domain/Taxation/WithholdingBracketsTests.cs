using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class WithholdingBracketsTests
{
    [Fact]
    public void Holds_the_brackets_of_the_income_tax_and_one_constant_per_bracket()
    {
        var brackets = BracketsWithConstants();

        brackets.Brackets.ShouldBe(Brackets());
        brackets.Constants.ShouldBe([Money.Zero, Dollars(5000m), Dollars(15000m)]);
        brackets.ShouldBe(BracketsWithConstants());
        brackets.ShouldNotBe(new WithholdingBrackets(Brackets(), [Money.Zero, Dollars(5000m), Dollars(15001m)]));
    }

    [Fact]
    public void Refuses_missing_brackets_or_constants_and_a_constant_missing()
    {
        Should.Throw<DomainException>(() => new WithholdingBrackets(null!, [Money.Zero])).Message.ShouldContain("brackets of the income tax");
        Should.Throw<DomainException>(() => new WithholdingBrackets(Brackets(), null!)).Message.ShouldContain("constants");
        Should.Throw<DomainException>(() => new WithholdingBrackets(Brackets(), [Money.Zero, null!, Dollars(15000m)])).Message.ShouldContain("missing");
    }

    [Fact]
    public void Refuses_a_number_of_constants_other_than_that_of_the_brackets()
    {
        Should.Throw<DomainException>(() => new WithholdingBrackets(Brackets(), [Money.Zero, Dollars(5000m)])).Message.ShouldContain("2 constants for 3 brackets");
    }

    [Fact]
    public void Refuses_a_negative_constant_and_a_constant_below_that_of_the_bracket_below()
    {
        Should.Throw<DomainException>(() => new WithholdingBrackets(Brackets(), [Dollars(-1m), Dollars(5000m), Dollars(15000m)])).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new WithholdingBrackets(Brackets(), [Money.Zero, Dollars(5000m), Dollars(4999m)])).Message.ShouldContain("below");
    }

    // 10 % up to 50 000 $, 20 % less 5 000 $ up to 100 000 $, 30 % less 15 000 $ above: an income equal to a ceiling is in that bracket.
    [Theory]
    [InlineData(0, 0)]
    [InlineData(40000.05, 4000.01)]
    [InlineData(50000, 5000)]
    [InlineData(80000, 11000)]
    [InlineData(100000, 15000)]
    [InlineData(120000, 21000)]
    public void Taxes_an_annual_income_at_the_rate_of_its_bracket_less_its_constant(decimal income, decimal tax)
    {
        BracketsWithConstants().TaxOn(Dollars(income)).ShouldBe(Dollars(tax));
    }

    [Fact]
    public void Never_taxes_below_zero_when_a_constant_is_above_the_tax_of_its_bracket()
    {
        new WithholdingBrackets(Brackets(), [Dollars(100m), Dollars(5000m), Dollars(15000m)]).TaxOn(Dollars(500m)).ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_a_missing_or_negative_annual_income()
    {
        Should.Throw<DomainException>(() => BracketsWithConstants().TaxOn(null!));
        Should.Throw<DomainException>(() => BracketsWithConstants().TaxOn(Dollars(-1m))).Message.ShouldContain("negative");
    }
}
