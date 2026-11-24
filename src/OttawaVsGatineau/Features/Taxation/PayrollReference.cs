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

    // The paths that the parameters of an employee outside Quebec read. $.ei.quebecEmployeeRate (an employee in Quebec) is read by
    // the calculation that uses it.
    public const string MaximumPensionableEarnings = "$.cpp.maximumPensionableEarnings";
    public const string BasicExemption = "$.cpp.basicExemption";
    public const string BaseRate = "$.cpp.baseRate";
    public const string FirstEnhancementRate = "$.cpp.firstEnhancementRate";
    public const string AdditionalMaximumPensionableEarnings = "$.cpp.additionalMaximumPensionableEarnings";
    public const string SecondEnhancementRate = "$.cpp.secondEnhancementRate";
    public const string CreditRate = "$.cpp.taxTreatment.creditRate";
    public const string DeductionRate = "$.cpp.taxTreatment.deductionRate";
    public const string SecondEnhancementDeductedShare = "$.cpp.taxTreatment.secondEnhancementDeductedShare";
    public const string MaximumInsurableEarnings = "$.ei.maximumInsurableEarnings";
    public const string EmployeeRate = "$.ei.employeeRate";

    public static FederalPayrollParameters Federal(ReferenceDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != Jurisdiction.Federal || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the federal payroll file: read data/<year>/federal/{Subject}.json.", nameof(document));

        var reader = new ReferenceReader(document);
        var maximumPensionableEarnings = reader.Money(MaximumPensionableEarnings);
        var basicExemption = reader.Money(BasicExemption);
        var baseRate = reader.Rate(BaseRate);
        var firstEnhancementRate = reader.Rate(FirstEnhancementRate);
        var additionalMaximumPensionableEarnings = reader.Money(AdditionalMaximumPensionableEarnings);
        var secondEnhancementRate = reader.Rate(SecondEnhancementRate);
        var creditRate = reader.Rate(CreditRate);
        var deductionRate = reader.Rate(DeductionRate);
        var secondEnhancementDeductedShare = reader.Rate(SecondEnhancementDeductedShare);
        var maximumInsurableEarnings = reader.Money(MaximumInsurableEarnings);
        var employeeRate = reader.Rate(EmployeeRate);

        var taxTreatment = reader.Build("$.cpp.taxTreatment", () => new CppTaxTreatment(creditRate!, deductionRate!, secondEnhancementDeductedShare!));
        var cpp = reader.Build("$.cpp", () => new CppParameters(
            maximumPensionableEarnings!,
            basicExemption!,
            baseRate!,
            firstEnhancementRate!,
            additionalMaximumPensionableEarnings!,
            secondEnhancementRate!,
            taxTreatment!));
        var ei = reader.Build("$.ei", () => new EiParameters(maximumInsurableEarnings!, employeeRate!));
        var parameters = reader.Build("$", () => new FederalPayrollParameters(document.Year, cpp!, ei!));

        return reader.Result(parameters);
    }
}
