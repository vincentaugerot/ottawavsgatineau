using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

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
// computed once its income taxes give the net income of each adult, after the deduction for child care expenses. A household with a
// dwelling (task 3.6) has two lines more, paid, after them: "Loyer", the rent of its neighbourhood on each side, which the Ontario
// energy and property tax credit reads, and "Électricité et chauffage", the bills of the year of its electricity and, when its rent does
// not include the heating, of its heating. Every household has a last line "Taxes de vente" (task 3.9), paid: the HST in Ottawa, the GST
// and the QST in Gatineau, on the same estimated basket of the household, placed by the employment income of its adults. A household
// that owns its house (task 5.20) has, in place of the rent, the line "Impôt foncier et services municipaux", which the Ontario energy and
// property tax credit reads, then "Électricité et chauffage" of the average house of its province, and the section of its purchase
// apart, which never changes what is left. Pure: it reads no clock, the day of the confidence comes as a parameter (HS010).
public sealed class HouseholdBudget
{
    public const string TaxesAndContributionsLabel = "Impôts et cotisations";

    public const string ChildcareLabel = "Garde des enfants";

    public const string BenefitsLabel = "Allocations et crédits remboursables";

    public const string RentLabel = "Loyer";

    public const string PropertyTaxLabel = "Impôt foncier et services municipaux";

    public const string PurchaseLabel = "Achat de la maison";

    public const string EnergyLabel = "Électricité et chauffage";

    public const string SalesTaxLabel = "Taxes de vente";

    public const string CarLabel = "Auto";

    public const string TransitLabel = "Transport en commun";

    // The pays of the year of the cash flow, those of the reference cases (data/reference-cases/README.md, commuter).
    public const int PayPeriods = 10;

    private readonly CitedTaxation _taxation;

    private readonly CitedChildcare _childcare;

    private readonly CitedBenefits _benefits;

    private readonly CitedHousing _housing;

    private readonly CitedTransportation _transportation;

    // What the budget reads of each module for one year (task 3.5): the parameters of the taxes and contributions of Taxation, of the
    // childcare of Childcare, of the benefits of Benefits, of the housing of Housing (task 3.6) and of the transportation of
    // Transportation (task 3.14), each with the cited values that its lines read, and the edition of the reference data of Sources, which holds the same year. A new part of the computation adds a
    // field to the value object of its module, or one value object more for a new module, and this constructor keeps its shape.
    public HouseholdBudget(
        CitedTaxation taxation, CitedChildcare childcare, CitedBenefits benefits, CitedHousing housing, CitedTransportation transportation, ReferenceEdition edition)
    {
        _taxation = taxation ?? throw new DomainException("A household budget needs the parameters of the taxes and contributions.");
        _childcare = childcare ?? throw new DomainException("A household budget needs the parameters of the childcare.");
        _benefits = benefits ?? throw new DomainException("A household budget needs the parameters of the benefits.");
        _housing = housing ?? throw new DomainException("A household budget needs the parameters of the housing.");
        _transportation = transportation ?? throw new DomainException("A household budget needs the parameters of the transportation.");
        Edition = edition ?? throw new DomainException("A household budget needs the edition of its reference data.");

        Year = taxation.Parameters.Year;
        if (childcare.Parameters.Year != Year || benefits.Parameters.Year != Year || housing.Parameters.Year != Year || transportation.Parameters.Year != Year)
            throw new DomainException($"The parameters of a household budget are not all of the year {Year}.");
        if (!edition.Years.Contains(Year))
            throw new DomainException($"The edition of the reference data of a household budget has no year {Year}.");
    }

    public int Year { get; }

    public ReferenceEdition Edition { get; }

    // The parameters of the taxes and contributions of the year.
    private TaxationParameters Taxes => _taxation.Parameters;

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
        var ottawaFees = household.Childcare.Count > 0 ? _childcare.Parameters.OttawaFees(household.Childcare) : null;
        var gatineauFees = household.Childcare.Count > 0 ? _childcare.Parameters.GatineauFees(household.Childcare) : null;
        var ottawaDeduction = DeductionOf(household, ottawaFees, adult);
        var gatineauDeduction = DeductionOf(household, gatineauFees, adult);

        var ottawaFederal = FederalClaims.Alone;
        var ontario = OntarioClaims.Alone;
        var gatineauFederal = FederalClaims.Alone;
        if (household.HasChildren)
        {
            var ottawaNetIncome = OttawaNetIncome(adult, new FederalClaims(null, ottawaDeduction, null));
            ottawaFederal = new FederalClaims(null, ottawaDeduction, Taxes.Dependants.FederalEligibleDependantAmountOf(ottawaNetIncome));
            ontario = new OntarioClaims(null, null, Taxes.Dependants.OntarioEligibleDependantAmountOf(), OntarioChildrenAmount(household));
            var gatineauNetIncome = GatineauNetIncome(adult, new FederalClaims(null, gatineauDeduction, null));
            gatineauFederal = new FederalClaims(null, gatineauDeduction, Taxes.Dependants.FederalEligibleDependantAmountOf(gatineauNetIncome));
        }

        var ottawa = OttawaAdultOf(adult, ottawaFederal, ontario);
        var gatineauContributions = GatineauContributions(adult);
        var gatineauQuebec = Taxes.QuebecIncomeTax.TaxOn(adult.EmploymentIncome, gatineauContributions.Quebec);
        var gatineau = gatineauContributions.Build(
            Taxes.FederalIncomeTax.TaxOnQuebecResident(adult.EmploymentIncome, gatineauContributions.Federal, gatineauFederal), gatineauQuebec);
        var benefits = BenefitsLine(
            household,
            _benefits.Parameters.InOttawa([(ottawa.NetIncome, adult.EmploymentIncome)], ChildAges(household), OttawaAnnualRent(household), OttawaPropertyTax(household)),
            _benefits.Parameters.InGatineau([(gatineau.FederalNetIncome, gatineau.QuebecNetIncome, adult.EmploymentIncome)], ChildAges(household)),
            today);

        CitedValue[] ottawaValues =
        [
            .. ottawa.Values,
            .. household.HasChildren ? [.. _taxation.OntarioSingleParentValues, .. _taxation.OntarioChildrenValues] : Array.Empty<CitedValue>(),
            .. ottawaDeduction is null ? [] : _childcare.FederalValues,
        ];
        CitedValue[] gatineauValues =
        [
            .. gatineau.Values,
            .. household.HasChildren ? _taxation.QuebecSingleParentValues : [],
            .. gatineauDeduction is null ? [] : _childcare.FederalValues,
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
                ottawaFees is { } fees ? _childcare.Parameters.OttawaCost(fees, ottawa.NetIncome + ottawaDeduction!, ottawaDeduction!) : null,
                gatineauFees is not null ? _childcare.Parameters.GatineauCost(household.Childcare, gatineauQuebec.NetIncome) : null,
                today),
            benefits,
            .. HousingLines(household, today),
            SalesTaxLine(household, today),
            .. CarLines(household, today),
            .. TransitLines(household, today),
        ];
        CashFlow? cashFlow = adult.Workplace switch
        {
            Workplace.Ottawa => CashFlowOf(Taxes.QuebecCommuterCashFlow.CashFlowOf(gatineau.Commuter!, PayPeriods), today),
            Workplace.Gatineau => CashFlowOf(Taxes.OntarioCommuterCashFlow.CashFlowOf(ottawa.Reverse!, PayPeriods), today),
            _ => null,
        };
        Assumption[] assumptions =
        [
            .. adult.Workplace is null ? [Assumption.EmployerOnEachSide] : Array.Empty<Assumption>(),
            .. household.HasChildren ? [Assumption.SingleParentClaims] : Array.Empty<Assumption>(),
            .. ChildcareAssumptions(household),
            .. BenefitsAssumptions(household),
            .. HousingAssumptions(household),
            .. SalesTaxAssumptions(household),
            .. CarAssumptions(household),
            .. TransitAssumptions(household),
        ];
        return new ComparisonResult(
            household, lines, assumptions, Edition, cashFlow is null ? [] : [cashFlow], PurchaseOf(household, [ottawa], [gatineau], today));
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
            first.Workplace == Workplace.Ottawa ? CashFlowOf(Taxes.QuebecCommuterCashFlow.CashFlowOf(gatineau.First.Commuter!, PayPeriods), today, 1) : null,
            first.Workplace == Workplace.Gatineau ? CashFlowOf(Taxes.OntarioCommuterCashFlow.CashFlowOf(ottawa.First.Reverse!, PayPeriods), today, 1) : null,
            second.Workplace == Workplace.Ottawa ? CashFlowOf(Taxes.QuebecCommuterCashFlow.CashFlowOf(gatineau.Second.Commuter!, PayPeriods), today, 2) : null,
            second.Workplace == Workplace.Gatineau ? CashFlowOf(Taxes.OntarioCommuterCashFlow.CashFlowOf(ottawa.Second.Reverse!, PayPeriods), today, 2) : null,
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
            .. HousingAssumptions(household),
            .. SalesTaxAssumptions(household),
            .. CarAssumptions(household),
            .. TransitAssumptions(household),
        ];
        var benefits = BenefitsLine(
            household,
            _benefits.Parameters.InOttawa(
                [(ottawa.First.NetIncome, first.EmploymentIncome), (ottawa.Second.NetIncome, second.EmploymentIncome)],
                ChildAges(household),
                OttawaAnnualRent(household),
                OttawaPropertyTax(household)),
            _benefits.Parameters.InGatineau(
                [
                    (gatineau.First.FederalNetIncome, gatineau.First.QuebecNetIncome, first.EmploymentIncome),
                    (gatineau.Second.FederalNetIncome, gatineau.Second.QuebecNetIncome, second.EmploymentIncome),
                ],
                ChildAges(household)),
            today);
        LineItem[] lines =
        [
            taxesAndContributions,
            .. ChildcareLines(household, ottawa.Childcare, gatineau.Childcare, today),
            benefits,
            .. HousingLines(household, today),
            SalesTaxLine(household, today),
            .. CarLines(household, today),
            .. TransitLines(household, today),
        ];
        return new ComparisonResult(
            household,
            lines,
            assumptions,
            Edition,
            cashFlows.OfType<CashFlow>(),
            PurchaseOf(household, [ottawa.First, ottawa.Second], [gatineau.First, gatineau.Second], today));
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
                new LineConfidence([.. _childcare.OttawaValues.Concat(_childcare.GatineauValues).Distinct()], today),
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
                Assumption.OttawaCappedFee(_childcare.Parameters.OntarioFee.DailyMaximum),
                .. household.Childcare.Any(need => !need.Subsidized) ? [Assumption.GatineauDailyRate] : Array.Empty<Assumption>(),
            ];

    // The line "Allocations et crédits remboursables" of a household, received: its benefits on each side, and their confidence on the
    // cited values that each side reads for its situation, those of the children with children, those of the rent with a rent.
    private LineItem BenefitsLine(Household household, OttawaBenefits ottawa, GatineauBenefits gatineau, DateOnly today)
    {
        CitedValue[] values =
        [
            .. _benefits.OttawaValues,
            .. household.HasChildren ? _benefits.OttawaChildrenValues : [],
            .. ottawa.OntarioEnergyProperty is null ? []
                : household.Home is null ? _benefits.OttawaRentValues
                : _benefits.OttawaPropertyTaxValues,
            .. _benefits.GatineauValues,
            .. household.HasChildren ? _benefits.GatineauChildrenValues : [],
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
        .. household.Home is not null ? [Assumption.OntarioEnergyPropertyOwner]
            : OttawaAnnualRent(household) is null ? [Assumption.OntarioEnergyPropertyWithoutRent]
            : Array.Empty<Assumption>(),
        Assumption.SolidarityHousing(Year, household.Home is not null),
        Assumption.NoQuebecWorkersBenefit(Year),
        Assumption.GroceriesSupplementNotAdopted,
        .. household.HasChildren
            ? [Assumption.ChildAges(Year, _benefits.Parameters.SchoolSupplies.AgeMonth, _benefits.Parameters.SchoolSupplies.AgeDay), Assumption.FamilyAllowanceNotYet]
            : Array.Empty<Assumption>(),
    ];

    // The rent that the household pays in a year in Ottawa, which the Ontario energy and property tax credit reads: that of the
    // neighbourhood of its dwelling, or the annual rent it gives without one; null when it gives neither.
    private Money? OttawaAnnualRent(Household household) =>
        household.Dwelling is { } dwelling ? _housing.Parameters.AnnualRentIn(City.Ottawa, dwelling) : household.AnnualRent;

    // The property tax of the year of the house of a household in Ottawa, municipal and education, which the Ontario energy and property
    // tax credit reads as the occupancy cost of an owner; null when it owns none.
    private Money? OttawaPropertyTax(Household household) =>
        household.Home is { } home ? _housing.Parameters.OttawaHomeCost(home, household.Persons).PropertyTax : null;

    // The lines "Loyer" and "Électricité et chauffage" of a household with a dwelling, none without one: the rent of its neighbourhood on
    // each side, with the confidence of the two rents it reads, then the bills of its electricity and of its heating, with the confidence
    // of the tariffs, the energy and the taxes that each side reads for it.
    private IEnumerable<LineItem> HousingLines(Household household, DateOnly today)
    {
        if (household.Home is { } home)
            return HomeLines(household, home, today);
        if (household.Dwelling is not { } dwelling)
            return [];

        var ottawa = _housing.Parameters.OttawaCost(dwelling);
        var gatineau = _housing.Parameters.GatineauCost(dwelling);
        CitedValue[] rents =
        [
            _housing.RentOf(City.Ottawa, dwelling.OttawaNeighbourhood, dwelling.Bedrooms).Value,
            _housing.RentOf(City.Gatineau, dwelling.GatineauNeighbourhood, dwelling.Bedrooms).Value,
        ];
        CitedValue[] energy =
        [
            .. _housing.OttawaElectricityValues,
            .. dwelling.HeatingIncluded ? [] : _housing.OttawaNaturalGasValues,
            .. _housing.GatineauElectricityValues,
            .. dwelling.HeatingIncluded ? [] : _housing.GatineauHeatingValues,
        ];
        return
        [
            new LineItem(
                LineItem.Rent,
                RentLabel,
                LineDirection.Paid,
                ottawa.AnnualRent,
                gatineau.AnnualRent,
                new LineConfidence([.. rents.Distinct()], today),
                ottawa.RentTrace,
                gatineau.RentTrace),
            new LineItem(
                LineItem.Energy,
                EnergyLabel,
                LineDirection.Paid,
                ottawa.Energy,
                gatineau.Energy,
                new LineConfidence([.. energy.Distinct()], today),
                ottawa.EnergyTrace,
                gatineau.EnergyTrace),
        ];
    }

    // The lines "Impôt foncier et services municipaux" and "Électricité et chauffage" of a household that owns its house: its property tax
    // and municipal services on each side, then the bills of the energy of the average house of the province, each with the confidence of
    // the cited values that both sides read for it.
    private IEnumerable<LineItem> HomeLines(Household household, Home home, DateOnly today)
    {
        var ottawa = _housing.Parameters.OttawaHomeCost(home, household.Persons);
        var gatineau = _housing.Parameters.GatineauHomeCost(home);
        return
        [
            new LineItem(
                LineItem.PropertyTax,
                PropertyTaxLabel,
                LineDirection.Paid,
                ottawa.PropertyTotal,
                gatineau.PropertyTotal,
                new LineConfidence([.. _housing.Home.OttawaPropertyValues.Concat(_housing.Home.GatineauPropertyValues).Distinct()], today),
                ottawa.PropertyTrace,
                gatineau.PropertyTrace),
            new LineItem(
                LineItem.Energy,
                EnergyLabel,
                LineDirection.Paid,
                ottawa.Energy,
                gatineau.Energy,
                new LineConfidence([.. _housing.Home.OttawaEnergyValues.Concat(_housing.Home.GatineauEnergyValues).Distinct()], today),
                ottawa.EnergyTrace,
                gatineau.EnergyTrace),
        ];
    }

    // The section of the purchase of the house of a household that owns one, null otherwise: the duties on each side less, for a first
    // home, the refund and the credits, each non-refundable credit at most the tax of the adults of its side before it, with the
    // confidence of the cited values that both sides read for it.
    private LineItem? PurchaseOf(Household household, IReadOnlyList<OttawaAdult> ottawaAdults, IReadOnlyList<GatineauAdult> gatineauAdults, DateOnly today)
    {
        if (household.Home is not { } home)
            return null;

        var ottawa = _housing.Parameters.HomeOwnership.OttawaPurchase(home, Sum(ottawaAdults.Select(adult => adult.FederalBasicTax)));
        var gatineau = _housing.Parameters.HomeOwnership.GatineauPurchase(
            home, Sum(gatineauAdults.Select(adult => adult.FederalBasicTax)), Sum(gatineauAdults.Select(adult => adult.QuebecTax)));
        CitedValue[] values =
        [
            .. _housing.Home.OttawaPurchaseValues,
            .. home.FirstHome ? _housing.Home.OttawaFirstHomeValues : [],
            .. _housing.Home.GatineauPurchaseValues,
            .. home.FirstHome ? _housing.Home.GatineauFirstHomeValues : [],
        ];
        return new LineItem(
            LineItem.Purchase,
            PurchaseLabel,
            LineDirection.Paid,
            ottawa.Total,
            gatineau.Total,
            new LineConfidence([.. values.Distinct()], today),
            ottawa.Trace,
            gatineau.Trace);

        static Money Sum(IEnumerable<Money> amounts) => amounts.Aggregate(Money.Zero, (total, amount) => total + amount);
    }

    // What the comparison assumes of the dwelling of a household, none without one: the source of the rents and the grade of each rent
    // it reads, the neighbourhoods it never estimates, the heating, the energy use and the bill of Hydro Ottawa. For a house (task
    // 5.20): the mortgage and the insurance not counted, the assessed value, the base rate of Gatineau, the water of Ottawa, the energy
    // of the house, the bill of Hydro Ottawa and the purchase.
    private IEnumerable<Assumption> HousingAssumptions(Household household)
    {
        if (household.Home is { } home)
        {
            var parameters = _housing.Parameters.HomeOwnership;
            return
            [
                Assumption.MortgageAndInsuranceNotCounted,
                Assumption.AssessedValue(
                    parameters.OttawaPropertyTax.ValuationIndex, parameters.OttawaPropertyTax.ComparisonIndex, parameters.GatineauPropertyTax.ComparativeFactor),
                Assumption.GatineauBaseRate,
                Assumption.OttawaWater(parameters.OttawaWater.DailyUsePerPerson),
                Assumption.HouseEnergy,
                Assumption.OntarioTieredPlan,
                Assumption.Purchase(home.FirstHome),
            ];
        }

        if (household.Dwelling is not { } dwelling)
            return [];

        var ottawaRent = _housing.RentOf(City.Ottawa, dwelling.OttawaNeighbourhood, dwelling.Bedrooms);
        var gatineauRent = _housing.RentOf(City.Gatineau, dwelling.GatineauNeighbourhood, dwelling.Bedrooms);
        return
        [
            Assumption.RentSource(Year, PlaceOf(City.Ottawa, dwelling), ottawaRent.Grade, PlaceOf(City.Gatineau, dwelling), gatineauRent.Grade),
            Assumption.RentNotEstimated,
            Assumption.Heating(dwelling.HeatingIncluded),
            Assumption.EnergyUse,
            Assumption.OntarioTieredPlan,
        ];
    }

    // The line "Taxes de vente" of a household, paid: the HST in Ottawa, the GST and the QST in Gatineau, on the same basket, placed by
    // the employment income of its adults and by its type; its confidence on the cited values of that basket and the rates of each side.
    private LineItem SalesTaxLine(Household household, DateOnly today)
    {
        var income = household.Adults.Aggregate(Money.Zero, (total, adult) => total + adult.EmploymentIncome);
        var ottawa = Taxes.SalesTax.InOttawa(income, BasketHouseholdOf(household));
        var gatineau = Taxes.SalesTax.InGatineau(income, BasketHouseholdOf(household));
        CitedValue[] values =
        [
            .. _taxation.BasketValuesOf(ottawa.Basket),
            .. _taxation.OttawaSalesTaxValues,
            .. _taxation.GatineauSalesTaxValues,
        ];
        return new LineItem(
            LineItem.SalesTax,
            SalesTaxLabel,
            LineDirection.Paid,
            ottawa.Total,
            gatineau.Total,
            new LineConfidence([.. values.Distinct()], today),
            ottawa.Trace,
            gatineau.Trace);
    }

    // What the comparison assumes of the sales taxes of a household: the estimated basket, what it leaves out, where it is bought and
    // the rules of each side, and, with children, the categories of the children.
    private IEnumerable<Assumption> SalesTaxAssumptions(Household household)
    {
        var paperPeriods = Taxes.SalesTax.Quebec.OtherPaperArticlesQst;
        return
        [
            Assumption.SalesTaxBasket(Taxes.SalesTax.Spending.SurveyPriceIndex.Year, Taxes.SalesTax.Spending.BasketPriceIndex.Year),
            Assumption.SalesTaxExclusions,
            Assumption.SalesTaxWhereBought(
                Taxes.SalesTax.Ontario.HstRate.Fraction,
                Taxes.SalesTax.Ontario.ChildrensClothingRebate.Fraction,
                paperPeriods.FirstOrDefault(period => period.From > new DateOnly(Year, 1, 1) && period.Rate.Fraction == 0m)?.From),
            .. household.HasChildren ? [Assumption.SalesTaxChildren] : Array.Empty<Assumption>(),
        ];
    }

    // The line "Auto" of a household with a car, none without one: what its cars cost on each side, a driver's licence per car and at most
    // one per adult, with the confidence of the values that each side reads.
    private IEnumerable<LineItem> CarLines(Household household, DateOnly today)
    {
        if (household.Cars.Count == 0)
            return [];

        var ottawa = _transportation.Parameters.OttawaCars(household.Cars, household.Adults.Count);
        var gatineau = _transportation.Parameters.GatineauCars(household.Cars, household.Adults.Count);
        return
        [
            new LineItem(
                LineItem.Car,
                CarLabel,
                LineDirection.Paid,
                ottawa.Total,
                gatineau.Total,
                new LineConfidence([.. _transportation.OttawaCarValues.Concat(_transportation.GatineauCarValues).Distinct()], today),
                ottawa.Trace,
                gatineau.Trace),
        ];
    }

    // The line "Transport en commun" of a household with an adult who goes to work by public transit, none otherwise: on each side, each
    // such adult with its office on its side or across the river, with the confidence of the fares of both networks, which the adult
    // reads on the side where its office is across the river.
    private IEnumerable<LineItem> TransitLines(Household household, DateOnly today)
    {
        if (!household.UsesTransit)
            return [];

        var parameters = _transportation.Parameters;
        var ottawa = new HouseholdTransitCost(household.Adults.Select(adult =>
            adult.Transit is { } commute ? parameters.OttawaTransitOf(commute, adult.Workplace == Workplace.Gatineau) : null));
        var gatineau = new HouseholdTransitCost(household.Adults.Select(adult =>
            adult.Transit is { } commute ? parameters.GatineauTransitOf(commute, adult.Workplace == Workplace.Ottawa) : null));
        return
        [
            new LineItem(
                LineItem.Transit,
                TransitLabel,
                LineDirection.Paid,
                ottawa.Total,
                gatineau.Total,
                new LineConfidence([.. _transportation.OttawaTransitValues.Concat(_transportation.GatineauTransitValues).Distinct()], today),
                ottawa.Trace,
                gatineau.Trace),
        ];
    }

    // What the comparison assumes of the cars of a household, none without one: the estimated insurance, the typical car and its
    // gasoline, the registration and the driver's licences, and what the line leaves out.
    private static IEnumerable<Assumption> CarAssumptions(Household household) =>
        household.Cars.Count == 0
            ? []
            : [Assumption.CarInsuranceEstimate, Assumption.TypicalCar, Assumption.CarRegistrationAndLicence, Assumption.CarExclusions];

    // What the comparison assumes of the public transit of a household, none without an adult who goes to work by it: the rule of its
    // fares, and what the telework changes.
    private static IEnumerable<Assumption> TransitAssumptions(Household household) =>
        household.UsesTransit ? [Assumption.TransitRule, Assumption.TransitTelework] : [];

    // The type of household whose spending on the categories of the children the basket reads.
    private static BasketHousehold BasketHouseholdOf(Household household) =>
        !household.HasChildren ? BasketHousehold.WithoutChildren
        : household.IsCouple ? BasketHousehold.CoupleWithChildren
        : BasketHousehold.LoneParent;

    // Where the dwelling is in that city, as the assumption of the rent says it: the name of its neighbourhood, or the average of the
    // city.
    private string PlaceOf(City city, Dwelling dwelling) =>
        dwelling.NeighbourhoodIn(city) is { } code && _housing.Parameters.RentsOf(city).Find(code) is { } rents
            ? $"le quartier {rents.Neighbourhood.Name}"
            : "la moyenne de la ville";

    // The ages at December 31 of the children of the household, in their order.
    private static int[] ChildAges(Household household) => [.. household.Children.Select(child => child.Age)];

    // Line 21400 of an adult of that household for those fees: the deduction for child care expenses on its earned income, its
    // employment income; null without fees.
    private Money? DeductionOf(Household household, Money? fees, Adult claimant) =>
        fees is { } paid ? _childcare.Parameters.DeductionFor(paid, household.ChildrenUnder(ChildcareExpenseDeduction.AgeLimit), claimant.EmploymentIncome) : null;

    // Line 75 of the ON428 of the adult who claims the reduction for the dependent children under 19 of the household; null without them.
    private Money? OntarioChildrenAmount(Household household) =>
        household.ChildrenUnder(DependantParameters.OntarioReductionAgeLimit) is var children and > 0 ? Taxes.Dependants.OntarioDependantChildrenAmountOf(children) : null;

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
        var fees = household.Childcare.Count > 0 ? _childcare.Parameters.OttawaFees(household.Childcare) : null;
        var firstClaims = FirstClaimsTheDeduction(OttawaNetIncome(first, FederalClaims.Alone), OttawaNetIncome(second, FederalClaims.Alone));
        var deduction = DeductionOf(household, fees, firstClaims ? first : second);
        var (firstDeduction, secondDeduction) = firstClaims ? (deduction, (Money?)null) : (null, deduction);

        var (firstNetIncome, secondNetIncome) = (
            OttawaNetIncome(first, new FederalClaims(null, firstDeduction, null)),
            OttawaNetIncome(second, new FederalClaims(null, secondDeduction, null)));
        var (firstFederal, secondFederal) = Taxes.Couple.FederalSpouseAmounts(firstNetIncome, secondNetIncome);
        var (firstOntario, secondOntario) = Taxes.Couple.OntarioSpouseAmounts(firstNetIncome, secondNetIncome);
        var family = firstNetIncome + secondNetIncome;
        var children = household.ChildrenUnder(DependantParameters.OntarioReductionAgeLimit);
        var (firstChildren, secondChildren) = children > 0
            ? Taxes.Dependants.OntarioDependantChildrenAmounts(firstNetIncome, secondNetIncome, children)
            : (null, null);

        var one = OttawaAdultOf(first, new FederalClaims(firstFederal, firstDeduction, null), new OntarioClaims(firstOntario, family, null, firstChildren));
        var two = OttawaAdultOf(second, new FederalClaims(secondFederal, secondDeduction, null), new OntarioClaims(secondOntario, family, null, secondChildren));
        CitedValue[] values =
        [
            .. one.Values, .. two.Values, .. _taxation.OntarioCoupleValues,
            .. children > 0 ? _taxation.OntarioChildrenValues : [],
            .. deduction is null ? [] : _childcare.FederalValues,
        ];
        return (
            new CoupleTaxesAndContributions(one.Trace, two.Trace),
            one,
            two,
            values,
            fees is { } paid ? _childcare.Parameters.OttawaCost(paid, one.NetIncome + two.NetIncome + deduction!, deduction!) : null);
    }

    // The net income (line 23600) of an adult of Ottawa with those claims, as the reverse case when it works in Gatineau.
    private Money OttawaNetIncome(Adult adult, FederalClaims claims) =>
        Taxes.FederalIncomeTax.TaxOn(adult.EmploymentIncome, OttawaContributions(adult), claims).NetIncome;

    // The amounts that the T1 of an adult of Ottawa takes from its payroll contributions: those of the reverse case when it works in
    // Gatineau, of an employee outside Quebec otherwise.
    private FederalContributionAmounts OttawaContributions(Adult adult) => adult.Workplace == Workplace.Gatineau
        ? Taxes.OntarioCommuterPayroll.ContributionsOn(adult.EmploymentIncome).FederalAmounts
        : Taxes.FederalPayroll.ContributionsOn(adult.EmploymentIncome).FederalAmounts;

    private OttawaAdult OttawaAdultOf(Adult adult, FederalClaims federal, OntarioClaims ontario)
    {
        if (adult.Workplace == Workplace.Gatineau)
        {
            var reverse = OttawaCommuterTaxesAndContributions(adult.EmploymentIncome, federal, ontario);
            return new OttawaAdult(reverse.Trace, _taxation.OntarioCommuterValues, reverse, reverse.Total, reverse.Federal.NetIncome, reverse.Federal.BasicTax);
        }

        var resident = OttawaTaxesAndContributions(adult.EmploymentIncome, federal, ontario);
        return new OttawaAdult(resident.Trace, _taxation.OntarioResidentValues, null, resident.Total, resident.Federal.NetIncome, resident.Federal.BasicTax);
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
        var fees = household.Childcare.Count > 0 ? _childcare.Parameters.GatineauFees(household.Childcare) : null;
        var firstClaims = FirstClaimsTheDeduction(GatineauNetIncome(first, FederalClaims.Alone), GatineauNetIncome(second, FederalClaims.Alone));
        var deduction = DeductionOf(household, fees, firstClaims ? first : second);
        var (firstDeduction, secondDeduction) = firstClaims ? (deduction, (Money?)null) : (null, deduction);

        var (firstFederal, secondFederal) = Taxes.Couple.FederalSpouseAmounts(
            GatineauNetIncome(first, new FederalClaims(null, firstDeduction, null)),
            GatineauNetIncome(second, new FederalClaims(null, secondDeduction, null)));
        var (firstQuebec, secondQuebec) = QuebecIncomeTax.WithSpouseTransfers(
            Taxes.QuebecIncomeTax.TaxOnAdultOfACouple(first.EmploymentIncome, one.Quebec),
            Taxes.QuebecIncomeTax.TaxOnAdultOfACouple(second.EmploymentIncome, two.Quebec));

        var firstAdult = one.Build(
            Taxes.FederalIncomeTax.TaxOnQuebecResident(first.EmploymentIncome, one.Federal, new FederalClaims(firstFederal, firstDeduction, null)), firstQuebec);
        var secondAdult = two.Build(
            Taxes.FederalIncomeTax.TaxOnQuebecResident(second.EmploymentIncome, two.Federal, new FederalClaims(secondFederal, secondDeduction, null)), secondQuebec);
        return (
            new CoupleTaxesAndContributions(firstAdult.Trace, secondAdult.Trace),
            firstAdult,
            secondAdult,
            [.. firstAdult.Values, .. secondAdult.Values, .. _taxation.QuebecCoupleValues, .. deduction is null ? [] : _childcare.FederalValues],
            fees is not null ? _childcare.Parameters.GatineauCost(household.Childcare, firstQuebec.NetIncome + secondQuebec.NetIncome) : null);
    }

    // The federal net income (line 23600) of an adult of Gatineau with those claims, as the commuter when it works in Ottawa.
    private Money GatineauNetIncome(Adult adult, FederalClaims claims) =>
        Taxes.FederalIncomeTax.TaxOnQuebecResident(adult.EmploymentIncome, GatineauContributions(adult).Federal, claims).NetIncome;

    // The amounts that the T1 and the TP-1 of an adult of Gatineau take from its payroll contributions, as the commuter when it works in
    // Ottawa, and how its taxes and contributions are built on them.
    private (FederalContributionAmounts Federal, QuebecContributionAmounts Quebec, Func<QuebecResidentFederalIncomeTax, QuebecIncomeTax, GatineauAdult> Build)
        GatineauContributions(Adult adult)
    {
        if (adult.Workplace == Workplace.Ottawa)
        {
            var commuter = Taxes.QuebecCommuterPayroll.ContributionsOn(adult.EmploymentIncome);
            return (commuter.FederalAmounts, commuter.QuebecAmounts, (federal, quebec) =>
            {
                var taxes = new QuebecCommuterTaxesAndContributions(commuter, federal, quebec);
                return new GatineauAdult(
                    taxes.Trace, _taxation.QuebecCommuterValues, taxes, taxes.Total, federal.NetIncome, quebec.NetIncome, federal.BasicTax, quebec.TaxAfterCredits);
            });
        }

        var resident = Taxes.QuebecPayroll.ContributionsOn(adult.EmploymentIncome);
        return (resident.FederalAmounts, resident.QuebecAmounts, (federal, quebec) =>
        {
            var taxes = new QuebecTaxesAndContributions(resident, federal, quebec);
            return new GatineauAdult(
                taxes.Trace, _taxation.QuebecResidentValues, null, taxes.Total, federal.NetIncome, quebec.NetIncome, federal.BasicTax, quebec.TaxAfterCredits);
        });
    }

    // The cash flow of the commuter of Gatineau, a resident of Quebec whose employer is in Ottawa, paid in PayPeriods equal pays.
    public QuebecCommuterCashFlow GatineauCommuterCashFlow(Money employmentIncome) =>
        Taxes.QuebecCommuterCashFlow.CashFlowOf(GatineauCommuterTaxesAndContributions(employmentIncome), PayPeriods);

    // The cash flow of the reverse case, a resident of Ontario whose employer is in Gatineau, paid in PayPeriods equal pays.
    public OntarioCommuterCashFlow OttawaCommuterCashFlow(Money employmentIncome) =>
        Taxes.OntarioCommuterCashFlow.CashFlowOf(OttawaCommuterTaxesAndContributions(employmentIncome), PayPeriods);

    // A resident of Ontario, employee outside Quebec: the payroll contributions to the CPP and EI, the federal income tax on them, then
    // the Ontario income tax on that.
    public OntarioTaxesAndContributions OttawaTaxesAndContributions(Money employmentIncome)
    {
        var contributions = Taxes.FederalPayroll.ContributionsOn(employmentIncome);
        var federal = Taxes.FederalIncomeTax.TaxOn(employmentIncome, contributions);
        return new OntarioTaxesAndContributions(contributions, federal, Taxes.OntarioIncomeTax.TaxOn(federal));
    }

    // The reverse case, a resident of Ontario whose employer is in Gatineau: the QPP, EI and the QPIP withheld in Quebec and reconciled
    // on the T2204, the federal income tax on them, then the Ontario income tax on that.
    public OntarioCommuterTaxesAndContributions OttawaCommuterTaxesAndContributions(Money employmentIncome)
    {
        var contributions = Taxes.OntarioCommuterPayroll.ContributionsOn(employmentIncome);
        var federal = Taxes.FederalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, Taxes.OntarioIncomeTax.TaxOn(federal));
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
        var contributions = Taxes.FederalPayroll.ContributionsOn(employmentIncome);
        var federal = Taxes.FederalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts, federalClaims);
        return new OntarioTaxesAndContributions(contributions, federal, Taxes.OntarioIncomeTax.TaxOn(federal, ontarioClaims));
    }

    // The reverse case with what its household adds to its returns: its claims on the T1 and on the ON428.
    public OntarioCommuterTaxesAndContributions OttawaCommuterTaxesAndContributions(Money employmentIncome, FederalClaims federalClaims, OntarioClaims ontarioClaims)
    {
        var contributions = Taxes.OntarioCommuterPayroll.ContributionsOn(employmentIncome);
        var federal = Taxes.FederalIncomeTax.TaxOn(employmentIncome, contributions.FederalAmounts, federalClaims);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, Taxes.OntarioIncomeTax.TaxOn(federal, ontarioClaims));
    }

    // A resident of Quebec, employee in Quebec: the payroll contributions to the QPP, EI at the rate in Quebec and the QPIP, then the
    // federal income tax of a resident of Quebec and the Quebec income tax on them.
    public QuebecTaxesAndContributions GatineauTaxesAndContributions(Money employmentIncome)
    {
        var contributions = Taxes.QuebecPayroll.ContributionsOn(employmentIncome);
        return new QuebecTaxesAndContributions(
            contributions,
            Taxes.FederalIncomeTax.TaxOnQuebecResident(employmentIncome, contributions),
            Taxes.QuebecIncomeTax.TaxOn(employmentIncome, contributions));
    }

    // The commuter of Gatineau, a resident of Quebec whose employer is in Ottawa: the CPP and EI withheld outside Quebec, reconciled on
    // schedule 10 of the T1 and schedule R of the TP-1 with the QPIP payable, then the federal income tax of a resident of Quebec and the
    // Quebec income tax on them.
    public QuebecCommuterTaxesAndContributions GatineauCommuterTaxesAndContributions(Money employmentIncome)
    {
        var contributions = Taxes.QuebecCommuterPayroll.ContributionsOn(employmentIncome);
        return new QuebecCommuterTaxesAndContributions(
            contributions,
            Taxes.FederalIncomeTax.TaxOnQuebecResident(employmentIncome, contributions.FederalAmounts),
            Taxes.QuebecIncomeTax.TaxOn(employmentIncome, contributions.QuebecAmounts));
    }

    // The cash flow of the commuter on the side of Gatineau: its instalments of either return, the date of its Quebec balance, and its
    // notes, the transfer of line 43800 among them.
    private CashFlow CashFlowOf(QuebecCommuterCashFlow cashFlow, DateOnly today, int? adult = null) => new(
        Province.Quebec,
        adult is { } number ? cashFlow.Trace.OfAdult(number) : cashFlow.Trace,
        new LineConfidence(_taxation.QuebecCommuterCashFlowValues, today),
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
        new LineConfidence(_taxation.OntarioCommuterCashFlowValues, today),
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

    // An adult of a couple in Ottawa: the trace of its taxes and contributions, the cited values its situation reads, and those of the
    // reverse case when it works in Gatineau, for its cash flow.
    // Its total and its net income (line 23600) too, and its basic federal tax (line 42900), which the home buyers' credit lowers.
    private sealed record OttawaAdult(
        ComputationTrace Trace, IReadOnlyList<CitedValue> Values, OntarioCommuterTaxesAndContributions? Reverse, Money Total, Money NetIncome, Money FederalBasicTax);

    // An adult of a couple in Gatineau: the same, and those of the commuter when it works in Ottawa, with its federal net income (line
    // 23600 of the T1) and its Quebec net income (line 275 of the TP-1), which the benefits read, and its basic federal tax and its Quebec
    // tax after its non-refundable credits, which the home buyers' credits lower.
    private sealed record GatineauAdult(
        ComputationTrace Trace,
        IReadOnlyList<CitedValue> Values,
        QuebecCommuterTaxesAndContributions? Commuter,
        Money Total,
        Money FederalNetIncome,
        Money QuebecNetIncome,
        Money FederalBasicTax,
        Money QuebecTax);
}
