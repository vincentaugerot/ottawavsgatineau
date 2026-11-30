using System.Text.Json;
using OttawaVsGatineau.Domain.Childcare;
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

// The line "Taxes de vente" of the 52 reference cases (docs/architecture.md, D5; tasks 3.8, 3.9, 3.13 and 4.1), compared by the household budget
// of 2026 built from the real data of data/2026/ as the web project embeds them, each household as its case gives it, with its rent or
// its dwelling, its cars and the public transit of its adults (task 3.14): every line sales-tax.* exact to the cent on the side of the
// case, in its order, with the label of the README; the line paid, last but the lines of the transportation, on the same basket on both
// sides; the cited values it reads, exactly those that the lines of the case and of its pair on
// the other side of the river cite; and what is left, the employment income less the lines paid plus the line received. No oracle
// computes a basket (task 3.8): each line is checked by its worksheet. The expected amounts are read from the cases, never written here.
public sealed class SalesTaxCasesTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Taxation = TaxationReference.From(Catalog);

    private static readonly HouseholdBudget Budget =
        ComparisonReference.From(Taxation, ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition).Budget(2026);

    // The cases of the owners (task 5.19) wait for task 5.20, which gives a household its home: the budget computes a tenant only.
    public static TheoryData<string> Cases() =>
    [
        .. Directory.GetFiles(Path.Combine(Repository.Root, "data", "reference-cases", "2026"), "*.json")
            .Where(file => !IsOfAnOwner(file))
            .Select(Path.GetFileNameWithoutExtension)
            .Order(StringComparer.Ordinal)
            .Select(id => id!),
    ];

    [Fact]
    public void Covers_the_52_cases_of_the_tenants()
    {
        Cases().Count.ShouldBe(52);
    }

    private static bool IsOfAnOwner(string file)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(file));
        return json.RootElement.GetProperty("household").GetProperty("housing").GetString() == "owner";
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_line_of_the_sales_taxes_is_exact_to_the_cent_in_the_order_of_the_case(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ReferenceCase.SalesTaxPrefix);

        reference.Lines.ShouldNotBeEmpty(caseId);
        reference.ShouldMatch(Side(Line(Compare(caseId), LineItem.SalesTax), caseId));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in Side(Line(Compare(caseId), LineItem.SalesTax), caseId).Steps)
            step.Label.ShouldBe(labels[step.LineId].Split(" (taxes de vente)", 2)[0].Split(" : ", 2)[0], step.LineId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_line_is_paid_last_on_the_same_basket_on_both_sides_and_its_gap_is_Gatineau_less_Ottawa(string caseId)
    {
        var lines = Compare(caseId).Lines;
        var line = lines.Last(line => line.Id is not (LineItem.Car or LineItem.Transit));
        lines.SkipWhile(other => other != line).Skip(1).ShouldAllBe(other => other.Id == LineItem.Car || other.Id == LineItem.Transit);

        (line.Id, line.Label, line.Direction).ShouldBe((LineItem.SalesTax, HouseholdBudget.SalesTaxLabel, LineDirection.Paid));
        line.Gap.ShouldBe(line.Gatineau - line.Ottawa);
        line.OttawaTrace.Steps.Take(6).ShouldBe(line.GatineauTrace.Steps.Take(6));
        line.Ottawa.ShouldBe(line.OttawaTrace.Step(OttawaSalesTax.TotalLine).Amount);
        line.Gatineau.ShouldBe(line.GatineauTrace.Step(OttawaSalesTax.TotalLine).Amount);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Reads_exactly_the_cited_values_that_the_lines_of_the_case_and_of_its_pair_cite(string caseId)
    {
        var cited = CitedBy(caseId).Concat(CitedBy(PairOf(caseId))).Distinct().ToArray();
        var adults = ReferenceCase.AdultsOf(caseId);
        var children = ReferenceCase.ChildrenOf(caseId);
        var household = children.Count == 0 ? BasketHousehold.WithoutChildren
            : adults.Count == 2 ? BasketHousehold.CoupleWithChildren
            : BasketHousehold.LoneParent;
        var basket = Taxation.SalesTax(2026).InOttawa(adults.Aggregate(Money.Zero, (total, adult) => total + adult.EmploymentIncome), household).Basket;

        CitedValue[] read =
        [
            .. Taxation.SalesTaxBasketValues(2026)
                .Select(value => new CitedBasketValue(value.Quintile, value.Household, value.Category, value.Value))
                .Where(value => value.IsReadBy(basket))
                .Select(value => value.Value),
            .. Taxation.OttawaSalesTaxValues(2026),
            .. Taxation.GatineauSalesTaxValues(2026),
        ];
        read.Distinct().ShouldBe(cited, ignoreOrder: true, caseId);
        Line(Compare(caseId), LineItem.SalesTax).Confidence.ShouldBe(new LineConfidence(cited, SourcesSamples.Today));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void What_is_left_is_the_employment_income_less_the_lines_paid_plus_the_line_received(string caseId)
    {
        var result = Compare(caseId);
        var paid = ReferenceCase.Read(
                caseId,
                "total.taxes-and-contributions", "childcare.total", OttawaHousingCost.RentLine, OttawaHousingCost.EnergyLine, OttawaSalesTax.TotalLine,
                OttawaCarsCost.TotalLine, AdultTransitCost.TotalLine)
            .Lines.Sum(line => line.Amount);
        var received = ReferenceCase.Read(caseId, "benefits.total").Lines.Single().Amount;

        (IsOttawa(caseId) ? result.OttawaRemaining : result.GatineauRemaining).ShouldBe(new Money(result.GrossIncome.Amount - paid + received), caseId);
    }

    [Theory]
    [InlineData("ottawa-single-55000", false)]
    [InlineData("gatineau-family-subsidized-85000-55000", true)]
    public void Says_its_basket_what_it_leaves_out_where_it_is_bought_and_with_children_their_categories(string caseId, bool children)
    {
        var assumptions = Compare(caseId).Assumptions.Where(assumption => assumption.Id.StartsWith("sales-tax.", StringComparison.Ordinal)).ToArray();

        assumptions.Select(assumption => assumption.Id).ShouldBe(
            ["sales-tax.basket", "sales-tax.exclusions", "sales-tax.where-bought", .. children ? ["sales-tax.children"] : Array.Empty<string>()]);
        assumptions[0].Text.ShouldContain("Enquête sur les dépenses des ménages de 2023");
        assumptions[0].Text.ShouldContain("en dollars de 2025");
        assumptions[2].Text.ShouldContain("la TVH de 13 %, dont la partie provinciale de 8 %");
        assumptions[2].Text.ShouldContain("à partir du 15 juillet 2026");
        Compare(caseId).Assumptions[^1].ShouldBe(assumptions[^1]);
    }

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    private static LineItem Line(ComparisonResult result, string id) => result.Lines.Single(line => line.Id == id);

    private static ComputationTrace Side(LineItem line, string caseId) => IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;

    // The case of the same household on the other side of the river (data/reference-cases/README.md, pairs).
    private static string PairOf(string caseId) =>
        (IsOttawa(caseId) ? "gatineau-" + caseId["ottawa-".Length..] : "ottawa-" + caseId["gatineau-".Length..])
            .Replace("orleans-est", "\0", StringComparison.Ordinal)
            .Replace("le-plateau", "orleans-est", StringComparison.Ordinal)
            .Replace("\0", "le-plateau", StringComparison.Ordinal);

    // The cited values of data/ that the lines sales-tax.* of the case name in their data.
    private static IEnumerable<CitedValue> CitedBy(string caseId)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{caseId}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Where(line => line.GetProperty("id").GetString()!.StartsWith(ReferenceCase.SalesTaxPrefix, StringComparison.Ordinal))
                .SelectMany(line => line.GetProperty("data").EnumerateArray())
                .Select(data => Catalog.Documents.Single(document => document.File == data.GetProperty("file").GetString()).Value(data.GetProperty("path").GetString()!)),
        ];
    }

    private static ComparisonResult Compare(string caseId) => Budget.Compare(HouseholdOf(caseId), SourcesSamples.Today);

    // The household of the case: its adults with their workplace and their public transit, its children with their childcare, its
    // dwelling, in its neighbourhood on the side of the case and in the average of the city on the other, or else the annual rent of its
    // assumption, and its cars.
    private static Household HouseholdOf(string caseId)
    {
        var dwelling = ReferenceCase.DwellingOf(caseId) is var (bedrooms, neighbourhood, heatingIncluded)
            ? new Dwelling(HousingNames.BedroomsOf(bedrooms)!.Value, IsOttawa(caseId) ? neighbourhood : null, IsOttawa(caseId) ? null : neighbourhood, heatingIncluded)
            : null;
        var transit = ReferenceCase.TransitOf(caseId);
        return new Household(
            2026,
            [
                .. ReferenceCase.AdultsOf(caseId).Select((adult, index) => new Adult(
                    adult.EmploymentIncome,
                    ComparisonNames.WorkplaceOf(adult.Workplace),
                    transit[index] is { } days ? new TransitCommute(days) : null)),
            ],
            [
                .. ReferenceCase.ChildrenOf(caseId).Select(child => new Child(
                    child.Age,
                    child.Childcare is { } childcare
                        ? new ChildcareNeed(childcare.DaysPerWeek, childcare.Subsidized, childcare.DailyRate is { } rate ? new Money(rate) : null)
                        : null)),
            ],
            dwelling is null ? ReferenceCase.AnnualRentOf(caseId) : null,
            dwelling,
            [.. ReferenceCase.CarsOf(caseId).Select(kilometres => new Car(kilometres))]);
    }
}
