using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The parameters of the domain of Taxation for every year of the reference catalog, translated once, when the application starts
// (AddTaxationModule, AddSingletonBuiltAtStart): data that the domain refuses, such as a rate outside [0, 1] or a missing value, throw a
// ReferenceDataException that lists every error of every file, and the application never starts on them. A year without one of the
// files of Taxation has no parameters of that file: asking for them throws a KeyNotFoundException that names the file. It keeps the
// cited values each file was translated from, which give the confidence of the lines that the parameters compute. The payroll of the
// commuter of Gatineau and of the reverse case (task 2.4) are translated for each year whose settlement file of their reconciliation
// exists: data/<year>/quebec/settlement.json for the commuter, data/<year>/federal/settlement.json for the reverse case. Their cash flow
// (task 2.5) is translated for each year whose withholding file of their employer exists: data/<year>/ontario/withholding.json for the
// commuter, data/<year>/quebec/withholding.json for the reverse case, each with the other files it reads. The parameters of a couple
// (task 2.8) are translated for each year whose federal and Ontario income tax files both exist, from $.spouseAmount of each, and so are
// the amounts for the children (task 2.14), from $.eligibleDependantAmount of each and $.taxReduction.dependantChildAmount of Ontario.
// The sales taxes on the household basket (task 3.9) are translated for each year whose data/<year>/federal/household-spending.json
// exists, with the three sales-tax.json of that year, which it needs (SalesTaxReference).
public sealed class TaxationReference
{
    private readonly IReadOnlyDictionary<int, Translated<FederalPayrollParameters>> _federalPayroll;

    private readonly IReadOnlyDictionary<int, Translated<QuebecPayrollParameters>> _quebecPayroll;

    private readonly IReadOnlyDictionary<int, Translated<FederalIncomeTaxParameters>> _federalIncomeTax;

    private readonly IReadOnlyDictionary<int, Translated<OntarioIncomeTaxParameters>> _ontarioIncomeTax;

    private readonly IReadOnlyDictionary<int, Translated<QuebecIncomeTaxParameters>> _quebecIncomeTax;

    private readonly IReadOnlyDictionary<int, Translated<QuebecCommuterPayrollParameters>> _quebecCommuterPayroll;

    private readonly IReadOnlyDictionary<int, Translated<OntarioCommuterPayrollParameters>> _ontarioCommuterPayroll;

    private readonly IReadOnlyDictionary<int, Translated<QuebecCommuterCashFlowParameters>> _quebecCommuterCashFlow;

    private readonly IReadOnlyDictionary<int, Translated<OntarioCommuterCashFlowParameters>> _ontarioCommuterCashFlow;

    private readonly IReadOnlyDictionary<int, Translated<CoupleTranslation>> _couple;

    private readonly IReadOnlyDictionary<int, Translated<DependantTranslation>> _dependants;

    private readonly IReadOnlyDictionary<int, Translated<SalesTaxTranslation>> _salesTax;

    private TaxationReference(
        IReadOnlyDictionary<int, Translated<FederalPayrollParameters>> federalPayroll,
        IReadOnlyDictionary<int, Translated<QuebecPayrollParameters>> quebecPayroll,
        IReadOnlyDictionary<int, Translated<FederalIncomeTaxParameters>> federalIncomeTax,
        IReadOnlyDictionary<int, Translated<OntarioIncomeTaxParameters>> ontarioIncomeTax,
        IReadOnlyDictionary<int, Translated<QuebecIncomeTaxParameters>> quebecIncomeTax,
        IReadOnlyDictionary<int, Translated<QuebecCommuterPayrollParameters>> quebecCommuterPayroll,
        IReadOnlyDictionary<int, Translated<OntarioCommuterPayrollParameters>> ontarioCommuterPayroll,
        IReadOnlyDictionary<int, Translated<QuebecCommuterCashFlowParameters>> quebecCommuterCashFlow,
        IReadOnlyDictionary<int, Translated<OntarioCommuterCashFlowParameters>> ontarioCommuterCashFlow,
        IReadOnlyDictionary<int, Translated<CoupleTranslation>> couple,
        IReadOnlyDictionary<int, Translated<DependantTranslation>> dependants,
        IReadOnlyDictionary<int, Translated<SalesTaxTranslation>> salesTax)
    {
        _federalPayroll = federalPayroll;
        _quebecPayroll = quebecPayroll;
        _federalIncomeTax = federalIncomeTax;
        _ontarioIncomeTax = ontarioIncomeTax;
        _quebecIncomeTax = quebecIncomeTax;
        _quebecCommuterPayroll = quebecCommuterPayroll;
        _ontarioCommuterPayroll = ontarioCommuterPayroll;
        _quebecCommuterCashFlow = quebecCommuterCashFlow;
        _ontarioCommuterCashFlow = ontarioCommuterCashFlow;
        _couple = couple;
        _dependants = dependants;
        _salesTax = salesTax;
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

    // The years whose payroll of the commuter of Gatineau was translated (the Quebec settlement file with both payroll files), ascending.
    public IReadOnlyList<int> QuebecCommuterPayrollYears => [.. _quebecCommuterPayroll.Keys.Order()];

    // The years whose payroll of the reverse case was translated (the federal settlement file with both payroll files), ascending.
    public IReadOnlyList<int> OntarioCommuterPayrollYears => [.. _ontarioCommuterPayroll.Keys.Order()];

    // The years whose seven files exist, ascending: those for which the taxes and contributions of a resident of Ontario and of a
    // resident of Quebec can all be computed, their employer on their side of the river or on the other (task 2.4).
    public IReadOnlyList<int> TaxesAndContributionsYears =>
    [
        .. FederalPayrollYears.Intersect(QuebecPayrollYears).Intersect(FederalIncomeTaxYears).Intersect(OntarioIncomeTaxYears)
            .Intersect(QuebecIncomeTaxYears).Intersect(QuebecCommuterPayrollYears).Intersect(OntarioCommuterPayrollYears),
    ];

    // The years whose cash flow of the commuter of Gatineau and of the reverse case were both translated (task 2.5): the three withholding
    // files, data/<year>/federal/withholding.json, data/<year>/ontario/withholding.json and data/<year>/quebec/withholding.json, with the
    // files of the taxes and contributions that they read, ascending.
    public IReadOnlyList<int> CommuterCashFlowYears => [.. _quebecCommuterCashFlow.Keys.Intersect(_ontarioCommuterCashFlow.Keys).Order()];

    // The years whose parameters of a couple were translated (the federal and the Ontario income tax files, task 2.8), ascending.
    public IReadOnlyList<int> CoupleYears => [.. _couple.Keys.Order()];

    // What a couple adds to the income tax of its adults: the federal and the Ontario amounts for a spouse, from $.spouseAmount of
    // data/<year>/federal/income-tax.json and data/<year>/ontario/income-tax.json.
    public CoupleParameters Couple(int year) => Find(_couple, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Parameters.Parameters;

    // The cited values that a couple of residents of Ontario adds to those of the situation of each adult in that year: both amounts for
    // a spouse. A KeyNotFoundException that names the file when one of them is missing.
    public IReadOnlyList<CitedValue> OntarioCoupleValues(int year) => [.. Find(_couple, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Values];

    // The cited values that a couple of residents of Quebec adds to those of the situation of each adult in that year: the federal
    // amount for a spouse; the transfer of the Quebec credits has no cited value of its own (task 2.6). A KeyNotFoundException that
    // names the file when it is missing.
    public IReadOnlyList<CitedValue> QuebecCoupleValues(int year) => Find(_couple, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Parameters.Federal;

    // The years whose amounts for the children were translated (the federal and the Ontario income tax files, task 2.14), ascending.
    public IReadOnlyList<int> DependantYears => [.. _dependants.Keys.Order()];

    // What the children of a household add to the income tax of its adults: the federal and the Ontario amounts for an eligible
    // dependant, from $.eligibleDependantAmount of data/<year>/federal/income-tax.json and data/<year>/ontario/income-tax.json, and the
    // part of the Ontario tax reduction for each dependent child, from $.taxReduction.dependantChildAmount of the Ontario file.
    public DependantParameters Dependants(int year) => FindDependants(year).Parameters;

    // The cited values that a parent without spouse of Ontario adds to those of its situation in that year: both amounts for an eligible
    // dependant. A KeyNotFoundException that names the file when one of them is missing.
    public IReadOnlyList<CitedValue> OntarioSingleParentValues(int year) => [.. FindDependants(year).Federal, .. FindDependants(year).OntarioEligibleDependant];

    // The cited values that a parent without spouse of Quebec adds to those of its situation in that year: the federal amount for an
    // eligible dependant; Quebec has no amount of its own for it (task 2.9).
    public IReadOnlyList<CitedValue> QuebecSingleParentValues(int year) => FindDependants(year).Federal;

    // The cited values that the children under 19 of a household of Ontario add to its income taxes in that year: the part of the Ontario
    // tax reduction for each dependent child.
    public IReadOnlyList<CitedValue> OntarioChildrenValues(int year) => FindDependants(year).OntarioChild;

    // The years whose sales taxes on the household basket were translated (the household spending and the three sales tax files, task
    // 3.9), ascending.
    public IReadOnlyList<int> SalesTaxYears => [.. _salesTax.Keys.Order()];

    // The sales taxes on the household basket of that year: the basket of data/<year>/federal/household-spending.json and the rates and
    // rules of the three sales-tax.json.
    public SalesTaxParameters SalesTax(int year) => FindSalesTax(year).Parameters;

    // The cited values of the household basket of that year, each with the quintile or the type of household it belongs to: a household
    // reads those of every basket, of the two quintiles that frame its income and of its type on the categories of the children it takes
    // from it. A KeyNotFoundException that names the file when it is missing.
    public IReadOnlyList<BasketValue> SalesTaxBasketValues(int year) => FindSalesTax(year).Basket;

    // The cited values that the sales taxes of Ottawa read in that year: the HST and its point-of-sale rebates.
    public IReadOnlyList<CitedValue> OttawaSalesTaxValues(int year) => FindSalesTax(year).Ottawa;

    // The cited values that the sales taxes of Gatineau read in that year: the GST, the QST, that of the books, and the rates of the QST
    // of the other paper articles with the month and the day of each bound of their periods that names its day.
    public IReadOnlyList<CitedValue> GatineauSalesTaxValues(int year) => FindSalesTax(year).Gatineau;

    // What the cash flow of the commuter of Gatineau reads: the withholdings of its employer in Ontario and its settlement, translated
    // with data/<year>/ontario/withholding.json.
    public QuebecCommuterCashFlowParameters QuebecCommuterCashFlow(int year) =>
        Find(_quebecCommuterCashFlow, year, Jurisdiction.Ontario, WithholdingReference.Subject).Parameters;

    // What the cash flow of the reverse case reads: the withholdings of its employer in Quebec and its settlement, translated with
    // data/<year>/quebec/withholding.json.
    public OntarioCommuterCashFlowParameters OntarioCommuterCashFlow(int year) =>
        Find(_ontarioCommuterCashFlow, year, Jurisdiction.Quebec, WithholdingReference.Subject).Parameters;

    // The cited values that the cash flow of the commuter of Gatineau reads in that year, whose citations give its confidence: those of
    // its taxes and contributions, whose balances it settles, then those that the withholdings of its employer in Ontario and its
    // settlement read: both withholding files, the Ontario income tax but the low-income tax credit, which no withholding reads, and the
    // values of both settlement files. A KeyNotFoundException that names the file when one of them is missing.
    public IReadOnlyList<CitedValue> QuebecCommuterCashFlowValues(int year) =>
    [
        .. QuebecCommuterValues(year),
        .. Find(_quebecCommuterCashFlow, year, Jurisdiction.Ontario, WithholdingReference.Subject).Read
            .Where(value => !value.Path.StartsWith(IncomeTaxReference.LowIncomeTaxCredit + ".", StringComparison.Ordinal))
            .Select(value => value.Value),
    ];

    // The cited values that the cash flow of the reverse case reads in that year, whose citations give its confidence: those of its taxes
    // and contributions, then those that the withholdings of its employer in Quebec and its T1 read: both withholding files, the Quebec
    // abatement of the federal tax withheld, the Quebec income tax but the amount for a person living alone, which the employer does not
    // know without a TP-1015.3, and the instalments of the federal settlement file. A KeyNotFoundException that names the file when one
    // of them is missing.
    public IReadOnlyList<CitedValue> OntarioCommuterCashFlowValues(int year) =>
    [
        .. OntarioCommuterValues(year),
        .. Find(_ontarioCommuterCashFlow, year, Jurisdiction.Quebec, WithholdingReference.Subject).Read
            .Where(value => !value.Path.StartsWith(IncomeTaxReference.LivingAloneAmount + ".", StringComparison.Ordinal)
                && value.Path is not (PayrollReference.QppQuebecDeductionRate or PayrollReference.QppQuebecSecondEnhancementDeductedShare))
            .Select(value => value.Value),
    ];

    // The payroll parameters of an employee outside Quebec, from data/<year>/federal/payroll.json.
    public FederalPayrollParameters FederalPayroll(int year) =>
        Find(_federalPayroll, year, Jurisdiction.Federal, PayrollReference.Subject).Parameters;

    // The payroll parameters of an employee in Quebec, from data/<year>/quebec/payroll.json and the rate in Quebec of
    // data/<year>/federal/payroll.json.
    public QuebecPayrollParameters QuebecPayroll(int year) =>
        Find(_quebecPayroll, year, Jurisdiction.Quebec, PayrollReference.Subject).Parameters;

    // The payroll parameters of the commuter of Gatineau, a resident of Quebec whose employer is outside Quebec: from
    // data/<year>/federal/payroll.json, the QPIP of data/<year>/quebec/payroll.json and both settlement files.
    public QuebecCommuterPayrollParameters QuebecCommuterPayroll(int year) =>
        Find(_quebecCommuterPayroll, year, Jurisdiction.Quebec, PayrollReference.SettlementSubject).Parameters;

    // The payroll parameters of the reverse case, a resident outside Quebec whose employer is in Quebec: from
    // data/<year>/quebec/payroll.json, employment insurance of data/<year>/federal/payroll.json and the federal settlement file.
    public OntarioCommuterPayrollParameters OntarioCommuterPayroll(int year) =>
        Find(_ontarioCommuterPayroll, year, Jurisdiction.Federal, PayrollReference.SettlementSubject).Parameters;

    // The federal income tax parameters, from data/<year>/federal/income-tax.json.
    public FederalIncomeTaxParameters FederalIncomeTax(int year) =>
        Find(_federalIncomeTax, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Parameters;

    // The Ontario income tax parameters, from data/<year>/ontario/income-tax.json.
    public OntarioIncomeTaxParameters OntarioIncomeTax(int year) =>
        Find(_ontarioIncomeTax, year, Jurisdiction.Ontario, IncomeTaxReference.Subject).Parameters;

    // The Quebec income tax parameters, from data/<year>/quebec/income-tax.json.
    public QuebecIncomeTaxParameters QuebecIncomeTax(int year) =>
        Find(_quebecIncomeTax, year, Jurisdiction.Quebec, IncomeTaxReference.Subject).Parameters;

    // Every parameter of the taxes and contributions of that year (task 3.5): those of the payroll, of the income taxes, of the cash flow
    // of each commuter, of a couple and of the dependants, and the sales taxes (task 3.9), which the household budget of the year holds. A
    // KeyNotFoundException that names the file when one of them is missing: a year of TaxesAndContributionsYears, CommuterCashFlowYears,
    // CoupleYears, DependantYears and SalesTaxYears has them all.
    public TaxationParameters Parameters(int year) => new(
        year,
        FederalPayroll(year),
        FederalIncomeTax(year),
        OntarioIncomeTax(year),
        QuebecPayroll(year),
        QuebecIncomeTax(year),
        QuebecCommuterPayroll(year),
        OntarioCommuterPayroll(year),
        QuebecCommuterCashFlow(year),
        OntarioCommuterCashFlow(year),
        Couple(year),
        Dependants(year),
        SalesTax(year));

    // The cited values that the taxes and contributions of a resident of Ontario, employee outside Quebec, read in that year, whose
    // citations give the confidence of their line: those of the federal payroll, of the federal income tax but the rate of the Quebec
    // abatement, and of the Ontario income tax. A KeyNotFoundException that names the file when one of them is missing.
    public IReadOnlyList<CitedValue> OntarioResidentValues(int year) =>
    [
        .. Find(_federalPayroll, year, Jurisdiction.Federal, PayrollReference.Subject).Values,
        .. Find(_federalIncomeTax, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Read
            .Where(value => value.Path != IncomeTaxReference.QuebecAbatementRate)
            .Select(value => value.Value),
        .. Find(_ontarioIncomeTax, year, Jurisdiction.Ontario, IncomeTaxReference.Subject).Values,
    ];

    // The cited values that the taxes and contributions of a resident of Quebec, employee in Quebec, read in that year, whose
    // citations give the confidence of their line: those of the Quebec payroll, employment insurance at the rate in Quebec of the
    // federal payroll file included, of the federal income tax and of the Quebec income tax. A KeyNotFoundException that names the file
    // when one of them is missing.
    public IReadOnlyList<CitedValue> QuebecResidentValues(int year) =>
    [
        .. Find(_quebecPayroll, year, Jurisdiction.Quebec, PayrollReference.Subject).Values,
        .. Find(_federalIncomeTax, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Values,
        .. Find(_quebecIncomeTax, year, Jurisdiction.Quebec, IncomeTaxReference.Subject).Values,
    ];

    // The cited values that the taxes and contributions of the commuter of Gatineau read in that year, whose citations give the
    // confidence of their line: those of its payroll (the CPP and EI of the federal payroll file, the deduction of the CPP on the TP-1,
    // the QPIP of the Quebec payroll file and both thresholds of the settlement files), of the federal income tax, the Quebec
    // abatement included, and of the Quebec income tax. A KeyNotFoundException that names the file when one of them is missing.
    public IReadOnlyList<CitedValue> QuebecCommuterValues(int year) =>
    [
        .. Find(_quebecCommuterPayroll, year, Jurisdiction.Quebec, PayrollReference.SettlementSubject).Values,
        .. Find(_federalIncomeTax, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Values,
        .. Find(_quebecIncomeTax, year, Jurisdiction.Quebec, IncomeTaxReference.Subject).Values,
    ];

    // The cited values that the taxes and contributions of the reverse case read in that year, whose citations give the confidence of
    // their line: those of its payroll (the QPP and its federal tax treatment, the QPIP, EI at both rates and the threshold of the
    // T2204), but the Quebec tax treatment of the QPP, which a resident outside Quebec never reads, of the federal income tax but the
    // rate of the Quebec abatement, and of the Ontario income tax. A KeyNotFoundException that names the file when one of them is
    // missing.
    public IReadOnlyList<CitedValue> OntarioCommuterValues(int year) =>
    [
        .. Find(_ontarioCommuterPayroll, year, Jurisdiction.Federal, PayrollReference.SettlementSubject).Read
            .Where(value => value.Path is not (PayrollReference.QppQuebecDeductionRate or PayrollReference.QppQuebecSecondEnhancementDeductedShare))
            .Select(value => value.Value),
        .. Find(_federalIncomeTax, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Read
            .Where(value => value.Path != IncomeTaxReference.QuebecAbatementRate)
            .Select(value => value.Value),
        .. Find(_ontarioIncomeTax, year, Jurisdiction.Ontario, IncomeTaxReference.Subject).Values,
    ];

    public static TaxationReference From(ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var federalPayroll = Translate(catalog, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.Federal, errors);
        var quebecPayroll = Translate(catalog, Jurisdiction.Quebec, PayrollReference.Subject, (quebec, read) => QuebecPayroll(catalog, quebec, read), errors);
        var federalIncomeTax = Translate(catalog, Jurisdiction.Federal, IncomeTaxReference.Subject, IncomeTaxReference.Federal, errors);
        var ontarioIncomeTax = Translate(catalog, Jurisdiction.Ontario, IncomeTaxReference.Subject, IncomeTaxReference.Ontario, errors);
        var quebecIncomeTax = Translate(catalog, Jurisdiction.Quebec, IncomeTaxReference.Subject, IncomeTaxReference.Quebec, errors);
        var quebecCommuterPayroll = Translate(
            catalog, Jurisdiction.Quebec, PayrollReference.SettlementSubject, (settlement, read) => QuebecCommuterPayroll(catalog, settlement, read), errors);
        var ontarioCommuterPayroll = Translate(
            catalog, Jurisdiction.Federal, PayrollReference.SettlementSubject, (settlement, read) => OntarioCommuterPayroll(catalog, settlement, read), errors);

        var quebecCommuterCashFlow = Translate(
            catalog, Jurisdiction.Ontario, WithholdingReference.Subject, (withholding, read) => QuebecCommuterCashFlow(catalog, withholding, read), errors);
        var ontarioCommuterCashFlow = Translate(
            catalog, Jurisdiction.Quebec, WithholdingReference.Subject, (withholding, read) => OntarioCommuterCashFlow(catalog, withholding, read), errors);

        var couple = Translate(
            catalog,
            Jurisdiction.Federal,
            IncomeTaxReference.Subject,
            (federal, read) => Couple(catalog, federal, read),
            errors,
            year => catalog.FindDocument(year, Jurisdiction.Ontario, IncomeTaxReference.Subject) is not null);

        var dependants = Translate(
            catalog,
            Jurisdiction.Federal,
            IncomeTaxReference.Subject,
            (federal, read) => Dependants(catalog, federal, read),
            errors,
            year => catalog.FindDocument(year, Jurisdiction.Ontario, IncomeTaxReference.Subject) is not null);

        var salesTax = Translate(
            catalog, Jurisdiction.Federal, SalesTaxReference.SpendingSubject, (spending, read) => SalesTax(catalog, spending, read), errors);

        // The payroll of the commuters reads the payroll files too, as the Quebec payroll reads $.ei of the federal file: an error there
        // is reported once.
        return errors.Count == 0
            ? new TaxationReference(
                federalPayroll, quebecPayroll, federalIncomeTax, ontarioIncomeTax, quebecIncomeTax, quebecCommuterPayroll, ontarioCommuterPayroll,
                quebecCommuterCashFlow, ontarioCommuterCashFlow, couple, dependants, salesTax)
            : throw new ReferenceDataException([.. errors.Distinct(StringComparer.Ordinal)]);
    }

    // The payroll of the commuter of Gatineau of the year of the Quebec settlement file, which also needs both payroll files and the
    // federal settlement file of that year.
    private static QuebecCommuterPayrollParameters QuebecCommuterPayroll(ReferenceCatalog catalog, ReferenceDocument quebecSettlement, ICollection<ReferenceValue> read)
    {
        var federal = Required(catalog, quebecSettlement, Jurisdiction.Federal, PayrollReference.Subject, "the payroll parameters of the commuter of Gatineau");
        var quebec = Required(catalog, quebecSettlement, Jurisdiction.Quebec, PayrollReference.Subject, "the payroll parameters of the commuter of Gatineau");
        var federalSettlement = Required(catalog, quebecSettlement, Jurisdiction.Federal, PayrollReference.SettlementSubject, "the payroll parameters of the commuter of Gatineau");
        return PayrollReference.QuebecCommuter(federal, quebec, federalSettlement, quebecSettlement, read);
    }

    // The payroll of the reverse case of the year of the federal settlement file, which also needs both payroll files of that year.
    private static OntarioCommuterPayrollParameters OntarioCommuterPayroll(ReferenceCatalog catalog, ReferenceDocument federalSettlement, ICollection<ReferenceValue> read)
    {
        var quebec = Required(catalog, federalSettlement, Jurisdiction.Quebec, PayrollReference.Subject, "the payroll parameters of the reverse case");
        var federal = Required(catalog, federalSettlement, Jurisdiction.Federal, PayrollReference.Subject, "the payroll parameters of the reverse case");
        return PayrollReference.OntarioCommuter(quebec, federal, federalSettlement, read);
    }

    // The cash flow of the commuter of Gatineau of the year of the Ontario withholding file, which also needs the federal withholding file,
    // the federal and the Ontario income tax files, the federal payroll file and both settlement files of that year.
    private static QuebecCommuterCashFlowParameters QuebecCommuterCashFlow(ReferenceCatalog catalog, ReferenceDocument ontarioWithholding, ICollection<ReferenceValue> read)
    {
        const string what = "the cash flow of the commuter of Gatineau";
        return WithholdingReference.QuebecCommuter(
            Required(catalog, ontarioWithholding, Jurisdiction.Federal, WithholdingReference.Subject, what),
            ontarioWithholding,
            Required(catalog, ontarioWithholding, Jurisdiction.Federal, IncomeTaxReference.Subject, what),
            Required(catalog, ontarioWithholding, Jurisdiction.Ontario, IncomeTaxReference.Subject, what),
            Required(catalog, ontarioWithholding, Jurisdiction.Federal, PayrollReference.Subject, what),
            Required(catalog, ontarioWithholding, Jurisdiction.Federal, PayrollReference.SettlementSubject, what),
            Required(catalog, ontarioWithholding, Jurisdiction.Quebec, PayrollReference.SettlementSubject, what),
            read);
    }

    // The cash flow of the reverse case of the year of the Quebec withholding file, which also needs the federal withholding file, the
    // federal and the Quebec income tax files, both payroll files and the federal settlement file of that year.
    private static OntarioCommuterCashFlowParameters OntarioCommuterCashFlow(ReferenceCatalog catalog, ReferenceDocument quebecWithholding, ICollection<ReferenceValue> read)
    {
        const string what = "the cash flow of the reverse case";
        return WithholdingReference.OntarioCommuter(
            Required(catalog, quebecWithholding, Jurisdiction.Federal, WithholdingReference.Subject, what),
            quebecWithholding,
            Required(catalog, quebecWithholding, Jurisdiction.Federal, IncomeTaxReference.Subject, what),
            Required(catalog, quebecWithholding, Jurisdiction.Quebec, IncomeTaxReference.Subject, what),
            Required(catalog, quebecWithholding, Jurisdiction.Quebec, PayrollReference.Subject, what),
            Required(catalog, quebecWithholding, Jurisdiction.Federal, PayrollReference.Subject, what),
            Required(catalog, quebecWithholding, Jurisdiction.Federal, PayrollReference.SettlementSubject, what),
            read);
    }

    // The parameters of a couple of the year of the federal income tax file, which also needs the Ontario income tax file of that year,
    // with the cited values of the federal file apart, the only ones that a couple of Quebec reads.
    private static CoupleTranslation Couple(ReferenceCatalog catalog, ReferenceDocument federal, ICollection<ReferenceValue> read)
    {
        var ontario = Required(catalog, federal, Jurisdiction.Ontario, IncomeTaxReference.Subject, "the parameters of a couple");
        var federalRead = new List<ReferenceValue>();
        var ontarioRead = new List<ReferenceValue>();
        var parameters = IncomeTaxReference.Couple(federal, ontario, federalRead, ontarioRead);
        foreach (var value in federalRead.Concat(ontarioRead))
            read.Add(value);

        return new CoupleTranslation(parameters, [.. federalRead.Select(value => value.Value)]);
    }

    // The amounts for the children of the year of the federal income tax file, which also needs the Ontario income tax file of that year,
    // with the cited values of each amount apart: a household reads only those of its situation.
    private static DependantTranslation Dependants(ReferenceCatalog catalog, ReferenceDocument federal, ICollection<ReferenceValue> read)
    {
        var ontario = Required(catalog, federal, Jurisdiction.Ontario, IncomeTaxReference.Subject, "the amounts for the children");
        var federalRead = new List<ReferenceValue>();
        var ontarioEligibleDependantRead = new List<ReferenceValue>();
        var ontarioChildRead = new List<ReferenceValue>();
        var parameters = IncomeTaxReference.Dependants(federal, ontario, federalRead, ontarioEligibleDependantRead, ontarioChildRead);
        foreach (var value in federalRead.Concat(ontarioEligibleDependantRead).Concat(ontarioChildRead))
            read.Add(value);

        return new DependantTranslation(
            parameters,
            [.. federalRead.Select(value => value.Value)],
            [.. ontarioEligibleDependantRead.Select(value => value.Value)],
            [.. ontarioChildRead.Select(value => value.Value)]);
    }

    // The sales taxes of the year of the household spending file, which also needs the three sales tax files of that year, with the
    // cited values that the basket and each side read.
    private static SalesTaxTranslation SalesTax(ReferenceCatalog catalog, ReferenceDocument spending, ICollection<ReferenceValue> read)
    {
        const string what = "the sales taxes on the household basket";
        var basket = new List<BasketValue>();
        var ottawa = new List<ReferenceValue>();
        var gatineau = new List<ReferenceValue>();
        var parameters = SalesTaxReference.Parameters(
            spending,
            Required(catalog, spending, Jurisdiction.Federal, SalesTaxReference.Subject, what),
            Required(catalog, spending, Jurisdiction.Ontario, SalesTaxReference.Subject, what),
            Required(catalog, spending, Jurisdiction.Quebec, SalesTaxReference.Subject, what),
            basket,
            ottawa,
            gatineau,
            read);
        return new SalesTaxTranslation(parameters, basket, [.. ottawa.Select(value => value.Value)], [.. gatineau.Select(value => value.Value)]);
    }

    private SalesTaxTranslation FindSalesTax(int year) => Find(_salesTax, year, Jurisdiction.Federal, SalesTaxReference.SpendingSubject).Parameters;

    private DependantTranslation FindDependants(int year) => Find(_dependants, year, Jurisdiction.Federal, IncomeTaxReference.Subject).Parameters;

    // The file of the year of that document that a translation needs, or a ReferenceDataException that names it.
    private static ReferenceDocument Required(ReferenceCatalog catalog, ReferenceDocument document, Jurisdiction jurisdiction, string subject, string what) =>
        catalog.FindDocument(document.Year, jurisdiction, subject)
        ?? throw new ReferenceDataException(
        [
            $"{document.File}: {what} read {ReferenceCatalog.PathOf(document.Year, jurisdiction, subject)}, which is missing.",
        ]);

    // The Quebec payroll of the year of the document, which also needs the federal payroll file of that year for employment insurance.
    private static QuebecPayrollParameters QuebecPayroll(ReferenceCatalog catalog, ReferenceDocument quebec, ICollection<ReferenceValue> read) =>
        catalog.FindDocument(quebec.Year, Jurisdiction.Federal, PayrollReference.Subject) is { } federal
            ? PayrollReference.Quebec(quebec, federal, read)
            : throw new ReferenceDataException(
            [
                $"{quebec.File}: the payroll parameters of an employee in Quebec read $.ei.maximumInsurableEarnings and {PayrollReference.QuebecEmployeeRate} of {ReferenceCatalog.PathOf(quebec.Year, Jurisdiction.Federal, PayrollReference.Subject)}, which is missing.",
            ]);

    // The parameters of each year that has the file, and that covered accepts when given, with the cited values they were translated
    // from, its errors added to those of the other files.
    private static Dictionary<int, Translated<T>> Translate<T>(
        ReferenceCatalog catalog,
        Jurisdiction jurisdiction,
        string subject,
        Func<ReferenceDocument, ICollection<ReferenceValue>, T> translate,
        List<string> errors,
        Func<int, bool>? covered = null)
    {
        var parameters = new Dictionary<int, Translated<T>>();
        foreach (var year in catalog.Years)
        {
            if (catalog.FindDocument(year, jurisdiction, subject) is not { } document || covered?.Invoke(year) == false)
                continue;

            try
            {
                var read = new List<ReferenceValue>();
                parameters.Add(year, new Translated<T>(translate(document, read), read));
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
            }
        }

        return parameters;
    }

    private static Translated<T> Find<T>(IReadOnlyDictionary<int, Translated<T>> translations, int year, Jurisdiction jurisdiction, string subject) =>
        translations.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, jurisdiction, subject)}: no such reference file.");

    // The parameters of one file and the cited values they were translated from, by their path, in the order they were read.
    // The parameters of a couple and the cited values of the federal file they were translated from.
    private sealed record CoupleTranslation(CoupleParameters Parameters, IReadOnlyList<CitedValue> Federal);

    // The amounts for the children and the cited values of each: the federal amount for an eligible dependant, that of Ontario, and the
    // part of the Ontario tax reduction for each dependent child.
    private sealed record DependantTranslation(
        DependantParameters Parameters,
        IReadOnlyList<CitedValue> Federal,
        IReadOnlyList<CitedValue> OntarioEligibleDependant,
        IReadOnlyList<CitedValue> OntarioChild);

    // The sales taxes of a year and the cited values that its basket and each side read.
    private sealed record SalesTaxTranslation(
        SalesTaxParameters Parameters,
        IReadOnlyList<BasketValue> Basket,
        IReadOnlyList<CitedValue> Ottawa,
        IReadOnlyList<CitedValue> Gatineau);

    private sealed record Translated<T>(T Parameters, IReadOnlyList<ReferenceValue> Read)
    {
        public IEnumerable<CitedValue> Values => Read.Select(value => value.Value);
    }
}
