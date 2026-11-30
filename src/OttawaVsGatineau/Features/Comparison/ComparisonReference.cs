using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.Features.Comparison;

// The household budget of every year that a comparison covers, built once, when the application starts (AddComparisonModule,
// AddSingletonBuiltAtStart), from the parameters of Taxation and the edition of the reference catalog. A year is covered when every
// file the lines and the cash flow need exists: today, the seven files of the taxes and contributions, the payroll and the income tax of
// each side and the settlement files of the commuter and of the reverse case (TaxationReference.TaxesAndContributionsYears), and the
// three withholding files of their cash flow (TaxationReference.CommuterCashFlowYears, task 2.5), whose federal and Ontario income tax
// files also give the parameters of a couple (TaxationReference.CoupleYears, task 2.8) and the amounts for the children
// (TaxationReference.DependantYears, task 2.14), the household spending and the three sales tax files (TaxationReference.SalesTaxYears,
// task 3.9), the three childcare files (ChildcareReference.Years, task 2.14) and the three benefits
// files (BenefitsReference.Years, task 2.15), the nineteen files of the housing (HousingReference.Years, task 3.6, the owners since task 5.20) and the eight files of the
// transportation (TransportationReference.Years, task 3.14). Each budget holds one value object per module (task 3.5): the parameters of
// Taxation, of Childcare, of Benefits, of Housing and of Transportation with the cited values that their lines read, and the edition of
// the catalog.
public sealed class ComparisonReference
{
    private readonly IReadOnlyDictionary<int, HouseholdBudget> _budgets;

    private ComparisonReference(IReadOnlyDictionary<int, HouseholdBudget> budgets) => _budgets = budgets;

    // The years a comparison covers, ascending.
    public IReadOnlyList<int> Years => [.. _budgets.Keys.Order()];

    // The household budget of that year; a KeyNotFoundException that names the year when a comparison does not cover it.
    public HouseholdBudget Budget(int year) =>
        _budgets.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"No comparison covers the year {year}: the reference data do not have every file of its lines.");

    public static ComparisonReference From(
        TaxationReference taxation,
        ChildcareReference childcare,
        BenefitsReference benefits,
        HousingReference housing,
        TransportationReference transportation,
        ReferenceEdition edition)
    {
        ArgumentNullException.ThrowIfNull(transportation);
        ArgumentNullException.ThrowIfNull(housing);
        ArgumentNullException.ThrowIfNull(taxation);
        ArgumentNullException.ThrowIfNull(childcare);
        ArgumentNullException.ThrowIfNull(benefits);
        ArgumentNullException.ThrowIfNull(edition);

        var years = taxation.TaxesAndContributionsYears
            .Intersect(taxation.CommuterCashFlowYears)
            .Intersect(taxation.CoupleYears)
            .Intersect(taxation.DependantYears)
            .Intersect(taxation.SalesTaxYears)
            .Intersect(childcare.Years)
            .Intersect(benefits.Years)
            .Intersect(housing.Years)
            .Intersect(transportation.Years);
        return new ComparisonReference(years.ToDictionary(
            year => year,
            year => new HouseholdBudget(
                new CitedTaxation(
                    taxation.Parameters(year),
                    taxation.OntarioResidentValues(year),
                    taxation.QuebecResidentValues(year),
                    taxation.QuebecCommuterValues(year),
                    taxation.OntarioCommuterValues(year),
                    taxation.QuebecCommuterCashFlowValues(year),
                    taxation.OntarioCommuterCashFlowValues(year),
                    taxation.OntarioCoupleValues(year),
                    taxation.QuebecCoupleValues(year),
                    taxation.OntarioSingleParentValues(year),
                    taxation.QuebecSingleParentValues(year),
                    taxation.OntarioChildrenValues(year),
                    taxation.SalesTaxBasketValues(year).Select(value => new CitedBasketValue(value.Quintile, value.Household, value.Category, value.Value)),
                    taxation.OttawaSalesTaxValues(year),
                    taxation.GatineauSalesTaxValues(year)),
                new CitedChildcare(childcare.Parameters(year), childcare.FederalValues(year), childcare.OttawaValues(year), childcare.GatineauValues(year)),
                new CitedBenefits(
                    benefits.Parameters(year),
                    benefits.OttawaValues(year),
                    benefits.OttawaChildrenValues(year),
                    benefits.OttawaRentValues(year),
                    benefits.OttawaPropertyTaxValues(year),
                    benefits.GatineauValues(year),
                    benefits.GatineauChildrenValues(year)),
                new CitedHousing(
                    housing.Parameters(year),
                    housing.Rents(year).Select(rent => new CitedRent(rent.City, rent.Neighbourhood, rent.Bedrooms, rent.Grade, rent.Value)),
                    housing.OttawaElectricityValues(year),
                    housing.OttawaNaturalGasValues(year),
                    housing.GatineauElectricityValues(year),
                    housing.GatineauHeatingValues(year),
                    new CitedHome(
                        housing.OttawaPropertyValues(year),
                        housing.GatineauPropertyValues(year),
                        housing.OttawaHouseEnergyValues(year),
                        housing.GatineauHouseEnergyValues(year),
                        housing.OttawaPurchaseValues(year),
                        housing.GatineauPurchaseValues(year),
                        housing.OttawaFirstHomeValues(year),
                        housing.GatineauFirstHomeValues(year))),
                new CitedTransportation(
                    transportation.Parameters(year),
                    transportation.OttawaCarValues(year),
                    transportation.GatineauCarValues(year),
                    transportation.OttawaTransitValues(year),
                    transportation.GatineauTransitValues(year)),
                edition)));
    }
}
