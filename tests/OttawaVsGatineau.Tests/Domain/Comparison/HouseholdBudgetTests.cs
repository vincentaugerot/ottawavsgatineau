using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;
using static OttawaVsGatineau.Tests.Domain.Comparison.ComparisonSamples;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

// The composition of the calculations of Taxation on parameters of the tests. The amounts of the reference cases, on the real data,
// are in tests/OttawaVsGatineau.Tests/Features/Comparison/ComparisonReferenceTests.cs.
public sealed class HouseholdBudgetTests
{
    private static readonly CitedValue OntarioValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-t4127", recordedOn: SourcesSamples.Today.AddDays(-10)));

    private static readonly CitedValue QuebecValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-tp-1", recordedOn: SourcesSamples.Today.AddDays(-40)));

    [Fact]
    public void Compares_the_taxes_and_contributions_of_the_household_on_both_sides()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(Household(85000m), SourcesSamples.Today);

        var ottawa = budget.OttawaTaxesAndContributions(income);
        var gatineau = budget.GatineauTaxesAndContributions(income);
        var line = result.Lines.ShouldHaveSingleItem();
        line.Id.ShouldBe(LineItem.TaxesAndContributions);
        line.Label.ShouldBe("Impôts et cotisations");
        line.Ottawa.ShouldBe(ottawa.Total);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        result.Household.ShouldBe(Household(85000m));
        result.Edition.ShouldBe(Edition);
    }

    [Fact]
    public void Chains_the_payroll_contributions_the_federal_income_tax_and_the_provincial_income_tax_of_each_side()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var ottawa = budget.OttawaTaxesAndContributions(income);
        var gatineau = budget.GatineauTaxesAndContributions(income);

        var contributions = FederalPayroll().ContributionsOn(income);
        var federal = FederalIncomeTax().TaxOn(income, contributions);
        ottawa.ShouldBe(new OntarioTaxesAndContributions(contributions, federal, OntarioIncomeTax().TaxOn(federal)));
        var quebecContributions = QuebecPayroll().ContributionsOn(income);
        gatineau.ShouldBe(new QuebecTaxesAndContributions(
            quebecContributions,
            FederalIncomeTax().TaxOnQuebecResident(income, quebecContributions),
            QuebecIncomeTax().TaxOn(income, quebecContributions)));
    }

    [Fact]
    public void Gives_the_line_the_confidence_of_every_value_it_uses_on_either_side_on_the_given_day()
    {
        var line = Budget().Compare(Household(), SourcesSamples.Today).Lines.Single();

        line.Confidence.ShouldBe(new LineConfidence([OntarioValue, QuebecValue], SourcesSamples.Today));
        line.Confidence.Level.ShouldBe(ConfidenceLevel.Official);
        line.Confidence.OldestRecordedOn.ShouldBe(SourcesSamples.Today.AddDays(-40));
        line.Sources.Select(source => source.Id).ShouldBe(["cra-t4127", "rq-tp-1"]);
    }

    [Fact]
    public void A_line_with_one_value_that_is_not_cross_checked_is_to_confirm()
    {
        var captured = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: VerificationStatus.Captured, sourceId: "rq-tp-1"));

        var line = Budget(quebecValues: [QuebecValue, captured]).Compare(Household(), SourcesSamples.Today).Lines.Single();

        line.Confidence.Level.ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Fact]
    public void A_line_whose_current_price_expired_on_the_given_day_is_to_confirm()
    {
        var price = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(validUntil: SourcesSamples.Today));
        var budget = Budget(ontarioValues: [price]);

        budget.Compare(Household(), SourcesSamples.Today).Lines.Single().Confidence.Level.ShouldBe(ConfidenceLevel.Official);
        budget.Compare(Household(), SourcesSamples.Today.AddDays(1)).Lines.Single().Confidence.Level.ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Fact]
    public void Refuses_a_household_of_another_year()
    {
        Should.Throw<DomainException>(() => Budget().Compare(new Household(2027, new Money(85000m)), SourcesSamples.Today))
            .Message.ShouldContain("year 2027");
        Should.Throw<DomainException>(() => Budget().Compare(null!, SourcesSamples.Today));
    }

    [Fact]
    public void Its_year_is_that_of_its_parameters()
    {
        Budget().Year.ShouldBe(2026);
        Budget().Edition.ShouldBe(Edition);
    }

    [Fact]
    public void Refuses_parameters_of_different_years()
    {
        var quebecIncomeTax2027 = new QuebecIncomeTaxParameters(2027, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), WorkerDeduction(), LivingAloneAmount());

        Should.Throw<DomainException>(() => new HouseholdBudget(
                FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), quebecIncomeTax2027, [QuebecValue], Edition))
            .Message.ShouldContain("not all of the year 2026");
    }

    [Fact]
    public void Refuses_an_edition_without_its_year()
    {
        Should.Throw<DomainException>(() => new HouseholdBudget(
            FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), QuebecIncomeTax(), [QuebecValue],
            new ReferenceEdition([2027], new string('a', 64))));
    }

    [Fact]
    public void Refuses_a_side_without_cited_values()
    {
        Should.Throw<DomainException>(() => Budget(ontarioValues: []));
        Should.Throw<DomainException>(() => Budget(quebecValues: []));
        Should.Throw<DomainException>(() => Budget(quebecValues: [null!]));
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => new HouseholdBudget(null!, FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), QuebecIncomeTax(), [QuebecValue], Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), null!, OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), QuebecIncomeTax(), [QuebecValue], Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), FederalIncomeTax(), null!, [OntarioValue], QuebecPayroll(), QuebecIncomeTax(), [QuebecValue], Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), null!, QuebecPayroll(), QuebecIncomeTax(), [QuebecValue], Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], null!, QuebecIncomeTax(), [QuebecValue], Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), null!, [QuebecValue], Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), QuebecIncomeTax(), null!, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), [OntarioValue], QuebecPayroll(), QuebecIncomeTax(), [QuebecValue], null!));
    }

    private static FederalPayrollParameters FederalPayroll() => new(2026, Cpp(), Ei());

    private static HouseholdBudget Budget(CitedValue[]? ontarioValues = null, CitedValue[]? quebecValues = null) =>
        new(
            FederalPayroll(),
            FederalIncomeTax(),
            OntarioIncomeTax(),
            ontarioValues ?? [OntarioValue],
            QuebecPayroll(),
            QuebecIncomeTax(),
            quebecValues ?? [QuebecValue],
            Edition);
}
