using System.Text.Json;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Features.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The lines of the house of the six households that own one of task 5.19 (docs/architecture.md, D5; task 5.20), compared by the household
// budget of 2026 built from the real data of data/2026/ as the web project embeds them, each household with its house at the price of
// each side, its children and its cars: every line property.*, electricity.*, natural-gas.*, housing.energy and purchase.* exact to the
// cent on the side of the case, in its order, with the label of the README; every other line of the case unchanged, the Ontario energy
// and property tax credit on the property tax among them; what is left, the employment income less the lines paid plus the line
// received, the purchase apart; every oracle reading within one dollar, or explained in the case; and the cited values that the lines
// read, those that the lines of the case cite among them. The expected amounts are read from the cases, never written here.
public sealed class OwnerCasesTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly HousingReference Housing = HousingReference.From(Catalog);

    private static readonly BenefitsReference Benefits = BenefitsReference.From(Catalog);

    private static readonly HouseholdBudget Budget = ComparisonReference.From(
        TaxationReference.From(Catalog), ChildcareReference.From(Catalog), Benefits, Housing, TransportationReference.From(Catalog), Catalog.Edition)
        .Budget(2026);

    public static TheoryData<string> Cases() => ReferenceCase.Owners();

    [Fact]
    public void Covers_the_six_cases()
    {
        Cases().Count.ShouldBe(6);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_line_of_the_house_is_exact_to_the_cent_in_the_order_of_the_case(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ReferenceCase.OwnerPrefixes);
        var result = Compare(caseId);

        reference.Lines.ShouldNotBeEmpty(caseId);
        reference.ShouldMatch(
            result.Lines
                .Where(line => line.Id is LineItem.PropertyTax or LineItem.Energy)
                .Append(result.Purchase!)
                .Select(line => Side(line, caseId))
                .Aggregate(ComputationTrace.Empty, (all, next) => all.Then(next)));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_other_line_of_the_case_is_unchanged(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "").Except(ReferenceCase.OwnerPrefixes);
        var trace = FullTrace(Compare(caseId), caseId);

        reference.Lines.ShouldNotBeEmpty(caseId);
        foreach (var line in reference.Lines)
            trace.Step(line.Id).Amount.ShouldBe(new Money(line.Amount), $"{caseId}: {line.Id}");
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_property_tax_replaces_the_rent_after_the_benefits_and_the_purchase_is_a_section_apart(string caseId)
    {
        var result = Compare(caseId);

        result.Lines.SkipWhile(line => line.Id != LineItem.Benefits).Skip(1).Take(3).Select(line => (line.Id, line.Label, line.Direction)).ShouldBe(
        [
            (LineItem.PropertyTax, HouseholdBudget.PropertyTaxLabel, LineDirection.Paid),
            (LineItem.Energy, HouseholdBudget.EnergyLabel, LineDirection.Paid),
            (LineItem.SalesTax, HouseholdBudget.SalesTaxLabel, LineDirection.Paid),
        ]);
        result.Lines.ShouldNotContain(line => line.Id == LineItem.Rent || line.Id == LineItem.Purchase);
        (result.Purchase!.Id, result.Purchase.Label, result.Purchase.Direction).ShouldBe((LineItem.Purchase, HouseholdBudget.PurchaseLabel, LineDirection.Paid));
        result.Purchase.Ottawa.ShouldBe(result.Purchase.OttawaTrace.Step(HomePurchase.TotalLine).Amount);
        result.Purchase.Gatineau.ShouldBe(result.Purchase.GatineauTrace.Step(HomePurchase.TotalLine).Amount);
        Line(result, LineItem.PropertyTax).Ottawa.ShouldBe(Line(result, LineItem.PropertyTax).OttawaTrace.Step(OttawaHomeCost.TotalLine).Amount);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_of_the_house_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();
        var result = Compare(caseId);

        foreach (var line in result.Lines.Where(line => line.Id is LineItem.PropertyTax or LineItem.Energy).Append(result.Purchase!))
        {
            foreach (var step in line.OttawaTrace.Steps.Concat(line.GatineauTrace.Steps))
                step.Label.ShouldBe(labels[step.LineId].Split(" (propriétaire)", 2)[0].Split(" (achat)", 2)[0].Split(" (logement", 2)[0], step.LineId);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void What_is_left_is_the_employment_income_less_the_lines_paid_plus_the_line_received_without_the_purchase(string caseId)
    {
        var result = Compare(caseId);
        var paid = ReferenceCase.Read(
                caseId,
                "total.taxes-and-contributions", "childcare.total", OttawaHomeCost.TotalLine, OttawaHousingCost.EnergyLine, OttawaSalesTax.TotalLine,
                OttawaCarsCost.TotalLine, AdultTransitCost.TotalLine)
            .Lines.Sum(line => line.Amount);
        var received = ReferenceCase.Read(caseId, "benefits.total").Lines.Single().Amount;

        (IsOttawa(caseId) ? result.OttawaRemaining : result.GatineauRemaining).ShouldBe(new Money(result.GrossIncome.Amount - paid + received), caseId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_oracle_reading_is_within_one_dollar_or_explained_in_the_case(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var trace = FullTrace(Compare(caseId), caseId);

        reference.OracleLines.ShouldNotBeEmpty(caseId);
        foreach (var line in reference.OracleLines)
        {
            var where = $"{caseId}: {line.Source}: {line.Label}";
            line.In(trace).ShouldBe(new Money(line.Expected), where);
            if (Math.Abs(line.Amount - line.Expected) > 1m)
                line.Explanation.ShouldNotBeNullOrWhiteSpace($"{where}: a gap above one dollar without explanation.");
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Gives_each_line_of_the_house_the_confidence_of_the_values_of_both_sides_among_which_those_that_the_case_cites(string caseId)
    {
        var result = Compare(caseId);
        var firstHome = ReferenceCase.HomeOf(caseId)!.FirstHome;

        foreach (var (line, prefixes, values) in new[]
                 {
                     (Line(result, LineItem.PropertyTax), new[] { "property." }, Housing.OttawaPropertyValues(2026).Concat(Housing.GatineauPropertyValues(2026))),
                     (Line(result, LineItem.Energy), ["electricity.", "natural-gas.", "housing."], Housing.OttawaHouseEnergyValues(2026).Concat(Housing.GatineauHouseEnergyValues(2026))),
                     (
                         result.Purchase!,
                         ["purchase."],
                         [
                             .. Housing.OttawaPurchaseValues(2026), .. firstHome ? Housing.OttawaFirstHomeValues(2026) : [],
                             .. Housing.GatineauPurchaseValues(2026), .. firstHome ? Housing.GatineauFirstHomeValues(2026) : [],
                         ]),
                 })
        {
            var all = values.Distinct().ToArray();
            var cited = prefixes.SelectMany(prefix => CitedBy(caseId, prefix)).ToArray();

            line.Confidence.ShouldBe(new LineConfidence(all, SourcesSamples.Today), $"{caseId}: {line.Id}");
            cited.ShouldNotBeEmpty($"{caseId}: {line.Id}");
            cited.ShouldAllBe(value => all.Contains(value), $"{caseId}: {line.Id}");
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Gives_the_Ontario_energy_and_property_tax_credit_the_values_of_an_owner_without_the_share_of_the_rent(string caseId)
    {
        var values = Line(Compare(caseId), LineItem.Benefits).Confidence.Citations;
        var rentRate = Catalog.Value(2026, Jurisdiction.Ontario, BenefitsReference.Subject, BenefitsReference.EnergyPropertyRentRate);

        Benefits.OttawaPropertyTaxValues(2026).ShouldNotContain(rentRate);
        Benefits.OttawaPropertyTaxValues(2026).ShouldAllBe(value => Benefits.OttawaRentValues(2026).Contains(value));
        values.ShouldNotContain(rentRate.Citation);
        CitedBy(caseId, "benefits.ontario-energy-property.").ShouldAllBe(value => Benefits.OttawaPropertyTaxValues(2026).Contains(value), caseId);
    }

    [Fact]
    public void Says_what_the_house_assumes_in_place_of_the_rent_and_the_Ontario_credit_of_an_owner()
    {
        var single = Compare("ottawa-owner-single-55000").Assumptions;
        var family = Compare("gatineau-owner-family-120000-0").Assumptions;
        var ids = single.Select(assumption => assumption.Id).ToArray();

        ids.ShouldContain("benefits.ontario-energy-property-owner");
        ids.ShouldNotContain("benefits.ontario-energy-property-rent");
        ids.ShouldNotContain("housing.rent-source");
        ids.SkipWhile(id => id != "home.mortgage-and-insurance").Take(7).ShouldBe(
        [
            "home.mortgage-and-insurance", "home.assessed-value", "home.gatineau-base-rate", "home.ottawa-water", "home.energy-use",
            "housing.ontario-tiered-plan", "home.purchase",
        ]);
        single.Single(assumption => assumption.Id == "home.assessed-value").Text.ShouldContain("99 en janvier 2016, 161,9 au dernier mois publié");
        single.Single(assumption => assumption.Id == "home.assessed-value").Text.ShouldContain("(1,02)");
        single.Single(assumption => assumption.Id == "home.ottawa-water").Text.ShouldContain("184 litres");
        single.Single(assumption => assumption.Id == "home.purchase").Lines.ShouldBe([LineItem.Purchase]);
        single.Single(assumption => assumption.Id == "home.purchase").Text.ShouldContain("Premier achat");
        family.Single(assumption => assumption.Id == "home.purchase").Text.ShouldContain("Ce n'est pas un premier achat");
        family.Single(assumption => assumption.Id == "benefits.solidarity-housing").Text.ShouldContain("propriétaire");
    }

    [Fact]
    public void Refuses_a_household_that_owns_its_house_and_pays_a_rent()
    {
        Should.Throw<OttawaVsGatineau.Domain.DomainException>(() => new Household(
            2026, [new Adult(new Money(55_000m))], [], null, new Dwelling(Bedrooms.OneBedroom, null, null, false), [], ReferenceCase.HomeOf("ottawa-owner-single-55000")));
        Should.Throw<OttawaVsGatineau.Domain.DomainException>(() => new Household(
            2026, [new Adult(new Money(55_000m))], [], new Money(12_000m), null, [], ReferenceCase.HomeOf("ottawa-owner-single-55000")));
    }

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    private static LineItem Line(ComparisonResult result, string id) => result.Lines.Single(line => line.Id == id);

    private static ComputationTrace Side(LineItem line, string caseId) => IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;

    // Every line of the side of the case, the section of the purchase, then the cash flow of each adult who lives there across the river
    // from its employer.
    private static ComputationTrace FullTrace(ComparisonResult result, string caseId) =>
        result.Lines.Append(result.Purchase!).Select(line => Side(line, caseId))
            .Concat(result.CashFlows.Where(cashFlow => cashFlow.Residence == (IsOttawa(caseId) ? Province.Ontario : Province.Quebec)).Select(cashFlow => cashFlow.Trace))
            .Aggregate(ComputationTrace.Empty, (all, next) => all.Then(next));

    // The cited values of data/ that the lines of the case whose identifier starts with that prefix name in their data.
    private static IEnumerable<CitedValue> CitedBy(string caseId, string prefix)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{caseId}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Where(line => line.GetProperty("id").GetString()!.StartsWith(prefix, StringComparison.Ordinal))
                .SelectMany(line => line.GetProperty("data").EnumerateArray())
                .Select(data => Catalog.Documents.Single(document => document.File == data.GetProperty("file").GetString()).Value(data.GetProperty("path").GetString()!)),
        ];
    }

    private static ComparisonResult Compare(string caseId) => Budget.Compare(HouseholdOf(caseId), SourcesSamples.Today);

    // The household of the case: its adults with their workplace, its children, its cars, and its house at the price of each side.
    private static Household HouseholdOf(string caseId) =>
        new(
            2026,
            [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))],
            [.. ReferenceCase.ChildrenOf(caseId).Select(child => new Child(child.Age, null))],
            null,
            null,
            [.. ReferenceCase.CarsOf(caseId).Select(kilometres => new Car(kilometres))],
            ReferenceCase.HomeOf(caseId));
}
