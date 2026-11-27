using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class LineConfidenceTests
{
    private static readonly DateOnly Today = SourcesSamples.Today;

    private static CitedValue Value(
        SourceAuthority authority = SourceAuthority.A,
        VerificationStatus status = VerificationStatus.CounterChecked,
        int recordedDaysAgo = 30,
        string sourceId = "cra-taux-federaux") =>
        SourcesSamples.CitedValue(citation: SourcesSamples.Citation(
            authority, status: status, recordedOn: Today.AddDays(-recordedDaysAgo), sourceId: sourceId));

    [Fact]
    public void Takes_to_confirm_and_the_oldest_day_from_a_line_that_mixes_official_and_to_confirm()
    {
        var official = Value(status: VerificationStatus.CounterChecked, recordedDaysAgo: 10, sourceId: "cra-taux-federaux");
        var toConfirm = Value(status: VerificationStatus.Captured, recordedDaysAgo: 40, sourceId: "cra-indexation-2026");
        official.ConfidenceOn(Today).ShouldBe(ConfidenceLevel.Official);
        toConfirm.ConfidenceOn(Today).ShouldBe(ConfidenceLevel.ToConfirm);

        var line = new LineConfidence([official, toConfirm], Today);

        line.Level.ShouldBe(ConfidenceLevel.ToConfirm);
        line.OldestRecordedOn.ShouldBe(Today.AddDays(-40));
        line.Sources.Select(source => source.Id).ShouldBe(["cra-indexation-2026", "cra-taux-federaux"]);
    }

    [Fact]
    public void Takes_the_level_of_its_only_value()
    {
        var line = new LineConfidence([Value(SourceAuthority.C)], Today);

        line.Level.ShouldBe(ConfidenceLevel.Estimate);
        line.OldestRecordedOn.ShouldBe(Today.AddDays(-30));
        line.Sources.ShouldBe([SourcesSamples.Source(SourceAuthority.C)]);
    }

    [Fact]
    public void Is_official_when_every_value_is_official()
    {
        new LineConfidence([Value(SourceAuthority.A), Value(SourceAuthority.B, sourceId: "statcan-loyers")], Today)
            .Level.ShouldBe(ConfidenceLevel.Official);
    }

    [Fact]
    public void Takes_estimate_from_a_line_that_mixes_official_and_estimate()
    {
        new LineConfidence([Value(SourceAuthority.A), Value(SourceAuthority.C, sourceId: "rentals-ca")], Today)
            .Level.ShouldBe(ConfidenceLevel.Estimate);
    }

    [Fact]
    public void Takes_to_confirm_from_a_line_that_mixes_estimate_and_to_confirm()
    {
        new LineConfidence([Value(SourceAuthority.C, sourceId: "rentals-ca"), Value(status: VerificationStatus.Disputed)], Today)
            .Level.ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Fact]
    public void Lists_each_source_once_ordered_by_id()
    {
        var line = new LineConfidence(
            [Value(sourceId: "revenu-quebec-tp1015"), Value(sourceId: "cra-t4127"), Value(sourceId: "revenu-quebec-tp1015")],
            Today);

        line.Sources.Select(source => source.Id).ShouldBe(["cra-t4127", "revenu-quebec-tp1015"]);
    }

    [Fact]
    public void Lists_each_citation_its_values_read_once_ordered_by_source_then_by_day()
    {
        var older = Value(sourceId: "cra-t4127", recordedDaysAgo: 40);
        var newer = Value(sourceId: "cra-t4127", recordedDaysAgo: 10);
        var other = Value(sourceId: "revenu-quebec-tp1015");

        var line = new LineConfidence([other, newer, older, newer], Today);

        line.Citations.ShouldBe([older.Citation, newer.Citation, other.Citation]);
        line.CitationsOf(other.Citation.Source).ShouldBe([other.Citation]);
        line.CitationsOf(newer.Citation.Source).ShouldBe([older.Citation, newer.Citation]);
        Should.Throw<DomainException>(() => line.CitationsOf(null!));
    }

    [Fact]
    public void Judges_its_values_on_the_day_given()
    {
        var expiring = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(validUntil: Today));

        new LineConfidence([expiring], Today).Level.ShouldBe(ConfidenceLevel.Official);
        new LineConfidence([expiring], Today.AddDays(1)).Level.ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Fact]
    public void Equals_another_built_from_the_same_values()
    {
        var first = new LineConfidence([Value(sourceId: "cra-t4127"), Value()], Today);
        var second = new LineConfidence([Value(), Value(sourceId: "cra-t4127")], Today);

        first.ShouldBe(second);
        first.GetHashCode().ShouldBe(second.GetHashCode());
        first.ShouldNotBe(new LineConfidence([Value()], Today));
        new LineConfidence([Value()], Today).ShouldNotBe(new LineConfidence([Value(recordedDaysAgo: 30), Value(recordedDaysAgo: 31)], Today));
    }

    [Fact]
    public void Refuses_missing_values()
    {
        Should.Throw<DomainException>(() => new LineConfidence(null!, Today));
    }

    [Fact]
    public void Refuses_a_line_without_any_value()
    {
        Should.Throw<DomainException>(() => new LineConfidence([], Today));
    }

    [Fact]
    public void Refuses_a_missing_value_among_its_values()
    {
        Should.Throw<DomainException>(() => new LineConfidence([Value(), null!], Today));
    }

    [Fact]
    public void Refuses_two_different_sources_that_share_an_id()
    {
        Should.Throw<DomainException>(() => new LineConfidence(
            [Value(SourceAuthority.A, sourceId: "cra-t4127"), Value(SourceAuthority.C, sourceId: "cra-t4127")], Today));
    }
}
