using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The cited values that the taxes and contributions of each side read, for an employer on its side or on the other (task 2.4), and
// those that the cash flow of the commuter and of the reverse case read (task 2.5), on the real data of data/2026/ as the web project
// embeds them, those that a couple adds (task 2.8), those that the children add (task 2.14), those of the sales taxes on the household
// basket (task 3.9, the tests after A_family_adds_the_amounts...), and the years whose files exist.
public sealed class TaxationReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Reference = TaxationReference.From(Catalog);

    // The amounts for a spouse or common-law partner (task 2.6), that only a couple reads (task 2.8): no situation of an adult alone.
    private static readonly (Jurisdiction Jurisdiction, string Subject, string PathPrefix)[] CoupleOnly =
    [
        (Jurisdiction.Federal, IncomeTaxReference.Subject, "$.spouseAmount."),
        (Jurisdiction.Ontario, IncomeTaxReference.Subject, "$.spouseAmount."),
    ];

    // The amounts for children (task 2.9), that only a household with children reads (task 2.14): the amount for an eligible dependant,
    // federal and Ontario, and the reduction of the Ontario tax per dependent child under 19.
    private static readonly (Jurisdiction Jurisdiction, string Subject, string PathPrefix)[] FamilyOnly =
    [
        (Jurisdiction.Federal, IncomeTaxReference.Subject, "$.eligibleDependantAmount."),
        (Jurisdiction.Ontario, IncomeTaxReference.Subject, "$.eligibleDependantAmount."),
        (Jurisdiction.Ontario, IncomeTaxReference.Subject, IncomeTaxReference.TaxReductionDependantChildAmount),
    ];

    // The amount of the federal credit for a home purchase (task 5.18), that the purchase of a first home alone reads, through
    // HousingReference (task 5.20): no situation of the taxes and contributions, nor a cash flow, reads it.
    private static readonly (Jurisdiction Jurisdiction, string Subject, string PathPrefix)[] OwnerOnly =
    [
        (Jurisdiction.Federal, IncomeTaxReference.Subject, "$.homeBuyersAmount"),
    ];

    private static readonly (Jurisdiction, string)[] Files =
    [
        (Jurisdiction.Federal, PayrollReference.Subject),
        (Jurisdiction.Quebec, PayrollReference.Subject),
        (Jurisdiction.Federal, IncomeTaxReference.Subject),
        (Jurisdiction.Ontario, IncomeTaxReference.Subject),
        (Jurisdiction.Quebec, IncomeTaxReference.Subject),
        (Jurisdiction.Federal, PayrollReference.SettlementSubject),
        (Jurisdiction.Quebec, PayrollReference.SettlementSubject),
        (Jurisdiction.Federal, WithholdingReference.Subject),
        (Jurisdiction.Ontario, WithholdingReference.Subject),
        (Jurisdiction.Quebec, WithholdingReference.Subject),
    ];

    [Fact]
    public void A_resident_of_Ontario_reads_the_federal_payroll_but_what_quebec_uses_the_federal_income_tax_but_the_abatement_and_the_Ontario_file()
    {
        Reference.OntarioResidentValues(2026).ShouldBe(
        [
            .. ValuesOf(Jurisdiction.Federal, PayrollReference.Subject)
                .Where(value => value.Path is not (PayrollReference.QuebecEmployeeRate or PayrollReference.CppQuebecDeductionRate or PayrollReference.CppQuebecSecondEnhancementDeductedShare))
                .Select(value => value.Value),
            .. ValuesOf(Jurisdiction.Federal, IncomeTaxReference.Subject).Where(value => value.Path != IncomeTaxReference.QuebecAbatementRate).Select(value => value.Value),
            .. ValuesOf(Jurisdiction.Ontario, IncomeTaxReference.Subject).Select(value => value.Value),
        ],
        ignoreOrder: true);
    }

    [Fact]
    public void A_resident_of_Quebec_reads_the_Quebec_payroll_employment_insurance_at_the_rate_in_Quebec_the_federal_income_tax_and_the_Quebec_file()
    {
        Reference.QuebecResidentValues(2026).ShouldBe(
        [
            .. ValuesOf(Jurisdiction.Quebec, PayrollReference.Subject).Select(value => value.Value),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.MaximumInsurableEarnings),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.QuebecEmployeeRate),
            .. ValuesOf(Jurisdiction.Federal, IncomeTaxReference.Subject).Select(value => value.Value),
            .. ValuesOf(Jurisdiction.Quebec, IncomeTaxReference.Subject).Select(value => value.Value),
        ],
        ignoreOrder: true);
    }

    [Fact]
    public void The_commuter_of_Gatineau_reads_the_federal_payroll_the_qpip_both_thresholds_the_federal_income_tax_and_the_Quebec_file()
    {
        Reference.QuebecCommuterValues(2026).ShouldBe(
        [
            .. ValuesOf(Jurisdiction.Federal, PayrollReference.Subject).Select(value => value.Value),
            .. ValuesOf(Jurisdiction.Quebec, PayrollReference.Subject).Where(value => value.Path.StartsWith("$.qpip.", StringComparison.Ordinal)).Select(value => value.Value),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.SettlementSubject, PayrollReference.EiOverpaymentMinimumInsurableEarnings),
            Catalog.Value(2026, Jurisdiction.Quebec, PayrollReference.SettlementSubject, PayrollReference.QpipOutsideQuebecMinimumWorkIncome),
            .. ValuesOf(Jurisdiction.Federal, IncomeTaxReference.Subject).Select(value => value.Value),
            .. ValuesOf(Jurisdiction.Quebec, IncomeTaxReference.Subject).Select(value => value.Value),
        ],
        ignoreOrder: true);
    }

    [Fact]
    public void The_reverse_case_reads_the_qpp_but_its_Quebec_tax_treatment_the_qpip_ei_at_both_rates_the_t2204_the_federal_income_tax_but_the_abatement_and_the_Ontario_file()
    {
        Reference.OntarioCommuterValues(2026).ShouldBe(
        [
            .. ValuesOf(Jurisdiction.Quebec, PayrollReference.Subject)
                .Where(value => value.Path is not (PayrollReference.QppQuebecDeductionRate or PayrollReference.QppQuebecSecondEnhancementDeductedShare))
                .Select(value => value.Value),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.MaximumInsurableEarnings),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.QuebecEmployeeRate),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.Subject, PayrollReference.EmployeeRate),
            Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.SettlementSubject, PayrollReference.EiOverpaymentMinimumInsurableEarnings),
            .. ValuesOf(Jurisdiction.Federal, IncomeTaxReference.Subject).Where(value => value.Path != IncomeTaxReference.QuebecAbatementRate).Select(value => value.Value),
            .. ValuesOf(Jurisdiction.Ontario, IncomeTaxReference.Subject).Select(value => value.Value),
        ],
        ignoreOrder: true);
    }

    [Fact]
    public void The_cash_flow_of_the_commuter_reads_its_taxes_and_contributions_its_withholdings_in_Ontario_but_the_lift_and_both_settlement_files()
    {
        Reference.QuebecCommuterCashFlowValues(2026).Distinct().ShouldBe(
            Distinct(
            [
                .. Reference.QuebecCommuterValues(2026),
                .. ValuesOf(Jurisdiction.Federal, WithholdingReference.Subject).Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Ontario, WithholdingReference.Subject).Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Ontario, IncomeTaxReference.Subject)
                    .Where(value => !value.Path.StartsWith(IncomeTaxReference.LowIncomeTaxCredit, StringComparison.Ordinal))
                    .Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Federal, PayrollReference.Subject)
                    .Where(value => value.Path is not (PayrollReference.QuebecEmployeeRate or PayrollReference.CppQuebecDeductionRate or PayrollReference.CppQuebecSecondEnhancementDeductedShare))
                    .Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Federal, PayrollReference.SettlementSubject)
                    .Where(value => value.Path is not (PayrollReference.EiOverpaymentMinimumInsurableEarnings or WithholdingReference.OtherResidentInstalmentThreshold))
                    .Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Quebec, PayrollReference.SettlementSubject)
                    .Where(value => value.Path != PayrollReference.QpipOutsideQuebecMinimumWorkIncome)
                    .Select(value => value.Value),
            ]),
            ignoreOrder: true);
    }

    [Fact]
    public void The_cash_flow_of_the_reverse_case_reads_its_taxes_and_contributions_its_withholdings_in_Quebec_but_the_amount_for_living_alone_and_the_federal_instalments()
    {
        Reference.OntarioCommuterCashFlowValues(2026).Distinct().ShouldBe(
            Distinct(
            [
                .. Reference.OntarioCommuterValues(2026),
                .. ValuesOf(Jurisdiction.Federal, WithholdingReference.Subject).Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Quebec, WithholdingReference.Subject).Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Federal, IncomeTaxReference.Subject).Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Quebec, IncomeTaxReference.Subject)
                    .Where(value => !value.Path.StartsWith(IncomeTaxReference.LivingAloneAmount, StringComparison.Ordinal))
                    .Select(value => value.Value),
                .. ValuesOf(Jurisdiction.Federal, PayrollReference.SettlementSubject)
                    .Where(value => value.Path is not (PayrollReference.EiOverpaymentMinimumInsurableEarnings or WithholdingReference.QuebecTaxTransferShare or WithholdingReference.QuebecResidentInstalmentThreshold))
                    .Select(value => value.Value),
            ]),
            ignoreOrder: true);
    }

    [Fact]
    public void The_cash_flow_reuses_the_parameters_of_the_income_tax_and_of_the_payroll_with_the_constants_of_the_withholding_files()
    {
        var commuter = Reference.QuebecCommuterCashFlow(2026);
        commuter.Withholding.Cpp.ShouldBe(Reference.FederalPayroll(2026).Cpp);
        commuter.Withholding.Ei.ShouldBe(Reference.FederalPayroll(2026).Ei);
        commuter.Withholding.FederalIncomeTax.ShouldBe(Reference.FederalIncomeTax(2026));
        commuter.Withholding.OntarioIncomeTax.ShouldBe(Reference.OntarioIncomeTax(2026));
        commuter.Withholding.FederalBrackets.Constants.Select(constant => constant.Amount)
            .ShouldBe(ValuesOf(Jurisdiction.Federal, WithholdingReference.Subject).Select(value => value.Value.Value));
        commuter.QuebecTaxTransferShare.Fraction.ShouldBe(Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.SettlementSubject, WithholdingReference.QuebecTaxTransferShare).Value);
        commuter.FederalInstalments.DueDates.ShouldBe([new DateOnly(2026, 3, 15), new DateOnly(2026, 6, 15), new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 15)]);
        commuter.QuebecBalanceDueDate.ShouldBe(new DateOnly(2027, 4, 30));

        var reverse = Reference.OntarioCommuterCashFlow(2026);
        reverse.Withholding.Qpp.ShouldBe(Reference.QuebecPayroll(2026).Qpp);
        reverse.Withholding.Ei.ShouldBe(Reference.QuebecPayroll(2026).Ei);
        reverse.Withholding.QuebecIncomeTax.ShouldBe(Reference.QuebecIncomeTax(2026));
        reverse.Withholding.QuebecBrackets.Constants.Select(constant => constant.Amount)
            .ShouldBe(ValuesOf(Jurisdiction.Quebec, WithholdingReference.Subject).Select(value => value.Value.Value));
        reverse.FederalInstalments.Threshold.Amount.ShouldBe(Catalog.Value(2026, Jurisdiction.Federal, PayrollReference.SettlementSubject, WithholdingReference.OtherResidentInstalmentThreshold).Value);
    }

    [Fact]
    public void Every_value_of_the_ten_files_is_read_by_one_situation_one_cash_flow_a_couple_or_a_family_at_least()
    {
        var read = Reference.OntarioResidentValues(2026)
            .Concat(Reference.QuebecResidentValues(2026))
            .Concat(Reference.QuebecCommuterValues(2026))
            .Concat(Reference.OntarioCommuterValues(2026))
            .Concat(Reference.QuebecCommuterCashFlowValues(2026))
            .Concat(Reference.OntarioCommuterCashFlowValues(2026))
            .Concat(Reference.OntarioCoupleValues(2026))
            .Concat(Reference.OntarioSingleParentValues(2026))
            .Concat(Reference.OntarioChildrenValues(2026))
            .ToHashSet();

        foreach (var (jurisdiction, subject) in Files)
        {
            foreach (var value in Catalog.Document(2026, jurisdiction, subject).Values.Where(value => !IsOwnerOnly(jurisdiction, subject, value)))
                read.ShouldContain(value.Value, $"{jurisdiction} {subject}: {value.Path}");
        }
    }

    [Fact]
    public void A_family_adds_the_amounts_for_an_eligible_dependant_of_a_parent_alone_and_the_ontario_reduction_for_the_children()
    {
        Reference.DependantYears.ShouldBe([2026]);
        Reference.OntarioSingleParentValues(2026).ShouldBe(
        [
            .. FamilyValuesOf(Jurisdiction.Federal).Select(value => value.Value),
            .. FamilyValuesOf(Jurisdiction.Ontario).Where(value => value.Path != IncomeTaxReference.TaxReductionDependantChildAmount).Select(value => value.Value),
        ]);
        Reference.QuebecSingleParentValues(2026).ShouldBe([.. FamilyValuesOf(Jurisdiction.Federal).Select(value => value.Value)]);
        Reference.OntarioChildrenValues(2026).ShouldBe([Catalog.Value(2026, Jurisdiction.Ontario, IncomeTaxReference.Subject, IncomeTaxReference.TaxReductionDependantChildAmount)]);
        FamilyValuesOf(Jurisdiction.Federal).Select(value => value.Path)
            .ShouldBe([IncomeTaxReference.EligibleDependantAmountMaximum, IncomeTaxReference.EligibleDependantAmountMinimum]);

        var dependants = Reference.Dependants(2026);
        dependants.FederalEligibleDependant.Base.Maximum.Amount.ShouldBe(Catalog.Value(2026, Jurisdiction.Federal, IncomeTaxReference.Subject, IncomeTaxReference.EligibleDependantAmountMaximum).Value);
        dependants.FederalEligibleDependant.Base.ReductionStartsAbove.ShouldBe(Reference.FederalIncomeTax(2026).BasicPersonalAmount.ReductionStartsAbove);
        dependants.OntarioEligibleDependant.Maximum.Amount.ShouldBe(Catalog.Value(2026, Jurisdiction.Ontario, IncomeTaxReference.Subject, IncomeTaxReference.EligibleDependantAmountMaximum).Value);
        dependants.OntarioDependantChild.AmountPerChild.Amount.ShouldBe(Catalog.Value(2026, Jurisdiction.Ontario, IncomeTaxReference.Subject, IncomeTaxReference.TaxReductionDependantChildAmount).Value);
        Should.Throw<KeyNotFoundException>(() => Reference.Dependants(2025)).Message.ShouldContain("data/2025/federal/income-tax.json");
    }

    // The four files of the sales taxes on the household basket (task 3.9).
    private static readonly (Jurisdiction, string)[] SalesTaxFiles =
    [
        (Jurisdiction.Federal, SalesTaxReference.SpendingSubject),
        (Jurisdiction.Federal, SalesTaxReference.Subject),
        (Jurisdiction.Ontario, SalesTaxReference.Subject),
        (Jurisdiction.Quebec, SalesTaxReference.Subject),
    ];

    [Fact]
    public void Every_value_of_the_four_files_of_the_sales_taxes_gives_the_confidence_of_the_basket_or_of_a_side_but_the_years_and_months_that_only_name_a_date()
    {
        var read = Reference.SalesTaxBasketValues(2026).Select(value => value.Value)
            .Concat(Reference.OttawaSalesTaxValues(2026))
            .Concat(Reference.GatineauSalesTaxValues(2026))
            .ToHashSet();

        foreach (var (jurisdiction, subject) in SalesTaxFiles)
        {
            var document = Catalog.Document(2026, jurisdiction, subject);
            foreach (var value in document.Values)
            {
                if (OnlyNamesADate(document, value.Path))
                    read.ShouldNotContain(value.Value, $"{jurisdiction} {subject}: {value.Path}");
                else
                    read.ShouldContain(value.Value, $"{jurisdiction} {subject}: {value.Path}");
            }
        }
    }

    // The basket is our construction (docs/methods/panier.md, task 4.0): each of its values cites the estimate estimation-panier (D),
    // an interpreted rule, with the capture of Statistique Canada it copies, while the rates and rules of each side keep their sources
    // A. Every value of the line reviewed by the maintainer, the line is an estimate, never official.
    [Fact]
    public void The_basket_is_our_estimate_and_the_rates_and_rules_of_each_side_keep_their_sources_A_so_the_reviewed_line_is_an_estimate()
    {
        var spending = Catalog.Document(2026, Jurisdiction.Federal, SalesTaxReference.SpendingSubject).Values.Select(value => value.Value).ToHashSet();
        var read = Reference.SalesTaxBasketValues(2026).Select(value => value.Value)
            .Concat(Reference.OttawaSalesTaxValues(2026))
            .Concat(Reference.GatineauSalesTaxValues(2026))
            .ToArray();

        spending.Select(value => value.Citation.Source.Id).Distinct().ShouldBe(["estimation-panier"]);
        spending.ShouldAllBe(value => value.Citation.Source.Authority == SourceAuthority.D
            && value.Citation.Interpretation.Level == InterpretationLevel.Interpreted
            && value.Citation.Capture.Contains("-statcan-", StringComparison.Ordinal));
        read.Where(value => !spending.Contains(value)).ShouldAllBe(value => value.Citation.Source.Authority == SourceAuthority.A);

        var today = new DateOnly(2026, 11, 27);
        new LineConfidence(read.Select(value => Reviewed(value, today)), today).Level.ShouldBe(ConfidenceLevel.Estimate);
        new LineConfidence(read.Where(value => !spending.Contains(value)).Select(value => Reviewed(value, today)), today).Level
            .ShouldBe(ConfidenceLevel.Official);
    }

    private static CitedValue Reviewed(CitedValue value, DateOnly today)
    {
        var citation = value.Citation;
        return new CitedValue(value.Value, new Citation(
            citation.Source,
            citation.Quote,
            citation.Location,
            citation.Capture,
            citation.RecordedOn,
            citation.Interpretation,
            new Verification(VerificationStatus.Reviewed, Verifier.Maintainer, today),
            citation.ValidUntil));
    }

    [Fact]
    public void The_values_of_the_basket_belong_to_their_quintile_two_deciles_each_or_to_the_type_of_household_of_a_category_of_the_children()
    {
        var spending = Catalog.Document(2026, Jurisdiction.Federal, SalesTaxReference.SpendingSubject);
        var values = Reference.SalesTaxBasketValues(2026);

        values.Single(value => value.Value == spending.Value("$.incomeDeciles[4].meanIncome") && value.Quintile is not null).Quintile.ShouldBe(3);
        values.Single(value => value.Value == spending.Value("$.incomeDeciles[5].meanIncome") && value.Quintile is not null).Quintile.ShouldBe(3);
        values.Where(value => value.Household is not null).Select(value => (value.Household, value.Category)).ShouldBe(
        [
            (BasketHousehold.CoupleWithChildren, BasketCategory.ChildrensClothing),
            (BasketHousehold.CoupleWithChildren, BasketCategory.Toys),
            (BasketHousehold.LoneParent, BasketCategory.ChildrensClothing),
        ]);
        values.Count(value => value.Quintile is null && value.Household is null).ShouldBe(3 + 7 + 6);
        Reference.OttawaSalesTaxValues(2026).Count.ShouldBe(3);
    }

    [Fact]
    public void The_sales_taxes_cover_the_years_whose_household_spending_file_exists_and_need_the_three_sales_tax_files()
    {
        Reference.SalesTaxYears.ShouldBe([2026]);
        Reference.SalesTax(2026).Spending.BasketPriceIndex.Year.ShouldBe(2025);
        TaxationReference.From(TaxationFiles.AllFiles()).SalesTaxYears.ShouldBe([2026]);
        TaxationReference.From(TaxationFiles.Catalog((TaxationFiles.PayrollFile, TaxationFiles.Payroll()))).SalesTaxYears.ShouldBeEmpty();
        Should.Throw<KeyNotFoundException>(() => Reference.SalesTax(2025)).Message.ShouldContain("data/2025/federal/household-spending.json");
        Should.Throw<KeyNotFoundException>(() => Reference.GatineauSalesTaxValues(2025)).Message.ShouldContain("data/2025/federal/household-spending.json");

        var withoutQuebec = TaxationFiles.Catalog(
            (TaxationFiles.HouseholdSpendingFile, TaxationFiles.HouseholdSpending()),
            (TaxationFiles.FederalSalesTaxFile, TaxationFiles.FederalSalesTax()),
            (TaxationFiles.OntarioSalesTaxFile, TaxationFiles.OntarioSalesTax()));
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(withoutQuebec)).Errors.ShouldBe(
            [$"{TaxationFiles.HouseholdSpendingFile}: the sales taxes on the household basket read {TaxationFiles.QuebecSalesTaxFile}, which is missing."]);
    }

    [Fact]
    public void Gives_every_parameter_of_the_taxes_and_contributions_of_a_year_in_one_value_object()
    {
        var parameters = Reference.Parameters(2026);

        parameters.ShouldBe(new TaxationParameters(
            2026,
            Reference.FederalPayroll(2026),
            Reference.FederalIncomeTax(2026),
            Reference.OntarioIncomeTax(2026),
            Reference.QuebecPayroll(2026),
            Reference.QuebecIncomeTax(2026),
            Reference.QuebecCommuterPayroll(2026),
            Reference.OntarioCommuterPayroll(2026),
            Reference.QuebecCommuterCashFlow(2026),
            Reference.OntarioCommuterCashFlow(2026),
            Reference.Couple(2026),
            Reference.Dependants(2026),
            Reference.SalesTax(2026)));
        Should.Throw<KeyNotFoundException>(() => Reference.Parameters(2025)).Message.ShouldContain("data/2025/federal/payroll.json");
    }

    [Fact]
    public void A_couple_adds_the_amounts_for_a_spouse_of_the_federal_and_the_ontario_files_and_in_Quebec_those_of_the_federal_file()
    {
        Reference.CoupleYears.ShouldBe([2026]);
        Reference.OntarioCoupleValues(2026).ShouldBe(
        [
            .. CoupleValuesOf(Jurisdiction.Federal).Select(value => value.Value),
            .. CoupleValuesOf(Jurisdiction.Ontario).Select(value => value.Value),
        ]);
        Reference.QuebecCoupleValues(2026).ShouldBe([.. CoupleValuesOf(Jurisdiction.Federal).Select(value => value.Value)]);
        CoupleValuesOf(Jurisdiction.Federal).Select(value => value.Path).ShouldBe([IncomeTaxReference.SpouseAmountMaximum, IncomeTaxReference.SpouseAmountMinimum]);
        CoupleValuesOf(Jurisdiction.Ontario).Select(value => value.Path).ShouldBe([IncomeTaxReference.SpouseAmountBaseAmount, IncomeTaxReference.SpouseAmountMaximum]);
    }

    [Fact]
    public void The_cash_flow_covers_the_years_whose_withholding_files_exist()
    {
        Reference.CommuterCashFlowYears.ShouldBe([2026]);
        TaxationReference.From(TaxationFiles.AllFiles()).CommuterCashFlowYears.ShouldBe([2026]);

        var withoutWithholding = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()),
            (TaxationFiles.QuebecIncomeTaxFile, TaxationFiles.QuebecIncomeTax()),
            (TaxationFiles.FederalSettlementFile, TaxationFiles.FederalSettlement()),
            (TaxationFiles.QuebecSettlementFile, TaxationFiles.QuebecSettlement()));
        var reference = TaxationReference.From(withoutWithholding);
        reference.CommuterCashFlowYears.ShouldBeEmpty();
        reference.TaxesAndContributionsYears.ShouldBe([2026]);
        Should.Throw<KeyNotFoundException>(() => reference.QuebecCommuterCashFlow(2026)).Message.ShouldContain("data/2026/ontario/withholding.json");
        Should.Throw<KeyNotFoundException>(() => reference.OntarioCommuterCashFlowValues(2026)).Message.ShouldContain("data/2026/quebec/withholding.json");
    }

    [Fact]
    public void Has_no_cited_values_for_a_year_without_its_files()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.OntarioResidentValues(2025)).Message.ShouldContain("data/2025/federal/payroll.json");
        Should.Throw<KeyNotFoundException>(() => Reference.QuebecResidentValues(2025)).Message.ShouldContain("data/2025/quebec/payroll.json");
        Should.Throw<KeyNotFoundException>(() => Reference.QuebecCommuterValues(2025)).Message.ShouldContain("data/2025/quebec/settlement.json");
        Should.Throw<KeyNotFoundException>(() => Reference.OntarioCommuterValues(2025)).Message.ShouldContain("data/2025/federal/settlement.json");
        Should.Throw<KeyNotFoundException>(() => Reference.QuebecCommuterCashFlowValues(2025)).Message.ShouldContain("data/2025/quebec/settlement.json");
        Should.Throw<KeyNotFoundException>(() => Reference.OntarioCommuterCashFlow(2025)).Message.ShouldContain("data/2025/quebec/withholding.json");
    }

    [Fact]
    public void The_taxes_and_contributions_cover_the_years_whose_seven_files_exist()
    {
        Reference.TaxesAndContributionsYears.ShouldBe([2026]);
        TaxationReference.From(TaxationFiles.AllFiles()).TaxesAndContributionsYears.ShouldBe([2026]);

        var withoutQuebecIncomeTax = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()),
            (TaxationFiles.FederalSettlementFile, TaxationFiles.FederalSettlement()),
            (TaxationFiles.QuebecSettlementFile, TaxationFiles.QuebecSettlement()));
        TaxationReference.From(withoutQuebecIncomeTax).TaxesAndContributionsYears.ShouldBeEmpty();

        var withoutSettlement = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()),
            (TaxationFiles.QuebecIncomeTaxFile, TaxationFiles.QuebecIncomeTax()));
        TaxationReference.From(withoutSettlement).TaxesAndContributionsYears.ShouldBeEmpty();
    }

    [Fact]
    public void A_translation_adds_the_cited_values_it_reads_by_their_path()
    {
        var document = Catalog.Document(2026, Jurisdiction.Federal, IncomeTaxReference.Subject);
        var read = new List<ReferenceValue>();

        IncomeTaxReference.Federal(document, read);

        read.ShouldBe(ValuesOf(Jurisdiction.Federal, IncomeTaxReference.Subject), ignoreOrder: true);
    }

    // Whether a value of the sales taxes only names a date and gives no confidence: the year of a price index, and the year of a bound of
    // a period, with its month when the bound does not name its day (task 3.8).
    private static bool OnlyNamesADate(ReferenceDocument document, string path) =>
        (path.StartsWith(SalesTaxReference.ConsumerPriceIndex, StringComparison.Ordinal) && path.EndsWith(".year", StringComparison.Ordinal))
        || (path.Contains(".effective", StringComparison.Ordinal)
            && (path.EndsWith(".year", StringComparison.Ordinal)
                || (path.EndsWith(".month", StringComparison.Ordinal) && document.FindValue(path[..^".month".Length] + ".day") is null)));

    private static CitedValue[] Distinct(CitedValue[] values) => [.. values.Distinct()];

    // The values of a file that a situation of an adult alone or a cash flow may read, without those that only a couple, a family or an
    // owner reads.
    private static IReadOnlyList<ReferenceValue> ValuesOf(Jurisdiction jurisdiction, string subject) =>
        [
            .. Catalog.Document(2026, jurisdiction, subject).Values
                .Where(value => !IsCoupleOnly(jurisdiction, subject, value) && !IsFamilyOnly(jurisdiction, subject, value)
                    && !IsOwnerOnly(jurisdiction, subject, value)),
        ];

    // The values of the income tax file of that jurisdiction that only a family reads, in the order of the file.
    private static IReadOnlyList<ReferenceValue> FamilyValuesOf(Jurisdiction jurisdiction) =>
        [.. Catalog.Document(2026, jurisdiction, IncomeTaxReference.Subject).Values.Where(value => IsFamilyOnly(jurisdiction, IncomeTaxReference.Subject, value))];

    // The values of the income tax file of that jurisdiction that only a couple reads, in the order of the file.
    private static IReadOnlyList<ReferenceValue> CoupleValuesOf(Jurisdiction jurisdiction) =>
        [.. Catalog.Document(2026, jurisdiction, IncomeTaxReference.Subject).Values.Where(value => IsCoupleOnly(jurisdiction, IncomeTaxReference.Subject, value))];

    private static bool IsFamilyOnly(Jurisdiction jurisdiction, string subject, ReferenceValue value) =>
        FamilyOnly.Any(family => family.Jurisdiction == jurisdiction && family.Subject == subject && value.Path.StartsWith(family.PathPrefix, StringComparison.Ordinal));

    private static bool IsOwnerOnly(Jurisdiction jurisdiction, string subject, ReferenceValue value) =>
        OwnerOnly.Any(owner => owner.Jurisdiction == jurisdiction && owner.Subject == subject && value.Path.StartsWith(owner.PathPrefix, StringComparison.Ordinal));

    private static bool IsCoupleOnly(Jurisdiction jurisdiction, string subject, ReferenceValue value) =>
        CoupleOnly.Any(couple => couple.Jurisdiction == jurisdiction && couple.Subject == subject && value.Path.StartsWith(couple.PathPrefix, StringComparison.Ordinal));
}
