using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using static OttawaVsGatineau.Tests.Features.Taxation.TaxationFiles;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The translation of data/<year>/federal/income-tax.json, data/<year>/ontario/income-tax.json and data/<year>/quebec/income-tax.json
// into the income tax parameters of the domain, on files written by the tests in the format of data/README.md, then on the real files.
public sealed class IncomeTaxReferenceTests
{
    private const string File = IncomeTaxFile;

    [Fact]
    public void Translates_the_brackets_the_credit_rate_the_basic_personal_amount_the_canada_employment_amount_and_the_quebec_abatement()
    {
        var parameters = IncomeTaxReference.Federal(Document(IncomeTax()));

        parameters.ShouldBe(new FederalIncomeTaxParameters(
            2026,
            new BracketSchedule(
            [
                new TaxBracket(new Money(58523m), new Rate(0.14m)),
                new TaxBracket(new Money(117045m), new Rate(0.205m)),
                new TaxBracket(null, new Rate(0.26m)),
            ]),
            new Rate(0.14m),
            new BasicPersonalAmount(new Money(16452m), new Money(14829m), new Money(181440m), new Money(258482m)),
            new Money(1501m),
            new Rate(0.165m)));
    }

    // The paths that the federal income tax reads: $.spouseAmount is that of a couple, and $.eligibleDependantAmount that of a family,
    // below.
    public static TheoryData<string> RequiredPaths() =>
        [.. IncomeTaxValues.Keys.Where(path => path != "brackets[2].rate" && !path.EndsWith(".upTo", StringComparison.Ordinal) && !IsOfACoupleOrAFamily(path))];

    [Theory]
    [MemberData(nameof(RequiredPaths))]
    public void Fails_on_a_missing_value_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Federal(Document(IncomeTax(without: name))));

        exception.Errors.ShouldBe([$"{File}: $.{name}: value missing."]);
    }

    [Fact]
    public void Fails_on_a_missing_ceiling_before_the_last_bracket_naming_the_brackets()
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Federal(Document(IncomeTax(without: "brackets[1].upTo"))));

        exception.Errors.ShouldBe([$"{File}: $.brackets: The tax bracket 2 has no ceiling: only the last one may have none."]);
    }

    [Fact]
    public void Fails_on_a_ceiling_of_the_last_bracket()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Federal(Document(IncomeTax(changed: ("brackets[2].upTo", 200000m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.brackets: The last tax bracket has a ceiling");
    }

    [Fact]
    public void Fails_on_ceilings_that_do_not_ascend()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Federal(Document(IncomeTax(changed: ("brackets[1].upTo", 58523m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.brackets: The ceiling of the tax bracket 2");
    }

    [Fact]
    public void Fails_on_a_file_without_brackets()
    {
        var withoutBrackets = IncomeTaxWithout(path => path.StartsWith("brackets[", StringComparison.Ordinal));

        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Federal(Document(withoutBrackets)))
            .Errors.ShouldBe([$"{File}: $.brackets: list missing."]);
    }

    [Fact]
    public void Fails_on_a_value_that_the_domain_refuses_naming_its_path()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Federal(Document(IncomeTax(changed: ("brackets[1].rate", 20.5m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.brackets[1].rate: The rate 20.5 is not a fraction between 0 and 1.");
    }

    [Fact]
    public void Fails_on_a_rule_of_the_basic_personal_amount_naming_its_group()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Federal(Document(IncomeTax(changed: ("basicPersonalAmount.minimum", 16452.01m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.basicPersonalAmount: The minimum of the basic personal amount");
    }

    [Fact]
    public void Gathers_every_error_of_the_file_at_once()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Federal(Document(IncomeTax(without: "canadaEmploymentAmount", changed: ("nonRefundableCreditRate", 14m)))));

        exception.Errors.Count.ShouldBe(2);
        exception.Errors[0].ShouldStartWith($"{File}: $.nonRefundableCreditRate: The rate 14");
        exception.Errors[1].ShouldBe($"{File}: $.canadaEmploymentAmount: value missing.");
    }

    [Fact]
    public void Refuses_a_document_that_is_not_the_federal_income_tax_file()
    {
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Federal(TaxationFiles.Document(PayrollFile, Payroll(), PayrollReference.Subject)))
            .Message.ShouldContain("not the federal income tax file");
    }

    [Fact]
    public void Translates_the_real_income_tax_file_of_2026()
    {
        var parameters = IncomeTaxReference.Federal(ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Federal, IncomeTaxReference.Subject));

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.Brackets.Select(bracket => (bracket.UpTo?.Amount, bracket.Rate.Fraction)).ShouldBe(
        [
            (58523m, 0.14m),
            (117045m, 0.205m),
            (181440m, 0.26m),
            (258482m, 0.29m),
            ((decimal?)null, 0.33m),
        ]);
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.14m));
        parameters.BasicPersonalAmount.ShouldBe(new BasicPersonalAmount(new Money(16452m), new Money(14829m), new Money(181440m), new Money(258482m)));
        parameters.CanadaEmploymentAmount.ShouldBe(new Money(1501m));
        parameters.QuebecAbatementRate.ShouldBe(new Rate(0.165m));
    }

    [Fact]
    public void Gives_the_parameters_of_each_year_that_has_the_file_and_names_the_file_of_a_year_without_it()
    {
        var reference = TaxationReference.From(Catalog((File, IncomeTax())));

        reference.FederalIncomeTaxYears.ShouldBe([2026]);
        reference.FederalIncomeTax(2026).ShouldBe(IncomeTaxReference.Federal(Document(IncomeTax())));
        Should.Throw<KeyNotFoundException>(() => reference.FederalIncomeTax(2027)).Message.ShouldContain("data/2027/federal/income-tax.json");
    }

    [Fact]
    public void Gives_no_income_tax_parameters_for_a_catalog_without_the_file()
    {
        TaxationReference.From(Catalog((PayrollFile, Payroll()))).FederalIncomeTaxYears.ShouldBeEmpty();
    }

    [Fact]
    public void Fails_on_the_errors_of_every_file_of_the_catalog_at_once()
    {
        var catalog = Catalog((PayrollFile, Payroll(without: "ei.employeeRate")), (File, IncomeTax(without: "canadaEmploymentAmount")));

        Should.Throw<ReferenceDataException>(() => TaxationReference.From(catalog)).Errors.ShouldBe(
        [
            $"{PayrollFile}: $.ei.employeeRate: value missing.",
            $"{File}: $.canadaEmploymentAmount: value missing.",
        ]);
    }

    [Fact]
    public void Translates_the_ontario_brackets_credits_surtax_health_premium_tax_reduction_and_low_income_tax_credit()
    {
        var parameters = IncomeTaxReference.Ontario(OntarioDocument(OntarioIncomeTax()));

        parameters.ShouldBe(new OntarioIncomeTaxParameters(
            2026,
            new BracketSchedule(
            [
                new TaxBracket(new Money(53891m), new Rate(0.0505m)),
                new TaxBracket(new Money(107785m), new Rate(0.0915m)),
                new TaxBracket(null, new Rate(0.1116m)),
            ]),
            new Rate(0.0505m),
            new Money(12989m),
            new OntarioSurtax([new SurtaxTier(new Money(5818m), new Rate(0.20m)), new SurtaxTier(new Money(7446m), new Rate(0.36m))]),
            new OntarioHealthPremium(
            [
                new HealthPremiumTier(new Money(20000m), Money.Zero, new Rate(0.06m), new Money(300m)),
                new HealthPremiumTier(new Money(36000m), new Money(300m), new Rate(0.06m), new Money(450m)),
            ]),
            new OntarioTaxReduction(new Money(300m), 2m),
            new LowIncomeTaxCredit(new Money(875m), new Rate(0.0505m), new Rate(0.05m), new Money(32500m), new Money(65000m))));
    }

    public static TheoryData<string> OntarioRequiredPaths() =>
        [.. OntarioIncomeTaxValues.Keys.Where(path => path != "brackets[2].rate" && !path.EndsWith(".upTo", StringComparison.Ordinal) && !IsOfACoupleOrAFamily(path))];

    // A path that only a couple ($.spouseAmount) or a family ($.eligibleDependantAmount, $.taxReduction.dependantChildAmount) reads.
    private static bool IsOfACoupleOrAFamily(string path) =>
        path.StartsWith("spouseAmount.", StringComparison.Ordinal)
        || path.StartsWith("eligibleDependantAmount.", StringComparison.Ordinal)
        || path == "taxReduction.dependantChildAmount";

    [Theory]
    [MemberData(nameof(OntarioRequiredPaths))]
    public void Fails_on_a_missing_ontario_value_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Ontario(OntarioDocument(OntarioIncomeTax(without: name))));

        exception.Errors.ShouldBe([$"{OntarioIncomeTaxFile}: $.{name}: value missing."]);
    }

    [Fact]
    public void Reads_a_base_of_the_first_tier_of_the_health_premium_when_the_file_has_one()
    {
        var parameters = IncomeTaxReference.Ontario(OntarioDocument(OntarioIncomeTax(changed: ("healthPremium[0].base", 10m))));

        parameters.HealthPremium.Tiers[0].Base.ShouldBe(new Money(10m));
    }

    [Theory]
    [InlineData("surtax", "$.surtax")]
    [InlineData("healthPremium", "$.healthPremium")]
    [InlineData("brackets", "$.brackets")]
    public void Fails_on_an_ontario_file_without_a_list_naming_it(string list, string path)
    {
        var without = OntarioIncomeTaxWithout(name => name.StartsWith($"{list}[", StringComparison.Ordinal));

        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Ontario(OntarioDocument(without)))
            .Errors.ShouldBe([$"{OntarioIncomeTaxFile}: {path}: list missing."]);
    }

    [Theory]
    [InlineData("surtax[1].threshold", 5818, "$.surtax", "The threshold of the tier 2 of the surtax")]
    [InlineData("healthPremium[1].threshold", 20000, "$.healthPremium", "The threshold of the tier 2 of the health premium")]
    [InlineData("healthPremium[1].maximum", 299, "$.healthPremium", "The maximum of the tier of the health premium")]
    [InlineData("taxReduction.multiplier", 0, "$.taxReduction", "The multiplier of the Ontario tax reduction")]
    [InlineData("lowIncomeTaxCredit.familyThreshold", 32000, "$.lowIncomeTaxCredit", "The family threshold of the low-income tax credit")]
    public void Fails_on_a_rule_of_an_ontario_group_naming_the_group(string name, double value, string group, string message)
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Ontario(OntarioDocument(OntarioIncomeTax(changed: (name, (decimal)value)))));

        exception.Errors.Single().ShouldStartWith($"{OntarioIncomeTaxFile}: {group}: {message}");
    }

    [Fact]
    public void Gathers_every_error_of_the_ontario_file_at_once()
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Ontario(
            OntarioDocument(OntarioIncomeTax(without: "basicPersonalAmount", changed: ("surtax[0].rate", 20m)))));

        exception.Errors.Count.ShouldBe(2);
        exception.Errors[0].ShouldBe($"{OntarioIncomeTaxFile}: $.basicPersonalAmount: value missing.");
        exception.Errors[1].ShouldStartWith($"{OntarioIncomeTaxFile}: $.surtax[0].rate: The rate 20");
    }

    [Fact]
    public void Refuses_a_document_that_is_not_the_ontario_income_tax_file()
    {
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Ontario(Document(IncomeTax())))
            .Message.ShouldContain("not the ontario income tax file");
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Federal(OntarioDocument(OntarioIncomeTax())))
            .Message.ShouldContain("not the federal income tax file");
    }

    [Fact]
    public void Translates_the_real_ontario_income_tax_file_of_2026()
    {
        var parameters = IncomeTaxReference.Ontario(ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Ontario, IncomeTaxReference.Subject));

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.Brackets.Select(bracket => (bracket.UpTo?.Amount, bracket.Rate.Fraction)).ShouldBe(
        [
            (53891m, 0.0505m),
            (107785m, 0.0915m),
            (150000m, 0.1116m),
            (220000m, 0.1216m),
            ((decimal?)null, 0.1316m),
        ]);
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.0505m));
        parameters.BasicPersonalAmount.ShouldBe(new Money(12989m));
        parameters.Surtax.Tiers.Select(tier => (tier.Threshold.Amount, tier.Rate.Fraction)).ShouldBe([(5818m, 0.20m), (7446m, 0.36m)]);
        parameters.HealthPremium.Tiers.Select(tier => (tier.Threshold.Amount, tier.Base.Amount, tier.Rate.Fraction, tier.Maximum.Amount)).ShouldBe(
        [
            (20000m, 0m, 0.06m, 300m),
            (36000m, 300m, 0.06m, 450m),
            (48000m, 450m, 0.25m, 600m),
            (72000m, 600m, 0.25m, 750m),
            (200000m, 750m, 0.25m, 900m),
        ]);
        parameters.TaxReduction.ShouldBe(new OntarioTaxReduction(new Money(300m), 2m));
        parameters.LowIncomeTaxCredit.ShouldBe(new LowIncomeTaxCredit(new Money(875m), new Rate(0.0505m), new Rate(0.05m), new Money(32500m), new Money(65000m)));
    }

    [Fact]
    public void Gives_the_ontario_parameters_of_each_year_that_has_the_file_and_names_the_file_of_a_year_without_it()
    {
        var reference = TaxationReference.From(Catalog((OntarioIncomeTaxFile, OntarioIncomeTax())));

        reference.OntarioIncomeTaxYears.ShouldBe([2026]);
        reference.FederalIncomeTaxYears.ShouldBeEmpty();
        reference.OntarioIncomeTax(2026).ShouldBe(IncomeTaxReference.Ontario(OntarioDocument(OntarioIncomeTax())));
        Should.Throw<KeyNotFoundException>(() => reference.OntarioIncomeTax(2027)).Message.ShouldContain("data/2027/ontario/income-tax.json");
    }

    [Fact]
    public void Fails_on_the_errors_of_the_federal_and_the_ontario_files_at_once()
    {
        var catalog = Catalog((File, IncomeTax(without: "canadaEmploymentAmount")), (OntarioIncomeTaxFile, OntarioIncomeTax(without: "basicPersonalAmount")));

        Should.Throw<ReferenceDataException>(() => TaxationReference.From(catalog)).Errors.ShouldBe(
        [
            $"{File}: $.canadaEmploymentAmount: value missing.",
            $"{OntarioIncomeTaxFile}: $.basicPersonalAmount: value missing.",
        ]);
    }

    [Fact]
    public void Translates_the_quebec_brackets_credit_rate_basic_personal_amount_worker_deduction_and_living_alone_amount()
    {
        var parameters = IncomeTaxReference.Quebec(QuebecDocument(QuebecIncomeTax()));

        parameters.ShouldBe(new QuebecIncomeTaxParameters(
            2026,
            new BracketSchedule(
            [
                new TaxBracket(new Money(54345m), new Rate(0.14m)),
                new TaxBracket(new Money(108680m), new Rate(0.19m)),
                new TaxBracket(new Money(132245m), new Rate(0.24m)),
                new TaxBracket(null, new Rate(0.2575m)),
            ]),
            new Rate(0.14m),
            new Money(18952m),
            new WorkerDeduction(new Rate(0.06m), new Money(1450m)),
            new LivingAloneAmount(new Money(2172m), new Money(42955m), new Rate(0.1875m))));
    }

    public static TheoryData<string> QuebecRequiredPaths() =>
        [.. QuebecIncomeTaxValues.Keys.Where(path => path != "brackets[3].rate" && !path.EndsWith(".upTo", StringComparison.Ordinal))];

    [Theory]
    [MemberData(nameof(QuebecRequiredPaths))]
    public void Fails_on_a_missing_quebec_value_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Quebec(QuebecDocument(QuebecIncomeTax(without: name))));

        exception.Errors.ShouldBe([$"{QuebecIncomeTaxFile}: $.{name}: value missing."]);
    }

    [Fact]
    public void Fails_on_a_quebec_file_without_brackets_naming_them()
    {
        var without = QuebecIncomeTaxWithout(name => name.StartsWith("brackets[", StringComparison.Ordinal));

        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Quebec(QuebecDocument(without)))
            .Errors.ShouldBe([$"{QuebecIncomeTaxFile}: $.brackets: list missing."]);
    }

    [Theory]
    [InlineData("workerDeduction.maximum", -1, "$.workerDeduction", "The maximum of the deduction for workers")]
    [InlineData("livingAloneAmount.reductionThreshold", -1, "$.livingAloneAmount", "The reduction threshold of the amount for a person living alone")]
    [InlineData("basicPersonalAmount", -1, "$", "The Quebec basic personal amount of 2026")]
    [InlineData("brackets[1].upTo", 50000, "$.brackets", "The ceiling")]
    public void Fails_on_a_rule_of_a_quebec_group_naming_the_group(string name, double value, string group, string message)
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            IncomeTaxReference.Quebec(QuebecDocument(QuebecIncomeTax(changed: (name, (decimal)value)))));

        exception.Errors.Single().ShouldStartWith($"{QuebecIncomeTaxFile}: {group}: {message}");
    }

    [Fact]
    public void Gathers_every_error_of_the_quebec_file_at_once()
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Quebec(
            QuebecDocument(QuebecIncomeTax(without: "workerDeduction.rate", changed: ("livingAloneAmount.reductionRate", 18.75m)))));

        exception.Errors.Count.ShouldBe(2);
        exception.Errors[0].ShouldBe($"{QuebecIncomeTaxFile}: $.workerDeduction.rate: value missing.");
        exception.Errors[1].ShouldStartWith($"{QuebecIncomeTaxFile}: $.livingAloneAmount.reductionRate: The rate 18.75");
    }

    [Fact]
    public void Refuses_a_document_that_is_not_the_quebec_income_tax_file()
    {
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Quebec(Document(IncomeTax())))
            .Message.ShouldContain("not the quebec income tax file");
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Federal(QuebecDocument(QuebecIncomeTax())))
            .Message.ShouldContain("not the federal income tax file");
    }

    [Fact]
    public void Translates_the_real_quebec_income_tax_file_of_2026()
    {
        var parameters = IncomeTaxReference.Quebec(ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Quebec, IncomeTaxReference.Subject));

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.Brackets.Select(bracket => (bracket.UpTo?.Amount, bracket.Rate.Fraction)).ShouldBe(
        [
            (54345m, 0.14m),
            (108680m, 0.19m),
            (132245m, 0.24m),
            ((decimal?)null, 0.2575m),
        ]);
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.14m));
        parameters.BasicPersonalAmount.ShouldBe(new Money(18952m));
        parameters.WorkerDeduction.ShouldBe(new WorkerDeduction(new Rate(0.06m), new Money(1450m)));
        parameters.LivingAloneAmount.ShouldBe(new LivingAloneAmount(new Money(2172m), new Money(42955m), new Rate(0.1875m)));
    }

    [Fact]
    public void Gives_the_quebec_parameters_of_each_year_that_has_the_file_and_names_the_file_of_a_year_without_it()
    {
        var reference = TaxationReference.From(Catalog((QuebecIncomeTaxFile, QuebecIncomeTax())));

        reference.QuebecIncomeTaxYears.ShouldBe([2026]);
        reference.FederalIncomeTaxYears.ShouldBeEmpty();
        reference.QuebecIncomeTax(2026).ShouldBe(IncomeTaxReference.Quebec(QuebecDocument(QuebecIncomeTax())));
        Should.Throw<KeyNotFoundException>(() => reference.QuebecIncomeTax(2027)).Message.ShouldContain("data/2027/quebec/income-tax.json");
    }

    [Fact]
    public void Fails_on_the_errors_of_the_federal_and_the_quebec_files_at_once()
    {
        var catalog = Catalog((File, IncomeTax(without: "quebecAbatementRate")), (QuebecIncomeTaxFile, QuebecIncomeTax(without: "basicPersonalAmount")));

        Should.Throw<ReferenceDataException>(() => TaxationReference.From(catalog)).Errors.ShouldBe(
        [
            $"{File}: $.quebecAbatementRate: value missing.",
            $"{QuebecIncomeTaxFile}: $.basicPersonalAmount: value missing.",
        ]);
    }

    [Fact]
    public void Translates_the_amounts_for_a_spouse_of_the_federal_and_the_ontario_files_with_the_thresholds_of_the_basic_personal_amount()
    {
        var federalRead = new List<ReferenceValue>();
        var ontarioRead = new List<ReferenceValue>();

        var parameters = IncomeTaxReference.Couple(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax()), federalRead, ontarioRead);

        parameters.ShouldBe(new CoupleParameters(
            2026,
            new FederalSpouseAmount(new BasicPersonalAmount(new Money(16452m), new Money(14829m), new Money(181440m), new Money(258482m))),
            new OntarioSpouseAmount(new Money(12132m), new Money(11029m))));
        federalRead.Select(value => value.Path).ShouldBe(["$.spouseAmount.maximum", "$.spouseAmount.minimum"]);
        ontarioRead.Select(value => value.Path).ShouldBe(["$.spouseAmount.baseAmount", "$.spouseAmount.maximum"]);
    }

    [Theory]
    [InlineData("spouseAmount.maximum")]
    [InlineData("spouseAmount.minimum")]
    [InlineData("basicPersonalAmount.reductionStartsAbove")]
    [InlineData("basicPersonalAmount.reductionEndsAt")]
    public void Fails_on_a_missing_federal_value_of_a_couple_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Couple(Document(IncomeTax(without: name)), OntarioDocument(OntarioIncomeTax())));

        exception.Errors.ShouldContain($"{File}: $.{name}: value missing.");
    }

    [Theory]
    [InlineData("spouseAmount.baseAmount")]
    [InlineData("spouseAmount.maximum")]
    public void Fails_on_a_missing_ontario_value_of_a_couple_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Couple(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax(without: name))));

        exception.Errors.ShouldBe([$"{OntarioIncomeTaxFile}: $.{name}: value missing."]);
    }

    [Fact]
    public void Fails_on_the_rules_of_the_amounts_for_a_spouse_at_the_path_of_their_group()
    {
        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Couple(Document(IncomeTax(changed: ("spouseAmount.minimum", 17000m))), OntarioDocument(OntarioIncomeTax())))
            .Errors.ShouldHaveSingleItem().ShouldStartWith($"{File}: $.spouseAmount: ");
        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Couple(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax(changed: ("spouseAmount.maximum", 13000m)))))
            .Errors.ShouldBe([$"{OntarioIncomeTaxFile}: $.spouseAmount: The maximum of the Ontario amount for a spouse, 13 000,00 $, is above its base amount, 12 132,00 $."]);
    }

    [Fact]
    public void Translates_the_amounts_for_the_children_of_the_federal_and_the_ontario_files_with_the_thresholds_of_the_basic_personal_amount()
    {
        var federalRead = new List<ReferenceValue>();
        var ontarioEligibleDependantRead = new List<ReferenceValue>();
        var ontarioChildRead = new List<ReferenceValue>();

        var parameters = IncomeTaxReference.Dependants(
            Document(IncomeTax()), OntarioDocument(OntarioIncomeTax()), federalRead, ontarioEligibleDependantRead, ontarioChildRead);

        parameters.ShouldBe(new DependantParameters(
            2026,
            new FederalEligibleDependantAmount(new BasicPersonalAmount(new Money(16452m), new Money(14829m), new Money(181440m), new Money(258482m))),
            new OntarioEligibleDependantAmount(new Money(12132m), new Money(11029m)),
            new OntarioDependantChildReduction(new Money(554m))));
        federalRead.Select(value => value.Path).ShouldBe([IncomeTaxReference.EligibleDependantAmountMaximum, IncomeTaxReference.EligibleDependantAmountMinimum]);
        ontarioEligibleDependantRead.Select(value => value.Path).ShouldBe([IncomeTaxReference.EligibleDependantAmountBaseAmount, IncomeTaxReference.EligibleDependantAmountMaximum]);
        ontarioChildRead.Select(value => value.Path).ShouldBe([IncomeTaxReference.TaxReductionDependantChildAmount]);
    }

    [Theory]
    [InlineData("eligibleDependantAmount.maximum")]
    [InlineData("eligibleDependantAmount.minimum")]
    [InlineData("basicPersonalAmount.reductionEndsAt")]
    public void Fails_on_a_missing_federal_value_of_the_children_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Dependants(Document(IncomeTax(without: name)), OntarioDocument(OntarioIncomeTax())));

        exception.Errors.ShouldContain($"{File}: $.{name}: value missing.");
    }

    [Theory]
    [InlineData("eligibleDependantAmount.baseAmount")]
    [InlineData("eligibleDependantAmount.maximum")]
    [InlineData("taxReduction.dependantChildAmount")]
    public void Fails_on_a_missing_ontario_value_of_the_children_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Dependants(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax(without: name))));

        exception.Errors.ShouldBe([$"{OntarioIncomeTaxFile}: $.{name}: value missing."]);
    }

    [Fact]
    public void Fails_on_the_rules_of_the_amounts_for_the_children_at_the_path_of_their_group()
    {
        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Dependants(Document(IncomeTax(changed: ("eligibleDependantAmount.minimum", 17000m))), OntarioDocument(OntarioIncomeTax())))
            .Errors.ShouldHaveSingleItem().ShouldStartWith($"{File}: $.eligibleDependantAmount: ");
        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Dependants(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax(changed: ("eligibleDependantAmount.maximum", 13000m)))))
            .Errors.ShouldHaveSingleItem().ShouldStartWith($"{OntarioIncomeTaxFile}: $.eligibleDependantAmount: ");
        Should.Throw<ReferenceDataException>(() => IncomeTaxReference.Dependants(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax(changed: ("taxReduction.dependantChildAmount", -1m)))))
            .Errors.ShouldHaveSingleItem().ShouldStartWith($"{OntarioIncomeTaxFile}: $.taxReduction: ");
    }

    [Fact]
    public void Refuses_for_a_couple_another_file_than_the_federal_and_the_ontario_income_tax_files_of_one_year()
    {
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Couple(OntarioDocument(OntarioIncomeTax()), OntarioDocument(OntarioIncomeTax())));
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Couple(Document(IncomeTax()), QuebecDocument(QuebecIncomeTax())));
        var ontario2027 = Catalog(("data/2027/ontario/income-tax.json", OntarioIncomeTax().Replace("\"year\": 2026", "\"year\": 2027", StringComparison.Ordinal))).Document(2027, Jurisdiction.Ontario, IncomeTaxReference.Subject);
        Should.Throw<ArgumentException>(() => IncomeTaxReference.Couple(Document(IncomeTax()), ontario2027)).Message.ShouldContain("not of the year");
    }

    [Fact]
    public void Gives_the_parameters_of_a_couple_of_each_year_whose_federal_and_ontario_files_exist()
    {
        var reference = TaxationReference.From(Catalog((File, IncomeTax()), (OntarioIncomeTaxFile, OntarioIncomeTax())));

        reference.CoupleYears.ShouldBe([2026]);
        reference.Couple(2026).ShouldBe(IncomeTaxReference.Couple(Document(IncomeTax()), OntarioDocument(OntarioIncomeTax())));
        reference.OntarioCoupleValues(2026).Select(value => value.Value).ShouldBe([16452m, 14829m, 12132m, 11029m]);
        reference.QuebecCoupleValues(2026).Select(value => value.Value).ShouldBe([16452m, 14829m]);
        Should.Throw<KeyNotFoundException>(() => reference.Couple(2027)).Message.ShouldContain("data/2027/federal/income-tax.json");
        TaxationReference.From(Catalog((File, IncomeTax()))).CoupleYears.ShouldBeEmpty();
        TaxationReference.From(Catalog((OntarioIncomeTaxFile, OntarioIncomeTax()))).CoupleYears.ShouldBeEmpty();
    }

    [Fact]
    public void Translates_the_amounts_for_a_spouse_of_the_real_files_of_2026()
    {
        var couple = TaxationReference.From(ReferenceCatalog.LoadEmbedded()).Couple(2026);

        couple.Federal.For(new Money(123873m), new Money(11915m)).ShouldBe(new Money(4537m));
        couple.Ontario.For(new Money(11915m)).ShouldBe(new Money(217m));
        couple.Ontario.For(Money.Zero).ShouldBe(new Money(11029m));
    }

    private static ReferenceDocument QuebecDocument(string incomeTax) =>
        TaxationFiles.Document(QuebecIncomeTaxFile, incomeTax, IncomeTaxReference.Subject, Jurisdiction.Quebec);

    private static ReferenceDocument OntarioDocument(string incomeTax) =>
        TaxationFiles.Document(OntarioIncomeTaxFile, incomeTax, IncomeTaxReference.Subject, Jurisdiction.Ontario);

    private static ReferenceDocument Document(string incomeTax) => TaxationFiles.Document(File, incomeTax, IncomeTaxReference.Subject);
}
