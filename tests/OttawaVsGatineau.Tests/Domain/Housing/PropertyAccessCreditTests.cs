using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class PropertyAccessCreditTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.FullRefundUpTo.ShouldBe(ValidFullRefundUpTo);
        value.PartialRefundAmount.ShouldBe(ValidPartialRefundAmount);
        value.PartialRefundRate.ShouldBe(ValidPartialRefundRate);
        value.ReductionThreshold.ShouldBe(ValidReductionThreshold);
        value.ReductionRate.ShouldBe(ValidReductionRate);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refunds_the_duties_up_to_a_first_amount_a_share_of_the_next_ones_less_a_rate_of_the_base_above_the_threshold()
    {
        Valid().For(new Money(13_000m), new Money(500_000m)).ShouldBe(new Money(5_875m));
        Valid().For(new Money(5_610.50m), new Money(500_000m)).ShouldBe(new Money(5_152.63m));
        Valid().For(new Money(3_000m), new Money(200_000m)).ShouldBe(new Money(3_000m));
        Valid().For(new Money(13_000m), new Money(1_000_000m)).ShouldBe(new Money(5_875m - 5_875m));
        Valid().For(new Money(20_000m), new Money(1_100_000m)).ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_negative_amounts_and_missing_rates()
    {
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidPartialRefundAmount, ValidPartialRefundRate, ValidReductionThreshold, ValidReductionRate));
        Should.Throw<DomainException>(() => Create(ValidFullRefundUpTo, ValidPartialRefundAmount, null!, ValidReductionThreshold, ValidReductionRate));
        Should.Throw<DomainException>(() => Create(ValidFullRefundUpTo, ValidPartialRefundAmount, ValidPartialRefundRate, ValidReductionThreshold, null!));
        Should.Throw<DomainException>(() => Valid().For(new Money(-1m), Money.Zero));
    }

    // A valid PropertyAccessCredit, built anew at each call from the valid value of each field below.
    private static PropertyAccessCredit Valid() => Create(ValidFullRefundUpTo, ValidPartialRefundAmount, ValidPartialRefundRate, ValidReductionThreshold, ValidReductionRate);

    private static PropertyAccessCredit Create(Money fullRefundUpTo, Money partialRefundAmount, Rate partialRefundRate, Money reductionThreshold, Rate reductionRate) =>
        new(fullRefundUpTo, partialRefundAmount, partialRefundRate, reductionThreshold, reductionRate);

    private static Money ValidFullRefundUpTo => new(5_000m);
    private static Money ValidPartialRefundAmount => new(3_500m);
    private static Rate ValidPartialRefundRate => new(0.25m);
    private static Money ValidReductionThreshold => new(750_000m);
    private static Rate ValidReductionRate => new(0.0235m);
}
