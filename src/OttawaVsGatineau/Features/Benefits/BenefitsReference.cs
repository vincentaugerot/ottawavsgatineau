using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Benefits;

// The translation of data/<year>/federal/benefits.json, data/<year>/ontario/benefits.json and data/<year>/quebec/benefits.json (format
// in data/README.md, tasks 2.10 and 2.11) into the benefits parameters of the domain, for every year whose three files exist, once, when
// the application starts (AddBenefitsModule, AddSingletonBuiltAtStart): every error of every file at once in a ReferenceDataException,
// each naming the file and the path at fault, a rule between values at the path of their group. A year without one of the three files
// has no parameters: asking for them throws a KeyNotFoundException that names the file. It keeps the cited values that it reads, by the
// situation that reads them, which give the confidence of the line "Allocations et crédits remboursables". Two groups are never read:
// the one-time supplement of 2027 of the groceries and essentials benefit (served once adopted, decision of the maintainer of
// 2026-11-25) and the family allowance of Quebec, whose amounts of January to June 2027 are not published (decision of the maintainer,
// task 2.13): the task that adds them translates them, with the check that its periods cover the payment period.
public sealed class BenefitsReference
{
    public const string Subject = "benefits";

    public const string CanadaChild = "$.canadaChildBenefit";
    public const string CanadaChildMaximumUnder6 = "$.canadaChildBenefit.maximumPerChildUnder6";
    public const string CanadaChildMaximum6To17 = "$.canadaChildBenefit.maximumPerChild6To17";
    public const string CanadaChildFirstThreshold = "$.canadaChildBenefit.firstReductionThreshold";
    public const string CanadaChildSecondThreshold = "$.canadaChildBenefit.secondReductionThreshold";
    public const string CanadaChildReductions = "$.canadaChildBenefit.reductions";

    public const string Groceries = "$.groceriesAndEssentialsBenefit";
    public const string GroceriesAdultAmount = "$.groceriesAndEssentialsBenefit.adultAmount";
    public const string GroceriesSpouseAmount = "$.groceriesAndEssentialsBenefit.spouseAmount";
    public const string GroceriesChildAmount = "$.groceriesAndEssentialsBenefit.childAmount";
    public const string GroceriesSingleParentFirstChildAmount = "$.groceriesAndEssentialsBenefit.singleParentFirstChildAmount";
    public const string GroceriesSingleSupplementMaximum = "$.groceriesAndEssentialsBenefit.singleSupplement.maximum";
    public const string GroceriesSingleSupplementPhaseInThreshold = "$.groceriesAndEssentialsBenefit.singleSupplement.phaseInThreshold";
    public const string GroceriesSingleSupplementPhaseInRate = "$.groceriesAndEssentialsBenefit.singleSupplement.phaseInRate";
    public const string GroceriesReductionThreshold = "$.groceriesAndEssentialsBenefit.reductionThreshold";
    public const string GroceriesReductionRate = "$.groceriesAndEssentialsBenefit.reductionRate";

    public const string Workers = "$.canadaWorkersBenefit";
    public const string WorkersWorkingIncomeThreshold = "$.canadaWorkersBenefit.workingIncomeThreshold";
    public const string WorkersPhaseInRate = "$.canadaWorkersBenefit.phaseInRate";
    public const string WorkersSingle = "$.canadaWorkersBenefit.single";
    public const string WorkersFamily = "$.canadaWorkersBenefit.family";
    public const string WorkersReductionRate = "$.canadaWorkersBenefit.reductionRate";
    public const string WorkersSecondEarnerExemption = "$.canadaWorkersBenefit.secondEarnerExemption";

    public const string OntarioChild = "$.ontarioChildBenefit";
    public const string OntarioChildMaximum = "$.ontarioChildBenefit.maximumPerChild";
    public const string OntarioChildReductionThreshold = "$.ontarioChildBenefit.reductionThreshold";
    public const string OntarioChildReductionRate = "$.ontarioChildBenefit.reductionRate";

    public const string SalesTax = "$.salesTaxCredit";
    public const string SalesTaxAmountPerPerson = "$.salesTaxCredit.amountPerPerson";
    public const string SalesTaxSingleThreshold = "$.salesTaxCredit.singleReductionThreshold";
    public const string SalesTaxFamilyThreshold = "$.salesTaxCredit.familyReductionThreshold";
    public const string SalesTaxReductionRate = "$.salesTaxCredit.reductionRate";

    public const string EnergyProperty = "$.energyAndPropertyTaxCredit";
    public const string EnergyPropertyRentRate = "$.energyAndPropertyTaxCredit.rentOccupancyCostRate";
    public const string EnergyPropertyEnergyMaximum = "$.energyAndPropertyTaxCredit.energyComponentMaximum";
    public const string EnergyPropertyTaxRate = "$.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate";
    public const string EnergyPropertyTaxMaximum = "$.energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum";
    public const string EnergyPropertyTaxBaseAmount = "$.energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount";
    public const string EnergyPropertySingleThreshold = "$.energyAndPropertyTaxCredit.singleReductionThreshold";
    public const string EnergyPropertyFamilyThreshold = "$.energyAndPropertyTaxCredit.familyReductionThreshold";
    public const string EnergyPropertyReductionRate = "$.energyAndPropertyTaxCredit.reductionRate";

    public const string SchoolSupplies = "$.schoolSuppliesSupplement";
    public const string SchoolSuppliesAmount = "$.schoolSuppliesSupplement.amount";
    public const string SchoolSuppliesMinimumAge = "$.schoolSuppliesSupplement.minimumAge";
    public const string SchoolSuppliesMaximumAge = "$.schoolSuppliesSupplement.maximumAge";
    public const string SchoolSuppliesAgeMonth = "$.schoolSuppliesSupplement.ageDate.month";
    public const string SchoolSuppliesAgeDay = "$.schoolSuppliesSupplement.ageDate.day";

    public const string Solidarity = "$.solidarityCredit";
    public const string SolidarityQstBaseAmount = "$.solidarityCredit.qstComponent.baseAmount";
    public const string SolidarityQstSpouseAmount = "$.solidarityCredit.qstComponent.spouseAmount";
    public const string SolidarityQstLivingAloneAmount = "$.solidarityCredit.qstComponent.livingAloneAmount";
    public const string SolidarityHousingCoupleAmount = "$.solidarityCredit.housingComponent.coupleAmount";
    public const string SolidarityHousingSingleAmount = "$.solidarityCredit.housingComponent.singleOrSingleParentAmount";
    public const string SolidarityHousingAmountPerChild = "$.solidarityCredit.housingComponent.amountPerChild";
    public const string SolidarityReductionThreshold = "$.solidarityCredit.reductionThreshold";
    public const string SolidarityReductionRate = "$.solidarityCredit.reductionRate";
    public const string SolidaritySingleComponentReductionRate = "$.solidarityCredit.singleComponentReductionRate";

    public const string WorkPremium = "$.workPremium";
    public const string WorkPremiumOneAdult = "$.workPremium.oneAdult";
    public const string WorkPremiumCouple = "$.workPremium.couple";
    public const string WorkPremiumReductionRate = "$.workPremium.reductionRate";

    // The groups that the translation never reads, and why (decisions of the maintainer of 2026-11-25, tasks 2.10 and 2.13).
    public const string GroceriesOneTimeSupplement2027 = "$.groceriesAndEssentialsBenefit.oneTimeSupplement2027";
    public const string FamilyAllowance = "$.familyAllowance";

    // The number of reductions of the Canada child benefit: one, two, three, then four children or more.
    public const int CanadaChildReductionCount = 4;

    private readonly IReadOnlyDictionary<int, Translation> _years;

    private BenefitsReference(IReadOnlyDictionary<int, Translation> years) => _years = years;

    // The first rate, the fixed amount and the second rate of the reduction of the Canada child benefit at that index.
    public static string CanadaChildFirstRate(int index) => $"{CanadaChildReductions}[{index}].firstRate";

    public static string CanadaChildSecondBaseAmount(int index) => $"{CanadaChildReductions}[{index}].secondBaseAmount";

    public static string CanadaChildSecondRate(int index) => $"{CanadaChildReductions}[{index}].secondRate";

    // The years whose three benefits files exist, ascending.
    public IReadOnlyList<int> Years => [.. _years.Keys.Order()];

    public BenefitsParameters Parameters(int year) => Find(year).Parameters;

    // The cited values that the benefits of every household of Ottawa read: the groceries and essentials benefit (without its
    // supplement of 2027), the Canada workers benefit and the Ontario sales tax credit.
    public IReadOnlyList<CitedValue> OttawaValues(int year) => Find(year).OttawaValues;

    // The cited values that the benefits of the children of Ottawa add: the Canada child benefit and the Ontario child benefit.
    public IReadOnlyList<CitedValue> OttawaChildrenValues(int year) => Find(year).OttawaChildrenValues;

    // The cited values that a rent adds in Ottawa: the Ontario energy and property tax credit.
    public IReadOnlyList<CitedValue> OttawaRentValues(int year) => Find(year).OttawaRentValues;

    // The cited values that the property tax of an owner adds in Ottawa (task 5.20): the Ontario energy and property tax credit without
    // the share of the rent, the occupancy cost of an owner being its property tax.
    public IReadOnlyList<CitedValue> OttawaPropertyTaxValues(int year) => Find(year).OttawaPropertyTaxValues;

    // The cited values that the benefits of every household of Gatineau read: the groceries and essentials benefit, the solidarity tax
    // credit and the work premium.
    public IReadOnlyList<CitedValue> GatineauValues(int year) => Find(year).GatineauValues;

    // The cited values that the benefits of the children of Gatineau add: the Canada child benefit and the supplement for school
    // supplies.
    public IReadOnlyList<CitedValue> GatineauChildrenValues(int year) => Find(year).GatineauChildrenValues;

    public static BenefitsReference From(ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var years = new Dictionary<int, Translation>();
        foreach (var year in catalog.Years)
        {
            if (catalog.FindDocument(year, Jurisdiction.Federal, Subject) is not { } federal
                || catalog.FindDocument(year, Jurisdiction.Ontario, Subject) is not { } ontario
                || catalog.FindDocument(year, Jurisdiction.Quebec, Subject) is not { } quebec)
            {
                continue;
            }

            try
            {
                years.Add(year, Translate(federal, ontario, quebec));
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
            }
        }

        return errors.Count == 0 ? new BenefitsReference(years) : throw new ReferenceDataException(errors);
    }

    // The parameters of the year of the three files, each read on its own so that the errors of all three come at once.
    public static BenefitsParameters Parameters(
        ReferenceDocument federal,
        ReferenceDocument ontario,
        ReferenceDocument quebec,
        ICollection<ReferenceValue>? federalRead = null,
        ICollection<ReferenceValue>? ontarioRead = null,
        ICollection<ReferenceValue>? quebecRead = null)
    {
        Check(federal, Jurisdiction.Federal, "federal");
        Check(ontario, Jurisdiction.Ontario, "ontario");
        Check(quebec, Jurisdiction.Quebec, "quebec");
        if (ontario.Year != federal.Year || quebec.Year != federal.Year)
            throw new ArgumentException($"{ontario.File} and {quebec.File} are not both of the year of {federal.File}.", nameof(ontario));

        var federalReader = new ReferenceReader(federal, federalRead);
        var canadaChild = ReadCanadaChild(federalReader);
        var groceries = ReadGroceries(federalReader);
        var workers = ReadWorkers(federalReader);

        var ontarioReader = new ReferenceReader(ontario, ontarioRead);
        var ontarioChild = ReadOntarioChild(ontarioReader);
        var salesTax = ReadSalesTax(ontarioReader);
        var energyProperty = ReadEnergyProperty(ontarioReader);

        var quebecReader = new ReferenceReader(quebec, quebecRead);
        var schoolSupplies = ReadSchoolSupplies(quebecReader);
        var solidarity = ReadSolidarity(quebecReader);
        var workPremium = ReadWorkPremium(quebecReader);

        if (ontarioReader.Errors.Count > 0 || quebecReader.Errors.Count > 0)
            throw new ReferenceDataException([.. federalReader.Errors, .. ontarioReader.Errors, .. quebecReader.Errors]);

        var parameters = federalReader.Build("$", () => new BenefitsParameters(
            federal.Year, canadaChild!, groceries!, workers!, ontarioChild!, salesTax!, energyProperty!, schoolSupplies!, solidarity!, workPremium!));
        return federalReader.Result(parameters);
    }

    private static CanadaChildBenefit? ReadCanadaChild(ReferenceReader reader)
    {
        var under6 = reader.Money(CanadaChildMaximumUnder6);
        var from6To17 = reader.Money(CanadaChildMaximum6To17);
        var firstThreshold = reader.Money(CanadaChildFirstThreshold);
        var secondThreshold = reader.Money(CanadaChildSecondThreshold);
        var count = reader.Count(CanadaChildReductions);
        var reductions = Enumerable.Range(0, count)
            .Select(index =>
            {
                var firstRate = reader.Rate(CanadaChildFirstRate(index));
                var secondBaseAmount = reader.Money(CanadaChildSecondBaseAmount(index));
                var secondRate = reader.Rate(CanadaChildSecondRate(index));
                return reader.Build($"{CanadaChildReductions}[{index}]", () => new CanadaChildBenefitReduction(firstRate!, secondBaseAmount!, secondRate!));
            })
            .ToArray();
        return reader.Build(CanadaChild, () => count == CanadaChildReductionCount
            ? new CanadaChildBenefit(under6!, from6To17!, firstThreshold!, secondThreshold!, reductions.Select(reduction => reduction!))
            : throw new Domain.DomainException(
                $"{CanadaChildReductions} has {count} reductions, not {CanadaChildReductionCount}: one, two, three, then four children or more."));
    }

    private static GroceriesAndEssentialsBenefit? ReadGroceries(ReferenceReader reader)
    {
        var adult = reader.Money(GroceriesAdultAmount);
        var spouse = reader.Money(GroceriesSpouseAmount);
        var child = reader.Money(GroceriesChildAmount);
        var firstChild = reader.Money(GroceriesSingleParentFirstChildAmount);
        var supplementMaximum = reader.Money(GroceriesSingleSupplementMaximum);
        var supplementThreshold = reader.Money(GroceriesSingleSupplementPhaseInThreshold);
        var supplementRate = reader.Rate(GroceriesSingleSupplementPhaseInRate);
        var threshold = reader.Money(GroceriesReductionThreshold);
        var rate = reader.Rate(GroceriesReductionRate);
        return reader.Build(Groceries, () => new GroceriesAndEssentialsBenefit(
            adult!, spouse!, child!, firstChild!, supplementMaximum!, supplementThreshold!, supplementRate!, threshold!, rate!));
    }

    private static CanadaWorkersBenefit? ReadWorkers(ReferenceReader reader)
    {
        var threshold = reader.Money(WorkersWorkingIncomeThreshold);
        var phaseInRate = reader.Rate(WorkersPhaseInRate);
        var single = ReadWorkersAmounts(reader, WorkersSingle);
        var family = ReadWorkersAmounts(reader, WorkersFamily);
        var reductionRate = reader.Rate(WorkersReductionRate);
        var exemption = reader.Money(WorkersSecondEarnerExemption);
        return reader.Build(Workers, () => new CanadaWorkersBenefit(threshold!, phaseInRate!, single!, family!, reductionRate!, exemption!));
    }

    private static CanadaWorkersBenefitAmounts? ReadWorkersAmounts(ReferenceReader reader, string group)
    {
        var maximum = reader.Money($"{group}.maximum");
        var threshold = reader.Money($"{group}.reductionThreshold");
        return reader.Build(group, () => new CanadaWorkersBenefitAmounts(maximum!, threshold!));
    }

    private static OntarioChildBenefit? ReadOntarioChild(ReferenceReader reader)
    {
        var maximum = reader.Money(OntarioChildMaximum);
        var threshold = reader.Money(OntarioChildReductionThreshold);
        var rate = reader.Rate(OntarioChildReductionRate);
        return reader.Build(OntarioChild, () => new OntarioChildBenefit(maximum!, threshold!, rate!));
    }

    private static OntarioSalesTaxCredit? ReadSalesTax(ReferenceReader reader)
    {
        var amount = reader.Money(SalesTaxAmountPerPerson);
        var single = reader.Money(SalesTaxSingleThreshold);
        var family = reader.Money(SalesTaxFamilyThreshold);
        var rate = reader.Rate(SalesTaxReductionRate);
        return reader.Build(SalesTax, () => new OntarioSalesTaxCredit(amount!, single!, family!, rate!));
    }

    private static OntarioEnergyAndPropertyTaxCredit? ReadEnergyProperty(ReferenceReader reader)
    {
        var rentRate = reader.Rate(EnergyPropertyRentRate);
        var energyMaximum = reader.Money(EnergyPropertyEnergyMaximum);
        var taxRate = reader.Rate(EnergyPropertyTaxRate);
        var taxMaximum = reader.Money(EnergyPropertyTaxMaximum);
        var taxBase = reader.Money(EnergyPropertyTaxBaseAmount);
        var single = reader.Money(EnergyPropertySingleThreshold);
        var family = reader.Money(EnergyPropertyFamilyThreshold);
        var rate = reader.Rate(EnergyPropertyReductionRate);
        return reader.Build(EnergyProperty, () => new OntarioEnergyAndPropertyTaxCredit(
            rentRate!, energyMaximum!, taxRate!, taxMaximum!, taxBase!, single!, family!, rate!));
    }

    private static SchoolSuppliesSupplement? ReadSchoolSupplies(ReferenceReader reader)
    {
        var amount = reader.Money(SchoolSuppliesAmount);
        var minimumAge = reader.Number(SchoolSuppliesMinimumAge);
        var maximumAge = reader.Number(SchoolSuppliesMaximumAge);
        var month = reader.Number(SchoolSuppliesAgeMonth);
        var day = reader.Number(SchoolSuppliesAgeDay);
        return reader.Build(SchoolSupplies, () => new SchoolSuppliesSupplement(
            amount!,
            WholeNumber(minimumAge!.Value, SchoolSuppliesMinimumAge),
            WholeNumber(maximumAge!.Value, SchoolSuppliesMaximumAge),
            WholeNumber(month!.Value, SchoolSuppliesAgeMonth),
            WholeNumber(day!.Value, SchoolSuppliesAgeDay)));
    }

    private static SolidarityCredit? ReadSolidarity(ReferenceReader reader)
    {
        var qstBase = reader.Money(SolidarityQstBaseAmount);
        var qstSpouse = reader.Money(SolidarityQstSpouseAmount);
        var qstAlone = reader.Money(SolidarityQstLivingAloneAmount);
        var housingCouple = reader.Money(SolidarityHousingCoupleAmount);
        var housingSingle = reader.Money(SolidarityHousingSingleAmount);
        var housingChild = reader.Money(SolidarityHousingAmountPerChild);
        var threshold = reader.Money(SolidarityReductionThreshold);
        var rate = reader.Rate(SolidarityReductionRate);
        var singleRate = reader.Rate(SolidaritySingleComponentReductionRate);
        return reader.Build(Solidarity, () => new SolidarityCredit(
            qstBase!, qstSpouse!, qstAlone!, housingCouple!, housingSingle!, housingChild!, threshold!, rate!, singleRate!));
    }

    private static WorkPremium? ReadWorkPremium(ReferenceReader reader)
    {
        var oneAdult = ReadWorkPremiumSchedule(reader, WorkPremiumOneAdult);
        var couple = ReadWorkPremiumSchedule(reader, WorkPremiumCouple);
        var rate = reader.Rate(WorkPremiumReductionRate);
        return reader.Build(WorkPremium, () => new WorkPremium(oneAdult!, couple!, rate!));
    }

    private static WorkPremiumSchedule? ReadWorkPremiumSchedule(ReferenceReader reader, string group)
    {
        var exclusion = reader.Money($"{group}.workIncomeExclusion");
        var threshold = reader.Money($"{group}.reductionThreshold");
        var withoutChild = reader.Rate($"{group}.rateWithoutChild");
        var withChild = reader.Rate($"{group}.rateWithChild");
        var maximumWithoutChild = reader.Money($"{group}.maximumWithoutChild");
        var maximumWithChild = reader.Money($"{group}.maximumWithChild");
        return reader.Build(group, () => new WorkPremiumSchedule(exclusion!, threshold!, withoutChild!, withChild!, maximumWithoutChild!, maximumWithChild!));
    }

    private static Translation Translate(ReferenceDocument federal, ReferenceDocument ontario, ReferenceDocument quebec)
    {
        var federalRead = new List<ReferenceValue>();
        var ontarioRead = new List<ReferenceValue>();
        var quebecRead = new List<ReferenceValue>();
        var parameters = Parameters(federal, ontario, quebec, federalRead, ontarioRead, quebecRead);
        CitedValue[] Under(IEnumerable<ReferenceValue> read, params string[] groups) =>
            [.. read.Where(value => groups.Any(group => value.Path.StartsWith(group + ".", StringComparison.Ordinal) || value.Path.StartsWith(group + "[", StringComparison.Ordinal)))
                .Select(value => value.Value)];
        return new Translation(
            parameters,
            [.. Under(federalRead, Groceries, Workers), .. Under(ontarioRead, SalesTax)],
            [.. Under(federalRead, CanadaChild), .. Under(ontarioRead, OntarioChild)],
            Under(ontarioRead, EnergyProperty),
            [.. ontarioRead.Where(value => value.Path.StartsWith(EnergyProperty + ".", StringComparison.Ordinal) && value.Path != EnergyPropertyRentRate).Select(value => value.Value)],
            [.. Under(federalRead, Groceries), .. Under(quebecRead, Solidarity, WorkPremium)],
            [.. Under(federalRead, CanadaChild), .. Under(quebecRead, SchoolSupplies)]);
    }

    // A count that the file writes as a number, such as an age, refused unless it is whole.
    private static int WholeNumber(decimal value, string path) =>
        value == decimal.Truncate(value) && value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new Domain.DomainException($"{path} is {value}, not a whole number.");

    private static void Check(ReferenceDocument document, Jurisdiction jurisdiction, string folder)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != jurisdiction || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the {folder} benefits file: read data/<year>/{folder}/{Subject}.json.", nameof(document));
    }

    private Translation Find(int year) =>
        _years.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Federal, Subject)}: no benefits parameters (the three benefits files of the year are needed).");

    // The parameters of one year and the cited values of each situation that reads them.
    private sealed record Translation(
        BenefitsParameters Parameters,
        IReadOnlyList<CitedValue> OttawaValues,
        IReadOnlyList<CitedValue> OttawaChildrenValues,
        IReadOnlyList<CitedValue> OttawaRentValues,
        IReadOnlyList<CitedValue> OttawaPropertyTaxValues,
        IReadOnlyList<CitedValue> GatineauValues,
        IReadOnlyList<CitedValue> GatineauChildrenValues);
}
