using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class BeyondMoneyPointTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Id.ShouldBe(ValidId);
        value.Title.ShouldBe(ValidTitle);
        value.RecordedOn.ShouldBe(ValidRecordedOn);
        value.Ottawa.ShouldBe(ValidOttawa);
        value.Gatineau.ShouldBe(ValidGatineau);
        value.BothSides.ShouldBe(ValidBothSides);
        value.Newcomer.ShouldBe(ValidNewcomer);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_blank_Id()
    {
        Should.Throw<DomainException>(() => Create(" ", ValidTitle, ValidRecordedOn, ValidOttawa, ValidGatineau, ValidBothSides, ValidNewcomer));
    }

    [Fact]
    public void Refuses_a_blank_Title()
    {
        Should.Throw<DomainException>(() => Create(ValidId, " ", ValidRecordedOn, ValidOttawa, ValidGatineau, ValidBothSides, ValidNewcomer));
    }

    [Fact]
    public void Refuses_a_blank_Newcomer()
    {
        Should.Throw<DomainException>(() => Create(ValidId, ValidTitle, ValidRecordedOn, ValidOttawa, ValidGatineau, ValidBothSides, " "));
    }

    [Fact]
    public void Holds_one_rule_alike_on_both_sides_alone()
    {
        var point = Create(ValidId, ValidTitle, ValidRecordedOn, null, null, ValidOttawa, ValidNewcomer);

        point.BothSides.ShouldBe(ValidOttawa);
        point.Ottawa.ShouldBeNull();
        point.Gatineau.ShouldBeNull();
    }

    [Theory]
    [InlineData("winterTires")]
    [InlineData("winter_tires")]
    [InlineData("-winter-tires")]
    [InlineData("winter--tires")]
    [InlineData("pneus-d’hiver")]
    public void Refuses_an_id_that_is_not_words_in_lowercase_separated_by_a_hyphen(string id)
    {
        Should.Throw<DomainException>(() => Create(id, ValidTitle, ValidRecordedOn, ValidOttawa, ValidGatineau, ValidBothSides, ValidNewcomer))
            .Message.ShouldBe($"The id '{id}' of a point beyond money is not words in lowercase letters and digits separated by a hyphen.");
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void Refuses_a_side_without_its_rule_and_a_rule_of_both_sides_beside_one_of_a_side(bool ottawa, bool gatineau, bool bothSides)
    {
        Should.Throw<DomainException>(() => Create(
                ValidId,
                ValidTitle,
                ValidRecordedOn,
                ottawa ? ValidOttawa : null,
                gatineau ? ValidGatineau : null,
                bothSides ? ValidOttawa : null,
                ValidNewcomer))
            .Message.ShouldBe($"The point beyond money '{ValidId}' has the rule of each side, Ottawa and Gatineau, or one rule alike on both sides alone.");
    }

    // A valid BeyondMoneyPoint, built anew at each call from the valid value of each field below.
    private static BeyondMoneyPoint Valid() => Create(ValidId, ValidTitle, ValidRecordedOn, ValidOttawa, ValidGatineau, ValidBothSides, ValidNewcomer);

    private static BeyondMoneyPoint Create(string id, string title, DateOnly recordedOn, BeyondMoneyRule? ottawa, BeyondMoneyRule? gatineau, BeyondMoneyRule? bothSides, string newcomer) =>
        new(id, title, recordedOn, ottawa, gatineau, bothSides, newcomer);

    // A point with the rule of each side; a rule alike on both sides goes alone, without a rule of a side (tested above).
    private static string ValidId => "winter-tires";
    private static string ValidTitle => "Les pneus d’hiver";
    private static DateOnly ValidRecordedOn => new DateOnly(2026, 11, 27);
    private static BeyondMoneyRule? ValidOttawa => new("Aucune obligation de pneus d’hiver.", [SourcesSamples.Citation()]);
    private static BeyondMoneyRule? ValidGatineau =>
        new("Pneus d’hiver obligatoires du 1er décembre au 15 mars.", [SourcesSamples.Citation(level: InterpretationLevel.Interpreted)]);
    private static BeyondMoneyRule? ValidBothSides => null;
    private static string ValidNewcomer => "Le foyer pose des pneus d’hiver à Gatineau.";
}
