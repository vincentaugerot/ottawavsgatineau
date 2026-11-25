using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Childcare;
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
// and each adult who works on the other side has its own cash flow. The children of a household (task 2.14) add to the returns of its
// adults the federal deduction for child care expenses of the adult of the lowest net income, the amounts for an eligible dependant of a
// parent without spouse and the Ontario tax reduction for the dependent children of the adult of the highest net income, and, when a
// child is in care, a line "Garde des enfants": the fees of each side less its refundable credit for childcare expenses. Every household
// has a line "Allocations et crédits remboursables" (task 2.15), the first line it receives instead of paying: the benefits of each side,
// computed once its income taxes give the net income of each adult, after the deduction for child care expenses. Pure: it reads no
// clock, the day of the confidence comes as a parameter (HS010).
public sealed class HouseholdBudget
{
    public const string TaxesAndContributionsLabel = "Impôts et cotisations";

    public const string ChildcareLabel = "Garde des enfants";

    public const string BenefitsLabel = "Allocations et crédits remboursables";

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

    private readonly DependantParameters _dependants;

    private readonly CitedValue[] _ontarioSingleParentValues;

    private readonly CitedValue[] _quebecSingleParentValues;

    private readonly CitedValue[] _ontarioChildrenValues;

    private readonly ChildcareParameters _childcare;

    private readonly CitedValue[] _federalChildcareValues;

    private readonly CitedValue[] _ottawaChildcareValues;

    private readonly CitedValue[] _gatineauChildcareValues;

    private readonly BenefitsParameters _benefits;

    private readonly CitedValue[] _ottawaBenefitsValues;

    private readonly CitedValue[] _ottawaChildrenBenefitsValues;

    private readonly CitedValue[] _ottawaRentBenefitsValues;

    private readonly CitedValue[] _gatineauBenefitsValues;

    private readonly CitedValue[] _gatineauChildrenBenefitsValues;

    // The parameters of one year, and the cited values that the taxes and contributions read in Ottawa (ontarioValues) and in Gatineau
    // (quebecValues) for an employer of the same side, and for an employer of the other side, in Gatineau for the commuter
    // (quebecCommuterValues) and in Ottawa for the reverse case (ontarioCommuterValues), then what the cash flow of the commuter and of the
    // reverse case read, with their cited values, then what a couple adds, with the cited values it adds in Ottawa (ontarioCoupleValues)
    // and in Gatineau (quebecCoupleValues), then what the children add to the income taxes, with the cited values that a parent without
    // spouse adds in Ottawa (ontarioSingleParentValues) and in Gatineau (quebecSingleParentValues) and that the children add in Ottawa
    // (ontarioChildrenValues), then the childcare, with the cited values that its federal deduction adds to the income taxes
    // (federalChildcareValues) and that the line "Garde des enfants" reads in Ottawa (ottawaChildcareValues) and in Gatineau
    // (gatineauChildcareValues), then the benefits, with the cited values that their line reads in Ottawa for every household
    // (ottawaBenefitsValues), for a household with children (ottawaChildrenBenefitsValues) and with a rent (ottawaRentBenefitsValues), and
    // in Gatineau for every household (gatineauBenefitsValues) and for a household with children (gatineauChildrenBenefitsValues), from
    // the same reference data as the edition.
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
        DependantParameters dependants,
        IEnumerable<CitedValue> ontarioSingleParentValues,
        IEnumerable<CitedValue> quebecSingleParentValues,
        IEnumerable<CitedValue> ontarioChildrenValues,
        ChildcareParameters childcare,
        IEnumerable<CitedValue> federalChildcareValues,
        IEnumerable<CitedValue> ottawaChildcareValues,
        IEnumerable<CitedValue> gatineauChildcareValues,
        BenefitsParameters benefits,
        IEnumerable<CitedValue> ottawaBenefitsValues,
        IEnumerable<CitedValue> ottawaChildrenBenefitsValues,
        IEnumerable<CitedValue> ottawaRentBenefitsValues,
        IEnumerable<CitedValue> gatineauBenefitsValues,
        IEnumerable<CitedValue> gatineauChildrenBenefitsValues,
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
        _dependants = dependants ?? throw new DomainException("A household budget needs the parameters of the dependants.");
        _childcare = childcare ?? throw new DomainException("A household budget needs the parameters of the childcare.");
        _benefits = benefits ?? throw new DomainException("A household budget needs the parameters of the benefits.");
        Edition = edition ?? throw new DomainException("A household budget needs the edition of its reference data.");

        Year = federalPayroll.Year;
        if (new[] { federalIncomeTax.Year, ontarioIncomeTax.Year, quebecPayroll.Year, quebecIncomeTax.Year, quebecCommuterPayroll.Year, ontarioCommuterPayroll.Year,
                quebecCommuterCashFlow.Year, ontarioCommuterCashFlow.Year, couple.Year, dependants.Year, childcare.Year, benefits.Year }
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
        _ontarioSingleParentValues = Values(ontarioSingleParentValues, "for a parent without spouse in Ottawa");
        _quebecSingleParentValues = Values(quebecSingleParentValues, "for a parent without spouse in Gatineau");
        _ontarioChildrenValues = Values(ontarioChildrenValues, "for the children in Ottawa");
        _federalChildcareValues = Values(federalChildcareValues, "for the federal deduction for child care expenses");
        _ottawaChildcareValues = Values(ottawaChildcareValues, "for the childcare in Ottawa");
        _gatineauChildcareValues = Values(gatineauChildcareValues, "for the childcare in Gatineau");
        _ottawaBenefitsValues = Values(ottawaBenefitsValues, "for the benefits in Ottawa");
        _ottawaChildrenBenefitsValues = Values(ottawaChildrenBenefitsValues, "for the benefits of the children in Ottawa");
        _ottawaRentBenefitsValues = Values(ottawaRentBenefitsValues, "for the benefits of a rent in Ottawa");
        _gatineauBenefitsValues = Values(gatineauBenefitsValues, "for the benefits in Gatineau");
        _gatineauChildrenBenefitsValues = Values(gatineauChildrenBenefitsValues, "for the benefits of the children in Gatineau");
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

    // One adult, alone or a parent without spouse: in Ottawa, the reverse case when it works in Gatineau, a resident of Ontario employee
    // outside Quebec otherwise; in Gatineau, the commuter when it works in Ottawa, a resident of Quebec employee in Quebec otherwise; with
    // what its children add to its returns, and the line of their childcare.
    private ComparisonResult CompareAdult(Household household, DateOnly today)
    {
        var adult = household.Adults[0];
        var ottawaFees = household.Childcare.Count > 0 ? _childcare.OttawaFees(household.Childcare) : null;
        var gatineauFees = household.Childcare.Count > 0 ? _childcare.GatineauFees(household.Childcare) : null;
        var ottawaDeduction = DeductionOf(household, ottawaFees, adult);
        var gatineauDeduction = DeductionOf(household, gatineauFees, adult);

        var ottawaFederal = FederalClaims.Alone;
        var ontario = OntarioClaims.Alone;
        var gatineauFederal = FederalClaims.Alone;
        if (household.HasChildren)
        {
            var ottawaNetIncome = OttawaNetIncome(adult, new FederalClaims(null, ottawaDeduction, null));
            ottawaFederal = new FederalClaims(null, ottawaDeduction, _dependants.FederalEligibleDependantAmountOf(ottawaNetIncome));
            ontario = new OntarioClaims(null, null, _dependants.OntarioEligibleDependantAmountOf(), OntarioChildrenAmount(household));
            var gatineauNetIncome = GatineauNetIncome(adult, new FederalClaims(null, gatineauDeduction, null));
            gatineauFederal = new FederalClaims(null, gatineauDeduction, _dependants.FederalEligibleDependantAmountOf(gatineauNetIncome));
        }

        var ottawa = OttawaAdultOf(adult, ottawaFederal, ontario);
        var gatineauContributions = GatineauContributions(adult);
        var gatineauQuebec = _quebecIncomeTax.TaxOn(adult.EmploymentIncome, gatineauContributions.Quebec);
        var gatineau = gatineauContributions.Build(
            _federalIncomeTax.TaxOnQuebecResident(adult.EmploymentIncome, gatineauContributions.Federal, gatineauFederal), gatineauQuebec);
        var benefits = BenefitsLine(
            household,
            _benefits.InOttawa([(ottawa.NetIncome, adult.EmploymentIncome)], ChildAges(household), household.AnnualRent),
            _benefits.InGatineau([(gatineau.FederalNetIncome, gatineau.QuebecNetIncome, adult.EmploymentIncome)], ChildAges(household)),
            today);

        CitedValue[] ottawaValues =
        [
            .. ottawa.Values,
            .. household.HasChildren ? [.. _ontarioSingleParentValues, .. _ontarioChildrenValues] : Array.Empty<CitedValue>(),
            .. ottawaDeduction is null ? [] : _federalChildcareValues,
        ];
        CitedValue[] gatineauValues =
        [
            .. gatineau.Values,
            .. household.HasChildren ? _quebecSingleParentValues : [],
            .. gatineauDeduction is null ? [] : _federalChildcareValues,
        ];
        var taxesAndContributions = new LineItem(
            LineItem.TaxesAndContributions,
            TaxesAndContributionsLabel,
            LineDirection.Paid,
            ottawa.Total,
            gatineau.Total,
            new LineConfidence([.. ottawaValues.Concat(gatineauValues).Distinct()], today),
            ottawa.Trace,
            gatineau.Trace);

        LineItem[] lines =
        [
            taxesAndContributions,
            .. ChildcareLines(
                household,
                ottawaFees is { } fees ? _childcare.OttawaCost(fees, ottawa.NetIncome + ottawaDeduction!, ottawaDeduction!) : null,
                gatineauFees is not null ? _childcare.GatineauCost(household.Childcare, gatineauQuebec.NetIncome) : null,
                today),
            benefits,
        ];
        CashFlow? cashFlow = adult.Workplace switch
        {
            Workplace.Ottawa => CashFlowOf(_quebecCommuterCashFlow.CashFlowOf(gatineau.Commuter!, PayPeriods), today),
            Workplace.Gatineau => CashFlowOf(_ontarioCommuterCashFlow.CashFlowOf(ottawa.Reverse!, PayPeriods), today),
            _ => null,
        };
        Assumption[] assumptions =
        [
            .. adult.Workplace is null ? [Assumption.EmployerOnEachSide] : Array.Empty<Assumption>(),
            .. household.HasChildren ? [Assumption.SingleParentClaims] : Array.Empty<Assumption>(),
            .. ChildcareAssumptions(household),
            .. BenefitsAssumptions(household),
        ];
        return new ComparisonResult(household, lines, assumptions, Edition, cashFlow is null ? [] : [cashFlow]);
    }

    // A couple: in Ottawa, then in Gatineau, each adult by its own workplace with what the couple and its children change, then the
    // totals of the couple; the line of the childcare of its children; the cash flow of each adult who works on the other side of its
    // residence; the employer that each side assumes for an adult who earns an employment income without a workplace.
    private ComparisonResult CompareCouple(Household household, DateOnly today)
    {
        var (first, second) = (household.Adults[0], household.Adults[1]);
        var ottawa = OttawaCouple(household, first, second);
        var gatineau = GatineauCouple(household, first, second);

        var taxesAndContributions = new LineItem(
            LineItem.TaxesAndContributions,
            TaxesAndContributionsLabel,
            LineDirection.Paid,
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
            .. household.HasChildren ? [Assumption.CoupleChildrenClaims] : Array.Empty<Assumption>(),
            .. ChildcareAssumptions(household),
            .. BenefitsAssumptions(household),
        ];
        var benefits = BenefitsLine(
            household,
            _benefits.InOttawa(
                [(ottawa.First.NetIncome, first.EmploymentIncome), (ottawa.Second.NetIncome, second.EmploymentIncome)], ChildAges(household), household.AnnualRent),
            _benefits.InGatineau(
                [
                    (gatineau.First.FederalNetIncome, gatineau.First.QuebecNetIncome, first.EmploymentIncome),
                    (gatineau.Second.FederalNetIncome, gatineau.Second.QuebecNetIncome, second.EmploymentIncome),
                ],
                ChildAges(household)),
            today);
        LineItem[] lines = [taxesAndContributions, .. ChildcareLines(household, ottawa.Childcare, gatineau.Childcare, today), benefits];
        return new ComparisonResult(household, lines, assumptions, Edition, cashFlows.OfType<CashFlow>());
    }

    // The line "Garde des enfants" of a household whose children are in care, none otherwise: the fees of each side less its credit.
    private IEnumerable<LineItem> ChildcareLines(Household household, OntarioChildcareCost? ottawa, QuebecChildcareCost? gatineau, DateOnly today)
    {
        if (household.Childcare.Count == 0)
            return [];

        return
        [
            new LineItem(
                LineItem.Childcare,
                ChildcareLabel,
                LineDirection.Paid,
                ottawa!.Total,
                gatineau!.Total,
                new LineConfidence([.. _ottawaChildcareValues.Concat(_gatineauChildcareValues).Distinct()], today),
                ottawa.Trace,
                gatineau.Trace),
        ];
    }

    // What the comparison assumes of the childcare of a household whose children are in care: their days, the fee of a place in Ottawa
    // and the price of a place that is not subsidized in Gatineau.
    private IEnumerable<Assumption> ChildcareAssumptions(Household household) =>
        household.Childcare.Count == 0
            ? []
            :
            [
                Assumption.ChildcareDays(Year, household.Childcare.Max(need => need.DaysIn(Year))),
                Assumption.OttawaCappedFee(_childcare.OntarioFee.DailyMaximum),
                .. household.Childcare.Any(need => !need.Subsidized) ? [Assumption.GatineauDailyRate] : Array.Empty<Assumption>(),
            ];

    // The line "Allocations et crédits remboursables" of a household, received: its benefits on each side, and their confidence on the
    // cited values that each side reads for its situation, those of the children with children, those of the rent with a rent.
    private LineItem BenefitsLine(Household household, OttawaBenefits ottawa, GatineauBenefits gatineau, DateOnly today)
    {
        CitedValue[] values =
        [
            .. _ottawaBenefitsValues,
            .. household.HasChildren ? _ottawaChildrenBenefitsValues : [],
            .. ottawa.OntarioEnergyProperty is null ? [] : _ottawaRentBenefitsValues,
            .. _gatineauBenefitsValues,
            .. household.HasChildren ? _gatineauChildrenBenefitsValues : [],
        ];
        return new LineItem(
            LineItem.Benefits,
            BenefitsLabel,
            LineDirection.Received,
            ottawa.Total,
            gatineau.Total,
            new LineConfidence([.. values.Distinct()], today),
            ottawa.Trace,
            gatineau.Trace);
    }

    // What the comparison assumes of the benefits of a household: their payment period, the Ontario credit that the rent needs when the
    // household gives none, the housing component of the solidarity tax credit, the Canada workers benefit of Gatineau, the supplement
    // of 2027 of the groceries and essentials benefit, and, with children, their ages and the family allowance of Quebec.
    private IEnumerable<Assumption> BenefitsAssumptions(Household household) =>
    [
        Assumption.BenefitsPaymentPeriod(Year),
        .. household.AnnualRent is null ? [Assumption.OntarioEnergyPropertyWithoutRent] : Array.Empty<Assumption>(),
        Assumption.SolidarityHousing(Year),
        Assumption.NoQuebecWorkersBenefit(Year),
        Assumption.GroceriesSupplementNotAdopted,
        .. household.HasChildren
            ? [Assumption.ChildAges(Year, _benefits.SchoolSupplies.AgeMonth, _benefits.SchoolSupplies.AgeDay), Assumption.FamilyAllowanceNotYet]
            : Array.Empty<Assumption>(),
    ];

    // The ages at December 31 of the children of the household, in their order.
    private static int[] ChildAges(Household household) => [.. household.Children.Select(child => child.Age)];

    // Line 21400 of an adult of that household for those fees: the deduction for child care expenses on its earned income, its
    // employment income; null without fees.
    private Money? DeductionOf(Household household, Money? fees, Adult claimant) =>
        fees is { } paid ? _childcare.DeductionFor(paid, household.ChildrenUnder(ChildcareExpenseDeduction.AgeLimit), claimant.EmploymentIncome) : null;

    // Line 75 of the ON428 of the adult who claims the reduction for the dependent children under 19 of the household; null without them.
    private Money? OntarioChildrenAmount(Household household) =>
        household.ChildrenUnder(DependantParameters.OntarioReductionAgeLimit) is var children and > 0 ? _dependants.OntarioDependantChildrenAmountOf(children) : null;

    // The adult of a couple who claims the deduction for child care expenses (T778, page 1): the spouse of the lower net income before
    // it, adult 2 on a tie.
    private static bool FirstClaimsTheDeduction(Money firstNetIncome, Money secondNetIncome) => firstNetIncome < secondNetIncome;

    // The couple in Ottawa: the net income of each adult (line 23600) before the deduction for child care expenses chooses its claimant,
    // and after it gives the amounts for a spouse, the adjusted net income of the family and the claimant of the reduction for the
    // dependent children, on which each adult computes its taxes, as the reverse case when it works in Gatineau; then the cost of the
    // childcare, on the adjusted family income of the CARE credit, the net income of both spouses plus the deduction.
    private (CoupleTaxesAndContributions Couple, OttawaAdult First, OttawaAdult Second, IEnumerable<CitedValue> Values, OntarioChildcareCost? Childcare)
        OttawaCouple(Household household, Adult first, Adult second)
    {
        var fees = household.Childcare.Count > 0 ? _childcare.OttawaFees(household.Childcare) : null;
        var firstClaims = FirstClaimsTheDeduction(OttawaNetIncome(first, FederalClaims.Alone), OttawaNetIncome(second, FederalClaims.Alone));
        var deduction = DeductionOf(household, fees, firstClaims ? first : second);
        var (firstDeduction, secondDeduction) = firstClaims ? (deduction, (Money?)null) : (null, deduction);

        var (firstNetIncome, secondNetIncome) = (
            OttawaNetIncome(first, new FederalClaims(null, firstDeduction, null)),
            OttawaNetIncome(second, new FederalClaims(null, secondDeduction, null)));
        var (firstFederal, secondFederal) = _couple.FederalSpouseAmounts(firstNetIncome, secondNetIncome);
        var (firstOntario, secondOntario) = _couple.OntarioSpouseAmounts(firstNetIncome, secondNetIncome);
        var family = firstNetIncome + secondNetIncome;
        var children = household.ChildrenUnder(DependantParameters.OntarioReductionAgeLimit);
        var (firstChildren, secondChildren) = children > 0
            ? _dependants.OntarioDependantChildrenAmounts(firstNetIncome, secondNetIncome, children)
            : (null, null);

        var one = OttawaAdultOf(first, new FederalClaims(firstFederal, firstDeduction, null), new OntarioClaims(firstOntario, family, null, firstChildren));
        var two = OttawaAdultOf(second, new FederalClaims(secondFederal, secondDeduction, null), new OntarioClaims(secondOntario, family, null, secondChildren));
        CitedValue[] values =
        [
            .. one.Values, .. two.Values, .. _ontarioCoupleValues,
            .. children > 0 ? _ontarioChildrenValues : [],
            .. deduction is null ? [] : _federalChildcareValues,
        ];
        return (
            new CoupleTaxesAndContributions(one.Trace, two.Trace),
            one,
            two,
            values,
            fees is { } paid ? _childcare.OttawaCost(paid, one.NetIncome + two.NetIncome + deduction!, deduction!) : null);
    }

    // The net income (line 23600) of an adult of Ottawa with those claims, as the reverse case when it works in Gatineau.
    private Money OttawaNetIncome(Adult adult, FederalClaims claims) =>
        _federalIncomeTax.TaxOn(adult.EmploymentIncome, OttawaContributions(adult), claims).NetIncome;

    // The amounts that the T1 of an adult of Ottawa takes from its payroll contributions: those of the reverse case when it works in
    // Gatineau, of an employee outside Quebec otherwise.
    private FederalContributionAmounts OttawaContributions(Adult adult) => adult.Workplace == Workplace.Gatineau
        ? _ontarioCommuterPayroll.ContributionsOn(adult.EmploymentIncome).FederalAmounts
        : _federalPayroll.ContributionsOn(adult.EmploymentIncome).FederalAmounts;

    private OttawaAdult OttawaAdultOf(Adult adult, FederalClaims federal, OntarioClaims ontario)
    {
        if (adult.Workplace == Workplace.Gatineau)
        {
            var reverse = OttawaCommuterTaxesAndContributions(adult.EmploymentIncome, federal, ontario);
            return new OttawaAdult(reverse.Trace, _ontarioCommuterValues, reverse, reverse.Total, reverse.Federal.NetIncome);
        }

        var resident = OttawaTaxesAndContributions(adult.EmploymentIncome, federal, ontario);
        return new OttawaAdult(resident.Trace, _ontarioValues, null, resident.Total, resident.Federal.NetIncome);
    }

    // The couple in Gatineau: the net income of each adult before the deduction for child care expenses chooses its claimant, and after
    // it gives the federal amounts for a spouse; each adult computes its federal and Quebec income taxes, as the commuter when it works in
    // Ottawa, then the unused part of the Quebec credits passes from one to the other; then the cost of the childcare, on the family
    // income of the Quebec credit, line 275 of both spouses.
    private (CoupleTaxesAndContributions Couple, GatineauAdult First, GatineauAdult Second, IEnumerable<CitedValue> Values, QuebecChildcareCost? Childcare)
        GatineauCouple(Household household, Adult first, Adult second)
    {
        var one = GatineauContributions(first);
        var two = GatineauContributions(second);
        var fees = household.Childcare.Count > 0 ? _childcare.GatineauFees(household.Childcare) : null;
        var firstClaims = FirstClaimsTheDeduction(GatineauNetIncome(first, FederalClaims.Alone), GatineauNetIncome(second, FederalClaims.Alone));
        var deduction = DeductionOf(household, fees, firstClaims ? first : second);
        var (firstDeduction, secondDeduction) = firstClaims ? (deduction, (Money?)null) : (null, deduction);

        var (firstFederal, secondFederal) = _couple.FederalSpouseAmounts(
            GatineauNetIncome(first, new FederalClaims(null, firstDeduction, null)),
            GatineauNetIncome(second, new FederalClaims(null, secondDeduction, null)));
        var (firstQuebec, secondQuebec) = QuebecIncomeTax.WithSpouseTransfers(
            _quebecIncomeTax.TaxOnAdultOfACouple(first.EmploymentIncome, one.Quebec),
            _quebecIncomeTax.TaxOnAdultOfACouple(second.EmploymentIncome, two.Quebec));

        var firstAdult = one.Build(
            _federalIncomeTax.TaxOnQuebecResident(first.EmploymentIncome, one.Federal, new FederalClaims(firstFederal, firstDeduction, null)), firstQuebec);
        var secondAdult = two.Build(
            _federalIncomeTax.TaxOnQuebecResident(second.EmploymentIncome, two.Federal, new FederalClaims(secondFederal, secondDeduction, null)), secondQuebec);
        return (
            new CoupleTaxesAndContributions(firstAdult.Trace, secondAdult.Trace),
            firstAdult,
            secondAdult,
            [.. firstAdult.Values, .. secondAdult.Values, .. _quebecCoupleValues, .. deduction is null ? [] : _federalChildcareValues],
            fees is not null ? _childcare.GatineauCost(household.Childcare, firstQuebec.NetIncome + secondQuebec.NetIncome) : null);
    }

    // The federal net income (line 23600) of an adult of Gatineau with those claims, as the commuter when it works in Ottawa.
    private Money GatineauNetIncome(Adult adult, FederalClaims claims) =>
        _federalIncomeTax.TaxOnQuebecResident(adult.EmploymentIncome, GatineauContributions(adult).Federal, claims).NetIncome;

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
                return new GatineauAdult(taxes.Trace, _quebecCommuterValues, taxes, taxes.Total, federal.NetIncome, quebec.NetIncome);
            });
        }

        var resident = _quebecPayroll.ContributionsOn(adult.EmploymentIncome);
        return (resident.FederalAmounts, resident.QuebecAmounts, (federal, quebec) =>
        {
            var taxes = new QuebecTaxesAndContributions(resident, federal, quebec);
            return new GatineauAdult(taxes.Trace, _quebecValues, null, taxes.Total, federal.NetIncome, quebec.NetIncome);
        });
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
        Money employmentIncome, Money federalSpouseAmount, Money ontarioSpouseAmount, Money familyAdjustedNetIncome) =>
        OttawaTaxesAndContributions(
            employmentIncome,
            new FederalClaims(federalSpouseAmount, null, null),
            new OntarioClaims(ontarioSpouseAmount, familyAdjustedNetIncome, null, null));

    // The reverse case, adult of a couple: the same, with its amounts for a spouse and the adjusted net income of the family.
    public OntarioCommuterTaxesAndContributions OttawaCommuterTaxesAndContributions(
        Money employmentIncome, Money federalSpouseAmount, Money ontarioSpouseAmount, Money familyAdjustedNetIncome) =>
        OttawaCommuterTaxesAndContributions(
            employmentIncome,
            new FederalClaims(federalSpouseAmount, null, null),
            new OntarioClaims(ontarioSpouseAmount, familyAdjustedNetIncome, null, null));

    // A resident of Ontario, employee outside Quebec, with what its household adds to its returns (tasks 2.8 and 2.14): its claims on the
    // T1 and on the ON428.
    public OntarioTaxesAndContributions OttawaTaxesAndContributions(Money employmentIncome, FederalClaims federalClaims, OntarioClaims ontarioClaims)
    {
        var contributions = _federalPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts, federalClaims);
        return new OntarioTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal, ontarioClaims));
    }

    // The reverse case with what its household adds to its returns: its claims on the T1 and on the ON428.
    public OntarioCommuterTaxesAndContributions OttawaCommuterTaxesAndContributions(Money employmentIncome, FederalClaims federalClaims, OntarioClaims ontarioClaims)
    {
        var contributions = _ontarioCommuterPayroll.ContributionsOn(employmentIncome);
        var federal = _federalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts, federalClaims);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, _ontarioIncomeTax.TaxOn(federal, ontarioClaims));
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
    // Its total and its net income (line 23600) too.
    private sealed record OttawaAdult(ComputationTrace Trace, CitedValue[] Values, OntarioCommuterTaxesAndContributions? Reverse, Money Total, Money NetIncome);

    // An adult of a couple in Gatineau: the same, and those of the commuter when it works in Ottawa, with its federal net income (line
    // 23600 of the T1) and its Quebec net income (line 275 of the TP-1), which the benefits read.
    private sealed record GatineauAdult(
        ComputationTrace Trace, CitedValue[] Values, QuebecCommuterTaxesAndContributions? Commuter, Money Total, Money FederalNetIncome, Money QuebecNetIncome);
}
