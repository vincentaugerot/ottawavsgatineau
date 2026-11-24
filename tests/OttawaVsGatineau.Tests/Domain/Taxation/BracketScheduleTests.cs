using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class BracketScheduleTests
{
    [Fact]
    public void Holds_its_brackets_in_order_and_equals_another_with_the_same()
    {
        var schedule = Brackets();

        schedule.Brackets.Select(bracket => bracket.Rate.Fraction).ShouldBe([0.10m, 0.20m, 0.30m]);
        schedule.ShouldBe(Brackets());
        schedule.GetHashCode().ShouldBe(Brackets().GetHashCode());
        schedule.ShouldNotBe(new BracketSchedule([new TaxBracket(null, new Rate(0.10m))]));
    }

    [Fact]
    public void Accepts_a_single_bracket_without_ceiling()
    {
        new BracketSchedule([new TaxBracket(null, new Rate(0.10m))]).TaxOn(Dollars(1000m)).ShouldBe(Dollars(100m));
    }

    [Fact]
    public void Refuses_missing_or_no_brackets()
    {
        Should.Throw<DomainException>(() => new BracketSchedule(null!));
        Should.Throw<DomainException>(() => new BracketSchedule([])).Message.ShouldContain("one bracket at least");
        Should.Throw<DomainException>(() => new BracketSchedule([null!, new TaxBracket(null, new Rate(0.1m))])).Message.ShouldContain("missing");
    }

    [Fact]
    public void Refuses_a_last_bracket_with_a_ceiling()
    {
        Should.Throw<DomainException>(() => new BracketSchedule([new TaxBracket(Dollars(50000m), new Rate(0.1m))]))
            .Message.ShouldContain("must have none");
    }

    [Fact]
    public void Refuses_a_bracket_without_ceiling_before_the_last()
    {
        Should.Throw<DomainException>(() => new BracketSchedule([new TaxBracket(null, new Rate(0.1m)), new TaxBracket(null, new Rate(0.2m))]))
            .Message.ShouldContain("only the last one");
    }

    [Theory]
    [InlineData(50000)]
    [InlineData(40000)]
    public void Refuses_ceilings_that_do_not_ascend(decimal secondCeiling)
    {
        Should.Throw<DomainException>(() => new BracketSchedule(
        [
            new TaxBracket(Dollars(50000m), new Rate(0.1m)),
            new TaxBracket(Dollars(secondCeiling), new Rate(0.2m)),
            new TaxBracket(null, new Rate(0.3m)),
        ])).Message.ShouldContain("is not above that of the bracket below");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(30000, 3000)]
    [InlineData(50000, 5000)]
    [InlineData(50000.01, 5000)]
    [InlineData(75000, 10000)]
    [InlineData(100000, 15000)]
    [InlineData(250000, 60000)]
    public void Taxes_each_part_of_the_income_at_the_rate_of_its_bracket(decimal income, decimal tax)
    {
        // 50 000,01 $: 5 000 $ for the first bracket, and 0,01 $ at 20 % = 0,002 $, rounded to 0,00 $.
        Brackets().TaxOn(Dollars(income)).ShouldBe(Dollars(tax));
    }

    [Fact]
    public void Rounds_the_exact_tax_of_the_brackets_below_once_then_the_part_of_the_bracket_as_the_column_of_a_form()
    {
        var schedule = new BracketSchedule(
        [
            new TaxBracket(Dollars(10m), new Rate(0.0505m)),
            new TaxBracket(Dollars(20m), new Rate(0.0915m)),
            new TaxBracket(null, new Rate(0.1116m)),
        ]);

        // The constant of the third column: 10 × 0,0505 + 10 × 0,0915 = 0,505 + 0,915 = 1,42 $, rounded once (each bracket rounded
        // first would give 0,51 $ + 0,92 $ = 1,43 $); then 10 $ at 0,1116 = 1,116, rounded to 1,12 $.
        schedule.TaxOn(Dollars(30m)).ShouldBe(Dollars(2.54m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income()
    {
        Should.Throw<DomainException>(() => Brackets().TaxOn(null!));
        Should.Throw<DomainException>(() => Brackets().TaxOn(Dollars(-0.01m))).Message.ShouldContain("negative");
    }
}
