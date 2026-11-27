using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class HouseholdArchetypeTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Code.ShouldBe(ValidCode);
        value.Household.ShouldBe(ValidHousehold);
        value.OttawaCase.ShouldBe(ValidOttawaCase);
        value.GatineauCase.ShouldBe(ValidGatineauCase);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Gives_the_year_of_its_household()
    {
        Valid().Year.ShouldBe(2026);
    }

    [Fact]
    public void Refuses_a_blank_Code()
    {
        Should.Throw<DomainException>(() => Create(" ", ValidHousehold, ValidOttawaCase, ValidGatineauCase));
    }

    [Fact]
    public void Refuses_a_blank_OttawaCase()
    {
        Should.Throw<DomainException>(() => Create(ValidCode, ValidHousehold, " ", ValidGatineauCase));
    }

    [Fact]
    public void Refuses_a_blank_GatineauCase()
    {
        Should.Throw<DomainException>(() => Create(ValidCode, ValidHousehold, ValidOttawaCase, " "));
    }

    [Fact]
    public void Refuses_a_missing_household()
    {
        Should.Throw<DomainException>(() => Create(ValidCode, null!, ValidOttawaCase, ValidGatineauCase))
            .Message.ShouldBe("The household archetype 'personne-seule' needs its household.");
    }

    [Theory]
    [InlineData("Personne-seule")]
    [InlineData("personne_seule")]
    [InlineData("personne--seule")]
    [InlineData("-personne-seule")]
    [InlineData("personne seule")]
    public void Refuses_a_code_that_is_not_lowercase_words_joined_by_hyphens(string code)
    {
        Should.Throw<DomainException>(() => Create(code, ValidHousehold, ValidOttawaCase, ValidGatineauCase));
    }

    [Theory]
    [InlineData("gatineau-housing-single-city-average-55000")]
    [InlineData("ottawa_single")]
    [InlineData("single-55000")]
    public void Refuses_an_Ottawa_case_that_is_not_a_case_of_Ottawa(string ottawaCase)
    {
        Should.Throw<DomainException>(() => Create(ValidCode, ValidHousehold, ottawaCase, ValidGatineauCase));
    }

    [Theory]
    [InlineData("ottawa-housing-single-city-average-55000")]
    [InlineData("gatineau-Single")]
    [InlineData("single-55000")]
    public void Refuses_a_Gatineau_case_that_is_not_a_case_of_Gatineau(string gatineauCase)
    {
        Should.Throw<DomainException>(() => Create(ValidCode, ValidHousehold, ValidOttawaCase, gatineauCase));
    }

    // A valid HouseholdArchetype, built anew at each call from the valid value of each field below.
    private static HouseholdArchetype Valid() => Create(ValidCode, ValidHousehold, ValidOttawaCase, ValidGatineauCase);

    private static HouseholdArchetype Create(string code, Household household, string ottawaCase, string gatineauCase) =>
        new(code, household, ottawaCase, gatineauCase);

    private static string ValidCode => "personne-seule";
    private static Household ValidHousehold => ComparisonSamples.Household(55000m);
    private static string ValidOttawaCase => "ottawa-housing-single-city-average-55000";
    private static string ValidGatineauCase => "gatineau-housing-single-city-average-55000";
}
