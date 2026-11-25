using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The domain service that compares a household on both sides of the river for one tax year (docs/architecture.md, D6): it chains the
// calculations of Taxation, in Ottawa for a resident of Ontario and in Gatineau for a resident of Quebec, and returns their lines with
// the confidence of the cited values each line uses. The workplace of the household chooses the calculation of each side (task 2.4): on
// the side where the adult works, that of an employee of its own province (phase 1); on the other side, that of the commuter of
// Gatineau (an employer in Ottawa) or of the reverse case (an employer in Gatineau). Without a workplace, each side assumes an employer
// in its own province, and the result says so. When the adult works on the other side, the result also holds its cash flow (task 2.5):
// the withholdings of its employer and the settlement of its returns, paid in ten equal pays as the reference cases are. A couple (task
// 2.8) composes each of its adults the same way, by its own workplace, then what the couple changes: the amounts for a spouse that the
// adult of the highest net income claims, the low-income tax credit of Ontario on the family income, and the transfer of the unused
// Quebec credits from one spouse to the other; its line holds the trace of each adult under its prefix, then the totals of the couple,
// and each adult who works on the other side has its own cash flow. Pure: it reads no clock, the day of the confidence comes as a
// parameter (HS010).
public sealed class HouseholdBudget
{
    public const string TaxesAndContributionsLabel = "Impôts et cotisations";

    // The pays of the year of the cash flow, those of the reference cases (data/reference-cases/README.md, commuter).
    public const int PayPeriods = 10;

    private readonly FederalPayrollParameters _federalPayroll;

    private readonly FederalIncomeTaxParameters _federalIncomeTax;

    private readonly OntarioIncomeTaxParameters _ontarioIncomeTax;

    private readonly QuebecPayrollParameters _quebecPayroll;

    private readonly QuebecIncomeTaxParameters _quebecIncomeTax;

    private readonly QuebecCommuterPayrollParameters _quebecCommuterPayroll;

    private readonly OntarioCommuterPayrollParameters _ontarioCommuterPayroll;

    private readonly CitedValue[] _ontarioValues;

    private readonly CitedValue[] _quebecValues;

    private readonly CitedValue[] _quebecCommuterValues;

    private readonly CitedValue[] _ontarioCommuterValues;

    private readonly QuebecCommuterCashFlowParameters _quebecCommuterCashFlow;

    private readonly OntarioCommuterCashFlowParameters _ontarioCommuterCashFlow;

    private readonly CitedValue[] _quebecCommuterCashFlowValues;

    private readonly CitedValue[] _ontarioCommuterCashFlowValues;

    private readonly CoupleParameters _couple;

    private readonly CitedValue[] _ontarioCoupleValues;

    private readonly CitedValue[] _quebecCoupleValues;

    // The parameters of one year, and the cited values that the taxes and contributions read in Ottawa (ontarioValues) and in Gatineau
    // (quebecValues) for an employer of the same side, and for an employer of the other side, in Gatineau for the commuter
    // (quebecCommuterValues) and in Ottawa for the reverse case (ontarioCommuterValues), then what the cash flow of the commuter and of the
    // reverse case read, with their cited values, then what a couple adds, with the cited values it adds in Ottawa (ontarioCoupleValues)
    // and in Gatineau (quebecCoupleValues), from the same reference data as the edition.
    public HouseholdBudget(
        FederalPayrollParameters federalPayroll,
        FederalIncomeTaxParameters federalIncomeTax,
        OntarioIncomeTaxParameters ontarioIncomeTax,
        IEnumerable<CitedValue> ontarioValues,
        QuebecPayrollParameters quebecPayroll,
        QuebecIncomeTaxParameters quebecIncomeTax,
        IEnumerable<CitedValue> quebecValues,
        QuebecCommuterPayrollParameters quebecCommuterPayroll,
        IEnumerable<CitedValue> quebecCommuterValues,
        OntarioCommuterPayrollParameters ontarioCommuterPayroll,
        IEnumerable<CitedValue> ontarioCommuterValues,
        QuebecCommuterCashFlowParameters quebecCommuterCashFlow,
        IEnumerable<CitedValue> quebecCommuterCashFlowValues,
        OntarioCommuterCashFlowParameters ontarioCommuterCashFlow,
        IEnumerable<CitedValue> ontarioCommuterCashFlowValues,
        CoupleParameters couple,
        IEnumerable<CitedValue> ontarioCoupleValues,
        IEnumerable<CitedValue> quebecCoupleValues,
        ReferenceEdition edition)
    {
        _federalPayroll = federalPayroll ?? throw new DomainException("A household budget needs the federal payroll parameters.");
        _federalIncomeTax = federalIncomeTax ?? throw new DomainException("A household budget needs the federal income tax parameters.");
        _ontarioIncomeTax = ontarioIncomeTax ?? throw new DomainException("A household budget needs the Ontario income tax parameters.");
        _quebecPayroll = quebecPayroll ?? throw new DomainException("A household budget needs the Quebec payroll parameters.");
        _quebecIncomeTax = quebecIncomeTax ?? throw new DomainException("A household budget needs the Quebec income tax parameters.");
        _quebecCommuterPayroll = quebecCommuterPayroll
            ?? throw new DomainException("A household budget needs the payroll parameters of the commuter of Gatineau.");
        _ontarioCommuterPayroll = ontarioCommuterPayroll
            ?? throw new DomainException("A household budget needs the payroll parameters of the reverse case.");
        _quebecCommuterCashFlow = quebecCommuterCashFlow
            ?? throw new DomainException("A household budget needs the parameters of the cash flow of the commuter of Gatineau.");
        _ontarioCommuterCashFlow = ontarioCommuterCashFlow
            ?? throw new DomainException("A household budget needs the parameters of the cash flow of the reverse case.");
        _couple = couple ?? throw new DomainException("A household budget needs the parameters of a couple.");
        Edition = edition ?? throw new DomainException("A household budget needs the edition of its reference data.");

        Year = federalPayroll.Year;
        if (new[] { federalIncomeTax.Year, ontarioIncomeTax.Year, quebecPayroll.Year, quebecIncomeTax.Year, quebecCommuterPayroll.Year, ontarioCommuterPayroll.Year,
                quebecCommuterCashFlow.Year, ontarioCommuterCashFlow.Year, couple.Year }
            .Any(year => year != Year))
            throw new DomainException($"The parameters of a household budget are not all of the year {Year}.");
        if (!edition.Years.Contains(Year))
            throw new DomainException($"The edition of the reference data of a household budget has no year {Year}.");

        _ontarioValues = Values(ontarioValues, "in Ottawa");
        _quebecValues = Values(quebecValues, "in Gatineau");
        _quebecCommuterValues = Values(quebecCommuterValues, "in Gatineau for an employer in Ottawa");
        _ontarioCommuterValues = Values(ontarioCommuterValues, "in Ottawa for an employer in Gatineau");
        _quebecCommuterCashFlowValues = Values(quebecCommuterCashFlowValues, "for the cash flow of the commuter of Gatineau");
        _ontarioCommuterCashFlowValues = Values(ontarioCommuterCashFlowValues, "for the cash flow of the reverse case");
        _ontarioCoupleValues = Values(ontarioCoupleValues, "for a couple in Ottawa");
        _quebecCoupleValues = Values(quebecCoupleValues, "for a couple in Gatineau");
    }

    public int Year { get; }

    public ReferenceEdition Edition { get; }

    // The comparison of the household on both sides, its confidence on that day: in Ottawa, the reverse case when the adult works in
    // Gatineau, a resident of Ontario employee outside Quebec otherwise; in Gatineau, the commuter when the adult works in Ottawa, a
    // resident of Quebec employee in Quebec otherwise. A couple composes each adult by its own workplace, then the couple.
    public ComparisonResult Compare(Household household, DateOnly today)
    {
        if (household is null)
            throw new DomainException("A comparison needs its household.");
        if (household.Year != Year)
            throw new DomainException($"The household of the year {household.Year} cannot be compared on the parameters of the year {Year}.");

        return household.IsCouple ? CompareCouple(household, today) : CompareAdult(household, today);
    }

    private ComparisonResult CompareAdult(Household household, DateOnly today)
    {
        var adult = household.Adults[0];
        var income = adult.EmploymentIncome;
        var (ottawaTotal, ottawaTrace, ottawaValues) = Side(OttawaTaxesAndContributions(income), _ontarioValues);
        var (gatineauTotal, gatineauTrace, gatineauValues) = Side(GatineauTaxesAndContributions(income), _quebecValues);
        CashFlow? cashFlow = null;
        if (adult.Workplace == Workplace.Ottawa)
        {
            var commuter = GatineauCommuterTaxesAndContributions(income);
            (gatineauTotal, gatineauTrace, gatineauValues) = Side(commuter, _quebecCommuterValues);
            cashFlow = CashFlowOf(_quebecCommuterCashFlow.CashFlowOf(commuter, PayPeriods), today);
        }
        else if (adult.Workplace == Workplace.Gatineau)
        {
            var reverse = OttawaCommuterTaxesAndContributions(income);
            (ottawaTotal, ottawaTrace, ottawaValues) = Side(reverse, _ontarioCommuterValues);
            cashFlow = CashFlowOf(_ontarioCommuterCashFlow.CashFlowOf(reverse, PayPeriods), today);
        }

        var taxesAndContributions = new LineItem(
            LineItem.TaxesAndContributions,
            TaxesAndContributionsLabel,
            ottawaTotal,
            gatineauTotal,
            new LineConfidence([.. ottawaValues, .. gatineauValues], today),
            ottawaTrace,
            gatineauTrace);
        Assumption[] assumptions = adult.Workplace is null ? [Assumption.EmployerOnEachSide] : [];
        return new ComparisonResult(household, [taxesAndContributions], assumptions, Edition, cashFlow is null ? [] : [cashFlow]);
    }

    // A couple: in Ottawa, then in Gatineau, each adult by its own workplace with what the couple changes, then the totals of the couple;
    // the cash flow of each adult who works on the other side of its residence; the employer that each side assumes for an adult who
    // earns an employment income without a workplace.
    private ComparisonResult CompareCouple(Household household, DateOnly today)
    {
        var (first, second) = (household.Adults[0], household.Adults[1]);
        var ottawa = OttawaCouple(first, second);
        var gatineau = GatineauCouple(first, second);

        var taxesAndContributions = new LineItem(
            LineItem.TaxesAndContributions,
            TaxesAndContributionsLabel,
            ottawa.Couple.Total,
            gatineau.Couple.Total,
            new LineConfidence([.. ottawa.Values.Concat(gatineau.Values).Distinct()], today),
            ottawa.Couple.Trace,
            gatineau.Couple.Trace);

        CashFlow?[] cashFlows =
        [
            first.Workplace == Workplace.Ottawa ? CashFlowOf(_quebecCommuterCashFlow.CashFlowOf(gatineau.First.Commuter!, PayPeriods), today, 1) : null,
            first.Workplace == Workplace.Gatineau ? CashFlowOf(_ontarioCommuterCashFlow.CashFlowOf(ottawa.First.Reverse!, PayPeriods), today, 1) : null,
            second.Workplace == Workplace.Ottawa ? CashFlowOf(_quebecCommuterCashFlow.CashFlowOf(gatineau.Second.Commuter!, PayPeriods), today, 2) : null,
            second.Workplace == Workplace.Gatineau ? CashFlowOf(_ontarioCommuterCashFlow.CashFlowOf(ottawa.Second.Reverse!, PayPeriods), today, 2) : null,
        ];
        Assumption[] assumptions =
        [
            .. household.Adults
                .Select((adult, index) => (Adult: adult, Number: index + 1))
                .Where(adult => adult.Adult.Workplace is null && adult.Adult.EmploymentIncome > Money.Zero)
                .Select(adult => Assumption.EmployerOnEachSideOf(adult.Number)),
            Assumption.CoupleClaims,
        ];
        return new ComparisonResult(household, [taxesAndContributions], assumptions, Edition, cashFlows.OfType<CashFlow>());
    }

    // The couple in Ottawa: the net income of each adult (line 23600) gives the amounts for a spouse and the adjusted net income of the
    // family, on which each adult computes its taxes, as the reverse case when it works in Gatineau.
    private (CoupleTaxesAndContributions Couple, OttawaAdult First, OttawaAdult Second, IEnumerable<CitedValue> Values) OttawaCouple(Adult first, Adult second)
    {
        var (firstNetIncome, secondNetIncome) = (OttawaNetIncome(first), OttawaNetIncome(second));
        var (firstFederal, secondFederal) = _couple.FederalSpouseAmounts(firstNetIncome, secondNetIncome);
        var (firstOntario, secondOntario) = _couple.OntarioSpouseAmounts(firstNetIncome, secondNetIncome);
        var family = firstNetIncome + secondNetIncome;

        var one = OttawaAdultOf(first, firstFederal, firstOntario, family);
        var two = OttawaAdultOf(second, secondFederal, secondOntario, family);
        return (new CoupleTaxesAndContributions(one.Trace, two.Trace), one, two, [.. one.Values, .. two.Values, .. _ontarioCoupleValues]);
    }

    private Money OttawaNetIncome(Adult adult) => adult.Workplace == Workplace.Gatineau
        ? _federalIncomeTax.TaxOn(adult.EmploymentIncome, _ontarioCommuterPayroll.ContributionsOn(adult.EmploymentIncome).FederalAmounts).NetIncome
        : _federalIncomeTax.TaxOn(adult.EmploymentIncome, _federalPayroll.ContributionsOn(adult.EmploymentIncome)).NetIncome;

    private OttawaAdult OttawaAdultOf(Adult adult, Money federalSpouseAmount, Money ontarioSpouseAmount, Money familyAdjustedNetIncome)
    {
        if (adult.Workplace == Workplace.Gatineau)
        {
            var reverse = OttawaCommuterTaxesAndContributions(adult.EmploymentIncome, federalSpouseAmount, ontarioSpouseAmount, familyAdjustedNetIncome);
            return new OttawaAdult(reverse.Trace, _ontarioCommuterValues, reverse);
        }

        var resident = OttawaTaxesAndContributions(adult.EmploymentIncome, federalSpouseAmount, ontarioSpouseAmount, familyAdjustedNetIncome);
        return new OttawaAdult(resident.Trace, _ontarioValues, null);
    }

    // The couple in Gatineau: the net income of each adult gives the federal amounts for a spouse; each adult computes its federal and
    // Quebec income taxes, as the commuter when it works in Ottawa, then the unused part of the Quebec credits passes from one to the
    // other.
    private (CoupleTaxesAndContributions Couple, GatineauAdult First, GatineauAdult Second, IEnumerable<CitedValue> Values) GatineauCouple(Adult first, Adult second)
    {
        var one = GatineauContributions(first);
        var two = GatineauContributions(second);
        var (firstFederal, secondFederal) = _couple.FederalSpouseAmounts(
            _federalIncomeTax.TaxOnQuebecResident(first.EmploymentIncome, one.Federal).NetIncome,
            _federalIncomeTax.TaxOnQuebecResident(second.EmploymentIncome, two.Federal).NetIncome);
        var (firstQuebec, secondQuebec) = QuebecIncomeTax.WithSpouseTransfers(
            _quebecIncomeTax.TaxOnAdultOfACouple(first.EmploymentIncome, one.Quebec),
            _quebecIncomeTax.TaxOnAdultOfACouple(second.EmploymentIncome, two.Quebec));

        var firstAdult = one.Build(_federalIncomeTax.TaxOnQuebecResident(first.EmploymentIncome, one.Federal, firstFederal), firstQuebec);
        var secondAdult = two.Build(_federalIncomeTax.TaxOnQuebecResident(second.EmploymentIncome, two.Federal, secondFederal), secondQuebec);
        return (
            new CoupleTaxesAndContributions(firstAdult.Trace, secondAdult.Trace),
            firstAdult,
            secondAdult,
            [.. firstAdult.Values, .. secondAdult.Values, .. _quebecCoupleValues]);
    }

    // The amounts that the T1 and the TP-1 of an adult of Gatineau take from its payroll contributions, as the commuter when it works in
    // Ottawa, and how its taxes and contributions are built on them.
    private (FederalContributionAmounts Federal, QuebecContributionAmounts Quebec, Func<QuebecResidentFederalIncomeTax, QuebecIncomeTax, GatineauAdult> Build)
        GatineauContributions(Adult adult)
    {
        if (adult.Workplace == Workplace.Ottawa)
        {
            var commuter = _quebecCommuterPayroll.ContributionsOn(adult.EmploymentIncome);
            return (commuter.FederalAmounts, commuter.QuebecAmounts, (federal, quebec) =>
            {
                var taxes = new QuebecCommuterTaxesAndContributions(commuter, federal, quebec);
                return new GatineauAdult(taxes.Trace, _quebecCommuterValues, taxes);
            });
        }

        var resident = _quebecPayroll.ContributionsOn(adult.EmploymentIncome);
        return (resident.FederalAmounts, resident.QuebecAmounts, (federal, quebec) =>
            new GatineauAdult(new QuebecTaxesAndContributions(resident, federal, quebec).Trace, _quebecValues, null));
    }

    // The cash flow of the commuter of Gatineau, a resident of Quebec whose employer is in Ottawa, paid in PayPeriods equal pays.
    public QuebecCommuterCashFlow GatineauCommuterCashFlow(Money employmentIncome) =>
        _quebecCommuterCashFlow.CashFlowOf(GatineauCommuterTaxesAndContributions(employmentIncome), PayPeriods);

    // The cash flow of the reverse case, a resident of Ontario whose employer is in Gatineau, paid in PayPeriods equal pays.
    public OntarioCommuterCashFlow OttawaCommuterCashFlow(Money employmentIncome) =>
        _ontarioCommuterCashFlow.CashFlowOf(OttawaCommuterTaxesAndContributions(employmentIncome), PayPeriods);

    // A resident of Ontario, employee outside Quebec: the payroll contributions to the CPP and EI, the federal income tax on them, then
    // the Ontario income tax on that.
    public OntarioTaxesAndContributions OttawaTaxesAndContributions(Money employmentIncome)
    {
        var contributions = _federalPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions);
        return new OntarioTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal));
    }

    // The reverse case, a resident of Ontario whose employer is in Gatineau: the QPP, EI and the QPIP withheld in Quebec and reconciled
    // on the T2204, the federal income tax on them, then the Ontario income tax on that.
    public OntarioCommuterTaxesAndContributions OttawaCommuterTaxesAndContributions(Money employmentIncome)
    {
        var contributions = _ontarioCommuterPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal));
    }

    // A resident of Ontario, employee outside Quebec, adult of a couple: the same, with its amounts for a spouse, nil when the other adult
    // claims them, and the adjusted net income of the family for its low-income tax credit.
    public OntarioTaxesAndContributions OttawaTaxesAndContributions(
        Money employmentIncome, Money federalSpouseAmount, Money ontarioSpouseAmount, Money familyAdjustedNetIncome)
    {
        var contributions = _federalPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts, federalSpouseAmount);
        return new OntarioTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal, ontarioSpouseAmount, familyAdjustedNetIncome));
    }

    // The reverse case, adult of a couple: the same, with its amounts for a spouse and the adjusted net income of the family.
    public OntarioCommuterTaxesAndContributions OttawaCommuterTaxesAndContributions(
        Money employmentIncome, Money federalSpouseAmount, Money ontarioSpouseAmount, Money familyAdjustedNetIncome)
    {
        var contributions = _ontarioCommuterPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts, federalSpouseAmount);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal, ontarioSpouseAmount, familyAdjustedNetIncome));
    }

    // A resident of Quebec, employee in Quebec: the payroll contributions to the QPP, EI at the rate in Quebec and the QPIP, then the
    // federal income tax of a resident of Quebec and the Quebec income tax on them.
    public QuebecTaxesAndContributions GatineauTaxesAndContributions(Money employmentIncome)
    {
        var contributions = _quebecPayroll.ContributionsOn(employmentIncome);
        return new QuebecTaxesAndContributions(
            contributions,
            _federalIncomeTax.TaxOnQuebecResident(employmentIncome, contributions),
            _quebecIncomeTax.TaxOn(employmentIncome, contributions));
    }

    // The commuter of Gatineau, a resident of Quebec whose employer is in Ottawa: the CPP and EI withheld outside Quebec, reconciled on
    // schedule 10 of the T1 and schedule R of the TP-1 with the QPIP payable, then the federal income tax of a resident of Quebec and the
    // Quebec income tax on them.
    public QuebecCommuterTaxesAndContributions GatineauCommuterTaxesAndContributions(Money employmentIncome)
    {
        var contributions = _quebecCommuterPayroll.ContributionsOn(employmentIncome);
        return new QuebecCommuterTaxesAndContributions(
            contributions,
            _federalIncomeTax.TaxOnQuebecResident(employmentIncome, contributions.FederalAmounts),
            _quebecIncomeTax.TaxOn(employmentIncome, contributions.QuebecAmounts));
    }

    private static (Money Total, ComputationTrace Trace, CitedValue[] Values) Side(OntarioTaxesAndContributions taxes, CitedValue[] values) =>
        (taxes.Total, taxes.Trace, values);

    private static (Money Total, ComputationTrace Trace, CitedValue[] Values) Side(OntarioCommuterTaxesAndContributions taxes, CitedValue[] values) =>
        (taxes.Total, taxes.Trace, values);

    private static (Money Total, ComputationTrace Trace, CitedValue[] Values) Side(QuebecTaxesAndContributions taxes, CitedValue[] values) =>
        (taxes.Total, taxes.Trace, values);

    private static (Money Total, ComputationTrace Trace, CitedValue[] Values) Side(QuebecCommuterTaxesAndContributions taxes, CitedValue[] values) =>
        (taxes.Total, taxes.Trace, values);

    // The cash flow of the commuter on the side of Gatineau: its instalments of either return, the date of its Quebec balance, and its
    // notes, the transfer of line 43800 among them.
    private CashFlow CashFlowOf(QuebecCommuterCashFlow cashFlow, DateOnly today, int? adult = null) => new(
        Province.Quebec,
        adult is { } number ? cashFlow.Trace.OfAdult(number) : cashFlow.Trace,
        new LineConfidence(_quebecCommuterCashFlowValues, today),
        [.. cashFlow.FederalInstalmentDueDates.Union(cashFlow.QuebecInstalmentDueDates).Order()],
        cashFlow.QuebecBalanceDueDate,
        [
            Assumption.EqualPays(PayPeriods),
            Assumption.NoAdditionalWithholding,
            Assumption.EstablishedSituation,
            Assumption.FirstYear,
            Assumption.QuebecTaxTransfer(cashFlow.Parameters.QuebecTaxTransferShare.Fraction),
        ],
        adult ?? 1);

    // The cash flow of the reverse case on the side of Ottawa: its federal instalments, no cited date of its balance, and its notes, the
    // interprovincial indicator of the federal pay among them.
    private CashFlow CashFlowOf(OntarioCommuterCashFlow cashFlow, DateOnly today, int? adult = null) => new(
        Province.Ontario,
        adult is { } number ? cashFlow.Trace.OfAdult(number) : cashFlow.Trace,
        new LineConfidence(_ontarioCommuterCashFlowValues, today),
        cashFlow.FederalInstalmentDueDates,
        null,
        [
            Assumption.EqualPays(PayPeriods),
            Assumption.NoAdditionalWithholding,
            Assumption.EstablishedSituation,
            Assumption.FirstYear,
            Assumption.InterprovincialIndicator,
        ],
        adult ?? 1);

    private static CitedValue[] Values(IEnumerable<CitedValue> values, string where)
    {
        var all = values?.ToArray() ?? throw new DomainException($"A household budget needs the cited values it uses {where}.");
        if (all.Length == 0)
            throw new DomainException($"A household budget needs at least one cited value {where}.");
        if (all.Any(value => value is null))
            throw new DomainException($"A cited value of a household budget {where} is missing.");
        return all;
    }

    // An adult of a couple in Ottawa: the trace of its taxes and contributions, the cited values its situation reads, and those of the
    // reverse case when it works in Gatineau, for its cash flow.
    private sealed record OttawaAdult(ComputationTrace Trace, CitedValue[] Values, OntarioCommuterTaxesAndContributions? Reverse);

    // An adult of a couple in Gatineau: the same, and those of the commuter when it works in Ottawa.
    private sealed record GatineauAdult(ComputationTrace Trace, CitedValue[] Values, QuebecCommuterTaxesAndContributions? Commuter);
}
