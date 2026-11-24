using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class CitedValueTests
{
    [Fact]
    public void Holds_its_value_and_its_citation_and_equals_another_built_with_the_same()
    {
        var citation = SourcesSamples.Citation();
        var value = new CitedValue(0.15m, citation);

        value.Value.ShouldBe(0.15m);
        value.Citation.ShouldBe(citation);
        value.ShouldBe(new CitedValue(0.15m, SourcesSamples.Citation()));
        value.ShouldNotBe(new CitedValue(0.205m, citation));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1250.75)]
    [InlineData(58523)]
    public void Accepts_any_number(decimal number)
    {
        new CitedValue(number, SourcesSamples.Citation()).Value.ShouldBe(number);
    }

    [Fact]
    public void Refuses_a_missing_citation()
    {
        Should.Throw<DomainException>(() => new CitedValue(0.15m, null!));
    }

    [Theory]
    [InlineData(VerificationStatus.Captured, ConfidenceLevel.ToConfirm)]
    [InlineData(VerificationStatus.CounterChecked, ConfidenceLevel.Official)]
    public void Takes_the_level_of_its_citation(VerificationStatus status, ConfidenceLevel expected)
    {
        new CitedValue(0.15m, SourcesSamples.Citation(status: status)).ConfidenceOn(SourcesSamples.Today).ShouldBe(expected);
    }
}
