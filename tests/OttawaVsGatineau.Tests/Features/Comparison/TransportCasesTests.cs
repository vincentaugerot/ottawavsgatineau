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

// The lines "Auto" and "Transport en commun" of the eight households of the transportation of tasks 3.13 and 4.1 (docs/architecture.md,
// D5; task 3.14), compared by the household budget of 2026 built from the real data of data/2026/ as the web project embeds them, each household
// with its cars, the public transit of its adults and the dwelling of its case: every line car.* and transit.* exact to the cent on the
// side of the case, in its order, with the label of the README; every other line of the case unchanged, those of the taxes, the cash
// flow, the benefits, the housing and the sales taxes it takes from the cases of the same household; what is left, the employment income
// less the lines paid plus the line received; every oracle reading within one dollar, or explained in the case; and the cited values that
// the lines read, those that the lines of the case cite among them. No oracle computes a car or a fare (task 3.13): each line is checked
// by its worksheet. The expected amounts are read from the cases, never written here.
public sealed class TransportCasesTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TransportationReference Transportation = TransportationReference.From(Catalog);

    private static readonly HouseholdBudget Budget = ComparisonReference.From(
        TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), Transportation, Catalog.Edition)
        .Budget(2026);

    public static TheoryData<string> Cases() => ReferenceCase.Transport();

    [Fact]
    public void Covers_the_eight_cases()
    {
        Cases().Count.ShouldBe(8);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_line_of_the_transportation_is_exact_to_the_cent_in_the_order_of_the_case(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ReferenceCase.TransportPrefixes);
        var result = Compare(caseId);

        reference.Lines.ShouldNotBeEmpty(caseId);
        reference.ShouldMatch(result.Lines
            .Where(line => line.Id is LineItem.Car or LineItem.Transit)
            .Select(line => Side(line, caseId))
            .Aggregate(ComputationTrace.Empty, (all, next) => all.Then(next)));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_other_line_of_the_case_is_unchanged(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "").Except(ReferenceCase.TransportPrefixes);
        var trace = FullTrace(Compare(caseId), caseId);

        reference.Lines.ShouldNotBeEmpty(caseId);
        foreach (var line in reference.Lines)
            trace.Step(line.Id).Amount.ShouldBe(new Money(line.Amount), $"{caseId}: {line.Id}");
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_lines_are_paid_after_the_sales_taxes_with_their_labels_only_when_the_household_has_them(string caseId)
    {
        var result = Compare(caseId);
        var cars = ReferenceCase.CarsOf(caseId).Count > 0;
        var transit = ReferenceCase.TransitOf(caseId).Any(days => days is not null);

        result.Lines.SkipWhile(line => line.Id != LineItem.SalesTax).Skip(1).Select(line => (line.Id, line.Label, line.Direction)).ShouldBe(
        [
            .. cars ? [(LineItem.Car, HouseholdBudget.CarLabel, LineDirection.Paid)] : Array.Empty<(string, string, LineDirection)>(),
            .. transit ? [(LineItem.Transit, HouseholdBudget.TransitLabel, LineDirection.Paid)] : Array.Empty<(string, string, LineDirection)>(),
        ]);
        result.Lines.Where(line => line.Id is LineItem.Car or LineItem.Transit).ShouldAllBe(line => line.Gap == line.Gatineau - line.Ottawa);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_of_the_transportation_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();

        foreach (var line in Compare(caseId).Lines.Where(line => line.Id is LineItem.Car or LineItem.Transit))
        {
            foreach (var step in line.OttawaTrace.Steps.Concat(line.GatineauTrace.Steps))
                step.Label.ShouldBe(labels[step.LineId].Split(" (auto)", 2)[0].Split(" (transport en commun)", 2)[0], step.LineId);
        }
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
    public void Gives_each_line_the_confidence_of_the_values_of_both_sides_among_which_those_that_the_case_cites(string caseId)
    {
        var result = Compare(caseId);

        foreach (var (id, prefix, values) in new[]
                 {
                     (LineItem.Car, "car.", Transportation.OttawaCarValues(2026).Concat(Transportation.GatineauCarValues(2026)).Distinct().ToArray()),
                     (LineItem.Transit, "transit.", Transportation.OttawaTransitValues(2026).Concat(Transportation.GatineauTransitValues(2026)).Distinct().ToArray()),
                 })
        {
            if (result.Lines.SingleOrDefault(line => line.Id == id) is not { } line)
            {
                CitedBy(caseId, prefix).ShouldBeEmpty(caseId);
                continue;
            }

            line.Confidence.ShouldBe(new LineConfidence(values, SourcesSamples.Today), $"{caseId}: {id}");
            values.ShouldBeSubsetOf(CitedBy(caseId, prefix).Concat(values), $"{caseId}: {id}");
            CitedBy(caseId, prefix).ShouldAllBe(value => values.Contains(value), $"{caseId}: {id}");
        }
    }

    [Fact]
    public void Says_what_the_cars_and_the_public_transit_assume_last_and_only_when_the_household_has_them()
    {
        var family = Compare("ottawa-transport-family-85000-55000").Assumptions.Select(assumption => assumption.Id).ToArray();
        var commuter = Compare("gatineau-transport-commuter-55000").Assumptions.Select(assumption => assumption.Id).ToArray();

        family.TakeLast(4).ShouldBe(["car.insurance-estimate", "car.typical-vehicle", "car.registration-and-licence", "car.exclusions"]);
        family.ShouldNotContain("transit.rule");
        commuter.TakeLast(2).ShouldBe(["transit.rule", "transit.telework"]);
        commuter.ShouldNotContain("car.insurance-estimate");
    }

    [Theory]
    [InlineData("ottawa-single-55000")]
    [InlineData("ottawa-housing-family-city-average-85000-55000")]
    public void A_household_without_car_nor_public_transit_has_neither_line_nor_their_assumptions(string caseId)
    {
        var result = Budget.Compare(
            new Household(
                2026,
                [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))],
                []),
            SourcesSamples.Today);

        result.Lines[^1].Id.ShouldBe(LineItem.SalesTax);
        result.Assumptions.ShouldNotContain(assumption => assumption.Id.StartsWith("car.", StringComparison.Ordinal) || assumption.Id.StartsWith("transit.", StringComparison.Ordinal));
    }

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    private static ComputationTrace Side(LineItem line, string caseId) => IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;

    // Every line of the side of the case, then the cash flow of each adult who lives there across the river from its employer.
    private static ComputationTrace FullTrace(ComparisonResult result, string caseId) =>
        result.Lines.Select(line => Side(line, caseId))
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

    // The household of the case: its adults with their workplace and their public transit, its children with their childcare, its
    // dwelling, in its neighbourhood on the side of the case and in the average of the city on the other, and its cars.
    private static Household HouseholdOf(string caseId)
    {
        var (bedrooms, neighbourhood, heatingIncluded) = ReferenceCase.DwellingOf(caseId)!.Value;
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
            null,
            new Dwelling(HousingNames.BedroomsOf(bedrooms)!.Value, IsOttawa(caseId) ? neighbourhood : null, IsOttawa(caseId) ? null : neighbourhood, heatingIncluded),
            [.. ReferenceCase.CarsOf(caseId).Select(kilometres => new Car(kilometres))]);
    }
}
