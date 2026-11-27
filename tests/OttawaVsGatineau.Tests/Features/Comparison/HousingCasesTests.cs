using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The lines "Loyer" and "Électricité et chauffage" of the eight households in a dwelling of task 3.4 (docs/architecture.md, D5; task
// 3.6), compared by the household budget of 2026 built from the real data of data/2026/ as the web project embeds them, each household in
// the dwelling of its case: every line housing.*, electricity.* and natural-gas.* exact to the cent on the side of the case, in its order,
// with the label of the README; every other line of the case unchanged, the Ontario energy and property tax credit on the rent of the
// neighbourhood included; what is left, the employment income less the lines paid plus the line received; and every oracle reading
// within one dollar, or explained in the case. The expected amounts are read from the cases, never written here.
public sealed class HousingCasesTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly HousingReference Housing = HousingReference.From(Catalog);

    private static readonly HouseholdBudget Budget =
        ComparisonReference.From(TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), Housing, TransportationReference.From(Catalog), Catalog.Edition).Budget(2026);

    public static TheoryData<string> Cases() => ReferenceCase.Housing();

    [Fact]
    public void Covers_the_eight_cases()
    {
        Cases().Count.ShouldBe(8);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_line_of_the_housing_is_exact_to_the_cent_in_the_order_of_the_case(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ReferenceCase.HousingPrefixes);
        var result = Compare(caseId);

        reference.Lines.ShouldNotBeEmpty(caseId);
        reference.ShouldMatch(Side(Line(result, LineItem.Rent), caseId).Then(Side(Line(result, LineItem.Energy), caseId)));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_other_line_of_the_case_is_unchanged(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "").Except(ReferenceCase.HousingPrefixes);
        var trace = FullTrace(Compare(caseId), caseId);

        reference.Lines.ShouldNotBeEmpty(caseId);
        foreach (var line in reference.Lines)
            trace.Step(line.Id).Amount.ShouldBe(new Money(line.Amount), $"{caseId}: {line.Id}");
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_two_lines_are_paid_last_before_the_sales_taxes_with_their_labels_and_their_gap_is_Gatineau_less_Ottawa(string caseId)
    {
        var result = Compare(caseId);

        result.Lines.SkipLast(1).TakeLast(2).Select(line => (line.Id, line.Label, line.Direction)).ShouldBe(
            [(LineItem.Rent, HouseholdBudget.RentLabel, LineDirection.Paid), (LineItem.Energy, HouseholdBudget.EnergyLabel, LineDirection.Paid)]);
        result.Lines[^1].Id.ShouldBe(LineItem.SalesTax);
        result.Lines.SkipLast(1).TakeLast(2).ShouldAllBe(line => line.Gap == line.Gatineau - line.Ottawa);
        Side(Line(result, LineItem.Rent), caseId).Steps.Single().Amount
            .ShouldBe(new Money(ReferenceCase.Read(caseId, OttawaHousingCost.RentLine).Lines.Single().Amount));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_of_the_housing_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();
        var result = Compare(caseId);

        foreach (var step in Side(Line(result, LineItem.Rent), caseId).Then(Side(Line(result, LineItem.Energy), caseId)).Steps)
            step.Label.ShouldBe(labels[step.LineId].Split(" (logement", 2)[0], step.LineId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void What_is_left_is_the_employment_income_less_the_lines_paid_plus_the_line_received(string caseId)
    {
        var result = Compare(caseId);
        var paid = ReferenceCase.Read(caseId, "total.taxes-and-contributions", "childcare.total", OttawaHousingCost.RentLine, OttawaHousingCost.EnergyLine, OttawaSalesTax.TotalLine)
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
    [InlineData("ottawa-housing-single-city-average-55000")]
    [InlineData("ottawa-housing-single-orleans-est-55000")]
    public void In_Ottawa_the_energy_and_property_tax_credit_reads_the_rent_of_the_neighbourhood_and_makes_no_assumption_about_it(string caseId)
    {
        var result = Compare(caseId);
        var benefits = Line(result, LineItem.Benefits);

        benefits.OttawaTrace.Step("benefits.ontario-energy-property.credit").Amount
            .ShouldBe(new Money(ReferenceCase.Read(caseId, "benefits.ontario-energy-property.credit").Lines.Single().Amount));
        benefits.OttawaTrace.Step("benefits.ontario-energy-property.credit").Amount.ShouldBeGreaterThan(Money.Zero);
        result.Assumptions.Select(assumption => assumption.Id).ShouldNotContain("benefits.ontario-energy-property-rent");
    }

    [Fact]
    public void Gives_each_line_the_confidence_of_the_values_it_reads_and_says_what_it_assumes()
    {
        var result = Compare("ottawa-housing-single-orleans-est-55000");

        var rents = Housing.Rents(2026);
        Line(result, LineItem.Rent).Confidence.ShouldBe(new LineConfidence(
            [
                rents.Single(rent => rent.City == City.Ottawa && rent.Neighbourhood == "orleans-est" && rent.Bedrooms == Bedrooms.OneBedroom).Value,
                rents.Single(rent => rent.City == City.Gatineau && rent.Neighbourhood == null && rent.Bedrooms == Bedrooms.OneBedroom).Value,
            ],
            SourcesSamples.Today));
        Line(result, LineItem.Energy).Confidence.ShouldBe(new LineConfidence(
            [.. Housing.OttawaElectricityValues(2026), .. Housing.GatineauElectricityValues(2026)], SourcesSamples.Today));
        Line(Compare("ottawa-housing-family-orleans-est-85000-55000"), LineItem.Energy).Confidence.ShouldBe(new LineConfidence(
            [
                .. Housing.OttawaElectricityValues(2026), .. Housing.OttawaNaturalGasValues(2026),
                .. Housing.GatineauElectricityValues(2026), .. Housing.GatineauHeatingValues(2026),
            ],
            SourcesSamples.Today));
        result.Assumptions.Where(assumption => assumption.Id.StartsWith("housing.", StringComparison.Ordinal)).Select(assumption => assumption.Id).ShouldBe(
            ["housing.rent-source", "housing.rent-not-estimated", "housing.heating", "housing.energy-use", "housing.ontario-tiered-plan"]);
        result.Assumptions.Single(assumption => assumption.Id == "housing.rent-source").Text
            .ShouldContain("À Ottawa, le quartier Orléans Est/Ottawa (zones rurales Est), cote de fiabilité");
    }

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    private static LineItem Line(ComparisonResult result, string id) => result.Lines.Single(line => line.Id == id);

    private static ComputationTrace Side(LineItem line, string caseId) => IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;

    // Every line of the side of the case, then the cash flow of each adult who lives there across the river from its employer.
    private static ComputationTrace FullTrace(ComparisonResult result, string caseId) =>
        result.Lines.Select(line => Side(line, caseId))
            .Concat(result.CashFlows.Where(cashFlow => cashFlow.Residence == (IsOttawa(caseId) ? Province.Ontario : Province.Quebec)).Select(cashFlow => cashFlow.Trace))
            .Aggregate(ComputationTrace.Empty, (all, next) => all.Then(next));

    private static ComparisonResult Compare(string caseId) => Budget.Compare(HouseholdOf(caseId), SourcesSamples.Today);

    // The household of the case: its adults with their workplace, its children with their childcare, and its dwelling, in its
    // neighbourhood on the side of the case and in the average of the city on the other.
    private static Household HouseholdOf(string caseId)
    {
        var (bedrooms, neighbourhood, heatingIncluded) = ReferenceCase.DwellingOf(caseId)!.Value;
        return new Household(
            2026,
            [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))],
            [
                .. ReferenceCase.ChildrenOf(caseId).Select(child => new Child(
                    child.Age,
                    child.Childcare is { } childcare
                        ? new ChildcareNeed(childcare.DaysPerWeek, childcare.Subsidized, childcare.DailyRate is { } rate ? new Money(rate) : null)
                        : null)),
            ],
            null,
            new Dwelling(HousingNames.BedroomsOf(bedrooms)!.Value, IsOttawa(caseId) ? neighbourhood : null, IsOttawa(caseId) ? null : neighbourhood, heatingIncluded));
    }
}
