using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class BasicPersonalAmountTests
{
    [Fact]
    public void Holds_its_amounts_and_its_thresholds_and_equals_another_with_the_same()
    {
        var amount = BasicPersonalAmount();

        amount.Maximum.ShouldBe(Dollars(15000m));
        amount.Minimum.ShouldBe(Dollars(13000m));
        amount.ReductionStartsAbove.ShouldBe(Dollars(150000m));
        amount.ReductionEndsAt.ShouldBe(Dollars(250000m));
        amount.ShouldBe(BasicPersonalAmount());
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new BasicPersonalAmount(null!, Dollars(13000m), Dollars(150000m), Dollars(250000m)));
        Should.Throw<DomainException>(() => new BasicPersonalAmount(Dollars(15000m), Dollars(13000m), Dollars(150000m), null!));
    }

    [Fact]
    public void Refuses_a_negative_minimum_or_a_minimum_above_the_maximum()
    {
        Should.Throw<DomainException>(() => new BasicPersonalAmount(Dollars(15000m), Dollars(-1m), Dollars(150000m), Dollars(250000m)))
            .Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new BasicPersonalAmount(Dollars(15000m), Dollars(15000.01m), Dollars(150000m), Dollars(250000m)))
            .Message.ShouldContain("above its maximum");
    }

    [Fact]
    public void Refuses_a_negative_start_of_the_reduction()
    {
        Should.Throw<DomainException>(() => new BasicPersonalAmount(Dollars(15000m), Dollars(13000m), Dollars(-1m), Dollars(250000m)))
            .Message.ShouldContain("negative");
    }

    [Theory]
    [InlineData(150000)]
    [InlineData(100000)]
    public void Refuses_an_end_of_the_reduction_that_is_not_above_its_start(decimal endsAt)
    {
        Should.Throw<DomainException>(() => new BasicPersonalAmount(Dollars(15000m), Dollars(13000m), Dollars(150000m), Dollars(endsAt)))
            .Message.ShouldContain("is not above the one where it starts");
    }

    [Theory]
    [InlineData(0, 15000, false)]
    [InlineData(150000, 15000, false)]
    [InlineData(150000.01, 15000, true)]
    [InlineData(200000, 14000, true)]
    [InlineData(225000, 13500, true)]
    [InlineData(250000, 13000, true)]
    [InlineData(400000, 13000, true)]
    public void Is_the_maximum_then_a_straight_line_down_to_the_minimum(decimal netIncome, decimal expected, bool reduced)
    {
        // 150 000,01 $: 15 000 $ less 0,01 / 100 000 of 2 000 $ = 14 999,9998 $, rounded to 15 000,00 $, yet reduced.
        BasicPersonalAmount().For(Dollars(netIncome)).ShouldBe(Dollars(expected));
        BasicPersonalAmount().IsReducedFor(Dollars(netIncome)).ShouldBe(reduced);
    }

    [Fact]
    public void Never_rounds_the_division_and_rounds_the_amount_to_the_cent_its_half_up()
    {
        var amount = new BasicPersonalAmount(Dollars(16452m), Dollars(14829m), Dollars(181440m), Dollars(258482m));

        // (67 433 ÷ 77 042) × 1 623 = 1 420,572662...; 16 452 − 1 420,572662... = 15 031,427338..., rounded to 15 031,43 $. Rounding
        // the division first (0,88 × 1 623 = 1 428,24) would give 15 023,76 $.
        amount.For(Dollars(248873m)).ShouldBe(Dollars(15031.43m));
    }

    [Fact]
    public void Refuses_a_missing_net_income()
    {
        Should.Throw<DomainException>(() => BasicPersonalAmount().For(null!));
    }
}
