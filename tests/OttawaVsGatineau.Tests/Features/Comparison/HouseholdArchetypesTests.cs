using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The household archetypes built from the real reference data (task 4.2): the eight of the maintainer for each year that a comparison
// covers, each with the reference case of each side whose household it is, without workplace on a side whose case works there. Their
// lines on each side, exact to the cent, are compared by HTTP (GetHouseholdArchetypesTests).
public sealed class HouseholdArchetypesTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly ComparisonReference Comparisons = ComparisonReference.From(
        TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition);

    private static readonly HouseholdArchetypes Archetypes = HouseholdArchetypes.From(Comparisons);

    [Fact]
    public void Has_household_archetypes_for_each_year_that_a_comparison_covers()
    {
        Archetypes.Years.ShouldBe(Comparisons.Years);
        Archetypes.Years.ShouldBe([2026]);
        Archetypes.Of(2026).ShouldAllBe(archetype => archetype.Year == 2026);
    }

    [Fact]
    public void Has_no_household_archetype_in_a_year_that_no_comparison_covers()
    {
        Should.Throw<KeyNotFoundException>(() => Archetypes.Of(2025)).Message.ShouldContain("2025");
    }

    [Fact]
    public void Lists_the_eight_household_archetypes_of_the_maintainer_with_their_cases()
    {
        Archetypes.Of(2026).Select(archetype => (archetype.Code, archetype.OttawaCase, archetype.GatineauCase)).ShouldBe(
        [
            ("personne-seule", "ottawa-housing-single-city-average-55000", "gatineau-housing-single-city-average-55000"),
            ("couple-sans-enfant", "ottawa-transport-couple-55000-55000", "gatineau-transport-couple-55000-55000"),
            ("couple-un-enfant", "ottawa-transport-family-one-child-85000-55000", "gatineau-transport-family-one-child-85000-55000"),
            ("famille-garderie", "ottawa-transport-family-85000-55000", "gatineau-transport-family-85000-55000"),
            ("couple-trois-enfants", "ottawa-transport-family-three-children-85000-55000", "gatineau-transport-family-three-children-85000-55000"),
            ("navetteur", "ottawa-transport-single-55000", "gatineau-transport-commuter-55000"),
            ("cas-inverse", "ottawa-transport-commuter-55000", "gatineau-transport-single-55000"),
            ("famille-proprietaire", "ottawa-owner-family-120000-0", "gatineau-owner-family-120000-0"),
        ]);
    }

    public static TheoryData<string> Codes() => [.. ComparisonNames.Archetypes];

    // The household of each case is that of the archetype on its side: its adults with their income and their public transit, the
    // workplace of each adult or, without one, the city of the side (none for an adult without employment income, who has no employer), its children and their childcare, its dwelling in the average of the
    // city or its house (task 5.21), and its cars.
    [Theory]
    [MemberData(nameof(Codes))]
    public void Is_the_household_of_the_case_of_each_side(string code)
    {
        var archetype = Archetypes.Of(2026).Single(archetype => archetype.Code == code);
        var household = archetype.Household;

        foreach (var (caseId, side) in new[] { (archetype.OttawaCase, ComparisonNames.Ottawa), (archetype.GatineauCase, ComparisonNames.Gatineau) })
        {
            ReferenceCase.AdultsOf(caseId).ShouldBe(
                [.. household.Adults.Select(adult => (adult.EmploymentIncome, adult.Workplace is { } workplace ? ComparisonNames.NameOf(workplace) : adult.EmploymentIncome == Money.Zero ? null : side))],
                caseId);
            ReferenceCase.TransitOf(caseId).ShouldBe([.. household.Adults.Select(adult => adult.Transit?.TeleworkDaysPerWeek)], caseId);
            ReferenceCase.ChildrenOf(caseId).ShouldBe(
                [.. household.Children.Select(child => (child.Age, child.Childcare is { } care ? ((int, bool, decimal?)?)(care.DaysPerWeek, care.Subsidized, care.DailyRate?.Amount) : null))],
                caseId);
            if (household.Home is { } home)
            {
                household.Dwelling.ShouldBeNull();
                ReferenceCase.DwellingOf(caseId).ShouldBeNull(caseId);
                ReferenceCase.HomeOf(caseId).ShouldBe(home, caseId);
            }
            else
            {
                var dwelling = household.Dwelling.ShouldNotBeNull();
                dwelling.NeighbourhoodIn(City.Ottawa).ShouldBeNull();
                dwelling.NeighbourhoodIn(City.Gatineau).ShouldBeNull();
                ReferenceCase.DwellingOf(caseId).ShouldBe((HousingNames.NameOf(dwelling.Bedrooms), (string?)null, dwelling.HeatingIncluded), caseId);
                ReferenceCase.HomeOf(caseId).ShouldBeNull(caseId);
            }
            ReferenceCase.CarsOf(caseId).ShouldBe([.. household.Cars.Select(car => car.AnnualKilometres)], caseId);
        }
    }

    [Fact]
    public void Are_built_when_the_application_starts_from_the_household_budgets_of_the_module()
    {
        var services = new ServiceCollection().AddComparisonModule().AddTransportationModule().AddHousingModule().AddBenefitsModule().AddChildcareModule().AddTaxationModule().AddSourcesModule().AddSingleton(TimeProvider.System);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        var archetypes = provider.GetRequiredService<HouseholdArchetypes>();

        archetypes.Years.ShouldBe(provider.GetRequiredService<ComparisonReference>().Years);
        archetypes.Of(2026).ShouldBe(Archetypes.Of(2026));
    }

    [Fact]
    public void Has_no_household_archetype_without_a_year_that_a_comparison_covers()
    {
        var catalog = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()));
        var comparisons = ComparisonReference.From(
            TaxationReference.From(catalog), ChildcareReference.From(catalog), BenefitsReference.From(catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), catalog.Edition);

        HouseholdArchetypes.From(comparisons).Years.ShouldBeEmpty();
    }
}
