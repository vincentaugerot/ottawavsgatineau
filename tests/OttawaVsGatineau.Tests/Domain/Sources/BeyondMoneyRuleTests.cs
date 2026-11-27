using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class BeyondMoneyRuleTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Text.ShouldBe(ValidText);
        value.Citations.ShouldBe(ValidCitations);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_blank_Text()
    {
        Should.Throw<DomainException>(() => Create(" ", ValidCitations));
    }

    [Fact]
    public void Refuses_a_missing_Citations()
    {
        Should.Throw<DomainException>(() => Create(ValidText, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Citations()
    {
        Should.Throw<DomainException>(() => Create(ValidText, [default!]));
    }

    [Fact]
    public void Refuses_a_rule_without_citation()
    {
        Should.Throw<DomainException>(() => Create(ValidText, []))
            .Message.ShouldBe("The rule \"Pneus d’hiver obligatoires du 1er décembre au 15 mars.\" needs at least one citation that proves it.");
    }

    [Fact]
    public void Compares_its_citations_by_their_values()
    {
        Create(ValidText, [SourcesSamples.Citation(), SourcesSamples.Citation(level: InterpretationLevel.Interpreted)])
            .ShouldBe(Create(ValidText, [SourcesSamples.Citation(), SourcesSamples.Citation(level: InterpretationLevel.Interpreted)]));
        Create(ValidText, [SourcesSamples.Citation()]).ShouldNotBe(Create(ValidText, [SourcesSamples.Citation(level: InterpretationLevel.Interpreted)]));
    }

    // A valid BeyondMoneyRule, built anew at each call from the valid value of each field below.
    private static BeyondMoneyRule Valid() => Create(ValidText, ValidCitations);

    private static BeyondMoneyRule Create(string text, IEnumerable<Citation> citations) =>
        new(text, citations);

    private static string ValidText => "Pneus d’hiver obligatoires du 1er décembre au 15 mars.";
    private static Citation[] ValidCitations => [SourcesSamples.Citation()];
}
