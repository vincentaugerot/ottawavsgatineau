using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison.CompareHouseholds;

// One test per rule of the validator, on the years of the real reference data: 2026 alone.
public sealed class CompareHouseholdsValidatorTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private readonly CompareHouseholdsValidator _validator = new(ComparisonReference.From(TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), Catalog.Edition));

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

    [Theory]
    [InlineData(0, null)]
    [InlineData(55000, null)]
    [InlineData(55000.25, "ottawa")]
    [InlineData(1000000, "gatineau")]
    public void Accepts_a_second_adult_with_its_income_and_its_workplace_when_given(decimal secondIncome, string? secondWorkplace)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "ottawa", secondIncome, secondWorkplace)).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000.01)]
    public void Refuses_a_second_income_below_zero_or_above_one_million_dollars(decimal secondIncome)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, secondIncome));

        result.ShouldHaveValidationErrorFor(query => query.SecondIncome);
        result.Errors.Count.ShouldBe(1);
    }

    [Fact]
    public void Refuses_a_second_income_with_more_than_two_decimals()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, 55000.005m))
            .ShouldHaveValidationErrorFor(query => query.SecondIncome)
            .WithErrorMessage("'secondIncome' must be in dollars and cents, with two decimals at most.");
    }

    // The fields of the second adult are linked: its workplace without its income is refused, and the error names the workplace.
    [Theory]
    [InlineData("gatineau")]
    [InlineData("remote")]
    public void Refuses_a_second_workplace_without_a_second_income_and_names_it(string secondWorkplace)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, null, secondWorkplace));

        result.ShouldHaveValidationErrorFor(query => query.SecondWorkplace)
            .WithErrorMessage("'secondWorkplace' needs 'secondIncome': the workplace of the second adult comes with its income.");
        result.Errors.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("remote")]
    [InlineData("Ottawa")]
    [InlineData("")]
    public void Refuses_a_second_workplace_other_than_the_city_of_the_employer(string secondWorkplace)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, 55000m, secondWorkplace));

        result.ShouldHaveValidationErrorFor(query => query.SecondWorkplace)
            .WithErrorMessage("'secondWorkplace' must be the city of the employer of the second adult: ottawa or gatineau.");
        result.Errors.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("8")]
    [InlineData("0,5")]
    [InlineData("5,1")]
    [InlineData("3,5,54")]
    [InlineData("1,3,64.5")]
    [InlineData("17")]
    public void Accepts_a_child_of_its_age_with_its_days_of_care_and_the_daily_rate_of_a_place_that_is_not_subsidized(string child)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Child: [child, "10"])).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("18", "The age of a child must be between 0 and 17.")]
    [InlineData("-1", "'child' must be the age of the child, then for a child in care its days per week, then for a place that is not subsidized its daily rate, separated by commas, such as 3,5,54.")]
    [InlineData("", "'child' must be the age of the child, then for a child in care its days per week, then for a place that is not subsidized its daily rate, separated by commas, such as 3,5,54.")]
    [InlineData("3,5,54,1", "'child' must be the age of the child, then for a child in care its days per week, then for a place that is not subsidized its daily rate, separated by commas, such as 3,5,54.")]
    [InlineData("6,5", "Only a child of 0 to 5 years has days of care: a child of 6 goes to school.")]
    [InlineData("12,3,40", "Only a child of 0 to 5 years has days of care: a child of 12 goes to school.")]
    [InlineData("3,0", "The days of care of a child must be a whole number between 1 and 5 per week.")]
    [InlineData("3,6", "The days of care of a child must be a whole number between 1 and 5 per week.")]
    [InlineData("3,5,0", "The daily rate of a place must be in dollars and cents, above 0 and at most 1000.")]
    [InlineData("3,5,54.255", "The daily rate of a place must be in dollars and cents, above 0 and at most 1000.")]
    [InlineData("3,5,1000.01", "The daily rate of a place must be in dollars and cents, above 0 and at most 1000.")]
    public void Refuses_a_child_at_fault_and_names_it_by_its_index(string child, string message)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Child: ["3,5", child]));

        result.ShouldHaveValidationErrorFor("Child[1]").WithErrorMessage(message);
        result.Errors.Count.ShouldBe(1);
    }

    [Fact]
    public void Refuses_more_than_ten_children()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Child: [.. Enumerable.Repeat("8", 11)]));

        result.ShouldHaveValidationErrorFor(query => query.Child).WithErrorMessage("'child' is given for at most 10 children.");
        result.Errors.Count.ShouldBe(1);
    }
}
