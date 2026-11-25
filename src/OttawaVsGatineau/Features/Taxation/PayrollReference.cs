using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of data/<year>/federal/payroll.json and data/<year>/quebec/payroll.json (format in data/README.md) into the payroll
// parameters of the domain, outside Quebec (Federal) and in Quebec (Quebec). It reads
// the values by their JSON path and fails with a ReferenceDataException that lists every error at once, each naming the file and the
// path at fault: a value missing, a value the domain refuses (an amount with more than two decimals, a rate outside [0, 1]), or a
// rule between values that the domain refuses (a basic exemption above the maximum), reported at the path of their group. Each method
// adds the cited values it reads to read, when given, those of both files for an employee in Quebec. The commuter of Gatineau
// (QuebecCommuter) and the reverse case (OntarioCommuter) read the same groups as those employees, and the values of the settlement files
// (data/<year>/federal/settlement.json, data/<year>/quebec/settlement.json) that reconcile their contributions on the T1 and the TP-1
// (task 2.4).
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

    // The paths of data/<year>/federal/payroll.json that the commuter of Gatineau reads too: the deduction of the enhanced
    // contributions to the CPP on the TP-1 (form LE-35).
    public const string CppQuebecDeductionRate = "$.cpp.quebecTaxTreatment.deductionRate";
    public const string CppQuebecSecondEnhancementDeductedShare = "$.cpp.quebecTaxTreatment.secondEnhancementDeductedShare";

    // The subject of the settlement files, and the paths of those files that the commuter and the reverse case read: the insurable
    // earnings at or under which EI is refunded (data/<year>/federal/settlement.json), and the work income under which no QPIP is
    // payable on an employment outside Quebec (data/<year>/quebec/settlement.json).
    public const string SettlementSubject = "settlement";
    public const string EiOverpaymentMinimumInsurableEarnings = "$.eiOverpayment.minimumInsurableEarnings";
    public const string QpipOutsideQuebecMinimumWorkIncome = "$.qpipOutsideQuebec.minimumWorkIncome";

    public static FederalPayrollParameters Federal(ReferenceDocument document, ICollection<ReferenceValue>? read = null)
    {
        ArgumentNullException.ThrowIfNull(document);
        Require(document, Jurisdiction.Federal, Subject, nameof(document));

        var reader = new ReferenceReader(document, read);
        var cpp = Cpp(reader);
        var ei = Ei(reader, reader.Money(MaximumInsurableEarnings), EmployeeRate);
        var parameters = reader.Build("$", () => new FederalPayrollParameters(document.Year, cpp!, ei!));

        return reader.Result(parameters);
    }

    // The parameters of an employee in Quebec: the QPP and the QPIP of data/<year>/quebec/payroll.json, and employment insurance at the
    // rate in Quebec of data/<year>/federal/payroll.json of the same year. The errors of both files are gathered, each naming its file.
    public static QuebecPayrollParameters Quebec(ReferenceDocument quebec, ReferenceDocument federal, ICollection<ReferenceValue>? read = null)
    {
        ArgumentNullException.ThrowIfNull(quebec);
        ArgumentNullException.ThrowIfNull(federal);
        Require(quebec, Jurisdiction.Quebec, Subject, nameof(quebec));
        Require(federal, Jurisdiction.Federal, Subject, nameof(federal));
        SameYear(quebec, federal, nameof(federal));

        var reader = new ReferenceReader(quebec, read);
        var qpp = Qpp(reader);
        var qpip = Qpip(reader);

        var federalReader = new ReferenceReader(federal, read);
        var ei = Ei(federalReader, federalReader.Money(MaximumInsurableEarnings), QuebecEmployeeRate);

        Gather(reader, federalReader);
        var parameters = reader.Build("$", () => new QuebecPayrollParameters(quebec.Year, qpp!, qpip!, ei!));
        return reader.Result(parameters);
    }

    // The parameters of the commuter of Gatineau, a resident of Quebec whose employer is outside Quebec: the CPP and EI at both rates of
    // data/<year>/federal/payroll.json, with the deduction of the CPP on the TP-1, the QPIP of data/<year>/quebec/payroll.json, and the
    // thresholds of both settlement files, all of the same year. The errors of the four files are gathered, each naming its file.
    public static QuebecCommuterPayrollParameters QuebecCommuter(
        ReferenceDocument federal,
        ReferenceDocument quebec,
        ReferenceDocument federalSettlement,
        ReferenceDocument quebecSettlement,
        ICollection<ReferenceValue>? read = null)
    {
        ArgumentNullException.ThrowIfNull(federal);
        ArgumentNullException.ThrowIfNull(quebec);
        ArgumentNullException.ThrowIfNull(federalSettlement);
        ArgumentNullException.ThrowIfNull(quebecSettlement);
        Require(federal, Jurisdiction.Federal, Subject, nameof(federal));
        Require(quebec, Jurisdiction.Quebec, Subject, nameof(quebec));
        Require(federalSettlement, Jurisdiction.Federal, SettlementSubject, nameof(federalSettlement));
        Require(quebecSettlement, Jurisdiction.Quebec, SettlementSubject, nameof(quebecSettlement));
        SameYear(federal, quebec, nameof(quebec));
        SameYear(federal, federalSettlement, nameof(federalSettlement));
        SameYear(federal, quebecSettlement, nameof(quebecSettlement));

        var reader = new ReferenceReader(federal, read);
        var cpp = Cpp(reader);
        var maximumInsurableEarnings = reader.Money(MaximumInsurableEarnings);
        var ei = Ei(reader, maximumInsurableEarnings, EmployeeRate);
        var quebecEi = Ei(reader, maximumInsurableEarnings, QuebecEmployeeRate);
        var cppQuebecDeductionRate = reader.Rate(CppQuebecDeductionRate);
        var cppQuebecSecondEnhancementDeductedShare = reader.Rate(CppQuebecSecondEnhancementDeductedShare);
        var cppQuebecTaxTreatment = reader.Build("$.cpp.quebecTaxTreatment", () =>
            new QppQuebecTaxTreatment(cppQuebecDeductionRate!, cppQuebecSecondEnhancementDeductedShare!));

        var quebecReader = new ReferenceReader(quebec, read);
        var qpip = Qpip(quebecReader);

        var federalSettlementReader = new ReferenceReader(federalSettlement, read);
        var minimumInsurableEarnings = federalSettlementReader.Money(EiOverpaymentMinimumInsurableEarnings);

        var quebecSettlementReader = new ReferenceReader(quebecSettlement, read);
        var qpipMinimumWorkIncome = quebecSettlementReader.Money(QpipOutsideQuebecMinimumWorkIncome);

        Gather(reader, quebecReader, federalSettlementReader, quebecSettlementReader);
        var parameters = reader.Build("$", () => new QuebecCommuterPayrollParameters(
            federal.Year, cpp!, ei!, quebecEi!, qpip!, cppQuebecTaxTreatment!, minimumInsurableEarnings!, qpipMinimumWorkIncome!));
        return reader.Result(parameters);
    }

    // The parameters of the reverse case, a resident outside Quebec whose employer is in Quebec: the QPP and the QPIP of
    // data/<year>/quebec/payroll.json, EI at both rates of data/<year>/federal/payroll.json, and the threshold of the T2204 of the
    // federal settlement file, all of the same year. The errors of the three files are gathered, each naming its file.
    public static OntarioCommuterPayrollParameters OntarioCommuter(
        ReferenceDocument quebec,
        ReferenceDocument federal,
        ReferenceDocument federalSettlement,
        ICollection<ReferenceValue>? read = null)
    {
        ArgumentNullException.ThrowIfNull(quebec);
        ArgumentNullException.ThrowIfNull(federal);
        ArgumentNullException.ThrowIfNull(federalSettlement);
        Require(quebec, Jurisdiction.Quebec, Subject, nameof(quebec));
        Require(federal, Jurisdiction.Federal, Subject, nameof(federal));
        Require(federalSettlement, Jurisdiction.Federal, SettlementSubject, nameof(federalSettlement));
        SameYear(quebec, federal, nameof(federal));
        SameYear(quebec, federalSettlement, nameof(federalSettlement));

        var reader = new ReferenceReader(quebec, read);
        var qpp = Qpp(reader);
        var qpip = Qpip(reader);

        var federalReader = new ReferenceReader(federal, read);
        var maximumInsurableEarnings = federalReader.Money(MaximumInsurableEarnings);
        var ei = Ei(federalReader, maximumInsurableEarnings, QuebecEmployeeRate);
        var outsideQuebecEi = Ei(federalReader, maximumInsurableEarnings, EmployeeRate);

        var federalSettlementReader = new ReferenceReader(federalSettlement, read);
        var minimumInsurableEarnings = federalSettlementReader.Money(EiOverpaymentMinimumInsurableEarnings);

        Gather(reader, federalReader, federalSettlementReader);
        var parameters = reader.Build("$", () => new OntarioCommuterPayrollParameters(
            quebec.Year, qpp!, ei!, qpip!, outsideQuebecEi!, minimumInsurableEarnings!));
        return reader.Result(parameters);
    }

    // The CPP of data/<year>/federal/payroll.json, with its federal tax treatment.
    private static CppParameters? Cpp(ReferenceReader reader)
    {
        var maximumPensionableEarnings = reader.Money(MaximumPensionableEarnings);
        var basicExemption = reader.Money(BasicExemption);
        var baseRate = reader.Rate(BaseRate);
        var firstEnhancementRate = reader.Rate(FirstEnhancementRate);
        var additionalMaximumPensionableEarnings = reader.Money(AdditionalMaximumPensionableEarnings);
        var secondEnhancementRate = reader.Rate(SecondEnhancementRate);
        var creditRate = reader.Rate(CreditRate);
        var deductionRate = reader.Rate(DeductionRate);
        var secondEnhancementDeductedShare = reader.Rate(SecondEnhancementDeductedShare);

        var taxTreatment = reader.Build("$.cpp.taxTreatment", () => new CppTaxTreatment(creditRate!, deductionRate!, secondEnhancementDeductedShare!));
        return reader.Build("$.cpp", () => new CppParameters(
            maximumPensionableEarnings!,
            basicExemption!,
            baseRate!,
            firstEnhancementRate!,
            additionalMaximumPensionableEarnings!,
            secondEnhancementRate!,
            taxTreatment!));
    }

    // Employment insurance of data/<year>/federal/payroll.json at the rate of that path, with its maximum read once by the caller.
    private static EiParameters? Ei(ReferenceReader reader, Money? maximumInsurableEarnings, string ratePath)
    {
        var employeeRate = reader.Rate(ratePath);
        return reader.Build("$.ei", () => new EiParameters(maximumInsurableEarnings!, employeeRate!));
    }

    // The QPP of data/<year>/quebec/payroll.json, with its federal and Quebec tax treatments.
    private static QppParameters? Qpp(ReferenceReader reader)
    {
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

        var qppFederalTaxTreatment = reader.Build("$.qpp.federalTaxTreatment", () =>
            new CppTaxTreatment(qppFederalCreditRate!, qppFederalDeductionRate!, qppFederalSecondEnhancementDeductedShare!));
        var qppQuebecTaxTreatment = reader.Build("$.qpp.quebecTaxTreatment", () =>
            new QppQuebecTaxTreatment(qppQuebecDeductionRate!, qppQuebecSecondEnhancementDeductedShare!));
        return reader.Build("$.qpp", () => new QppParameters(
            maximumPensionableEarnings!,
            basicExemption!,
            baseRate!,
            firstEnhancementRate!,
            additionalMaximumPensionableEarnings!,
            secondEnhancementRate!,
            qppFederalTaxTreatment!,
            qppQuebecTaxTreatment!));
    }

    // The QPIP of data/<year>/quebec/payroll.json, with the share that the federal income tax credits.
    private static QpipParameters? Qpip(ReferenceReader reader)
    {
        var qpipMaximumInsurableEarnings = reader.Money(QpipMaximumInsurableEarnings);
        var qpipEmployeeRate = reader.Rate(QpipEmployeeRate);
        var qpipFederalCreditShare = reader.Rate(QpipFederalCreditShare);
        return reader.Build("$.qpip", () => new QpipParameters(qpipMaximumInsurableEarnings!, qpipEmployeeRate!, qpipFederalCreditShare!));
    }

    private static void Require(ReferenceDocument document, Jurisdiction jurisdiction, string subject, string parameter)
    {
        if (document.Jurisdiction != jurisdiction || document.Subject != subject)
        {
            var path = ReferenceCatalog.PathOf(document.Year, jurisdiction, subject);
            var name = jurisdiction == Jurisdiction.Federal ? "federal" : jurisdiction.ToString();
            throw new ArgumentException($"{document.File} is not the {name} {subject} file: read {path}.", parameter);
        }
    }

    private static void SameYear(ReferenceDocument first, ReferenceDocument other, string parameter)
    {
        if (other.Year != first.Year)
            throw new ArgumentException($"{other.File} is not of the year of {first.File}: read {ReferenceCatalog.PathOf(first.Year, other.Jurisdiction, other.Subject)}.", parameter);
    }

    // The errors of every file read, each naming its file, before the parameters are built on the first.
    private static void Gather(ReferenceReader first, params ReferenceReader[] others)
    {
        if (others.Any(reader => reader.Errors.Count > 0))
            throw new ReferenceDataException([.. first.Errors, .. others.SelectMany(reader => reader.Errors)]);
    }
}
