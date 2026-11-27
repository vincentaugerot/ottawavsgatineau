using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class PriceIndexTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Year.ShouldBe(ValidYear);
        value.Index.ShouldBe(ValidIndex);
        value.ShouldBe(Valid());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10000)]
    public void Refuses_a_year_outside_the_calendar(int year)
    {
        Should.Throw<DomainException>(() => Create(year, ValidIndex));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Refuses_an_index_that_is_not_positive(decimal index)
    {
        Should.Throw<DomainException>(() => Create(ValidYear, index));
    }

    // A valid PriceIndex, built anew at each call from the valid value of each field below.
    private static PriceIndex Valid() => Create(ValidYear, ValidIndex);

    private static PriceIndex Create(int year, decimal index) =>
        new(year, index);

    private static int ValidYear => 2023;
    private static decimal ValidIndex => 157.1m;
}
