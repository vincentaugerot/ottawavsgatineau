using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Housing.GetNeighbourhoods;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Housing.GetNeighbourhoods;

// One test per rule of the validator: a year, among those of the reference data of the housing.
public sealed class GetNeighbourhoodsValidatorTests
{
    private readonly GetNeighbourhoodsValidator _validator = new(HousingReference.From(ReferenceCatalog.LoadEmbedded()));

    [Fact]
    public void Accepts_a_year_of_the_reference_data_of_the_housing()
    {
        _validator.TestValidate(new GetNeighbourhoodsQuery(2026))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Names_a_missing_year()
    {
        var result = _validator.TestValidate(new GetNeighbourhoodsQuery(null));

        result.ShouldHaveValidationErrorFor(query => query.Year);
    }

    [Fact]
    public void Refuses_a_year_without_the_files_of_the_housing_naming_those_it_covers()
    {
        var result = _validator.TestValidate(new GetNeighbourhoodsQuery(2025));

        result.ShouldHaveValidationErrorFor(query => query.Year).WithErrorMessage("'year' must be a year of the reference data of the housing: 2026.");
    }
}
