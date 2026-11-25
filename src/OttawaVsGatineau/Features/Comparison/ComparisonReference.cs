using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Features.Comparison;

// The household budget of every year that a comparison covers, built once, when the application starts (AddComparisonModule,
// AddSingletonBuiltAtStart), from the parameters of Taxation and the edition of the reference catalog. A year is covered when every
// file the lines and the cash flow need exists: today, the seven files of the taxes and contributions, the payroll and the income tax of
// each side and the settlement files of the commuter and of the reverse case (TaxationReference.TaxesAndContributionsYears), and the
// three withholding files of their cash flow (TaxationReference.CommuterCashFlowYears, task 2.5), whose federal and Ontario income tax
// files also give the parameters of a couple (TaxationReference.CoupleYears, task 2.8) and the amounts for the children
// (TaxationReference.DependantYears, task 2.14), the three childcare files (ChildcareReference.Years, task 2.14) and the three benefits
// files (BenefitsReference.Years, task 2.15).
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

    public static ComparisonReference From(TaxationReference taxation, ChildcareReference childcare, BenefitsReference benefits, ReferenceEdition edition)
    {
        ArgumentNullException.ThrowIfNull(taxation);
        ArgumentNullException.ThrowIfNull(childcare);
        ArgumentNullException.ThrowIfNull(benefits);
        ArgumentNullException.ThrowIfNull(edition);

        var years = taxation.TaxesAndContributionsYears
            .Intersect(taxation.CommuterCashFlowYears)
            .Intersect(taxation.CoupleYears)
            .Intersect(taxation.DependantYears)
            .Intersect(childcare.Years)
            .Intersect(benefits.Years);
        return new ComparisonReference(years.ToDictionary(
            year => year,
            year => new HouseholdBudget(
                taxation.FederalPayroll(year),
                taxation.FederalIncomeTax(year),
                taxation.OntarioIncomeTax(year),
                taxation.OntarioResidentValues(year),
                taxation.QuebecPayroll(year),
                taxation.QuebecIncomeTax(year),
                taxation.QuebecResidentValues(year),
                taxation.QuebecCommuterPayroll(year),
                taxation.QuebecCommuterValues(year),
                taxation.OntarioCommuterPayroll(year),
                taxation.OntarioCommuterValues(year),
                taxation.QuebecCommuterCashFlow(year),
                taxation.QuebecCommuterCashFlowValues(year),
                taxation.OntarioCommuterCashFlow(year),
                taxation.OntarioCommuterCashFlowValues(year),
                taxation.Couple(year),
                taxation.OntarioCoupleValues(year),
                taxation.QuebecCoupleValues(year),
                taxation.Dependants(year),
                taxation.OntarioSingleParentValues(year),
                taxation.QuebecSingleParentValues(year),
                taxation.OntarioChildrenValues(year),
                childcare.Parameters(year),
                childcare.FederalValues(year),
                childcare.OttawaValues(year),
                childcare.GatineauValues(year),
                benefits.Parameters(year),
                benefits.OttawaValues(year),
                benefits.OttawaChildrenValues(year),
                benefits.OttawaRentValues(year),
                benefits.GatineauValues(year),
                benefits.GatineauChildrenValues(year),
                edition)));
    }
}
