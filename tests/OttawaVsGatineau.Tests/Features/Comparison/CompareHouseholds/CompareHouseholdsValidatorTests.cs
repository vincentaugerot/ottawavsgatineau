using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.Tests.Features.Comparison.CompareHouseholds;

// One test per rule of the validator, on the years of the real reference data: 2026 alone.
public sealed class CompareHouseholdsValidatorTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly HousingReference Housing = HousingReference.From(Catalog);

    private readonly CompareHouseholdsValidator _validator = new(
        ComparisonReference.From(TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), Housing, TransportationReference.From(Catalog), Catalog.Edition),
        Housing);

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

    [Theory]
    [InlineData("studio", null, null, null)]
    [InlineData("one-bedroom", "orleans-est", "le-plateau", true)]
    [InlineData("three-bedrooms-or-more", "barrhaven", null, false)]
    public void Accepts_a_dwelling_whose_neighbourhoods_publish_a_rent_for_its_bedrooms(string bedrooms, string? ottawa, string? gatineau, bool? heatingIncluded)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: bedrooms, OttawaNeighbourhood: ottawa, GatineauNeighbourhood: gatineau, HeatingIncluded: heatingIncluded))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("four-bedrooms")]
    [InlineData("Studio")]
    [InlineData("")]
    public void Refuses_a_number_of_bedrooms_that_is_not_one_of_its_codes_and_names_them(string bedrooms)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: bedrooms))
            .ShouldHaveValidationErrorFor(query => query.Bedrooms)
            .WithErrorMessage("'bedrooms' must be the number of bedrooms of the dwelling: studio, one-bedroom, two-bedrooms, three-bedrooms-or-more.");
    }

    [Fact]
    public void Refuses_a_neighbourhood_or_the_heating_without_bedrooms()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, OttawaNeighbourhood: "kanata", GatineauNeighbourhood: "le-plateau", HeatingIncluded: true));

        result.ShouldHaveValidationErrorFor(query => query.OttawaNeighbourhood).WithErrorMessage("'ottawaNeighbourhood' needs 'bedrooms': the neighbourhood comes with the dwelling.");
        result.ShouldHaveValidationErrorFor(query => query.GatineauNeighbourhood).WithErrorMessage("'gatineauNeighbourhood' needs 'bedrooms': the neighbourhood comes with the dwelling.");
        result.ShouldHaveValidationErrorFor(query => query.HeatingIncluded).WithErrorMessage("'heatingIncluded' needs 'bedrooms': the heating comes with the dwelling.");
    }

    [Fact]
    public void Refuses_a_neighbourhood_that_its_city_does_not_have_and_names_those_it_has()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: "one-bedroom", OttawaNeighbourhood: "le-plateau", GatineauNeighbourhood: "hull"));

        result.Errors.Single(error => error.PropertyName == nameof(CompareHouseholdsQuery.OttawaNeighbourhood)).ErrorMessage
            .ShouldStartWith("'ottawaNeighbourhood' must be the code of a neighbourhood of ottawa in 2026 (GET /housing/neighbourhoods): alta-vista, ");
        result.Errors.Single(error => error.PropertyName == nameof(CompareHouseholdsQuery.GatineauNeighbourhood)).ErrorMessage
            .ShouldContain("of gatineau in 2026 (GET /housing/neighbourhoods): centre-ville, ");
    }

    [Fact]
    public void Refuses_a_neighbourhood_that_publishes_no_rent_for_the_bedrooms_and_names_those_it_publishes()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: "studio", OttawaNeighbourhood: "barrhaven"))
            .ShouldHaveValidationErrorFor(query => query.OttawaNeighbourhood)
            .WithErrorMessage("'ottawaNeighbourhood': the SCHL publishes no rent of studio in barrhaven, only of three-bedrooms-or-more: choose another neighbourhood, or the average of the city without one.");
    }

    [Fact]
    public void Checks_only_the_need_of_bedrooms_for_a_year_or_bedrooms_that_the_other_rules_refuse()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2025, 85000m, Bedrooms: "studio", OttawaNeighbourhood: "nowhere"))
            .ShouldNotHaveValidationErrorFor(query => query.OttawaNeighbourhood);
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: "four", OttawaNeighbourhood: "nowhere"))
            .ShouldNotHaveValidationErrorFor(query => query.OttawaNeighbourhood);
    }

    [Fact]
    public void Accepts_one_or_two_cars_and_public_transit_for_each_adult_with_its_workplace()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(
                2026, 85000m, "ottawa", SecondIncome: 55000m, SecondWorkplace: "gatineau",
                Car: ["15000", "1"], TransitTeleworkDays: 0, SecondTransitTeleworkDays: 5))
            .ShouldNotHaveAnyValidationErrors();
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["100000"])).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Refuses_more_than_two_cars()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["15000", "8000", "5000"]))
            .ShouldHaveValidationErrorFor(query => query.Car)
            .WithErrorMessage("'car' is given for at most 2 cars.");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("100001")]
    [InlineData("-5")]
    [InlineData("15000.5")]
    [InlineData("15 000")]
    [InlineData("")]
    public void Refuses_a_mileage_outside_the_bounds_naming_the_car_at_fault(string kilometres)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["15000", kilometres]))
            .ShouldHaveValidationErrorFor("Car[1]")
            .WithErrorMessage("'car' must be the annual mileage of the car, a whole number of kilometres from 1 to 100000, such as 15000.");
    }

    [Fact]
    public void Refuses_public_transit_without_the_workplace_of_its_adult()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, TransitTeleworkDays: 2))
            .ShouldHaveValidationErrorFor(query => query.TransitTeleworkDays)
            .WithErrorMessage("'transitTeleworkDays' needs 'workplace': public transit goes to the office of the employer, on the side that the workplace gives.");
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "ottawa", SecondIncome: 55000m, SecondTransitTeleworkDays: 2))
            .ShouldHaveValidationErrorFor(query => query.SecondTransitTeleworkDays)
            .WithErrorMessage("'secondTransitTeleworkDays' needs 'secondIncome' and 'secondWorkplace': public transit goes to the office of the employer of the second adult.");
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "ottawa", SecondTransitTeleworkDays: 2))
            .ShouldHaveValidationErrorFor(query => query.SecondTransitTeleworkDays);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Refuses_telework_days_outside_0_to_5(int days)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "gatineau", TransitTeleworkDays: days))
            .ShouldHaveValidationErrorFor(query => query.TransitTeleworkDays)
            .WithErrorMessage("'transitTeleworkDays' must be the telework days per week of the first adult, from 0 to 5.");
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "gatineau", SecondIncome: 55000m, SecondWorkplace: "ottawa", SecondTransitTeleworkDays: days))
            .ShouldHaveValidationErrorFor(query => query.SecondTransitTeleworkDays)
            .WithErrorMessage("'secondTransitTeleworkDays' must be the telework days per week of the second adult, from 0 to 5.");
    }
}
