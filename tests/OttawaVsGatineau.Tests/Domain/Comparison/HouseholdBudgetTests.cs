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

    private static readonly CitedValue QuebecCommuterValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-annexe-r", recordedOn: SourcesSamples.Today.AddDays(-5)));

    private static readonly CitedValue OntarioCommuterValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-t2204", recordedOn: SourcesSamples.Today.AddDays(-60)));

    private static readonly CitedValue QuebecCommuterCashFlowValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: VerificationStatus.Captured, sourceId: "rq-tp-1026", recordedOn: SourcesSamples.Today.AddDays(-2)));

    private static readonly CitedValue OntarioCommuterCashFlowValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-tp-1015-f", recordedOn: SourcesSamples.Today.AddDays(-3)));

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
        result.CashFlow.ShouldBeNull();
    }

    [Fact]
    public void The_commuter_of_Gatineau_has_the_cash_flow_of_its_employer_in_Ontario_and_of_both_returns_on_its_side()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Ottawa), SourcesSamples.Today);

        var expected = QuebecCommuterCashFlow().CashFlowOf(budget.GatineauCommuterTaxesAndContributions(income), 10);
        budget.GatineauCommuterCashFlow(income).ShouldBe(expected);
        var cashFlow = result.CashFlow.ShouldNotBeNull();
        cashFlow.Residence.ShouldBe(Province.Quebec);
        cashFlow.Trace.ShouldBe(expected.Trace);
        cashFlow.Confidence.ShouldBe(new LineConfidence([QuebecCommuterCashFlowValue], SourcesSamples.Today));
        cashFlow.Confidence.Level.ShouldBe(ConfidenceLevel.ToConfirm);
        cashFlow.InstalmentDueDates.ShouldBe(expected.FederalInstalmentDueDates.Union(expected.QuebecInstalmentDueDates).Order());
        cashFlow.BalanceDueDate.ShouldBe(expected.QuebecBalanceDueDate);
        cashFlow.Notes.Select(note => note.Id).ShouldBe(
            ["cash-flow.pay-periods", "cash-flow.no-additional-withholding", "cash-flow.established-situation", "cash-flow.first-year", "cash-flow.quebec-tax-transfer"]);
        cashFlow.Notes[^1].Text.ShouldContain("jusqu'à 45 %");
    }

    [Fact]
    public void The_reverse_case_has_the_cash_flow_of_its_employer_in_Quebec_and_of_its_t1_on_its_side()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Gatineau), SourcesSamples.Today);

        var expected = OntarioCommuterCashFlow().CashFlowOf(budget.OttawaCommuterTaxesAndContributions(income), 10);
        budget.OttawaCommuterCashFlow(income).ShouldBe(expected);
        var cashFlow = result.CashFlow.ShouldNotBeNull();
        cashFlow.Residence.ShouldBe(Province.Ontario);
        cashFlow.Trace.ShouldBe(expected.Trace);
        cashFlow.Confidence.ShouldBe(new LineConfidence([OntarioCommuterCashFlowValue], SourcesSamples.Today));
        cashFlow.InstalmentDueDates.ShouldBe(expected.FederalInstalmentDueDates);
        cashFlow.BalanceDueDate.ShouldBeNull();
        cashFlow.Notes.Select(note => note.Id).ShouldBe(
            ["cash-flow.pay-periods", "cash-flow.no-additional-withholding", "cash-flow.established-situation", "cash-flow.first-year", "cash-flow.interprovincial-indicator"]);
    }

    [Fact]
    public void The_cash_flow_never_changes_what_is_left_nor_the_lines()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var commuter = budget.Compare(new Household(2026, income, Workplace.Ottawa), SourcesSamples.Today);
        var reverse = budget.Compare(new Household(2026, income, Workplace.Gatineau), SourcesSamples.Today);

        commuter.Lines.Single().Gatineau.ShouldBe(budget.GatineauCommuterTaxesAndContributions(income).Total);
        commuter.GatineauRemaining.ShouldBe(income - budget.GatineauCommuterTaxesAndContributions(income).Total);
        reverse.Lines.Single().Ottawa.ShouldBe(budget.OttawaCommuterTaxesAndContributions(income).Total);
        reverse.OttawaRemaining.ShouldBe(income - budget.OttawaCommuterTaxesAndContributions(income).Total);
    }

    [Fact]
    public void Without_a_workplace_assumes_an_employer_on_each_side_and_says_so()
    {
        var result = Budget().Compare(Household(85000m), SourcesSamples.Today);

        result.Assumptions.ShouldBe([Assumption.EmployerOnEachSide]);
    }

    [Fact]
    public void An_adult_who_works_in_Ottawa_is_a_resident_of_ontario_employee_outside_quebec_in_Ottawa_and_the_commuter_in_Gatineau()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Ottawa), SourcesSamples.Today);

        var line = result.Lines.ShouldHaveSingleItem();
        var ottawa = budget.OttawaTaxesAndContributions(income);
        var gatineau = budget.GatineauCommuterTaxesAndContributions(income);
        line.Ottawa.ShouldBe(ottawa.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        line.Confidence.ShouldBe(new LineConfidence([OntarioValue, QuebecCommuterValue], SourcesSamples.Today));
        result.Assumptions.ShouldBeEmpty();
    }

    [Fact]
    public void An_adult_who_works_in_Gatineau_is_the_reverse_case_in_Ottawa_and_a_resident_of_quebec_employee_in_quebec_in_Gatineau()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Gatineau), SourcesSamples.Today);

        var line = result.Lines.ShouldHaveSingleItem();
        var ottawa = budget.OttawaCommuterTaxesAndContributions(income);
        var gatineau = budget.GatineauTaxesAndContributions(income);
        line.Ottawa.ShouldBe(ottawa.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        line.Confidence.ShouldBe(new LineConfidence([OntarioCommuterValue, QuebecValue], SourcesSamples.Today));
        line.Confidence.OldestRecordedOn.ShouldBe(SourcesSamples.Today.AddDays(-60));
        result.Assumptions.ShouldBeEmpty();
    }

    [Fact]
    public void Chains_the_calculations_of_the_commuter_and_of_the_reverse_case_on_the_common_forms_of_their_amounts()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var commuter = QuebecCommuterPayroll().ContributionsOn(income);
        budget.GatineauCommuterTaxesAndContributions(income).ShouldBe(new QuebecCommuterTaxesAndContributions(
            commuter,
            FederalIncomeTax().TaxOnQuebecResident(income, commuter.FederalAmounts),
            QuebecIncomeTax().TaxOn(income, commuter.QuebecAmounts)));
        var reverse = OntarioCommuterPayroll().ContributionsOn(income);
        var federal = FederalIncomeTax().TaxOn(income, reverse.FederalAmounts);
        budget.OttawaCommuterTaxesAndContributions(income)
            .ShouldBe(new OntarioCommuterTaxesAndContributions(reverse, federal, OntarioIncomeTax().TaxOn(federal)));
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

        Should.Throw<DomainException>(() => Build(quebecIncomeTax: quebecIncomeTax2027)).Message.ShouldContain("not all of the year 2026");
        var commuter2027 = new QuebecCommuterPayrollParameters(2027, Cpp(), Ei(), QuebecEi(), Qpip(), QppQuebecTaxTreatment(), Dollars(2000m), Dollars(2000m));
        Should.Throw<DomainException>(() => Build(quebecCommuterPayroll: commuter2027)).Message.ShouldContain("not all of the year 2026");
        var reverse2027 = new OntarioCommuterPayrollParameters(2027, Qpp(), QuebecEi(), Qpip(), Ei(), Dollars(2000m));
        Should.Throw<DomainException>(() => Build(ontarioCommuterPayroll: reverse2027)).Message.ShouldContain("not all of the year 2026");
    }

    [Fact]
    public void Refuses_an_edition_without_its_year()
    {
        Should.Throw<DomainException>(() => Build(edition: new ReferenceEdition([2027], new string('a', 64))));
    }

    [Fact]
    public void Refuses_a_side_without_cited_values()
    {
        Should.Throw<DomainException>(() => Budget(ontarioValues: []));
        Should.Throw<DomainException>(() => Budget(quebecValues: []));
        Should.Throw<DomainException>(() => Budget(quebecValues: [null!]));
        Should.Throw<DomainException>(() => Build(quebecCommuterValues: [])).Message.ShouldContain("for an employer in Ottawa");
        Should.Throw<DomainException>(() => Build(ontarioCommuterValues: [])).Message.ShouldContain("for an employer in Gatineau");
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        CitedValue[] o = [OntarioValue], q = [QuebecValue], qc = [QuebecCommuterValue], oc = [OntarioCommuterValue];
        CitedValue[] qcf = [QuebecCommuterCashFlowValue], ocf = [OntarioCommuterCashFlowValue];
        var (fp, ft, ot, qp, qt, qcp, ocp) = (FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), QuebecPayroll(), QuebecIncomeTax(), QuebecCommuterPayroll(), OntarioCommuterPayroll());
        var (qccf, occf) = (QuebecCommuterCashFlow(), OntarioCommuterCashFlow());

        Should.Throw<DomainException>(() => new HouseholdBudget(null!, ft, ot, o, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, null!, ot, o, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, null!, o, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, null!, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, null!, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, null!, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, null!, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, null!, qc, ocp, oc, qccf, qcf, occf, ocf, Edition)).Message.ShouldContain("commuter");
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, null!, ocp, oc, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, null!, oc, qccf, qcf, occf, ocf, Edition)).Message.ShouldContain("reverse case");
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, ocp, null!, qccf, qcf, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, ocp, oc, null!, qcf, occf, ocf, Edition)).Message.ShouldContain("cash flow of the commuter");
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, ocp, oc, qccf, null!, occf, ocf, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, null!, ocf, Edition)).Message.ShouldContain("cash flow of the reverse case");
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, null!, Edition));
        Should.Throw<DomainException>(() => new HouseholdBudget(fp, ft, ot, o, qp, qt, q, qcp, qc, ocp, oc, qccf, qcf, occf, ocf, null!));
    }

    [Fact]
    public void Refuses_a_cash_flow_without_cited_values()
    {
        Should.Throw<DomainException>(() => Build(quebecCommuterCashFlowValues: [])).Message.ShouldContain("cash flow of the commuter");
        Should.Throw<DomainException>(() => Build(ontarioCommuterCashFlowValues: [])).Message.ShouldContain("cash flow of the reverse case");
    }

    private static FederalPayrollParameters FederalPayroll() => new(2026, Cpp(), Ei());

    private static HouseholdBudget Budget(CitedValue[]? ontarioValues = null, CitedValue[]? quebecValues = null) =>
        Build(ontarioValues: ontarioValues, quebecValues: quebecValues);

    // A budget of valid parameters, each replaced by the one given.
    private static HouseholdBudget Build(
        CitedValue[]? ontarioValues = null,
        QuebecIncomeTaxParameters? quebecIncomeTax = null,
        CitedValue[]? quebecValues = null,
        QuebecCommuterPayrollParameters? quebecCommuterPayroll = null,
        CitedValue[]? quebecCommuterValues = null,
        OntarioCommuterPayrollParameters? ontarioCommuterPayroll = null,
        CitedValue[]? ontarioCommuterValues = null,
        CitedValue[]? quebecCommuterCashFlowValues = null,
        CitedValue[]? ontarioCommuterCashFlowValues = null,
        ReferenceEdition? edition = null) =>
        new(
            FederalPayroll(),
            FederalIncomeTax(),
            OntarioIncomeTax(),
            ontarioValues ?? [OntarioValue],
            QuebecPayroll(),
            quebecIncomeTax ?? QuebecIncomeTax(),
            quebecValues ?? [QuebecValue],
            quebecCommuterPayroll ?? QuebecCommuterPayroll(),
            quebecCommuterValues ?? [QuebecCommuterValue],
            ontarioCommuterPayroll ?? OntarioCommuterPayroll(),
            ontarioCommuterValues ?? [OntarioCommuterValue],
            QuebecCommuterCashFlow(),
            quebecCommuterCashFlowValues ?? [QuebecCommuterCashFlowValue],
            OntarioCommuterCashFlow(),
            ontarioCommuterCashFlowValues ?? [OntarioCommuterCashFlowValue],
            edition ?? Edition);
}
