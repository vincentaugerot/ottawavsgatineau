using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.GetHouseholdArchetypes;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.Tests.Features.Comparison.GetHouseholdArchetypes;

// One test per rule of the validator, on the years of the real reference data: a year, among those that a comparison covers (2026 alone).
public sealed class GetHouseholdArchetypesValidatorTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private readonly GetHouseholdArchetypesValidator _validator = new(HouseholdArchetypes.From(ComparisonReference.From(
        TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition)));

    [Fact]
    public void Accepts_a_year_that_a_comparison_covers()
    {
        _validator.TestValidate(new GetHouseholdArchetypesQuery(2026))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Names_every_missing_filter()
    {
        var result = _validator.TestValidate(new GetHouseholdArchetypesQuery(null));

        result.ShouldHaveValidationErrorFor(query => query.Year);
    }

    [Fact]
    public void Refuses_a_year_that_no_comparison_covers_naming_those_it_covers()
    {
        var result = _validator.TestValidate(new GetHouseholdArchetypesQuery(2025));

        result.ShouldHaveValidationErrorFor(query => query.Year).WithErrorMessage("'year' must be a year of the reference data: 2026.");
    }
}
