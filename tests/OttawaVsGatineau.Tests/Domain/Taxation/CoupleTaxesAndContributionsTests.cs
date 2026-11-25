using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class CoupleTaxesAndContributionsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.First.ShouldBe(AdultTrace(5000m, 10000m));
        value.Second.ShouldBe(AdultTrace(700m, 0m));
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Sums_each_total_of_both_adults()
    {
        var couple = Valid();

        couple.Contributions.ShouldBe(Dollars(5700m));
        couple.IncomeTax.ShouldBe(Dollars(10000m));
        couple.Total.ShouldBe(Dollars(15700m));
    }

    [Fact]
    public void Traces_the_lines_of_each_adult_under_its_prefix_then_the_totals_of_the_couple()
    {
        var trace = Valid().Trace;

        trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            "adult-1.federal.net-tax", "adult-1.total.contributions", "adult-1.total.income-tax", "adult-1.total.taxes-and-contributions",
            "adult-2.federal.net-tax", "adult-2.total.contributions", "adult-2.total.income-tax", "adult-2.total.taxes-and-contributions",
            "total.contributions", "total.income-tax", "total.taxes-and-contributions",
        ]);
        trace.Step("adult-2.total.contributions").ShouldBe(new ComputationStep("adult-2.total.contributions", "Libellé de total.contributions", "t1", "ligne 1", Dollars(700m)));
        trace.Step("total.taxes-and-contributions").Amount.ShouldBe(Dollars(15700m));
        trace.Step("total.income-tax").Form.ShouldBeNull();
        trace.Step("total.income-tax").Label.ShouldBe("Impôts sur le revenu");
    }

    [Fact]
    public void Refuses_a_missing_trace()
    {
        Should.Throw<DomainException>(() => new CoupleTaxesAndContributions(null!, AdultTrace(700m, 0m))).Message.ShouldContain("adult 1");
        Should.Throw<DomainException>(() => new CoupleTaxesAndContributions(AdultTrace(5000m, 10000m), null!)).Message.ShouldContain("adult 2");
    }

    [Fact]
    public void Refuses_the_trace_of_an_adult_without_its_totals()
    {
        var withoutTotal = new ComputationTrace([Step("federal.net-tax", 10000m), Step("total.contributions", 700m), Step("total.income-tax", 0m)]);

        Should.Throw<DomainException>(() => new CoupleTaxesAndContributions(AdultTrace(5000m, 10000m), withoutTotal))
            .Message.ShouldContain("total.taxes-and-contributions");
    }

    [Fact]
    public void Refuses_the_trace_of_an_adult_already_under_the_prefix_of_an_adult()
    {
        Should.Throw<DomainException>(() => new CoupleTaxesAndContributions(AdultTrace(5000m, 10000m).OfAdult(1), AdultTrace(700m, 0m)))
            .Message.ShouldContain("adult-1.federal.net-tax");
    }

    private static CoupleTaxesAndContributions Valid() => new(AdultTrace(5000m, 10000m), AdultTrace(700m, 0m));

    // The trace of an adult: its net federal tax, then its totals.
    private static ComputationTrace AdultTrace(decimal contributions, decimal incomeTax) => new(
    [
        Step("federal.net-tax", incomeTax),
        Step("total.contributions", contributions),
        Step("total.income-tax", incomeTax),
        Step("total.taxes-and-contributions", contributions + incomeTax),
    ]);
}
