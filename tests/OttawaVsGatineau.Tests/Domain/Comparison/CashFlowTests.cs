using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Comparison.ComparisonSamples;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CashFlowTests
{
    private static readonly DateOnly[] DueDates = [new(2026, 3, 15), new(2026, 6, 15), new(2026, 9, 15), new(2026, 12, 15)];

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Adult.ShouldBe(1);
        value.Residence.ShouldBe(Province.Quebec);
        value.Trace.ShouldBe(ValidTrace);
        value.Confidence.ShouldBe(Confidence());
        value.Sources.ShouldBe(Confidence().Sources);
        value.InstalmentDueDates.ShouldBe(DueDates);
        value.BalanceDueDate.ShouldBe(new DateOnly(2027, 4, 30));
        value.Notes.ShouldBe([Assumption.EqualPays(10), Assumption.FirstYear]);
        value.ShouldBe(Valid());
        value.GetHashCode().ShouldBe(Valid().GetHashCode());
        value.ShouldNotBe(Create(notes: [Assumption.FirstYear]));
        value.ShouldNotBe(Create(dueDates: []));
    }

    [Fact]
    public void Names_the_adult_of_a_couple_whose_cash_flow_it_is()
    {
        var second = new CashFlow(Province.Quebec, ValidTrace, Confidence(), DueDates, null, [], 2);

        second.Adult.ShouldBe(2);
        second.ShouldNotBe(new CashFlow(Province.Quebec, ValidTrace, Confidence(), DueDates, null, [], 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Refuses_an_adult_other_than_1_or_2(int adult)
    {
        Should.Throw<DomainException>(() => new CashFlow(Province.Quebec, ValidTrace, Confidence(), DueDates, null, [], adult))
            .Message.ShouldContain("neither 1 nor 2");
    }

    [Fact]
    public void May_have_no_instalment_no_balance_due_and_no_note()
    {
        var value = Create(dueDates: [], withoutBalance: true, notes: []);

        value.InstalmentDueDates.ShouldBeEmpty();
        value.BalanceDueDate.ShouldBeNull();
        value.Notes.ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_a_province_it_does_not_define_and_a_missing_or_empty_trace_or_confidence()
    {
        Should.Throw<DomainException>(() => Create(residence: (Province)7)).Message.ShouldContain("not a province");
        Should.Throw<DomainException>(() => new CashFlow(Province.Quebec, null!, Confidence(), DueDates, null, [])).Message.ShouldContain("trace");
        Should.Throw<DomainException>(() => new CashFlow(Province.Quebec, new ComputationTrace([]), Confidence(), DueDates, null, [])).Message.ShouldContain("one step at least");
        Should.Throw<DomainException>(() => new CashFlow(Province.Quebec, ValidTrace, null!, DueDates, null, [])).Message.ShouldContain("confidence");
    }

    [Fact]
    public void Refuses_due_dates_missing_or_out_of_order()
    {
        Should.Throw<DomainException>(() => new CashFlow(Province.Quebec, ValidTrace, Confidence(), null!, null, [])).Message.ShouldContain("due dates");
        Should.Throw<DomainException>(() => Create(dueDates: [new DateOnly(2026, 6, 15), new DateOnly(2026, 3, 15)])).Message.ShouldContain("not after the one before");
        Should.Throw<DomainException>(() => Create(dueDates: [new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 15)])).Message.ShouldContain("not after the one before");
    }

    [Fact]
    public void Refuses_notes_missing_a_missing_note_and_a_note_twice()
    {
        Should.Throw<DomainException>(() => new CashFlow(Province.Quebec, ValidTrace, Confidence(), DueDates, null, null!)).Message.ShouldContain("notes");
        Should.Throw<DomainException>(() => Create(notes: [null!])).Message.ShouldContain("missing");
        Should.Throw<DomainException>(() => Create(notes: [Assumption.FirstYear, Assumption.FirstYear])).Message.ShouldContain("cash-flow.first-year appears twice");
    }

    private static readonly ComputationTrace ValidTrace = new([TaxationSamples.Step("settlement.quebec.balance", 230m)]);

    // A valid CashFlow, built anew at each call, each value replaced by the one given.
    private static CashFlow Valid() => Create();

    private static CashFlow Create(
        Province residence = Province.Quebec,
        DateOnly[]? dueDates = null,
        bool withoutBalance = false,
        Assumption[]? notes = null) =>
        new(residence, ValidTrace, Confidence(), dueDates ?? DueDates, withoutBalance ? null : new DateOnly(2027, 4, 30), notes ?? [Assumption.EqualPays(10), Assumption.FirstYear]);
}
