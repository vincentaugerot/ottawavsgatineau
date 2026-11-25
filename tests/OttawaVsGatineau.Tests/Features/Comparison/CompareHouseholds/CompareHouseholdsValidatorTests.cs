using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison.CompareHouseholds;

// One test per rule of the validator, on the years of the real reference data: 2026 alone.
public sealed class CompareHouseholdsValidatorTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private readonly CompareHouseholdsValidator _validator = new(ComparisonReference.From(TaxationReference.From(Catalog), Catalog.Edition));

    [Theory]
    [InlineData(0)]
    [InlineData(85000)]
    [InlineData(85000.25)]
    [InlineData(1000000)]
    public void Accepts_a_year_of_the_reference_data_and_an_income_in_dollars_and_cents_up_to_one_million(decimal income)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, income)).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Names_every_missing_filter()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(null, null));

        result.ShouldHaveValidationErrorFor(query => query.Year);
        result.ShouldHaveValidationErrorFor(query => query.Income);
        result.Errors.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData(2025)]
    [InlineData(2027)]
    [InlineData(1999)]
    public void Refuses_a_year_that_the_reference_data_do_not_cover_and_names_those_they_do(int year)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(year, 85000m))
            .ShouldHaveValidationErrorFor(query => query.Year)
            .WithErrorMessage("'year' must be a year of the reference data: 2026.");
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000.01)]
    public void Refuses_an_income_below_zero_or_above_one_million_dollars(decimal income)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, income)).ShouldHaveValidationErrorFor(query => query.Income);
    }

    [Fact]
    public void Refuses_an_income_with_more_than_two_decimals()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000.005m))
            .ShouldHaveValidationErrorFor(query => query.Income)
            .WithErrorMessage("'income' must be in dollars and cents, with two decimals at most.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ottawa")]
    [InlineData("gatineau")]
    public void Accepts_no_workplace_or_the_city_of_the_employer(string? workplace)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, workplace)).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("remote")]
    [InlineData("Ottawa")]
    [InlineData("GATINEAU")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("montreal")]
    public void Refuses_a_workplace_other_than_the_city_of_the_employer_and_names_both(string workplace)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, workplace));

        result.ShouldHaveValidationErrorFor(query => query.Workplace).WithErrorMessage("'workplace' must be the city of the employer: ottawa or gatineau.");
        result.Errors.Count.ShouldBe(1);
    }
}
