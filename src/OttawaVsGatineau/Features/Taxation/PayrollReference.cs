using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of data/<year>/federal/payroll.json (format in data/README.md) into the payroll parameters of the domain. It reads
// the values by their JSON path and fails with a ReferenceDataException that lists every error at once, each naming the file and the
// path at fault: a value missing, a value the domain refuses (an amount with more than two decimals, a rate outside [0, 1]), or a
// rule between values that the domain refuses (a basic exemption above the maximum), reported at the path of their group.
public static class PayrollReference
{
    public const string Subject = "payroll";

    // The paths that the parameters of an employee outside Quebec read. $.cpp.taxTreatment (the federal income tax) and
    // $.ei.quebecEmployeeRate (an employee in Quebec) are read by the calculations that use them.
    public const string MaximumPensionableEarnings = "$.cpp.maximumPensionableEarnings";
    public const string BasicExemption = "$.cpp.basicExemption";
    public const string BaseRate = "$.cpp.baseRate";
    public const string FirstEnhancementRate = "$.cpp.firstEnhancementRate";
    public const string AdditionalMaximumPensionableEarnings = "$.cpp.additionalMaximumPensionableEarnings";
    public const string SecondEnhancementRate = "$.cpp.secondEnhancementRate";
    public const string MaximumInsurableEarnings = "$.ei.maximumInsurableEarnings";
    public const string EmployeeRate = "$.ei.employeeRate";

    public static FederalPayrollParameters Federal(ReferenceDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != Jurisdiction.Federal || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the federal payroll file: read data/<year>/federal/{Subject}.json.", nameof(document));

        var reader = new Reader(document);
        var maximumPensionableEarnings = reader.Money(MaximumPensionableEarnings);
        var basicExemption = reader.Money(BasicExemption);
        var baseRate = reader.Rate(BaseRate);
        var firstEnhancementRate = reader.Rate(FirstEnhancementRate);
        var additionalMaximumPensionableEarnings = reader.Money(AdditionalMaximumPensionableEarnings);
        var secondEnhancementRate = reader.Rate(SecondEnhancementRate);
        var maximumInsurableEarnings = reader.Money(MaximumInsurableEarnings);
        var employeeRate = reader.Rate(EmployeeRate);

        var cpp = reader.Build("$.cpp", () => new CppParameters(
            maximumPensionableEarnings!,
            basicExemption!,
            baseRate!,
            firstEnhancementRate!,
            additionalMaximumPensionableEarnings!,
            secondEnhancementRate!));
        var ei = reader.Build("$.ei", () => new EiParameters(maximumInsurableEarnings!, employeeRate!));
        var parameters = reader.Build("$", () => new FederalPayrollParameters(document.Year, cpp!, ei!));

        return reader.Errors.Count == 0 ? parameters! : throw new ReferenceDataException(reader.Errors);
    }

    // Reads the values of one document and gathers its errors; a group is built only when every value it needs was read.
    private sealed class Reader(ReferenceDocument document)
    {
        private readonly List<string> _errors = [];

        private bool _complete = true;

        public IReadOnlyList<string> Errors => _errors;

        public Money? Money(string path) => Read(path, value => new Money(value));

        public Rate? Rate(string path) => Read(path, value => new Rate(value));

        public T? Build<T>(string path, Func<T> build) where T : class
        {
            if (!_complete)
                return null;

            try
            {
                return build();
            }
            catch (DomainException exception)
            {
                Error(path, exception.Message);
                _complete = false;
                return null;
            }
        }

        private T? Read<T>(string path, Func<decimal, T> build) where T : class
        {
            if (document.FindValue(path) is not { } cited)
            {
                Error(path, "value missing.");
                _complete = false;
                return null;
            }

            try
            {
                return build(cited.Value);
            }
            catch (DomainException exception)
            {
                Error(path, exception.Message);
                _complete = false;
                return null;
            }
        }

        private void Error(string path, string message) => _errors.Add($"{document.File}: {path}: {message}");
    }
}
