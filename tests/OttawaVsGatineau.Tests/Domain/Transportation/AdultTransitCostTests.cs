using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class AdultTransitCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Passes.ShouldBe(ValidPasses);
        value.Fares.ShouldBe(ValidFares);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidFares));
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidFares));
        Should.Throw<DomainException>(() => Create(ValidPasses, null!));
        Should.Throw<DomainException>(() => Create(ValidPasses, new Money(-1m)));
    }

    // The commuter of Ottawa at three days at the office: 1 263.60 $ of fares, less than 1 662.00 $ of passes; at five days, the passes.
    [Theory]
    [InlineData(1662, 1263.6, 1263.6)]
    [InlineData(1662, 2106, 1662)]
    [InlineData(1662, 0, 0)]
    public void Pays_the_cheaper_of_the_passes_and_the_fares(decimal passes, decimal fares, decimal total)
    {
        Create(new Money(passes), new Money(fares)).Total.ShouldBe(new Money(total));
    }

    [Fact]
    public void Traces_the_lines_of_the_cases_in_their_order()
    {
        Valid().Trace.Steps.Select(step => (step.LineId, step.Amount.Amount)).ShouldBe(
            [("transit.passes", 1662m), ("transit.fares", 1263.6m), ("transit.total", 1263.6m)]);
    }

    // A valid AdultTransitCost, built anew at each call from the valid value of each field below.
    private static AdultTransitCost Valid() => Create(ValidPasses, ValidFares);

    private static AdultTransitCost Create(Money passes, Money fares) =>
        new(passes, fares);

    private static Money ValidPasses => new(1662m);
    private static Money ValidFares => new(1263.6m);
}
