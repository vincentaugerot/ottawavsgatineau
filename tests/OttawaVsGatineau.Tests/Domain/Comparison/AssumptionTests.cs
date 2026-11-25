using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class AssumptionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Id.ShouldBe(ValidId);
        value.Text.ShouldBe(ValidText);
        value.ShouldBe(Valid());
        value.ShouldNotBe(Create(ValidId, "Une autre phrase."));
    }

    [Fact]
    public void Says_without_a_workplace_that_each_side_assumes_an_employer_of_its_province()
    {
        Assumption.EmployerOnEachSide.Id.ShouldBe("workplace.employer-on-each-side");
        Assumption.EmployerOnEachSide.Text.ShouldContain("chaque côté suppose un employeur de sa province");
        Assumption.EmployerOnEachSide.Text.ShouldContain("nouvel arrivant qui n'a pas encore d'emploi");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Workplace")]
    [InlineData("workplace..none")]
    [InlineData("workplace--none")]
    [InlineData("workplace.none.")]
    public void Refuses_an_id_that_is_not_words_of_lowercase_letters_and_digits_joined_by_dots_or_single_hyphens(string? id)
    {
        Should.Throw<DomainException>(() => Create(id!, ValidText)).Message.ShouldContain("is not words of lowercase letters");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Refuses_a_blank_text(string? text)
    {
        Should.Throw<DomainException>(() => Create(ValidId, text!)).Message.ShouldContain("needs its text");
    }

    [Fact]
    public void Refuses_a_text_that_starts_or_ends_with_a_space()
    {
        Should.Throw<DomainException>(() => Create(ValidId, " Une phrase.")).Message.ShouldContain("starts or ends with a space");
        Should.Throw<DomainException>(() => Create(ValidId, "Une phrase. ")).Message.ShouldContain("starts or ends with a space");
    }

    // A valid Assumption, built anew at each call from the valid value of each field below.
    private static Assumption Valid() => Create(ValidId, ValidText);

    private static Assumption Create(string id, string text) =>
        new(id, text);

    private static string ValidId => "household.lives-alone";
    private static string ValidText => "L'adulte vit seul.";
}
