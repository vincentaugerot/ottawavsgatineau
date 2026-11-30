using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class GatineauTransferDutiesTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Brackets.ShouldBe(ValidBrackets);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Brackets()
    {
        Should.Throw<DomainException>(() => Create(null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Brackets()
    {
        Should.Throw<DomainException>(() => Create([default!]));
    }

    [Fact]
    public void Taxes_a_base_on_its_brackets()
    {
        Valid().DutiesOn(new Money(500_000m)).ShouldBe(new Money(13_000m));
        new GatineauTransferDuties(
            [
                new TransferTaxBracket(new Money(62_900m), new Rate(0.005m)), new TransferTaxBracket(new Money(315_000m), new Rate(0.01m)),
                new TransferTaxBracket(new Money(500_000m), new Rate(0.015m)), new TransferTaxBracket(null, new Rate(0.03m)),
            ]).DutiesOn(new Money(550_000m)).ShouldBe(new Money(7_110.50m));
    }

    [Fact]
    public void Refuses_brackets_out_of_their_order()
    {
        Should.Throw<DomainException>(() => Create([]));
        Should.Throw<DomainException>(() => Create([.. ValidBrackets.Reverse()]));
    }

    // A valid GatineauTransferDuties, built anew at each call from the valid value of each field below.
    private static GatineauTransferDuties Valid() => Create(ValidBrackets);

    private static GatineauTransferDuties Create(IEnumerable<TransferTaxBracket> brackets) =>
        new(brackets);

    private static TransferTaxBracket[] ValidBrackets => [.. HomeSamples.TransferDuties().Brackets];
}
