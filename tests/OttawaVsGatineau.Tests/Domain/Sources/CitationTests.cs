using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class CitationTests
{
    private static readonly DateOnly Today = SourcesSamples.Today;

    private static Citation Build(
        string quote = "15 %",
        string location = "Table of the federal rates, first row",
        string capture = "2026-11-24-cra-taux-federaux",
        DateOnly? validUntil = null) =>
        new(
            SourcesSamples.Source(),
            quote,
            location,
            capture,
            SourcesSamples.RecordedOn,
            SourcesSamples.Interpretation(),
            SourcesSamples.Verification(),
            validUntil);

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var citation = Build(validUntil: Today.AddDays(10));

        citation.Source.ShouldBe(SourcesSamples.Source());
        citation.Quote.ShouldBe("15 %");
        citation.Location.ShouldBe("Table of the federal rates, first row");
        citation.Capture.ShouldBe("2026-11-24-cra-taux-federaux");
        citation.RecordedOn.ShouldBe(SourcesSamples.RecordedOn);
        citation.Interpretation.ShouldBe(SourcesSamples.Interpretation());
        citation.Verification.ShouldBe(SourcesSamples.Verification());
        citation.ValidUntil.ShouldBe(Today.AddDays(10));
        citation.ShouldBe(Build(validUntil: Today.AddDays(10)));
        citation.ShouldNotBe(Build());
    }

    [Fact]
    public void Has_no_last_day_by_default_for_a_value_of_a_tax_year()
    {
        Build().ValidUntil.ShouldBeNull();
    }

    [Fact]
    public void Accepts_a_last_day_equal_to_the_day_it_was_recorded()
    {
        Build(validUntil: SourcesSamples.RecordedOn).ValidUntil.ShouldBe(SourcesSamples.RecordedOn);
    }

    [Fact]
    public void Refuses_a_missing_source()
    {
        Should.Throw<DomainException>(() => new Citation(
            null!, "15 %", "Table", "2026-11-24-cra-taux-federaux", SourcesSamples.RecordedOn, SourcesSamples.Interpretation(), SourcesSamples.Verification()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_an_empty_quote(string? quote)
    {
        Should.Throw<DomainException>(() => Build(quote: quote!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_an_empty_location(string? location)
    {
        Should.Throw<DomainException>(() => Build(location: location!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("cra-taux-federaux")]
    [InlineData("2026-11-24-cra")]
    [InlineData("2026-11-24-CRA-taux")]
    [InlineData("2026-11-24-cra_taux")]
    [InlineData("2026-13-01-cra-taux")]
    [InlineData("2026-02-30-cra-taux")]
    [InlineData("26-11-24-cra-taux")]
    public void Refuses_a_capture_id_other_than_a_date_a_publisher_and_a_subject(string? capture)
    {
        Should.Throw<DomainException>(() => Build(capture: capture!));
    }

    [Fact]
    public void Refuses_a_missing_interpretation()
    {
        Should.Throw<DomainException>(() => new Citation(
            SourcesSamples.Source(), "15 %", "Table", "2026-11-24-cra-taux-federaux", SourcesSamples.RecordedOn, null!, SourcesSamples.Verification()));
    }

    [Fact]
    public void Refuses_a_missing_verification()
    {
        Should.Throw<DomainException>(() => new Citation(
            SourcesSamples.Source(), "15 %", "Table", "2026-11-24-cra-taux-federaux", SourcesSamples.RecordedOn, SourcesSamples.Interpretation(), null!));
    }

    [Fact]
    public void Refuses_a_last_day_before_the_day_it_was_recorded()
    {
        Should.Throw<DomainException>(() => Build(validUntil: SourcesSamples.RecordedOn.AddDays(-1)));
    }

    // The rule of the level shown (docs/architecture.md, D3), line by line.

    [Theory]
    [InlineData(SourceAuthority.A, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.B, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.C, ConfidenceLevel.Estimate)]
    [InlineData(SourceAuthority.D, ConfidenceLevel.Estimate)]
    public void Is_official_for_an_authority_A_or_B_and_an_estimate_for_C_or_D_once_cross_checked(
        SourceAuthority authority, ConfidenceLevel expected)
    {
        SourcesSamples.Citation(authority, status: VerificationStatus.CounterChecked).ConfidenceOn(Today).ShouldBe(expected);
    }

    [Theory]
    [InlineData(SourceAuthority.A, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.B, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.C, ConfidenceLevel.Estimate)]
    [InlineData(SourceAuthority.D, ConfidenceLevel.Estimate)]
    public void Follows_its_authority_once_reviewed(SourceAuthority authority, ConfidenceLevel expected)
    {
        SourcesSamples.Citation(authority, status: VerificationStatus.Reviewed).ConfidenceOn(Today).ShouldBe(expected);
    }

    [Theory]
    [InlineData(SourceAuthority.A)]
    [InlineData(SourceAuthority.B)]
    [InlineData(SourceAuthority.C)]
    [InlineData(SourceAuthority.D)]
    public void Is_to_confirm_while_only_captured_whatever_its_authority(SourceAuthority authority)
    {
        SourcesSamples.Citation(authority, status: VerificationStatus.Captured).ConfidenceOn(Today).ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Theory]
    [InlineData(SourceAuthority.A)]
    [InlineData(SourceAuthority.B)]
    [InlineData(SourceAuthority.C)]
    [InlineData(SourceAuthority.D)]
    public void Is_to_confirm_once_disputed_whatever_its_authority(SourceAuthority authority)
    {
        SourcesSamples.Citation(authority, status: VerificationStatus.Disputed).ConfidenceOn(Today).ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Theory]
    [InlineData(InterpretationLevel.ReadAsIs, VerificationStatus.Captured, ConfidenceLevel.ToConfirm)]
    [InlineData(InterpretationLevel.ReadAsIs, VerificationStatus.CounterChecked, ConfidenceLevel.Official)]
    [InlineData(InterpretationLevel.ReadAsIs, VerificationStatus.Reviewed, ConfidenceLevel.Official)]
    [InlineData(InterpretationLevel.ReadAsIs, VerificationStatus.Disputed, ConfidenceLevel.ToConfirm)]
    [InlineData(InterpretationLevel.Derived, VerificationStatus.Captured, ConfidenceLevel.ToConfirm)]
    [InlineData(InterpretationLevel.Derived, VerificationStatus.CounterChecked, ConfidenceLevel.Official)]
    [InlineData(InterpretationLevel.Derived, VerificationStatus.Reviewed, ConfidenceLevel.Official)]
    [InlineData(InterpretationLevel.Derived, VerificationStatus.Disputed, ConfidenceLevel.ToConfirm)]
    [InlineData(InterpretationLevel.Interpreted, VerificationStatus.Captured, ConfidenceLevel.ToConfirm)]
    [InlineData(InterpretationLevel.Interpreted, VerificationStatus.CounterChecked, ConfidenceLevel.ToConfirm)]
    [InlineData(InterpretationLevel.Interpreted, VerificationStatus.Reviewed, ConfidenceLevel.Official)]
    [InlineData(InterpretationLevel.Interpreted, VerificationStatus.Disputed, ConfidenceLevel.ToConfirm)]
    public void Needs_a_review_for_an_interpretation_3_and_a_cross_check_or_a_review_otherwise(
        InterpretationLevel level, VerificationStatus status, ConfidenceLevel expected)
    {
        SourcesSamples.Citation(SourceAuthority.A, level, status).ConfidenceOn(Today).ShouldBe(expected);
    }

    [Fact]
    public void Is_an_estimate_for_a_reviewed_interpretation_3_of_an_authority_C()
    {
        SourcesSamples.Citation(SourceAuthority.C, InterpretationLevel.Interpreted, VerificationStatus.Reviewed)
            .ConfidenceOn(Today).ShouldBe(ConfidenceLevel.Estimate);
    }

    [Theory]
    [InlineData(SourceAuthority.A)]
    [InlineData(SourceAuthority.C)]
    public void Is_to_confirm_once_its_last_day_has_passed(SourceAuthority authority)
    {
        SourcesSamples.Citation(authority, validUntil: Today.AddDays(-1)).ConfidenceOn(Today).ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Theory]
    [InlineData(SourceAuthority.A, 0, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.A, 1, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.A, 365, ConfidenceLevel.Official)]
    [InlineData(SourceAuthority.C, 0, ConfidenceLevel.Estimate)]
    [InlineData(SourceAuthority.C, 30, ConfidenceLevel.Estimate)]
    public void Follows_its_authority_until_its_last_day_included(SourceAuthority authority, int daysLeft, ConfidenceLevel expected)
    {
        SourcesSamples.Citation(authority, validUntil: Today.AddDays(daysLeft)).ConfidenceOn(Today).ShouldBe(expected);
    }

    [Fact]
    public void Is_judged_on_the_day_given_rather_than_on_a_clock()
    {
        var citation = SourcesSamples.Citation(validUntil: Today);

        citation.ConfidenceOn(Today).ShouldBe(ConfidenceLevel.Official);
        citation.ConfidenceOn(Today.AddDays(1)).ShouldBe(ConfidenceLevel.ToConfirm);
    }

    // A row of the table of the federal rates, as tools/capture wrote it in text.txt: tabs between the cells, non-breaking spaces
    // inside the numbers and before the symbols.
    private const string CapturedRow = "Taux fédéral : 2026\n0\u00a0$\t58\u00a0523\u00a0$\t14\u00a0%\n58\u00a0523,01\u00a0$\t117\u00a0045\u00a0$\t20,5\u00a0%\n";

    [Theory]
    [InlineData("58 523,01 $ 117 045 $ 20,5 %")]
    [InlineData("  58 523,01 $\t117 045 $  20,5 %\n")]
    [InlineData("14 % 58 523,01 $")]
    [InlineData("Taux fédéral : 2026")]
    public void Is_quoted_in_a_capture_that_holds_its_text_once_whitespace_is_normalized(string quote)
    {
        Build(quote: quote).IsQuotedIn(CapturedRow).ShouldBeTrue();
    }

    [Theory]
    [InlineData("58 523.01 $")]
    [InlineData("58523,01 $")]
    [InlineData("taux fédéral : 2026")]
    [InlineData("Taux federal : 2026")]
    [InlineData("20,5 % 58 523 $")]
    public void Is_not_quoted_in_a_capture_whose_text_differs_by_more_than_whitespace(string quote)
    {
        Build(quote: quote).IsQuotedIn(CapturedRow).ShouldBeFalse();
    }

    [Fact]
    public void Is_not_quoted_in_a_missing_capture_text()
    {
        Build().IsQuotedIn(null!).ShouldBeFalse();
    }
}
