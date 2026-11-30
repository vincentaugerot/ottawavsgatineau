using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Tests.Domain.Benefits;
using OttawaVsGatineau.Tests.Domain.Childcare;
using OttawaVsGatineau.Tests.Domain.Housing;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Transportation;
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

    private static readonly CitedValue OntarioCoupleValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-td1on-ws", recordedOn: SourcesSamples.Today.AddDays(-7)));

    private static readonly CitedValue QuebecCoupleValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: VerificationStatus.Captured, sourceId: "cra-annexe-5", recordedOn: SourcesSamples.Today.AddDays(-8)));

    // What the children add (task 2.14): the amounts for an eligible dependant of each side, the Ontario reduction for the children,
    // the federal deduction for child care expenses, and the childcare of each side.
    private static readonly CitedValue OntarioSingleParentValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-on428", recordedOn: SourcesSamples.Today.AddDays(-11)));

    private static readonly CitedValue QuebecSingleParentValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-schedule-5", recordedOn: SourcesSamples.Today.AddDays(-12)));

    private static readonly CitedValue OntarioChildrenValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-on428-c", recordedOn: SourcesSamples.Today.AddDays(-13)));

    // What the sales taxes read (task 3.9): a value of every basket, and the rates of each side.
    private static readonly CitedValue SalesTaxBasketValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "statcan-shs", recordedOn: SourcesSamples.Today.AddDays(-17)));

    private static readonly CitedValue OttawaSalesTaxValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-hst", recordedOn: SourcesSamples.Today.AddDays(-18)));

    private static readonly CitedValue GatineauSalesTaxValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-qst", recordedOn: SourcesSamples.Today.AddDays(-19)));

    private static readonly CitedValue FederalChildcareValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-t778", recordedOn: SourcesSamples.Today.AddDays(-14)));

    private static readonly CitedValue OttawaChildcareValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "ontario-cwelcc", recordedOn: SourcesSamples.Today.AddDays(-15)));

    private static readonly CitedValue GatineauChildcareValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-annexe-c", recordedOn: SourcesSamples.Today.AddDays(-16)));

    // What the benefits read (task 2.15): those of every household of each side, those of the children and those of a rent.
    private static readonly CitedValue OttawaBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-acebe-montants-versements", recordedOn: SourcesSamples.Today.AddDays(-17)));

    private static readonly CitedValue OttawaChildrenBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "ontario-prestation-ontarienne-enfants", recordedOn: SourcesSamples.Today.AddDays(-18)));

    private static readonly CitedValue OttawaRentBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-cioceif-feuille-seules-2026", recordedOn: SourcesSamples.Today.AddDays(-19)));

    private static readonly CitedValue OttawaPropertyTaxBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-cioceif-feuille-couples-2026", recordedOn: SourcesSamples.Today.AddDays(-48)));

    private static readonly CitedValue GatineauBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-annexe-d", recordedOn: SourcesSamples.Today.AddDays(-20)));

    private static readonly CitedValue GatineauChildrenBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-ace-combien-recevoir", recordedOn: SourcesSamples.Today.AddDays(-21)));

    // The assumptions of the sales taxes of a household without children (task 3.9), last.
    private static readonly string[] SalesTaxAssumptions = ["sales-tax.basket", "sales-tax.exclusions", "sales-tax.where-bought"];

    // The assumptions of the benefits and of the sales taxes of a household without children nor rent, which every comparison of these
    // tests makes.
    private static readonly string[] BenefitsAssumptions =
    [
        "benefits.payment-period", "benefits.ontario-energy-property-rent", "benefits.solidarity-housing", "benefits.gatineau-no-workers-benefit",
        "benefits.groceries-2027-supplement", .. SalesTaxAssumptions,
    ];

    [Fact]
    public void Compares_the_taxes_and_contributions_of_the_household_on_both_sides()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(Household(85000m), SourcesSamples.Today);

        var ottawa = budget.OttawaTaxesAndContributions(income);
        var gatineau = budget.GatineauTaxesAndContributions(income);
        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.SalesTax]);
        var line = TaxesOf(result);
        line.Id.ShouldBe(LineItem.TaxesAndContributions);
        line.Label.ShouldBe("Impôts et cotisations");
        line.Direction.ShouldBe(LineDirection.Paid);
        line.Ottawa.ShouldBe(ottawa.Total);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        result.Household.ShouldBe(Household(85000m));
        result.Edition.ShouldBe(Edition);
        result.CashFlows.ShouldBeEmpty();
    }

    [Fact]
    public void The_commuter_of_Gatineau_has_the_cash_flow_of_its_employer_in_Ontario_and_of_both_returns_on_its_side()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Ottawa), SourcesSamples.Today);

        var expected = QuebecCommuterCashFlow().CashFlowOf(budget.GatineauCommuterTaxesAndContributions(income), 10);
        budget.GatineauCommuterCashFlow(income).ShouldBe(expected);
        var cashFlow = result.CashFlows.ShouldHaveSingleItem();
        cashFlow.Adult.ShouldBe(1);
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
        var cashFlow = result.CashFlows.ShouldHaveSingleItem();
        cashFlow.Adult.ShouldBe(1);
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

        commuter.Lines.Single(IsTaxes).Gatineau.ShouldBe(budget.GatineauCommuterTaxesAndContributions(income).Total);
        commuter.GatineauRemaining.ShouldBe(income - budget.GatineauCommuterTaxesAndContributions(income).Total + BenefitsOf(commuter).Gatineau - SalesTaxOf(commuter).Gatineau);
        reverse.Lines.Single(IsTaxes).Ottawa.ShouldBe(budget.OttawaCommuterTaxesAndContributions(income).Total);
        reverse.OttawaRemaining.ShouldBe(income - budget.OttawaCommuterTaxesAndContributions(income).Total + BenefitsOf(reverse).Ottawa - SalesTaxOf(reverse).Ottawa);
    }

    [Fact]
    public void Without_a_workplace_assumes_an_employer_on_each_side_and_says_so()
    {
        var result = Budget().Compare(Household(85000m), SourcesSamples.Today);

        result.Assumptions.ShouldBe([Assumption.EmployerOnEachSide, .. result.Assumptions.Skip(1)]);
        result.Assumptions.Skip(1).Select(assumption => assumption.Id).ShouldBe(BenefitsAssumptions);
    }

    [Fact]
    public void An_adult_who_works_in_Ottawa_is_a_resident_of_ontario_employee_outside_quebec_in_Ottawa_and_the_commuter_in_Gatineau()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Ottawa), SourcesSamples.Today);

        var line = TaxesOf(result);
        var ottawa = budget.OttawaTaxesAndContributions(income);
        var gatineau = budget.GatineauCommuterTaxesAndContributions(income);
        line.Ottawa.ShouldBe(ottawa.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        line.Confidence.ShouldBe(new LineConfidence([OntarioValue, QuebecCommuterValue], SourcesSamples.Today));
        result.Assumptions.Select(assumption => assumption.Id).ShouldBe(BenefitsAssumptions);
    }

    [Fact]
    public void An_adult_who_works_in_Gatineau_is_the_reverse_case_in_Ottawa_and_a_resident_of_quebec_employee_in_quebec_in_Gatineau()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(new Household(2026, income, Workplace.Gatineau), SourcesSamples.Today);

        var line = TaxesOf(result);
        var ottawa = budget.OttawaCommuterTaxesAndContributions(income);
        var gatineau = budget.GatineauTaxesAndContributions(income);
        line.Ottawa.ShouldBe(ottawa.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        line.Confidence.ShouldBe(new LineConfidence([OntarioCommuterValue, QuebecValue], SourcesSamples.Today));
        line.Confidence.OldestRecordedOn.ShouldBe(SourcesSamples.Today.AddDays(-60));
        result.Assumptions.Select(assumption => assumption.Id).ShouldBe(BenefitsAssumptions);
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
        var line = Budget().Compare(Household(), SourcesSamples.Today).Lines.Single(IsTaxes);

        line.Confidence.ShouldBe(new LineConfidence([OntarioValue, QuebecValue], SourcesSamples.Today));
        line.Confidence.Level.ShouldBe(ConfidenceLevel.Official);
        line.Confidence.OldestRecordedOn.ShouldBe(SourcesSamples.Today.AddDays(-40));
        line.Sources.Select(source => source.Id).ShouldBe(["cra-t4127", "rq-tp-1"]);
    }

    [Fact]
    public void A_line_with_one_value_that_is_not_cross_checked_is_to_confirm()
    {
        var captured = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: VerificationStatus.Captured, sourceId: "rq-tp-1"));

        var line = Budget(quebecValues: [QuebecValue, captured]).Compare(Household(), SourcesSamples.Today).Lines.Single(IsTaxes);

        line.Confidence.Level.ShouldBe(ConfidenceLevel.ToConfirm);
    }

    [Fact]
    public void A_line_whose_current_price_expired_on_the_given_day_is_to_confirm()
    {
        var price = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(validUntil: SourcesSamples.Today));
        var budget = Budget(ontarioValues: [price]);

        budget.Compare(Household(), SourcesSamples.Today).Lines.Single(IsTaxes).Confidence.Level.ShouldBe(ConfidenceLevel.Official);
        budget.Compare(Household(), SourcesSamples.Today.AddDays(1)).Lines.Single(IsTaxes).Confidence.Level.ShouldBe(ConfidenceLevel.ToConfirm);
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
        Should.Throw<DomainException>(() => new HouseholdBudget(null!, Childcare(), Benefits(), Housing(), Transportation(), Edition)).Message.ShouldContain("taxes and contributions");
        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), null!, Benefits(), Housing(), Transportation(), Edition)).Message.ShouldContain("parameters of the childcare");
        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), Childcare(), null!, Housing(), Transportation(), Edition)).Message.ShouldContain("parameters of the benefits");
        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), Childcare(), Benefits(), null!, Transportation(), Edition)).Message.ShouldContain("parameters of the housing");
        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), Childcare(), Benefits(), Housing(), null!, Edition)).Message.ShouldContain("parameters of the transportation");
        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), Childcare(), Benefits(), Housing(), Transportation(), null!)).Message.ShouldContain("edition");
        new HouseholdBudget(Taxation(), Childcare(), Benefits(), Housing(), Transportation(), Edition).Year.ShouldBe(2026);
    }

    [Fact]
    public void Refuses_a_cash_flow_without_cited_values()
    {
        Should.Throw<DomainException>(() => Build(quebecCommuterCashFlowValues: [])).Message.ShouldContain("cash flow of the commuter");
        Should.Throw<DomainException>(() => Build(ontarioCommuterCashFlowValues: [])).Message.ShouldContain("cash flow of the reverse case");
    }

    [Fact]
    public void Composes_each_adult_of_a_couple_then_the_totals_of_the_couple_on_both_sides()
    {
        var budget = Budget();
        var household = CoupleOf(100000m, null, 0m, null);

        var line = budget.Compare(household, SourcesSamples.Today).Lines.Single(IsTaxes);

        var ottawa = line.OttawaTrace;
        ottawa.Steps[0].LineId.ShouldStartWith("adult-1.");
        ottawa.Steps[^1].LineId.ShouldBe("total.taxes-and-contributions");
        line.Ottawa.ShouldBe(ottawa.Step("adult-1.total.taxes-and-contributions").Amount + ottawa.Step("adult-2.total.taxes-and-contributions").Amount);
        line.Gatineau.ShouldBe(line.GatineauTrace.Step("total.taxes-and-contributions").Amount);
        line.Gatineau.ShouldBe(
            line.GatineauTrace.Step("adult-1.total.taxes-and-contributions").Amount + line.GatineauTrace.Step("adult-2.total.taxes-and-contributions").Amount);
    }

    [Fact]
    public void The_adult_of_the_highest_net_income_claims_the_amounts_for_a_spouse()
    {
        var line = Budget().Compare(CoupleOf(0m, null, 100000m, null), SourcesSamples.Today).Lines.Single(IsTaxes);

        // Adult 1 earns nothing: adult 2 claims the whole federal amount (15 000 $) and the Ontario maximum (11 000 $).
        line.OttawaTrace.Step("adult-1.federal.spouse-amount").Amount.ShouldBe(Money.Zero);
        line.OttawaTrace.Step("adult-2.federal.spouse-amount").Amount.ShouldBe(Dollars(15000m));
        line.OttawaTrace.Step("adult-1.ontario.spouse-amount").Amount.ShouldBe(Money.Zero);
        line.OttawaTrace.Step("adult-2.ontario.spouse-amount").Amount.ShouldBe(Dollars(11000m));
        line.GatineauTrace.Step("adult-2.federal.spouse-amount").Amount.ShouldBe(Dollars(15000m));
        line.OttawaTrace.Step("adult-1.federal.spouse-transfer").Amount.ShouldBe(Money.Zero);
        line.OttawaTrace.Step("adult-2.ontario.spouse-transfer").Amount.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Reduces_the_low_income_tax_credit_of_each_adult_of_Ottawa_on_the_family_income()
    {
        var line = Budget().Compare(CoupleOf(40000m, null, 40000m, null), SourcesSamples.Today).Lines.Single(IsTaxes);

        var family = line.OttawaTrace.Step("adult-1.federal.net-income").Amount + line.OttawaTrace.Step("adult-2.federal.net-income").Amount;
        line.OttawaTrace.Step("adult-1.ontario.lift.family-adjusted-net-income").Amount.ShouldBe(family);
        line.OttawaTrace.Step("adult-2.ontario.lift.family-adjusted-net-income").Amount.ShouldBe(family);
        // 5 % of the family income above 60 000 $, higher than 5 % of the income of each adult above 30 000 $.
        line.OttawaTrace.Step("adult-1.ontario.lift.reduction").Amount.ShouldBe(new Rate(0.05m).Of(family - Dollars(60000m)));
    }

    [Fact]
    public void Transfers_the_unused_Quebec_credits_of_one_spouse_to_the_other()
    {
        var line = Budget().Compare(CoupleOf(100000m, null, 0m, null), SourcesSamples.Today).Lines.Single(IsTaxes);

        var unused = line.GatineauTrace.Step("adult-2.quebec.tax-before-transfer").Amount;
        unused.ShouldBeLessThan(Money.Zero);
        line.GatineauTrace.Step("adult-2.quebec.spouse-transfer").Amount.ShouldBe(unused);
        line.GatineauTrace.Step("adult-2.quebec.tax-after-credits").Amount.ShouldBe(Money.Zero);
        line.GatineauTrace.Step("adult-1.quebec.spouse-transfer").Amount.ShouldBe(Money.Zero - unused);
        line.GatineauTrace.Step("adult-1.quebec.tax-after-credits").Amount.ShouldBe(
            line.GatineauTrace.Step("adult-1.quebec.tax-before-transfer").Amount + unused);
        line.GatineauTrace.Step("adult-1.quebec.living-alone-amount").Amount.ShouldBe(Money.Zero);
        line.GatineauTrace.FindStep("adult-1.quebec.living-alone-reduction").ShouldBeNull();
    }

    [Fact]
    public void The_confidence_of_a_couple_reads_the_values_of_each_situation_and_of_the_couple()
    {
        var line = Budget().Compare(CoupleOf(100000m, Workplace.Ottawa, 50000m, null), SourcesSamples.Today).Lines.Single(IsTaxes);

        line.Confidence.ShouldBe(new LineConfidence(
            [OntarioValue, OntarioCoupleValue, QuebecCommuterValue, QuebecValue, QuebecCoupleValue], SourcesSamples.Today));
    }

    [Fact]
    public void Each_adult_of_a_couple_who_works_across_the_river_has_its_own_cash_flow_under_its_prefix()
    {
        var budget = Budget();

        var result = budget.Compare(CoupleOf(100000m, Workplace.Ottawa, 50000m, Workplace.Gatineau), SourcesSamples.Today);

        result.CashFlows.Select(cashFlow => (cashFlow.Adult, cashFlow.Residence)).ShouldBe([(1, Province.Quebec), (2, Province.Ontario)]);
        result.CashFlows[0].Trace.Steps.ShouldAllBe(step => step.LineId.StartsWith("adult-1.", StringComparison.Ordinal));
        result.CashFlows[1].Trace.Steps.ShouldAllBe(step => step.LineId.StartsWith("adult-2.", StringComparison.Ordinal));
        result.CashFlows[0].Confidence.ShouldBe(new LineConfidence([QuebecCommuterCashFlowValue], SourcesSamples.Today));
        TaxesOf(result).GatineauTrace.Step("adult-1.cpp.base").ShouldNotBeNull();
        TaxesOf(result).OttawaTrace.Step("adult-2.qpp.base").ShouldNotBeNull();
        budget.Compare(CoupleOf(100000m, Workplace.Gatineau, 50000m, null), SourcesSamples.Today).CashFlows
            .ShouldHaveSingleItem().Residence.ShouldBe(Province.Ontario);
        budget.Compare(CoupleOf(100000m, null, 50000m, null), SourcesSamples.Today).CashFlows.ShouldBeEmpty();
    }

    [Fact]
    public void A_couple_assumes_an_employer_on_each_side_only_for_an_adult_who_earns_without_a_workplace()
    {
        var budget = Budget();

        budget.Compare(CoupleOf(100000m, null, 0m, null), SourcesSamples.Today).Assumptions.Select(assumption => assumption.Id)
            .ShouldBe(["adult-1.workplace.employer-on-each-side", "couple.spouse-amount-and-transfer", .. BenefitsAssumptions]);
        budget.Compare(CoupleOf(100000m, Workplace.Ottawa, 50000m, null), SourcesSamples.Today).Assumptions.Select(assumption => assumption.Id)
            .ShouldBe(["adult-2.workplace.employer-on-each-side", "couple.spouse-amount-and-transfer", .. BenefitsAssumptions]);
        budget.Compare(CoupleOf(100000m, Workplace.Ottawa, 50000m, Workplace.Ottawa), SourcesSamples.Today).Assumptions.Select(assumption => assumption.Id)
            .ShouldBe(["couple.spouse-amount-and-transfer", .. BenefitsAssumptions]);
    }

    [Fact]
    public void Refuses_parameters_of_a_couple_of_another_year()
    {
        Should.Throw<DomainException>(() => Build(couple: new CoupleParameters(2027, FederalSpouseAmount(), OntarioSpouseAmount())))
            .Message.ShouldContain("not all of the year 2026");
    }

    [Fact]
    public void Refuses_a_couple_without_cited_values()
    {
        Should.Throw<DomainException>(() => Build(ontarioCoupleValues: [])).Message.ShouldContain("couple in Ottawa");
        Should.Throw<DomainException>(() => Build(quebecCoupleValues: [])).Message.ShouldContain("couple in Gatineau");
    }

    [Fact]
    public void Every_household_receives_its_benefits_on_the_net_income_of_its_returns_on_each_side()
    {
        var result = Budget().Compare(Household(30000m), SourcesSamples.Today);

        var taxes = TaxesOf(result);
        var line = BenefitsOf(result);
        line.Label.ShouldBe("Allocations et crédits remboursables");
        line.Direction.ShouldBe(LineDirection.Received);
        var ottawa = BenefitsSamples.Parameters().InOttawa(
            [(taxes.OttawaTrace.Step("federal.net-income").Amount, Dollars(30000m))], [], null);
        var gatineau = BenefitsSamples.Parameters().InGatineau(
            [(taxes.GatineauTrace.Step("federal.net-income").Amount, taxes.GatineauTrace.Step("quebec.net-income").Amount, Dollars(30000m))], []);
        line.Ottawa.ShouldBe(ottawa.Total);
        line.OttawaTrace.ShouldBe(ottawa.Trace);
        line.Gatineau.ShouldBe(gatineau.Total);
        line.GatineauTrace.ShouldBe(gatineau.Trace);
        line.Confidence.ShouldBe(new LineConfidence([OttawaBenefitsValue, GatineauBenefitsValue], SourcesSamples.Today));
        result.OttawaRemaining.ShouldBe(Dollars(30000m) - taxes.Ottawa + line.Ottawa - SalesTaxOf(result).Ottawa);
        result.GatineauRemaining.ShouldBe(Dollars(30000m) - taxes.Gatineau + line.Gatineau - SalesTaxOf(result).Gatineau);
    }

    [Fact]
    public void A_household_with_a_rent_has_the_Ontario_energy_and_property_tax_credit_and_no_assumption_about_it()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m))], [], Dollars(18000m));

        var result = Budget().Compare(household, SourcesSamples.Today);

        var line = BenefitsOf(result);
        line.OttawaTrace.Step("benefits.ontario-energy-property.occupancy-cost").Amount.ShouldBe(Dollars(3600m));
        line.GatineauTrace.FindStep("benefits.ontario-energy-property.credit").ShouldBeNull();
        line.Confidence.ShouldBe(new LineConfidence([OttawaBenefitsValue, OttawaRentBenefitsValue, GatineauBenefitsValue], SourcesSamples.Today));
        result.Assumptions.Select(assumption => assumption.Id).ShouldNotContain("benefits.ontario-energy-property-rent");
        line.Ottawa.ShouldBe(BenefitsOf(Budget().Compare(Household(30000m), SourcesSamples.Today)).Ottawa
            + line.OttawaTrace.Step("benefits.ontario-energy-property.credit").Amount);
    }

    [Fact]
    public void A_household_with_a_dwelling_pays_its_rent_and_its_electricity_and_heating_after_the_benefits()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m))], [], null, HousingSamples.Dwelling());

        var result = Budget().Compare(household, SourcesSamples.Today);

        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.Rent, LineItem.Energy, LineItem.SalesTax]);
        var housing = HousingSamples.Parameters();
        var (ottawa, gatineau) = (housing.OttawaCost(household.Dwelling!), housing.GatineauCost(household.Dwelling!));
        var rent = result.Lines.Single(line => line.Id == LineItem.Rent);
        rent.ShouldBe(new LineItem(
            LineItem.Rent,
            HouseholdBudget.RentLabel,
            LineDirection.Paid,
            Dollars(14400m),
            Dollars(12000m),
            new LineConfidence(
                [Housing().RentOf(City.Ottawa, null, Bedrooms.OneBedroom).Value, Housing().RentOf(City.Gatineau, null, Bedrooms.OneBedroom).Value], SourcesSamples.Today),
            ottawa.RentTrace,
            gatineau.RentTrace));
        var energy = result.Lines.Single(line => line.Id == LineItem.Energy);
        energy.ShouldBe(new LineItem(
            LineItem.Energy,
            HouseholdBudget.EnergyLabel,
            LineDirection.Paid,
            Dollars(2960.46m),
            Dollars(1784.41m),
            new LineConfidence([OttawaElectricityValue, OttawaNaturalGasValue, GatineauElectricityValue, GatineauHeatingValue], SourcesSamples.Today),
            ottawa.EnergyTrace,
            gatineau.EnergyTrace));
        var withoutDwelling = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m))], []), SourcesSamples.Today);
        result.OttawaRemaining.ShouldBe(withoutDwelling.OttawaRemaining - Dollars(14400m) - Dollars(2960.46m) + BenefitsOf(result).Ottawa - BenefitsOf(withoutDwelling).Ottawa);
        result.GatineauRemaining.ShouldBe(withoutDwelling.GatineauRemaining - Dollars(12000m) - Dollars(1784.41m));
    }

    [Fact]
    public void A_household_that_owns_its_house_pays_its_property_tax_and_the_energy_of_a_house_after_the_benefits_and_its_purchase_apart()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m)), new Adult(Dollars(0m))], [], home: HomeSamples.House());

        var result = Budget().Compare(household, SourcesSamples.Today);

        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.PropertyTax, LineItem.Energy, LineItem.SalesTax]);
        var housing = HousingSamples.Parameters();
        var (ottawa, gatineau) = (housing.OttawaHomeCost(household.Home!, 2), housing.GatineauHomeCost(household.Home!));
        ottawa.Water.ShouldBe(HomeSamples.WaterBillOfTwo());
        result.Lines.Single(line => line.Id == LineItem.PropertyTax).ShouldBe(new LineItem(
            LineItem.PropertyTax,
            HouseholdBudget.PropertyTaxLabel,
            LineDirection.Paid,
            Dollars(4_000m + 800m + 200m + 770.40m),
            Dollars(4_000m + 400m + 200m + 562.50m + 150m),
            new LineConfidence([OttawaPropertyValue, GatineauPropertyValue], SourcesSamples.Today),
            ottawa.PropertyTrace,
            gatineau.PropertyTrace));
        result.Lines.Single(line => line.Id == LineItem.Energy).ShouldBe(new LineItem(
            LineItem.Energy,
            HouseholdBudget.EnergyLabel,
            LineDirection.Paid,
            HousingSamples.OttawaElectricityBill().Total + HousingSamples.EnbridgeBill().Total,
            HousingSamples.HydroQuebecBillWithHeating().Total,
            new LineConfidence([OttawaHouseEnergyValue, GatineauHouseEnergyValue], SourcesSamples.Today),
            ottawa.EnergyTrace,
            gatineau.EnergyTrace));
        result.Purchase!.ShouldBe(new LineItem(
            LineItem.Purchase,
            HouseholdBudget.PurchaseLabel,
            LineDirection.Paid,
            Dollars(9_000m),
            Dollars(13_000m),
            new LineConfidence([OttawaPurchaseValue, GatineauPurchaseValue], SourcesSamples.Today),
            new HomePurchase(Dollars(9_000m), null, null, null).Trace,
            new HomePurchase(Dollars(13_000m), null, null, null).Trace));
        BenefitsOf(result).OttawaTrace.Step("benefits.ontario-energy-property.occupancy-cost").Amount.ShouldBe(Dollars(4_800m));
        BenefitsOf(result).Confidence.ShouldBe(new LineConfidence([OttawaBenefitsValue, OttawaPropertyTaxBenefitsValue, GatineauBenefitsValue], SourcesSamples.Today));
        result.Assumptions.Select(assumption => assumption.Id).ShouldContain("benefits.ontario-energy-property-owner");
        result.Assumptions.Select(assumption => assumption.Id).ShouldNotContain("housing.rent-source");
    }

    [Fact]
    public void A_first_home_counts_its_refund_and_its_credits_at_most_the_tax_of_the_adults_of_each_side()
    {
        var household = new Household(2026, [new Adult(Dollars(55000m))], [], home: HomeSamples.House(firstHome: true));

        var purchase = Budget().Compare(household, SourcesSamples.Today).Purchase!;

        purchase.OttawaTrace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
        [
            (HomePurchase.TransferTaxLine, Dollars(9_000m)), (HomePurchase.FirstHomeRefundLine, Dollars(2_000m)),
            (HomePurchase.FederalHomeBuyersCreditLine, Dollars(1_500m)), (HomePurchase.TotalLine, Dollars(5_500m)),
        ]);
        purchase.GatineauTrace.Step(HomePurchase.FirstHomeRefundLine).Amount.ShouldBe(Dollars(5_875m));
        purchase.GatineauTrace.Step(HomePurchase.FederalHomeBuyersCreditLine).Amount.ShouldBe(Dollars(1_252.50m));
        purchase.GatineauTrace.Step(HomePurchase.QuebecHomeBuyersCreditLine).Amount.ShouldBe(Dollars(1_400m));
        purchase.Confidence.ShouldBe(new LineConfidence([OttawaPurchaseValue, OttawaFirstHomeValue, GatineauPurchaseValue, GatineauFirstHomeValue], SourcesSamples.Today));
        Budget().Compare(new Household(2026, [new Adult(Dollars(10000m))], [], home: HomeSamples.House(firstHome: true)), SourcesSamples.Today).Purchase!
            .OttawaTrace.Step(HomePurchase.FederalHomeBuyersCreditLine).Amount.ShouldBe(Money.Zero);
    }

    [Fact]
    public void A_household_with_a_dwelling_has_the_Ontario_energy_and_property_tax_credit_on_the_rent_of_Ottawa_and_the_assumptions_of_its_housing()
    {
        var result = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m))], [], null, HousingSamples.Dwelling()), SourcesSamples.Today);

        BenefitsOf(result).OttawaTrace.Step("benefits.ontario-energy-property.occupancy-cost").Amount.ShouldBe(Dollars(2880m));
        result.Assumptions.Select(assumption => assumption.Id).ShouldBe(
        [
            "workplace.employer-on-each-side", "benefits.payment-period", "benefits.solidarity-housing", "benefits.gatineau-no-workers-benefit",
            "benefits.groceries-2027-supplement", "housing.rent-source", "housing.rent-not-estimated", "housing.heating", "housing.energy-use", "housing.ontario-tiered-plan",
            .. SalesTaxAssumptions,
        ]);
        result.Assumptions.ShouldContain(Assumption.RentSource(2026, "la moyenne de la ville", "a", "la moyenne de la ville", "a"));
        result.Assumptions.ShouldContain(Assumption.Heating(false));
    }

    [Fact]
    public void A_dwelling_whose_rent_includes_the_heating_pays_the_electricity_alone_and_reads_none_of_the_values_of_the_heating()
    {
        var result = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m))], [], null, HousingSamples.Dwelling(heatingIncluded: true)), SourcesSamples.Today);

        var energy = result.Lines.Single(line => line.Id == LineItem.Energy);
        energy.Ottawa.ShouldBe(Dollars(2392.63m));
        energy.Gatineau.ShouldBe(Dollars(1049.72m));
        energy.OttawaTrace.FindStep(NaturalGasBill.TotalLine).ShouldBeNull();
        energy.Confidence.ShouldBe(new LineConfidence([OttawaElectricityValue, GatineauElectricityValue], SourcesSamples.Today));
        result.Assumptions.ShouldContain(Assumption.Heating(true));
    }

    // One car of 10 000 km on the parameters of the tests: in Ottawa 10 $ of plate, 20 $ of licence, 2 000 $ of insurance and 1 200 $ of
    // gasoline, 3 230 $; in Gatineau 250 $ + 90 $ - 20 $ + 50 $ + 1 000 $ + 1 280 $, 2 650 $; paid after the sales taxes.
    [Fact]
    public void A_household_with_a_car_pays_the_line_car_after_the_sales_taxes_with_the_values_of_both_sides()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m))], [], null, null, [new Car(10000)]);

        var result = Budget().Compare(household, SourcesSamples.Today);

        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.SalesTax, LineItem.Car]);
        var parameters = TransportationSamples.Parameters();
        result.Lines[^1].ShouldBe(new LineItem(
            LineItem.Car,
            HouseholdBudget.CarLabel,
            LineDirection.Paid,
            Dollars(3230m),
            Dollars(2650m),
            new LineConfidence([OttawaCarValue, GatineauCarValue], SourcesSamples.Today),
            parameters.OttawaCars(household.Cars, 1).Trace,
            parameters.GatineauCars(household.Cars, 1).Trace));
        var withoutCar = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m))], []), SourcesSamples.Today);
        result.OttawaRemaining.ShouldBe(withoutCar.OttawaRemaining - Dollars(3230m));
        result.GatineauRemaining.ShouldBe(withoutCar.GatineauRemaining - Dollars(2650m));
        result.Assumptions.Select(assumption => assumption.Id).TakeLast(4)
            .ShouldBe(["car.insurance-estimate", "car.typical-vehicle", "car.registration-and-licence", "car.exclusions"]);
        withoutCar.Assumptions.ShouldNotContain(assumption => assumption.Id.StartsWith("car.", StringComparison.Ordinal));
    }

    // Two cars and one adult: one licence, on the first car; two adults, one each.
    [Fact]
    public void A_household_has_a_licence_per_car_at_most_one_per_adult()
    {
        Car[] cars = [new(10000), new(10000)];

        var alone = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m))], [], null, null, cars), SourcesSamples.Today);
        var couple = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m)), new Adult(Dollars(20000m))], [], null, null, cars), SourcesSamples.Today);

        alone.Lines.Single(line => line.Id == LineItem.Car).OttawaTrace.Step(OttawaCarsCost.DriversLicenceLine).Amount.ShouldBe(Dollars(20m));
        couple.Lines.Single(line => line.Id == LineItem.Car).OttawaTrace.Step(OttawaCarsCost.DriversLicenceLine).Amount.ShouldBe(Dollars(40m));
        couple.Lines.Single(line => line.Id == LineItem.Car).GatineauTrace.Step(OttawaCarsCost.DriversLicenceLine).Amount.ShouldBe(Dollars(100m));
    }

    // An adult whose office is in Ottawa, three days a week: in Ottawa on its side, the passes, 1 320 $, cheaper than its 312 fares, 1 404 $;
    // in Gatineau across the river, half its fares at each network, 1 248 $, dearer than the passes of the STO, 1 200 $.
    [Fact]
    public void An_adult_who_goes_to_work_by_public_transit_pays_the_line_after_the_sales_taxes_on_its_side_or_across_the_river()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m), Workplace.Ottawa, new TransitCommute(2))], []);

        var result = Budget().Compare(household, SourcesSamples.Today);

        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.SalesTax, LineItem.Transit]);
        result.Lines[^1].ShouldBe(new LineItem(
            LineItem.Transit,
            HouseholdBudget.TransitLabel,
            LineDirection.Paid,
            Dollars(1320m),
            Dollars(1200m),
            new LineConfidence([OttawaTransitValue, GatineauTransitValue], SourcesSamples.Today),
            new AdultTransitCost(Dollars(1320m), Dollars(1404m)).Trace,
            new AdultTransitCost(Dollars(1200m), Dollars(1248m)).Trace));
        var withoutTransit = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m), Workplace.Ottawa)], []), SourcesSamples.Today);
        result.OttawaRemaining.ShouldBe(withoutTransit.OttawaRemaining - Dollars(1320m));
        result.Assumptions.Select(assumption => assumption.Id).ShouldBe([.. withoutTransit.Assumptions.Select(assumption => assumption.Id), "transit.rule", "transit.telework"]);
    }

    // A couple whose adult 2 alone goes by public transit, to an office in Gatineau: its lines under adult-2., then the total of the couple.
    [Fact]
    public void In_a_couple_each_adult_who_goes_by_public_transit_has_its_lines_under_its_prefix()
    {
        var household = new Household(
            2026, [new Adult(Dollars(30000m), Workplace.Ottawa), new Adult(Dollars(20000m), Workplace.Gatineau, new TransitCommute(5))], [], null, null, [new Car(10000)]);

        var result = Budget().Compare(household, SourcesSamples.Today);

        result.Lines.Select(line => line.Id).TakeLast(3).ShouldBe([LineItem.SalesTax, LineItem.Car, LineItem.Transit]);
        var transit = result.Lines[^1];
        transit.OttawaTrace.Steps.Select(step => step.LineId).ShouldBe(["adult-2.transit.passes", "adult-2.transit.fares", "adult-2.transit.total", "transit.total"]);
        (transit.Ottawa, transit.Gatineau).ShouldBe((Money.Zero, Money.Zero));
        result.Assumptions.Select(assumption => assumption.Id).TakeLast(6)
            .ShouldBe(["car.insurance-estimate", "car.typical-vehicle", "car.registration-and-licence", "car.exclusions", "transit.rule", "transit.telework"]);
    }

    [Fact]
    public void Refuses_the_transportation_of_another_year()
    {
        var network = new TransitNetwork([new TransitPeriod(TransportationSamples.Months(1, 12, 2027), Dollars(100m), Dollars(4m))]);
        var other = new TransportationParameters(2027, TransportationSamples.OntarioFees(), TransportationSamples.QuebecFees(), 8m, 1.5m, 1.6m, network, network);

        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), Childcare(), Benefits(), Housing(), ComparisonSamples.Transportation(other), Edition))
            .Message.ShouldContain("not all of the year 2026");
    }

    [Fact]
    public void A_dwelling_in_a_neighbourhood_pays_its_rent_and_says_its_name_and_a_fair_grade()
    {
        var dwelling = HousingSamples.Dwelling(Bedrooms.TwoBedrooms, ottawa: "kanata", gatineau: "le-plateau");

        var result = Budget().Compare(new Household(2026, [new Adult(Dollars(30000m))], [], null, dwelling), SourcesSamples.Today);

        var rent = result.Lines.Single(line => line.Id == LineItem.Rent);
        rent.Ottawa.ShouldBe(Dollars(20400m));
        rent.Gatineau.ShouldBe(Dollars(15600m));
        var source = result.Assumptions.Single(assumption => assumption.Id == "housing.rent-source");
        source.ShouldBe(Assumption.RentSource(2026, "le quartier Kanata", "d", "le quartier Le Plateau", "a"));
        source.Text.ShouldContain("La cote « d » (le quartier Kanata) dit une fiabilité passable");
    }

    [Fact]
    public void Never_estimates_a_rent_that_the_neighbourhood_does_not_publish()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m))], [], null, HousingSamples.Dwelling(Bedrooms.Studio, ottawa: "kanata"));

        Should.Throw<DomainException>(() => Budget().Compare(household, SourcesSamples.Today)).Message.ShouldContain("publishes no rent");
    }

    [Fact]
    public void Refuses_housing_parameters_of_another_year()
    {
        var housing = HousingSamples.Parameters();
        var other = new HousingParameters(
            2027, housing.OttawaRents, housing.GatineauRents, housing.OttawaEnergyUse, housing.GatineauEnergyUse,
            new HydroOttawaTariff([new HydroOttawaPeriod(HousingSamples.Months(1, 12, 2027), 600m, 0.1m, 0.2m, new Rate(0.1m))], housing.OttawaElectricity.Delivery, housing.OttawaElectricity.Regulatory, 1.05m),
            new HydroQuebecTariff(40m, [new HydroQuebecPeriod(HousingSamples.Months(1, 12, 2027), 0.4m, 0.06m, 0.1m)]),
            new EnbridgeTariff([new EnbridgePeriod(HousingSamples.Months(1, 12, 2027), Dollars(25m), HousingSamples.Blocks(), 0.04m, 0.2m, 0m)], 40m),
            housing.GstRate, housing.HstRate, housing.QstRate, HomeSamples.Parameters2027());

        Should.Throw<DomainException>(() => new HouseholdBudget(Taxation(), Childcare(), Benefits(), ComparisonSamples.Housing(other), Transportation(), Edition));
    }

    [Fact]
    public void The_children_add_their_benefits_their_values_and_their_assumptions()
    {
        var household = new Household(2026, [new Adult(Dollars(30000m))], [new Child(3, null), new Child(10, null)]);

        var result = Budget().Compare(household, SourcesSamples.Today);

        var line = BenefitsOf(result);
        line.OttawaTrace.Step("benefits.canada-child.base-amount").Amount.ShouldBe(Dollars(13000m));
        line.OttawaTrace.Step("benefits.ontario-child.base-amount").Amount.ShouldBe(Dollars(3400m));
        line.GatineauTrace.Step("benefits.school-supplies").Amount.ShouldBe(Dollars(120m));
        line.Confidence.ShouldBe(new LineConfidence(
            [OttawaBenefitsValue, OttawaChildrenBenefitsValue, GatineauBenefitsValue, GatineauChildrenBenefitsValue], SourcesSamples.Today));
        result.Assumptions.Select(assumption => assumption.Id).SkipLast(4).TakeLast(2).ShouldBe(["benefits.child-ages", "benefits.family-allowance"]);
        result.Assumptions.Select(assumption => assumption.Id).TakeLast(4).ShouldBe([.. SalesTaxAssumptions, "sales-tax.children"]);
        result.Assumptions.Single(assumption => assumption.Id == "benefits.child-ages").Text.ShouldContain("au 30 septembre 2026");
    }

    [Fact]
    public void A_couple_receives_its_benefits_on_the_net_incomes_of_both_adults()
    {
        var result = Budget().Compare(CoupleOf(30000m, null, 10000m, null), SourcesSamples.Today);

        var taxes = TaxesOf(result);
        var line = BenefitsOf(result);
        var family = taxes.OttawaTrace.Step("adult-1.federal.net-income").Amount + taxes.OttawaTrace.Step("adult-2.federal.net-income").Amount;
        line.OttawaTrace.Step("benefits.adjusted-family-net-income").Amount.ShouldBe(family);
        line.OttawaTrace.Step("benefits.groceries.base-amount").Amount.ShouldBe(Dollars(800m));
        line.OttawaTrace.Step("benefits.workers.working-income").Amount.ShouldBe(Dollars(40000m));
        line.GatineauTrace.Step("benefits.quebec-family-income").Amount.ShouldBe(
            taxes.GatineauTrace.Step("adult-1.quebec.net-income").Amount + taxes.GatineauTrace.Step("adult-2.quebec.net-income").Amount);
        line.GatineauTrace.Step("benefits.solidarity.qst-component").FormLine.ShouldBe("partie B, ligne 40");
    }

    [Fact]
    public void Refuses_benefits_of_another_year_and_benefits_without_cited_values()
    {
        Should.Throw<DomainException>(() => Build(benefits: BenefitsSamples.Parameters(2027))).Message.ShouldContain("not all of the year 2026");
        Should.Throw<DomainException>(() => Build(ottawaBenefitsValues: [])).Message.ShouldContain("benefits in Ottawa");
    }

    [Fact]
    public void Every_household_pays_its_sales_taxes_last_on_the_same_basket_of_its_employment_income_and_its_type()
    {
        var parameters = OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples.Parameters();

        var single = Budget().Compare(Household(33000m), SourcesSamples.Today);

        var line = single.Lines[^1];
        line.ShouldBe(new LineItem(
            LineItem.SalesTax,
            HouseholdBudget.SalesTaxLabel,
            LineDirection.Paid,
            Dollars(477.40m),
            Dollars(541.43m),
            new LineConfidence([SalesTaxBasketValue, OttawaSalesTaxValue, GatineauSalesTaxValue], SourcesSamples.Today),
            parameters.InOttawa(Dollars(33000m), BasketHousehold.WithoutChildren).Trace,
            parameters.InGatineau(Dollars(33000m), BasketHousehold.WithoutChildren).Trace));

        // A couple with children is placed by the income of both adults, a parent alone by its own, each on the spending of its type.
        var couple = Budget().Compare(new Household(2026, [new Adult(Dollars(20000m)), new Adult(Dollars(13000m))], [new Child(10, null)]), SourcesSamples.Today);
        SalesTaxOf(couple).Ottawa.ShouldBe(parameters.InOttawa(Dollars(33000m), BasketHousehold.CoupleWithChildren).Total);
        SalesTaxOf(couple).Ottawa.ShouldBe(Dollars(558.80m));
        var parent = Budget().Compare(new Household(2026, [new Adult(Dollars(33000m))], [new Child(10, null)]), SourcesSamples.Today);
        SalesTaxOf(parent).Gatineau.ShouldBe(Dollars(627.91m));
    }

    [Fact]
    public void The_assumptions_of_the_sales_taxes_say_their_basket_its_years_its_rates_and_the_day_the_paper_articles_are_zero_rated()
    {
        var assumptions = Budget().Compare(Household(33000m), SourcesSamples.Today).Assumptions.TakeLast(3).ToArray();

        assumptions[0].Text.ShouldContain("Enquête sur les dépenses des ménages de 2023");
        assumptions[0].Text.ShouldContain("en dollars de 2025");
        assumptions[1].ShouldBe(Assumption.SalesTaxExclusions);
        assumptions[2].ShouldBe(Assumption.SalesTaxWhereBought(0.13m, 0.08m, new DateOnly(2026, 7, 15)));
        assumptions[2].Text.ShouldContain("la TVH de 13 %, dont la partie provinciale de 8 %");
        assumptions[2].Text.ShouldContain("à partir du 15 juillet 2026");
        Assumption.SalesTaxWhereBought(0.13m, 0.08m, null).Text.ShouldNotContain("papier hygiénique");
        Assumption.SalesTaxWhereBought(0.13m, 0.08m, new DateOnly(2027, 1, 1)).Text.ShouldContain("à partir du 1er janvier 2027");
    }

    private static bool IsTaxes(LineItem line) => line.Id == LineItem.TaxesAndContributions;

    private static LineItem TaxesOf(ComparisonResult result) => result.Lines.Single(IsTaxes);

    private static LineItem SalesTaxOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.SalesTax);

    private static LineItem BenefitsOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.Benefits);

    private static Household CoupleOf(decimal first, Workplace? firstWorkplace, decimal second, Workplace? secondWorkplace) =>
        new(2026, [new Adult(Dollars(first), firstWorkplace), new Adult(Dollars(second), secondWorkplace)]);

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
        CoupleParameters? couple = null,
        CitedValue[]? ontarioCoupleValues = null,
        CitedValue[]? quebecCoupleValues = null,
        BenefitsParameters? benefits = null,
        CitedValue[]? ottawaBenefitsValues = null,
        ReferenceEdition? edition = null) =>
        new(
            Taxation(
                ontarioValues, quebecIncomeTax, quebecValues, quebecCommuterPayroll, quebecCommuterValues, ontarioCommuterPayroll, ontarioCommuterValues,
                quebecCommuterCashFlowValues, ontarioCommuterCashFlowValues, couple, ontarioCoupleValues, quebecCoupleValues),
            Childcare(),
            Benefits(benefits, ottawaBenefitsValues),
            Housing(),
            Transportation(),
            edition ?? Edition);

    // What the budget reads of Taxation: valid parameters of 2026 and one cited value per situation, each replaced by the one given.
    private static CitedTaxation Taxation(
        CitedValue[]? ontarioValues = null,
        QuebecIncomeTaxParameters? quebecIncomeTax = null,
        CitedValue[]? quebecValues = null,
        QuebecCommuterPayrollParameters? quebecCommuterPayroll = null,
        CitedValue[]? quebecCommuterValues = null,
        OntarioCommuterPayrollParameters? ontarioCommuterPayroll = null,
        CitedValue[]? ontarioCommuterValues = null,
        CitedValue[]? quebecCommuterCashFlowValues = null,
        CitedValue[]? ontarioCommuterCashFlowValues = null,
        CoupleParameters? couple = null,
        CitedValue[]? ontarioCoupleValues = null,
        CitedValue[]? quebecCoupleValues = null) =>
        new(
            new TaxationParameters(
                2026,
                FederalPayroll(),
                FederalIncomeTax(),
                OntarioIncomeTax(),
                QuebecPayroll(),
                quebecIncomeTax ?? QuebecIncomeTax(),
                quebecCommuterPayroll ?? QuebecCommuterPayroll(),
                ontarioCommuterPayroll ?? OntarioCommuterPayroll(),
                QuebecCommuterCashFlow(),
                OntarioCommuterCashFlow(),
                couple ?? Couple(),
                Dependants(),
                OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples.Parameters()),
            ontarioValues ?? [OntarioValue],
            quebecValues ?? [QuebecValue],
            quebecCommuterValues ?? [QuebecCommuterValue],
            ontarioCommuterValues ?? [OntarioCommuterValue],
            quebecCommuterCashFlowValues ?? [QuebecCommuterCashFlowValue],
            ontarioCommuterCashFlowValues ?? [OntarioCommuterCashFlowValue],
            ontarioCoupleValues ?? [OntarioCoupleValue],
            quebecCoupleValues ?? [QuebecCoupleValue],
            [OntarioSingleParentValue],
            [QuebecSingleParentValue],
            [OntarioChildrenValue],
            [new CitedBasketValue(null, null, null, SalesTaxBasketValue)],
            [OttawaSalesTaxValue],
            [GatineauSalesTaxValue]);

    // What the budget reads of Childcare: valid parameters of 2026 and one cited value per side.
    private static CitedChildcare Childcare() =>
        new(ChildcareSamples.Parameters(), [FederalChildcareValue], [OttawaChildcareValue], [GatineauChildcareValue]);

    // What the budget reads of Housing: the parameters of the tests and one cited value per rent and per situation.
    private static CitedHousing Housing() => ComparisonSamples.Housing();

    private static CitedTransportation Transportation() => ComparisonSamples.Transportation();

    // What the budget reads of Benefits: valid parameters of 2026 and one cited value per situation, each replaced by the one given.
    private static CitedBenefits Benefits(BenefitsParameters? benefits = null, CitedValue[]? ottawaBenefitsValues = null) =>
        new(
            benefits ?? BenefitsSamples.Parameters(),
            ottawaBenefitsValues ?? [OttawaBenefitsValue],
            [OttawaChildrenBenefitsValue],
            [OttawaRentBenefitsValue],
            [OttawaPropertyTaxBenefitsValue],
            [GatineauBenefitsValue],
            [GatineauChildrenBenefitsValue]);
}
