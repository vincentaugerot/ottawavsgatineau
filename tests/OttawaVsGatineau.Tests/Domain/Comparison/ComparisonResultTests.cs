using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Comparison.ComparisonSamples;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class ComparisonResultTests
{
    [Fact]
    public void Holds_its_household_its_lines_and_its_edition_and_equals_another_built_with_the_same()
    {
        var result = new ComparisonResult(Household(), [Line()], [], Edition);

        result.Household.ShouldBe(Household());
        result.GrossIncome.ShouldBe(new Money(85000m));
        result.Lines.ShouldBe([Line()]);
        result.Edition.ShouldBe(Edition);
        result.ShouldBe(new ComparisonResult(Household(), [Line()], [], Edition));
        result.ShouldNotBe(new ComparisonResult(Household(), [Line(20000m, 25000.01m)], [], Edition));
        result.ShouldNotBe(new ComparisonResult(Household(85000.01m), [Line()], [], Edition));
    }

    [Fact]
    public void What_is_left_on_each_side_is_the_gross_income_less_every_line_and_its_gap_is_Gatineau_less_Ottawa()
    {
        var result = new ComparisonResult(Household(85000m), [Line(20000m, 25000m), Line(1000.50m, 300.25m, "rent")], [], Edition);

        result.OttawaRemaining.ShouldBe(new Money(63999.50m));
        result.GatineauRemaining.ShouldBe(new Money(59699.75m));
        result.RemainingGap.ShouldBe(new Money(-4299.75m));
    }

    [Fact]
    public void What_is_left_per_month_is_the_year_divided_by_twelve_rounded_to_the_cent_its_half_up()
    {
        // 12,06 $ a year is 1,005 $ a month, rounded up to 1,01 $; 12,18 $ is 1,015 $, rounded up to 1,02 $.
        var result = new ComparisonResult(Household(12.06m), [Line(0m, -0.12m)], [], Edition);

        result.OttawaMonthlyRemaining.ShouldBe(new Money(1.01m));
        result.GatineauMonthlyRemaining.ShouldBe(new Money(1.02m));
        result.MonthlyRemainingGap.ShouldBe(new Money(0.01m));
    }

    [Fact]
    public void Refuses_a_result_without_its_household_its_lines_or_its_edition()
    {
        Should.Throw<DomainException>(() => new ComparisonResult(null!, [Line()], [], Edition));
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), null!, [], Edition));
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [], [], Edition));
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line(), null!], [], Edition));
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line()], [], null!));
    }

    [Fact]
    public void Holds_the_assumptions_it_makes_in_their_order_and_equals_only_a_result_with_the_same()
    {
        var other = new Assumption("household.other", "Une autre hypothèse.");
        var result = new ComparisonResult(Household(), [Line()], [Assumption.EmployerOnEachSide, other], Edition);

        result.Assumptions.ShouldBe([Assumption.EmployerOnEachSide, other]);
        result.ShouldBe(new ComparisonResult(Household(), [Line()], [Assumption.EmployerOnEachSide, other], Edition));
        result.ShouldNotBe(new ComparisonResult(Household(), [Line()], [Assumption.EmployerOnEachSide], Edition));
        new ComparisonResult(Household(), [Line()], [], Edition).Assumptions.ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_missing_assumptions_a_missing_assumption_and_the_same_assumption_twice()
    {
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line()], null!, Edition));
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line()], [null!], Edition));
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line()], [Assumption.EmployerOnEachSide, Assumption.EmployerOnEachSide], Edition))
            .Message.ShouldContain("workplace.employer-on-each-side appears twice");
    }

    [Fact]
    public void Refuses_the_same_line_twice()
    {
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line(), Line(1m, 2m)], [], Edition))
            .Message.ShouldContain("taxes-and-contributions appears twice");
    }

    [Fact]
    public void Refuses_an_edition_without_the_year_of_the_household()
    {
        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line()], [], new ReferenceEdition([2027], new string('a', 64))));
    }

    [Fact]
    public void Holds_the_cash_flow_apart_from_the_lines_without_changing_what_is_left()
    {
        var household = new Household(2026, new Money(85000m), Workplace.Ottawa);
        var cashFlow = new CashFlow(Province.Quebec, Trace(230m), Confidence(), [], null, [Assumption.FirstYear]);

        var result = new ComparisonResult(household, [Line()], [], Edition, cashFlow);

        result.CashFlow.ShouldBe(cashFlow);
        result.GatineauRemaining.ShouldBe(new ComparisonResult(household, [Line()], [], Edition).GatineauRemaining);
        result.ShouldNotBe(new ComparisonResult(household, [Line()], [], Edition));
        new ComparisonResult(household, [Line()], [], Edition).CashFlow.ShouldBeNull();
    }

    [Fact]
    public void Refuses_a_cash_flow_for_a_household_without_a_workplace()
    {
        var cashFlow = new CashFlow(Province.Quebec, Trace(230m), Confidence(), [], null, []);

        Should.Throw<DomainException>(() => new ComparisonResult(Household(), [Line()], [Assumption.EmployerOnEachSide], Edition, cashFlow))
            .Message.ShouldContain("without a workplace has no cash flow");
    }
}
