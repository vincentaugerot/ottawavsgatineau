using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class InterpretationTests
{
    [Theory]
    [InlineData(InterpretationLevel.ReadAsIs)]
    [InlineData(InterpretationLevel.Derived)]
    [InlineData(InterpretationLevel.Interpreted)]
    public void Holds_its_level_and_its_justification(InterpretationLevel level)
    {
        var interpretation = new Interpretation(level, "Read as it stands in the table.");

        interpretation.Level.ShouldBe(level);
        interpretation.Justification.ShouldBe("Read as it stands in the table.");
        interpretation.ShouldBe(new Interpretation(level, "Read as it stands in the table."));
        interpretation.ShouldNotBe(new Interpretation(level, "Another justification."));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Refuses_a_level_other_than_1_2_or_3(int level)
    {
        Should.Throw<DomainException>(() => new Interpretation((InterpretationLevel)level, "Read as it stands."));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Refuses_an_empty_justification(string? justification)
    {
        Should.Throw<DomainException>(() => new Interpretation(InterpretationLevel.ReadAsIs, justification!));
    }
}
