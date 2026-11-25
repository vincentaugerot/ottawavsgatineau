using System.Runtime.CompilerServices;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of the files that the cash flow of the commuters reads (task 2.5, format in data/README.md) into the parameters of the
// domain: the constants of the withholding formulas, data/<year>/<jurisdiction>/withholding.json, one per bracket of the income tax of
// the same jurisdiction, read with the parameters of the income tax and of the payroll that the withholdings reuse, and the values of
// the settlement files, data/<year>/federal/settlement.json and data/<year>/quebec/settlement.json: the transfer to Quebec, the
// instalments and the date of the Quebec balance. It reads the values by their JSON path and fails with a ReferenceDataException that
// lists every error of every file at once, each naming the file and the path at fault, and adds the cited values it reads to read,
// when given.
public static class WithholdingReference
{
    public const string Subject = "withholding";

    // The paths of data/<year>/<jurisdiction>/withholding.json.
    public const string TaxConstants = "$.taxConstants";

    // The paths of data/<year>/federal/settlement.json that the cash flow reads.
    public const string QuebecTaxTransferShare = "$.quebecTaxTransfer.maximumShare";
    public const string QuebecResidentInstalmentThreshold = "$.instalments.quebecResidentThreshold";
    public const string OtherResidentInstalmentThreshold = "$.instalments.otherResidentThreshold";
    public const string InstalmentDueDates = "$.instalments.dueDates";

    // The paths of data/<year>/quebec/settlement.json that the cash flow reads, with its due dates at the same path as the federal file.
    public const string QuebecInstalmentThreshold = "$.instalments.threshold";
    public const string BalanceDueDate = "$.balanceDueDate";

    public static string TaxConstant(int index) => $"{TaxConstants}[{index}]";

    // The cash flow of the commuter of Gatineau: its employer in Ontario withholds with the CPP and EI of the federal payroll file, the
    // federal and the Ontario income taxes and their constants; its returns read both settlement files. All of the same year.
    public static QuebecCommuterCashFlowParameters QuebecCommuter(
        ReferenceDocument federalWithholding,
        ReferenceDocument ontarioWithholding,
        ReferenceDocument federalIncomeTax,
        ReferenceDocument ontarioIncomeTax,
        ReferenceDocument federalPayroll,
        ReferenceDocument federalSettlement,
        ReferenceDocument quebecSettlement,
        ICollection<ReferenceValue>? read = null)
    {
        Require(federalWithholding, Jurisdiction.Federal, Subject, nameof(federalWithholding));
        Require(ontarioWithholding, Jurisdiction.Ontario, Subject, nameof(ontarioWithholding));
        Require(federalIncomeTax, Jurisdiction.Federal, IncomeTaxReference.Subject, nameof(federalIncomeTax));
        Require(ontarioIncomeTax, Jurisdiction.Ontario, IncomeTaxReference.Subject, nameof(ontarioIncomeTax));
        Require(federalPayroll, Jurisdiction.Federal, PayrollReference.Subject, nameof(federalPayroll));
        Require(federalSettlement, Jurisdiction.Federal, PayrollReference.SettlementSubject, nameof(federalSettlement));
        Require(quebecSettlement, Jurisdiction.Quebec, PayrollReference.SettlementSubject, nameof(quebecSettlement));
        var year = ontarioWithholding.Year;
        SameYear(ontarioWithholding, federalWithholding, federalIncomeTax, ontarioIncomeTax, federalPayroll, federalSettlement, quebecSettlement);

        var errors = new List<string>();
        var federal = Gathered(() => IncomeTaxReference.Federal(federalIncomeTax, read), errors);
        var ontario = Gathered(() => IncomeTaxReference.Ontario(ontarioIncomeTax, read), errors);
        var payroll = Gathered(() => PayrollReference.Federal(federalPayroll, read), errors);

        var federalReader = new ReferenceReader(federalWithholding, read);
        var federalConstants = Constants(federalReader);
        var ontarioReader = new ReferenceReader(ontarioWithholding, read);
        var ontarioConstants = Constants(ontarioReader);

        var federalSettlementReader = new ReferenceReader(federalSettlement, read);
        var share = federalSettlementReader.Rate(QuebecTaxTransferShare);
        var federalThreshold = federalSettlementReader.Money(QuebecResidentInstalmentThreshold);
        var federalDueDates = DueDates(federalSettlementReader, year);

        var quebecSettlementReader = new ReferenceReader(quebecSettlement, read);
        var quebecThreshold = quebecSettlementReader.Money(QuebecInstalmentThreshold);
        var quebecDueDates = DueDates(quebecSettlementReader, year);
        var balanceMonth = quebecSettlementReader.Number($"{BalanceDueDate}.month");
        var balanceDay = quebecSettlementReader.Number($"{BalanceDueDate}.day");

        // The brackets of each withholding are those of the income tax of its jurisdiction, reported at the path of the constants.
        var federalBrackets = federal is null ? null : federalReader.Build(TaxConstants, () => new WithholdingBrackets(federal.Brackets, federalConstants!));
        var ontarioBrackets = ontario is null ? null : ontarioReader.Build(TaxConstants, () => new WithholdingBrackets(ontario.Brackets, ontarioConstants!));
        var federalInstalments = federalSettlementReader.Build("$.instalments", () => new InstalmentSchedule(federalThreshold!, federalDueDates!));
        var quebecInstalments = quebecSettlementReader.Build("$.instalments", () => new InstalmentSchedule(quebecThreshold!, quebecDueDates!));
        var balanceDueDate = quebecSettlementReader.Build(BalanceDueDate, () => Box(Date(year + 1, balanceMonth!.Value, balanceDay!.Value)));

        errors.AddRange([.. federalReader.Errors, .. ontarioReader.Errors, .. federalSettlementReader.Errors, .. quebecSettlementReader.Errors]);
        if (errors.Count > 0 || federal is null || ontario is null || payroll is null)
            throw new ReferenceDataException(errors);

        var withholding = ontarioReader.Build("$", () => new OntarioEmployerWithholdingParameters(
            year, payroll.Cpp, payroll.Ei, federal, federalBrackets!, ontario, ontarioBrackets!));
        var parameters = ontarioReader.Build("$", () => new QuebecCommuterCashFlowParameters(
            year, withholding!, share!, federalInstalments!, quebecInstalments!, balanceDueDate!.Value));
        return ontarioReader.Result(parameters);
    }

    // The cash flow of the reverse case: its employer in Quebec withholds with the QPP and the QPIP of the Quebec payroll file, EI at the
    // rate in Quebec of the federal payroll file, the federal and the Quebec income taxes and their constants; its T1 reads the federal
    // settlement file. All of the same year.
    public static OntarioCommuterCashFlowParameters OntarioCommuter(
        ReferenceDocument federalWithholding,
        ReferenceDocument quebecWithholding,
        ReferenceDocument federalIncomeTax,
        ReferenceDocument quebecIncomeTax,
        ReferenceDocument quebecPayroll,
        ReferenceDocument federalPayroll,
        ReferenceDocument federalSettlement,
        ICollection<ReferenceValue>? read = null)
    {
        Require(federalWithholding, Jurisdiction.Federal, Subject, nameof(federalWithholding));
        Require(quebecWithholding, Jurisdiction.Quebec, Subject, nameof(quebecWithholding));
        Require(federalIncomeTax, Jurisdiction.Federal, IncomeTaxReference.Subject, nameof(federalIncomeTax));
        Require(quebecIncomeTax, Jurisdiction.Quebec, IncomeTaxReference.Subject, nameof(quebecIncomeTax));
        Require(quebecPayroll, Jurisdiction.Quebec, PayrollReference.Subject, nameof(quebecPayroll));
        Require(federalPayroll, Jurisdiction.Federal, PayrollReference.Subject, nameof(federalPayroll));
        Require(federalSettlement, Jurisdiction.Federal, PayrollReference.SettlementSubject, nameof(federalSettlement));
        var year = quebecWithholding.Year;
        SameYear(quebecWithholding, federalWithholding, federalIncomeTax, quebecIncomeTax, quebecPayroll, federalPayroll, federalSettlement);

        var errors = new List<string>();
        var federal = Gathered(() => IncomeTaxReference.Federal(federalIncomeTax, read), errors);
        var quebec = Gathered(() => IncomeTaxReference.Quebec(quebecIncomeTax, read), errors);
        var payroll = Gathered(() => PayrollReference.Quebec(quebecPayroll, federalPayroll, read), errors);

        var federalReader = new ReferenceReader(federalWithholding, read);
        var federalConstants = Constants(federalReader);
        var quebecReader = new ReferenceReader(quebecWithholding, read);
        var quebecConstants = Constants(quebecReader);

        var settlementReader = new ReferenceReader(federalSettlement, read);
        var threshold = settlementReader.Money(OtherResidentInstalmentThreshold);
        var dueDates = DueDates(settlementReader, year);

        var federalBrackets = federal is null ? null : federalReader.Build(TaxConstants, () => new WithholdingBrackets(federal.Brackets, federalConstants!));
        var quebecBrackets = quebec is null ? null : quebecReader.Build(TaxConstants, () => new WithholdingBrackets(quebec.Brackets, quebecConstants!));
        var instalments = settlementReader.Build("$.instalments", () => new InstalmentSchedule(threshold!, dueDates!));

        errors.AddRange([.. federalReader.Errors, .. quebecReader.Errors, .. settlementReader.Errors]);
        if (errors.Count > 0 || federal is null || quebec is null || payroll is null)
            throw new ReferenceDataException(errors);

        var withholding = quebecReader.Build("$", () => new QuebecEmployerWithholdingParameters(
            year, payroll.Qpp, payroll.Ei, payroll.Qpip, federal, federalBrackets!, quebec, quebecBrackets!));
        var parameters = quebecReader.Build("$", () => new OntarioCommuterCashFlowParameters(year, withholding!, instalments!));
        return quebecReader.Result(parameters);
    }

    // The constants of the file, one per item of its list.
    private static Money[]? Constants(ReferenceReader reader)
    {
        var constants = Enumerable.Range(0, reader.Count(TaxConstants)).Select(index => reader.Money(TaxConstant(index))).ToArray();
        return constants.Any(constant => constant is null) ? null : [.. constants!];
    }

    // The due dates of the instalments of the year, each a month and a day of the year.
    private static DateOnly[]? DueDates(ReferenceReader reader, int year)
    {
        var dates = new List<DateOnly>();
        var count = reader.Count(InstalmentDueDates);
        for (var index = 0; index < count; index++)
        {
            var path = $"{InstalmentDueDates}[{index}]";
            var month = reader.Number($"{path}.month");
            var day = reader.Number($"{path}.day");
            if (reader.Build(path, () => Box(Date(year, month!.Value, day!.Value))) is { } date)
                dates.Add(date.Value);
        }

        return reader.Errors.Count == 0 ? [.. dates] : null;
    }

    // The day of that month of the year, or a DomainException for a month or a day that it does not have, such as February 30.
    private static DateOnly Date(int year, decimal month, decimal day)
    {
        if (decimal.Truncate(month) != month || month is < 1 or > 12)
            throw new DomainException($"The month {month} is not a month from 1 to 12.");
        if (decimal.Truncate(day) != day || day < 1 || day > DateTime.DaysInMonth(year, (int)month))
            throw new DomainException($"The day {day} is not a day of the month {month} of {year}.");
        return new DateOnly(year, (int)month, (int)day);
    }

    // A date as a reference, which ReferenceReader.Build builds.
    private static StrongBox<DateOnly> Box(DateOnly date) => new(date);

    // The parameters of another translation, or null with its errors added to those of the others.
    private static T? Gathered<T>(Func<T> translate, List<string> errors) where T : class
    {
        try
        {
            return translate();
        }
        catch (ReferenceDataException exception)
        {
            errors.AddRange(exception.Errors);
            return null;
        }
    }

    private static void Require(ReferenceDocument document, Jurisdiction jurisdiction, string subject, string parameter)
    {
        ArgumentNullException.ThrowIfNull(document, parameter);
        if (document.Jurisdiction != jurisdiction || document.Subject != subject)
            throw new ArgumentException($"{document.File} is not the {subject} file of {jurisdiction}: read {ReferenceCatalog.PathOf(document.Year, jurisdiction, subject)}.", parameter);
    }

    private static void SameYear(ReferenceDocument first, params ReferenceDocument[] others)
    {
        foreach (var other in others.Where(other => other.Year != first.Year))
            throw new ArgumentException($"{other.File} is not of the year of {first.File}: read {ReferenceCatalog.PathOf(first.Year, other.Jurisdiction, other.Subject)}.", nameof(others));
    }
}
