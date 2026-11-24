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

    private TaxationReference(IReadOnlyDictionary<int, FederalPayrollParameters> federalPayroll) =>
        _federalPayroll = federalPayroll;

    // The years whose federal payroll file exists, ascending.
    public IReadOnlyList<int> FederalPayrollYears => [.. _federalPayroll.Keys.Order()];

    // The payroll parameters of an employee outside Quebec, from data/<year>/federal/payroll.json.
    public FederalPayrollParameters FederalPayroll(int year) =>
        _federalPayroll.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Federal, PayrollReference.Subject)}: no such reference file.");

    public static TaxationReference From(ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var federalPayroll = new Dictionary<int, FederalPayrollParameters>();
        foreach (var year in catalog.Years)
        {
            if (catalog.FindDocument(year, Jurisdiction.Federal, PayrollReference.Subject) is not { } document)
                continue;

            try
            {
                federalPayroll.Add(year, PayrollReference.Federal(document));
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
            }
        }

        return errors.Count == 0 ? new TaxationReference(federalPayroll) : throw new ReferenceDataException(errors);
    }
}
