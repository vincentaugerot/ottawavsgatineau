using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Benefits;
using OttawaVsGatineau.Tests.Domain.Childcare;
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

    private static readonly CitedValue OntarioCoupleValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-td1on-ws", recordedOn: SourcesSamples.Today.AddDays(-7)));

    private static readonly CitedValue QuebecCoupleValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: VerificationStatus.Captured, sourceId: "cra-annexe-5", recordedOn: SourcesSamples.Today.AddDays(-8)));

    // What the children add (task 2.14): the amounts for an eligible dependant of each side, the Ontario reduction for the children,
    // the federal deduction for child care expenses, and the childcare of each side.
    private static readonly CitedValue OntarioSingleParentValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-on428", recordedOn: SourcesSamples.Today.AddDays(-11)));

    private static readonly CitedValue QuebecSingleParentValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-schedule-5", recordedOn: SourcesSamples.Today.AddDays(-12)));

    private static readonly CitedValue OntarioChildrenValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-on428-c", recordedOn: SourcesSamples.Today.AddDays(-13)));

    private static readonly CitedValue FederalChildcareValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-t778", recordedOn: SourcesSamples.Today.AddDays(-14)));

    private static readonly CitedValue OttawaChildcareValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "ontario-cwelcc", recordedOn: SourcesSamples.Today.AddDays(-15)));

    private static readonly CitedValue GatineauChildcareValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-annexe-c", recordedOn: SourcesSamples.Today.AddDays(-16)));

    // What the benefits read (task 2.15): those of every household of each side, those of the children and those of a rent.
    private static readonly CitedValue OttawaBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-acebe-montants-versements", recordedOn: SourcesSamples.Today.AddDays(-17)));

    private static readonly CitedValue OttawaChildrenBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "ontario-prestation-ontarienne-enfants", recordedOn: SourcesSamples.Today.AddDays(-18)));

    private static readonly CitedValue OttawaRentBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-cioceif-feuille-seules-2026", recordedOn: SourcesSamples.Today.AddDays(-19)));

    private static readonly CitedValue GatineauBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "rq-annexe-d", recordedOn: SourcesSamples.Today.AddDays(-20)));

    private static readonly CitedValue GatineauChildrenBenefitsValue = SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: "cra-ace-combien-recevoir", recordedOn: SourcesSamples.Today.AddDays(-21)));

    // The assumptions of the benefits of a household without children nor rent, which every comparison of these tests makes.
    private static readonly string[] BenefitsAssumptions =
    [
        "benefits.payment-period", "benefits.ontario-energy-property-rent", "benefits.solidarity-housing", "benefits.gatineau-no-workers-benefit",
        "benefits.groceries-2027-supplement",
    ];

    [Fact]
    public void Compares_the_taxes_and_contributions_of_the_household_on_both_sides()
    {
        var budget = Budget();
        var income = new Money(85000m);

        var result = budget.Compare(Household(85000m), SourcesSamples.Today);

        var ottawa = budget.OttawaTaxesAndContributions(income);
        var gatineau = budget.GatineauTaxesAndContributions(income);
        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits]);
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
        commuter.GatineauRemaining.ShouldBe(income - budget.GatineauCommuterTaxesAndContributions(income).Total + BenefitsOf(commuter).Gatineau);
        reverse.Lines.Single(IsTaxes).Ottawa.ShouldBe(budget.OttawaCommuterTaxesAndContributions(income).Total);
        reverse.OttawaRemaining.ShouldBe(income - budget.OttawaCommuterTaxesAndContributions(income).Total + BenefitsOf(reverse).Ottawa);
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
        object?[] valid =
        [
            FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), new[] { OntarioValue }, QuebecPayroll(), QuebecIncomeTax(), new[] { QuebecValue },
            QuebecCommuterPayroll(), new[] { QuebecCommuterValue }, OntarioCommuterPayroll(), new[] { OntarioCommuterValue },
            QuebecCommuterCashFlow(), new[] { QuebecCommuterCashFlowValue }, OntarioCommuterCashFlow(), new[] { OntarioCommuterCashFlowValue },
            Couple(), new[] { OntarioCoupleValue }, new[] { QuebecCoupleValue },
            Dependants(), new[] { OntarioSingleParentValue }, new[] { QuebecSingleParentValue }, new[] { OntarioChildrenValue },
            ChildcareSamples.Parameters(), new[] { FederalChildcareValue }, new[] { OttawaChildcareValue }, new[] { GatineauChildcareValue },
            BenefitsSamples.Parameters(), new[] { OttawaBenefitsValue }, new[] { OttawaChildrenBenefitsValue }, new[] { OttawaRentBenefitsValue },
            new[] { GatineauBenefitsValue }, new[] { GatineauChildrenBenefitsValue },
            Edition,
        ];
        string?[] messages =
        [
            null, null, null, null, null, null, null, "commuter", null, "reverse case", null, "cash flow of the commuter", null,
            "cash flow of the reverse case", null, "couple", null, null, "dependants", "parent without spouse in Ottawa",
            "parent without spouse in Gatineau", "children in Ottawa", "parameters of the childcare", "federal deduction for child care expenses",
            "childcare in Ottawa", "childcare in Gatineau", "parameters of the benefits", "benefits in Ottawa", "benefits of the children in Ottawa",
            "benefits of a rent in Ottawa", "benefits in Gatineau", "benefits of the children in Gatineau", "edition",
        ];

        Construct(valid).Year.ShouldBe(2026);
        for (var index = 0; index < valid.Length; index++)
        {
            var arguments = (object?[])valid.Clone();
            arguments[index] = null;
            var exception = Should.Throw<DomainException>(() => Construct(arguments), $"parameter {index}");
            if (messages[index] is { } message)
                exception.Message.ShouldContain(message);
        }
    }

    // The constructor of the budget on its 33 parameters, in their order.
    private static HouseholdBudget Construct(object?[] a) => new(
        (FederalPayrollParameters)a[0]!, (FederalIncomeTaxParameters)a[1]!, (OntarioIncomeTaxParameters)a[2]!, (CitedValue[])a[3]!,
        (QuebecPayrollParameters)a[4]!, (QuebecIncomeTaxParameters)a[5]!, (CitedValue[])a[6]!, (QuebecCommuterPayrollParameters)a[7]!,
        (CitedValue[])a[8]!, (OntarioCommuterPayrollParameters)a[9]!, (CitedValue[])a[10]!, (QuebecCommuterCashFlowParameters)a[11]!,
        (CitedValue[])a[12]!, (OntarioCommuterCashFlowParameters)a[13]!, (CitedValue[])a[14]!, (CoupleParameters)a[15]!, (CitedValue[])a[16]!,
        (CitedValue[])a[17]!, (DependantParameters)a[18]!, (CitedValue[])a[19]!, (CitedValue[])a[20]!, (CitedValue[])a[21]!,
        (ChildcareParameters)a[22]!, (CitedValue[])a[23]!, (CitedValue[])a[24]!, (CitedValue[])a[25]!, (BenefitsParameters)a[26]!,
        (CitedValue[])a[27]!, (CitedValue[])a[28]!, (CitedValue[])a[29]!, (CitedValue[])a[30]!, (CitedValue[])a[31]!, (ReferenceEdition)a[32]!);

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
        result.OttawaRemaining.ShouldBe(Dollars(30000m) - taxes.Ottawa + line.Ottawa);
        result.GatineauRemaining.ShouldBe(Dollars(30000m) - taxes.Gatineau + line.Gatineau);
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
        result.Assumptions.Select(assumption => assumption.Id).TakeLast(2).ShouldBe(["benefits.child-ages", "benefits.family-allowance"]);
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

    private static bool IsTaxes(LineItem line) => line.Id == LineItem.TaxesAndContributions;

    private static LineItem TaxesOf(ComparisonResult result) => result.Lines.Single(IsTaxes);

    private static LineItem BenefitsOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.Benefits);

    private static Household CoupleOf(decimal first, Workplace? firstWorkplace, decimal second, Workplace? secondWorkplace) =>
        new(2026, [new Adult(Dollars(first), firstWorkplace), new Adult(Dollars(second), secondWorkplace)]);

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
        CoupleParameters? couple = null,
        CitedValue[]? ontarioCoupleValues = null,
        CitedValue[]? quebecCoupleValues = null,
        BenefitsParameters? benefits = null,
        CitedValue[]? ottawaBenefitsValues = null,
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
            couple ?? Couple(),
            ontarioCoupleValues ?? [OntarioCoupleValue],
            quebecCoupleValues ?? [QuebecCoupleValue],
            Dependants(),
            [OntarioSingleParentValue],
            [QuebecSingleParentValue],
            [OntarioChildrenValue],
            ChildcareSamples.Parameters(),
            [FederalChildcareValue],
            [OttawaChildcareValue],
            [GatineauChildcareValue],
            benefits ?? BenefitsSamples.Parameters(),
            ottawaBenefitsValues ?? [OttawaBenefitsValue],
            [OttawaChildrenBenefitsValue],
            [OttawaRentBenefitsValue],
            [GatineauBenefitsValue],
            [GatineauChildrenBenefitsValue],
            edition ?? Edition);
}
