using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class TransferTaxBracketTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.UpTo.ShouldBe(ValidUpTo);
        value.Rate.ShouldBe(ValidRate);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Taxes_each_part_of_a_base_at_the_rate_of_its_bracket_rounded_once()
    {
        var brackets = HomeSamples.LandTransferTax().Brackets;

        TransferTaxBracket.DutiesOn(brackets, new Money(500_000m)).ShouldBe(new Money(9_000m));
        TransferTaxBracket.DutiesOn(brackets, new Money(50_000m)).ShouldBe(new Money(500m));
        TransferTaxBracket.DutiesOn(brackets, Money.Zero).ShouldBe(Money.Zero);
        Should.Throw<DomainException>(() => TransferTaxBracket.DutiesOn(brackets, new Money(-1m)));
    }

    [Fact]
    public void Refuses_a_ceiling_not_above_zero_a_missing_rate_and_brackets_out_of_their_order()
    {
        Should.Throw<DomainException>(() => Create(Money.Zero, ValidRate));
        Should.Throw<DomainException>(() => Create(ValidUpTo, null!));
        Should.Throw<DomainException>(() => TransferTaxBracket.CheckSchedule([], "duties")).Message.ShouldContain("at least one bracket");
        Should.Throw<DomainException>(() => TransferTaxBracket.CheckSchedule([Create(ValidUpTo, ValidRate)], "duties")).Message.ShouldContain("is the last one");
        Should.Throw<DomainException>(() => TransferTaxBracket.CheckSchedule([Create(ValidUpTo, ValidRate), Create(ValidUpTo, ValidRate), Create(null, ValidRate)], "duties"))
            .Message.ShouldContain("not above the one before");
    }

    // A valid TransferTaxBracket, built anew at each call from the valid value of each field below.
    private static TransferTaxBracket Valid() => Create(ValidUpTo, ValidRate);

    private static TransferTaxBracket Create(Money? upTo, Rate rate) =>
        new(upTo, rate);

    private static Money? ValidUpTo => new(100_000m);
    private static Rate ValidRate => new(0.01m);
}
