using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The codes of the grid of confidence that every response writes.
public sealed class ReferenceNamesTests
{
    [Theory]
    [InlineData(ConfidenceLevel.Official, "official")]
    [InlineData(ConfidenceLevel.Estimate, "estimate")]
    [InlineData(ConfidenceLevel.ToConfirm, "to-confirm")]
    public void Names_each_confidence_level(ConfidenceLevel level, string code)
    {
        ReferenceNames.NameOf(level).ShouldBe(code);
    }

    [Theory]
    [InlineData(SourceAuthority.A, "A")]
    [InlineData(SourceAuthority.B, "B")]
    [InlineData(SourceAuthority.C, "C")]
    [InlineData(SourceAuthority.D, "D")]
    public void Names_each_authority_as_the_registry_writes_it(SourceAuthority authority, string code)
    {
        ReferenceNames.NameOf(authority).ShouldBe(code);
    }

    [Fact]
    public void Refuses_a_level_that_is_not_one()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => ReferenceNames.NameOf((ConfidenceLevel)0));
    }
}
