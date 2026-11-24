using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The parameters of the domain of Taxation for every year of the reference catalog, translated once, while the application registers
// its services (AddTaxationModule): data that the domain refuses, such as a rate outside [0, 1] or a missing value, throw a
// ReferenceDataException that lists every error of every file, and the application never starts on them. A year without one of the
// files of Taxation has no parameters of that file: asking for them throws a KeyNotFoundException that names the file.
public sealed class TaxationReference
{
    private readonly IReadOnlyDictionary<int, FederalPayrollParameters> _federalPayroll;

    private readonly IReadOnlyDictionary<int, QuebecPayrollParameters> _quebecPayroll;

    private readonly IReadOnlyDictionary<int, FederalIncomeTaxParameters> _federalIncomeTax;

    private readonly IReadOnlyDictionary<int, OntarioIncomeTaxParameters> _ontarioIncomeTax;

    private readonly IReadOnlyDictionary<int, QuebecIncomeTaxParameters> _quebecIncomeTax;

    private TaxationReference(
        IReadOnlyDictionary<int, FederalPayrollParameters> federalPayroll,
        IReadOnlyDictionary<int, QuebecPayrollParameters> quebecPayroll,
        IReadOnlyDictionary<int, FederalIncomeTaxParameters> federalIncomeTax,
        IReadOnlyDictionary<int, OntarioIncomeTaxParameters> ontarioIncomeTax,
        IReadOnlyDictionary<int, QuebecIncomeTaxParameters> quebecIncomeTax)
    {
        _federalPayroll = federalPayroll;
        _quebecPayroll = quebecPayroll;
        _federalIncomeTax = federalIncomeTax;
        _ontarioIncomeTax = ontarioIncomeTax;
        _quebecIncomeTax = quebecIncomeTax;
    }

    // The years whose federal payroll file exists, ascending.
    public IReadOnlyList<int> FederalPayrollYears => [.. _federalPayroll.Keys.Order()];

    // The years whose Quebec payroll file exists, ascending.
    public IReadOnlyList<int> QuebecPayrollYears => [.. _quebecPayroll.Keys.Order()];

    // The years whose federal income tax file exists, ascending.
    public IReadOnlyList<int> FederalIncomeTaxYears => [.. _federalIncomeTax.Keys.Order()];

    // The years whose Ontario income tax file exists, ascending.
    public IReadOnlyList<int> OntarioIncomeTaxYears => [.. _ontarioIncomeTax.Keys.Order()];

    // The years whose Quebec income tax file exists, ascending.
    public IReadOnlyList<int> QuebecIncomeTaxYears => [.. _quebecIncomeTax.Keys.Order()];

    // The payroll parameters of an employee outside Quebec, from data/<year>/federal/payroll.json.
    public FederalPayrollParameters FederalPayroll(int year) =>
        _federalPayroll.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Federal, PayrollReference.Subject)}: no such reference file.");

    // The payroll parameters of an employee in Quebec, from data/<year>/quebec/payroll.json and the rate in Quebec of
    // data/<year>/federal/payroll.json.
    public QuebecPayrollParameters QuebecPayroll(int year) =>
        _quebecPayroll.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Quebec, PayrollReference.Subject)}: no such reference file.");

    // The federal income tax parameters, from data/<year>/federal/income-tax.json.
    public FederalIncomeTaxParameters FederalIncomeTax(int year) =>
        _federalIncomeTax.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Federal, IncomeTaxReference.Subject)}: no such reference file.");

    // The Ontario income tax parameters, from data/<year>/ontario/income-tax.json.
    public OntarioIncomeTaxParameters OntarioIncomeTax(int year) =>
        _ontarioIncomeTax.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Ontario, IncomeTaxReference.Subject)}: no such reference file.");

    // The Quebec income tax parameters, from data/<year>/quebec/income-tax.json.
    public QuebecIncomeTaxParameters QuebecIncomeTax(int year) =>
        _quebecIncomeTax.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Quebec, IncomeTaxReference.Subject)}: no such reference file.");

    public static TaxationReference From(ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var federalPayroll = Translate(catalog, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.Federal, errors);
        var quebecPayroll = Translate(catalog, Jurisdiction.Quebec, PayrollReference.Subject, quebec => QuebecPayroll(catalog, quebec), errors);
        var federalIncomeTax = Translate(catalog, Jurisdiction.Federal, IncomeTaxReference.Subject, IncomeTaxReference.Federal, errors);
        var ontarioIncomeTax = Translate(catalog, Jurisdiction.Ontario, IncomeTaxReference.Subject, IncomeTaxReference.Ontario, errors);
        var quebecIncomeTax = Translate(catalog, Jurisdiction.Quebec, IncomeTaxReference.Subject, IncomeTaxReference.Quebec, errors);

        // The Quebec payroll reads $.ei of the federal file too: an error there is reported once.
        return errors.Count == 0
            ? new TaxationReference(federalPayroll, quebecPayroll, federalIncomeTax, ontarioIncomeTax, quebecIncomeTax)
            : throw new ReferenceDataException([.. errors.Distinct(StringComparer.Ordinal)]);
    }

    // The Quebec payroll of the year of the document, which also needs the federal payroll file of that year for employment insurance.
    private static QuebecPayrollParameters QuebecPayroll(ReferenceCatalog catalog, ReferenceDocument quebec) =>
        catalog.FindDocument(quebec.Year, Jurisdiction.Federal, PayrollReference.Subject) is { } federal
            ? PayrollReference.Quebec(quebec, federal)
            : throw new ReferenceDataException(
            [
                $"{quebec.File}: the payroll parameters of an employee in Quebec read $.ei.maximumInsurableEarnings and {PayrollReference.QuebecEmployeeRate} of {ReferenceCatalog.PathOf(quebec.Year, Jurisdiction.Federal, PayrollReference.Subject)}, which is missing.",
            ]);

    // The parameters of each year that has the file, its errors added to those of the other files.
    private static Dictionary<int, T> Translate<T>(
        ReferenceCatalog catalog, Jurisdiction jurisdiction, string subject, Func<ReferenceDocument, T> translate, List<string> errors)
    {
        var parameters = new Dictionary<int, T>();
        foreach (var year in catalog.Years)
        {
            if (catalog.FindDocument(year, jurisdiction, subject) is not { } document)
                continue;

            try
            {
                parameters.Add(year, translate(document));
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
            }
        }

        return parameters;
    }
}
