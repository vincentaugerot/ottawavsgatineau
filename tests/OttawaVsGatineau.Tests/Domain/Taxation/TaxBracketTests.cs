using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class TaxBracketTests
{
    [Fact]
    public void Holds_its_ceiling_and_its_rate_and_equals_another_with_the_same()
    {
        var bracket = new TaxBracket(Dollars(58523m), new Rate(0.14m));

        bracket.UpTo.ShouldBe(Dollars(58523m));
        bracket.Rate.ShouldBe(new Rate(0.14m));
        bracket.HasCeiling.ShouldBeTrue();
        bracket.ShouldBe(new TaxBracket(Dollars(58523m), new Rate(0.14m)));
        bracket.ShouldNotBe(new TaxBracket(Dollars(58523m), new Rate(0.15m)));
    }

    [Fact]
    public void Has_no_ceiling_when_it_is_the_last_bracket()
    {
        var bracket = new TaxBracket(null, new Rate(0.33m));

        bracket.UpTo.ShouldBeNull();
        bracket.HasCeiling.ShouldBeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Refuses_a_ceiling_that_is_not_positive(decimal upTo)
    {
        Should.Throw<DomainException>(() => new TaxBracket(Dollars(upTo), new Rate(0.14m))).Message.ShouldContain("not positive");
    }

    [Fact]
    public void Refuses_a_missing_rate()
    {
        Should.Throw<DomainException>(() => new TaxBracket(Dollars(1m), null!)).Message.ShouldContain("rate");
    }
}
