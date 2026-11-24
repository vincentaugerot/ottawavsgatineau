using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The domain service that compares a household on both sides of the river for one tax year (docs/architecture.md, D6): it chains the
// calculations of Taxation, in Ottawa for a resident of Ontario, employee outside Quebec, and in Gatineau for a resident of Quebec,
// employee in Quebec, and returns their lines with the confidence of the cited values each line uses. Pure: it reads no clock, the
// day of the confidence comes as a parameter (HS010).
public sealed class HouseholdBudget
{
    public const string TaxesAndContributionsLabel = "Impôts et cotisations";

    private readonly FederalPayrollParameters _federalPayroll;

    private readonly FederalIncomeTaxParameters _federalIncomeTax;

    private readonly OntarioIncomeTaxParameters _ontarioIncomeTax;

    private readonly QuebecPayrollParameters _quebecPayroll;

    private readonly QuebecIncomeTaxParameters _quebecIncomeTax;

    private readonly CitedValue[] _taxesAndContributionsValues;

    // The parameters of one year, and the cited values that the taxes and contributions read in Ottawa (ontarioValues) and in Gatineau
    // (quebecValues), from the same reference data as the edition.
    public HouseholdBudget(
        FederalPayrollParameters federalPayroll,
        FederalIncomeTaxParameters federalIncomeTax,
        OntarioIncomeTaxParameters ontarioIncomeTax,
        IEnumerable<CitedValue> ontarioValues,
        QuebecPayrollParameters quebecPayroll,
        QuebecIncomeTaxParameters quebecIncomeTax,
        IEnumerable<CitedValue> quebecValues,
        ReferenceEdition edition)
    {
        _federalPayroll = federalPayroll ?? throw new DomainException("A household budget needs the federal payroll parameters.");
        _federalIncomeTax = federalIncomeTax ?? throw new DomainException("A household budget needs the federal income tax parameters.");
        _ontarioIncomeTax = ontarioIncomeTax ?? throw new DomainException("A household budget needs the Ontario income tax parameters.");
        _quebecPayroll = quebecPayroll ?? throw new DomainException("A household budget needs the Quebec payroll parameters.");
        _quebecIncomeTax = quebecIncomeTax ?? throw new DomainException("A household budget needs the Quebec income tax parameters.");
        Edition = edition ?? throw new DomainException("A household budget needs the edition of its reference data.");

        Year = federalPayroll.Year;
        if (new[] { federalIncomeTax.Year, ontarioIncomeTax.Year, quebecPayroll.Year, quebecIncomeTax.Year }.Any(year => year != Year))
            throw new DomainException($"The parameters of a household budget are not all of the year {Year}.");
        if (!edition.Years.Contains(Year))
            throw new DomainException($"The edition of the reference data of a household budget has no year {Year}.");

        var ontario = ontarioValues?.ToArray() ?? throw new DomainException("A household budget needs the cited values it uses in Ottawa.");
        var quebec = quebecValues?.ToArray() ?? throw new DomainException("A household budget needs the cited values it uses in Gatineau.");
        if (ontario.Length == 0 || quebec.Length == 0)
            throw new DomainException("A household budget needs at least one cited value on each side.");
        if (ontario.Concat(quebec).Any(value => value is null))
            throw new DomainException("A cited value of a household budget is missing.");

        _taxesAndContributionsValues = [.. ontario, .. quebec];
    }

    public int Year { get; }

    public ReferenceEdition Edition { get; }

    // The comparison of the household on both sides, its confidence on that day.
    public ComparisonResult Compare(Household household, DateOnly today)
    {
        if (household is null)
            throw new DomainException("A comparison needs its household.");
        if (household.Year != Year)
            throw new DomainException($"The household of the year {household.Year} cannot be compared on the parameters of the year {Year}.");

        var ottawa = OttawaTaxesAndContributions(household.EmploymentIncome);
        var gatineau = GatineauTaxesAndContributions(household.EmploymentIncome);
        var taxesAndContributions = new LineItem(
            LineItem.TaxesAndContributions,
            TaxesAndContributionsLabel,
            ottawa.Total,
            gatineau.Total,
            new LineConfidence(_taxesAndContributionsValues, today),
            ottawa.Trace,
            gatineau.Trace);

        return new ComparisonResult(household, [taxesAndContributions], Edition);
    }

    // The payroll contributions to the CPP and EI, the federal income tax on them, then the Ontario income tax on that.
    public OntarioTaxesAndContributions OttawaTaxesAndContributions(Money employmentIncome)
    {
        var contributions = _federalPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions);
        return new OntarioTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal));
    }

    // The payroll contributions to the QPP, EI at the rate in Quebec and the QPIP, then the federal income tax of a resident of Quebec
    // and the Quebec income tax on them.
    public QuebecTaxesAndContributions GatineauTaxesAndContributions(Money employmentIncome)
    {
        var contributions = _quebecPayroll.ContributionsOn(employmentIncome);
        return new QuebecTaxesAndContributions(
            contributions,
            _federalIncomeTax.TaxOnQuebecResident(employmentIncome, contributions),
            _quebecIncomeTax.TaxOn(employmentIncome, contributions));
    }
}
