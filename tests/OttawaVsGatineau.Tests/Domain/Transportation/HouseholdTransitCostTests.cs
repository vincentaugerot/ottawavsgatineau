using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class HouseholdTransitCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Adults.ShouldBe(ValidAdults);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Adults()
    {
        Should.Throw<DomainException>(() => Create(null!));
    }

    [Fact]
    public void Refuses_no_adult_more_than_two_or_no_adult_who_goes_by_public_transit()
    {
        Should.Throw<DomainException>(() => Create([]));
        Should.Throw<DomainException>(() => Create([First, First, First]));
        Should.Throw<DomainException>(() => Create([null, null]));
    }

    [Fact]
    public void Traces_one_adult_without_prefix()
    {
        var cost = Create([First]);

        cost.Trace.ShouldBe(First.Trace);
        cost.Total.ShouldBe(new Money(1263.6m));
    }

    // A couple: each adult who goes by public transit under its prefix, then transit.total of the couple, the sum of theirs.
    [Fact]
    public void Traces_each_adult_of_a_couple_under_its_prefix_then_the_total_of_the_couple()
    {
        Valid().Trace.Steps.Select(step => (step.LineId, step.Amount.Amount)).ShouldBe(
        [
            ("adult-1.transit.passes", 1662m), ("adult-1.transit.fares", 1263.6m), ("adult-1.transit.total", 1263.6m),
            ("adult-2.transit.passes", 1398m), ("adult-2.transit.fares", 2080m), ("adult-2.transit.total", 1398m),
            ("transit.total", 2661.6m),
        ]);
        Create([null, First]).Trace.Steps.Select(step => step.LineId).ShouldBe(
            ["adult-2.transit.passes", "adult-2.transit.fares", "adult-2.transit.total", "transit.total"]);
    }

    private static readonly AdultTransitCost First = new(new Money(1662m), new Money(1263.6m));

    // A valid HouseholdTransitCost, built anew at each call from the valid value of each field below.
    private static HouseholdTransitCost Valid() => Create(ValidAdults);

    private static HouseholdTransitCost Create(IEnumerable<AdultTransitCost?> adults) =>
        new(adults);

    private static AdultTransitCost?[] ValidAdults => [First, new AdultTransitCost(new Money(1398m), new Money(2080m))];
}
