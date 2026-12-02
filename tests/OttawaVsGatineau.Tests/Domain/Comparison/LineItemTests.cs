using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;
using static OttawaVsGatineau.Tests.Domain.Comparison.ComparisonSamples;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class LineItemTests
{
    [Fact]
    public void Holds_its_amounts_its_confidence_and_its_traces_and_equals_another_built_with_the_same()
    {
        var line = Line(20000m, 25000m);

        line.Id.ShouldBe("taxes-and-contributions");
        line.Label.ShouldBe("Impôts et cotisations");
        line.Direction.ShouldBe(LineDirection.Paid);
        line.Ottawa.ShouldBe(new Money(20000m));
        line.Gatineau.ShouldBe(new Money(25000m));
        line.Confidence.ShouldBe(Confidence());
        line.OttawaTrace.ShouldBe(Trace(20000m));
        line.GatineauTrace.ShouldBe(Trace(25000m));
        line.ShouldBe(Line(20000m, 25000m));
        line.ShouldNotBe(Line(20000m, 25000.01m));
        line.ShouldNotBe(Line(20000m, 25000m, direction: LineDirection.Received));
    }

    [Fact]
    public void Takes_a_line_paid_off_what_is_left_and_adds_a_line_received_to_it_with_the_same_gap()
    {
        var paid = Line(20000m, 25000m);
        var received = Line(3000m, 2000m, LineItem.Benefits, LineDirection.Received);

        (paid.OttawaEffect, paid.GatineauEffect).ShouldBe((new Money(-20000m), new Money(-25000m)));
        (received.OttawaEffect, received.GatineauEffect).ShouldBe((new Money(3000m), new Money(2000m)));
        received.Gap.ShouldBe(new Money(-1000m));
    }

    [Fact]
    public void Its_effect_is_what_it_leaves_in_Gatineau_less_what_it_leaves_in_Ottawa_whatever_its_direction()
    {
        var paid = Line(20000m, 25000m);
        var received = Line(3000m, 2000m, LineItem.Benefits, LineDirection.Received);

        paid.Effect.ShouldBe(new Money(-5000m));
        paid.Effect.ShouldBe(paid.GatineauEffect - paid.OttawaEffect);
        received.Effect.ShouldBe(new Money(-1000m));
        received.Effect.ShouldBe(received.Gap);
        Line(1234.56m, 1234.56m).Effect.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_a_direction_that_it_does_not_define_and_a_line_received_of_a_negative_amount()
    {
        Should.Throw<DomainException>(() => Line(direction: (LineDirection)0)).Message.ShouldContain("neither paid nor received");
        Should.Throw<DomainException>(() => Line(direction: (LineDirection)3)).Message.ShouldContain("neither paid nor received");
        Should.Throw<DomainException>(() => Line(-1m, 0m, LineItem.Benefits, LineDirection.Received)).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => Line(0m, -1m, LineItem.Benefits, LineDirection.Received)).Message.ShouldContain("never negative");
        Line(-1m, 0m).Ottawa.ShouldBe(new Money(-1m));
    }

    [Theory]
    [InlineData(20000, 25000, 5000)]
    [InlineData(25000, 20000, -5000)]
    [InlineData(1234.56, 1234.56, 0)]
    public void Its_gap_is_the_amount_in_Gatineau_less_the_amount_in_Ottawa(decimal ottawa, decimal gatineau, decimal gap)
    {
        Line(ottawa, gatineau).Gap.ShouldBe(new Money(gap));
    }

    [Fact]
    public void Its_sources_are_those_of_its_confidence()
    {
        var confidence = new LineConfidence(
            [
                SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-tp-1")),
                SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-t4127")),
            ],
            SourcesSamples.Today);

        var line = new LineItem("taxes-and-contributions", "Impôts et cotisations", LineDirection.Paid, new Money(1m), new Money(2m), confidence, Trace(1m), Trace(2m));

        line.Sources.Select(source => source.Id).ShouldBe(["cra-t4127", "rq-tp-1"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Taxes")]
    [InlineData("taxes--contributions")]
    [InlineData("taxes.contributions")]
    public void Refuses_an_identifier_that_is_not_words_joined_by_single_hyphens(string? id)
    {
        Should.Throw<DomainException>(() => Line(id: id!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void Refuses_a_line_without_its_label(string? label)
    {
        Should.Throw<DomainException>(() =>
            new LineItem("taxes-and-contributions", label!, LineDirection.Paid, new Money(1m), new Money(2m), Confidence(), Trace(1m), Trace(2m)));
    }

    [Fact]
    public void Refuses_a_line_without_an_amount_its_confidence_or_a_trace()
    {
        Should.Throw<DomainException>(() => new LineItem("a", "A", LineDirection.Paid, null!, new Money(2m), Confidence(), Trace(1m), Trace(2m)));
        Should.Throw<DomainException>(() => new LineItem("a", "A", LineDirection.Paid, new Money(1m), null!, Confidence(), Trace(1m), Trace(2m)));
        Should.Throw<DomainException>(() => new LineItem("a", "A", LineDirection.Paid, new Money(1m), new Money(2m), null!, Trace(1m), Trace(2m)));
        Should.Throw<DomainException>(() => new LineItem("a", "A", LineDirection.Paid, new Money(1m), new Money(2m), Confidence(), null!, Trace(2m)));
        Should.Throw<DomainException>(() => new LineItem("a", "A", LineDirection.Paid, new Money(1m), new Money(2m), Confidence(), Trace(1m), null!));
    }
}
