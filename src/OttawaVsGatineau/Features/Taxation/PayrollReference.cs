using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of data/<year>/federal/payroll.json and data/<year>/quebec/payroll.json (format in data/README.md) into the payroll
// parameters of the domain, outside Quebec (Federal) and in Quebec (Quebec). It reads
// the values by their JSON path and fails with a ReferenceDataException that lists every error at once, each naming the file and the
// path at fault: a value missing, a value the domain refuses (an amount with more than two decimals, a rate outside [0, 1]), or a
// rule between values that the domain refuses (a basic exemption above the maximum), reported at the path of their group. Each method
// adds the cited values it reads to read, when given, those of both files for an employee in Quebec.
public static class PayrollReference
{
    public const string Subject = "payroll";

    // The paths of data/<year>/federal/payroll.json that the parameters of an employee outside Quebec read.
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

    // The path of data/<year>/federal/payroll.json that the parameters of an employee in Quebec read, with $.ei.maximumInsurableEarnings.
    public const string QuebecEmployeeRate = "$.ei.quebecEmployeeRate";

    // The paths of data/<year>/quebec/payroll.json that the parameters of an employee in Quebec read, the tax treatments of the QPP
    // and of the QPIP included.
    public const string QppMaximumPensionableEarnings = "$.qpp.maximumPensionableEarnings";
    public const string QppBasicExemption = "$.qpp.basicExemption";
    public const string QppBaseRate = "$.qpp.baseRate";
    public const string QppFirstEnhancementRate = "$.qpp.firstEnhancementRate";
    public const string QppAdditionalMaximumPensionableEarnings = "$.qpp.additionalMaximumPensionableEarnings";
    public const string QppSecondEnhancementRate = "$.qpp.secondEnhancementRate";
    public const string QppFederalCreditRate = "$.qpp.federalTaxTreatment.creditRate";
    public const string QppFederalDeductionRate = "$.qpp.federalTaxTreatment.deductionRate";
    public const string QppFederalSecondEnhancementDeductedShare = "$.qpp.federalTaxTreatment.secondEnhancementDeductedShare";
    public const string QppQuebecDeductionRate = "$.qpp.quebecTaxTreatment.deductionRate";
    public const string QppQuebecSecondEnhancementDeductedShare = "$.qpp.quebecTaxTreatment.secondEnhancementDeductedShare";
    public const string QpipMaximumInsurableEarnings = "$.qpip.maximumInsurableEarnings";
    public const string QpipEmployeeRate = "$.qpip.employeeRate";
    public const string QpipFederalCreditShare = "$.qpip.federalTaxTreatment.creditShare";

    public static FederalPayrollParameters Federal(ReferenceDocument document, ICollection<ReferenceValue>? read = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != Jurisdiction.Federal || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the federal payroll file: read data/<year>/federal/{Subject}.json.", nameof(document));

        var reader = new ReferenceReader(document, read);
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

    // The parameters of an employee in Quebec: the QPP and the QPIP of data/<year>/quebec/payroll.json, and employment insurance at the
    // rate in Quebec of data/<year>/federal/payroll.json of the same year. The errors of both files are gathered, each naming its file.
    public static QuebecPayrollParameters Quebec(ReferenceDocument quebec, ReferenceDocument federal, ICollection<ReferenceValue>? read = null)
    {
        ArgumentNullException.ThrowIfNull(quebec);
        ArgumentNullException.ThrowIfNull(federal);
        if (quebec.Jurisdiction != Jurisdiction.Quebec || quebec.Subject != Subject)
            throw new ArgumentException($"{quebec.File} is not the Quebec payroll file: read data/<year>/quebec/{Subject}.json.", nameof(quebec));
        if (federal.Jurisdiction != Jurisdiction.Federal || federal.Subject != Subject)
            throw new ArgumentException($"{federal.File} is not the federal payroll file: read data/<year>/federal/{Subject}.json.", nameof(federal));
        if (federal.Year != quebec.Year)
            throw new ArgumentException($"{federal.File} is not of the year of {quebec.File}: read data/{quebec.Year}/federal/{Subject}.json.", nameof(federal));

        var reader = new ReferenceReader(quebec, read);
        var maximumPensionableEarnings = reader.Money(QppMaximumPensionableEarnings);
        var basicExemption = reader.Money(QppBasicExemption);
        var baseRate = reader.Rate(QppBaseRate);
        var firstEnhancementRate = reader.Rate(QppFirstEnhancementRate);
        var additionalMaximumPensionableEarnings = reader.Money(QppAdditionalMaximumPensionableEarnings);
        var secondEnhancementRate = reader.Rate(QppSecondEnhancementRate);
        var qppFederalCreditRate = reader.Rate(QppFederalCreditRate);
        var qppFederalDeductionRate = reader.Rate(QppFederalDeductionRate);
        var qppFederalSecondEnhancementDeductedShare = reader.Rate(QppFederalSecondEnhancementDeductedShare);
        var qppQuebecDeductionRate = reader.Rate(QppQuebecDeductionRate);
        var qppQuebecSecondEnhancementDeductedShare = reader.Rate(QppQuebecSecondEnhancementDeductedShare);
        var qpipMaximumInsurableEarnings = reader.Money(QpipMaximumInsurableEarnings);
        var qpipEmployeeRate = reader.Rate(QpipEmployeeRate);
        var qpipFederalCreditShare = reader.Rate(QpipFederalCreditShare);

        var qppFederalTaxTreatment = reader.Build("$.qpp.federalTaxTreatment", () =>
            new CppTaxTreatment(qppFederalCreditRate!, qppFederalDeductionRate!, qppFederalSecondEnhancementDeductedShare!));
        var qppQuebecTaxTreatment = reader.Build("$.qpp.quebecTaxTreatment", () =>
            new QppQuebecTaxTreatment(qppQuebecDeductionRate!, qppQuebecSecondEnhancementDeductedShare!));
        var qpp = reader.Build("$.qpp", () => new QppParameters(
            maximumPensionableEarnings!,
            basicExemption!,
            baseRate!,
            firstEnhancementRate!,
            additionalMaximumPensionableEarnings!,
            secondEnhancementRate!,
            qppFederalTaxTreatment!,
            qppQuebecTaxTreatment!));
        var qpip = reader.Build("$.qpip", () => new QpipParameters(qpipMaximumInsurableEarnings!, qpipEmployeeRate!, qpipFederalCreditShare!));

        var federalReader = new ReferenceReader(federal, read);
        var eiMaximumInsurableEarnings = federalReader.Money(MaximumInsurableEarnings);
        var quebecEmployeeRate = federalReader.Rate(QuebecEmployeeRate);
        var ei = federalReader.Build("$.ei", () => new EiParameters(eiMaximumInsurableEarnings!, quebecEmployeeRate!));

        if (federalReader.Errors.Count > 0)
            throw new ReferenceDataException([.. reader.Errors, .. federalReader.Errors]);

        var parameters = reader.Build("$", () => new QuebecPayrollParameters(quebec.Year, qpp!, qpip!, ei!));
        return reader.Result(parameters);
    }
}
