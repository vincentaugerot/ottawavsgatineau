using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Sources.GetBeyondMoney;

namespace OttawaVsGatineau.Tests.Features.Sources.GetBeyondMoney;

// One test per rule of the validator, on the real points beyond money: a year, among those that have a file of points (2026 alone).
public sealed class GetBeyondMoneyValidatorTests
{
    private readonly GetBeyondMoneyValidator _validator = new(BeyondMoneyCatalog.LoadEmbedded(ReferenceCatalog.LoadEmbedded()));

    [Fact]
    public void Accepts_a_year_that_has_a_file_of_points()
    {
        _validator.TestValidate(new GetBeyondMoneyQuery(2026))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Names_every_missing_filter()
    {
        var result = _validator.TestValidate(new GetBeyondMoneyQuery(null));

        result.ShouldHaveValidationErrorFor(query => query.Year);
    }

    [Theory]
    [InlineData(2025)]
    [InlineData(2027)]
    public void Refuses_a_year_without_a_file_of_points_naming_those_that_have_one(int year)
    {
        var result = _validator.TestValidate(new GetBeyondMoneyQuery(year));

        result.ShouldHaveValidationErrorFor(query => query.Year).WithErrorMessage("'year' must be a year of the points beyond money: 2026.");
    }
}
