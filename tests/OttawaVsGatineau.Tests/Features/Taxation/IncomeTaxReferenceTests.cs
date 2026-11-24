using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using static OttawaVsGatineau.Tests.Features.Taxation.TaxationFiles;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The translation of data/<year>/federal/income-tax.json into the federal income tax parameters of the domain, on files written by
// the tests in the format of data/README.md, then on the real file.
public sealed class IncomeTaxReferenceTests
{
    private const string File = IncomeTaxFile;

    [Fact]
    public void Translates_the_brackets_the_credit_rate_the_basic_personal_amount_and_the_canada_employment_amount()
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
            new Money(1501m)));
    }

    public static TheoryData<string> RequiredPaths() => [.. IncomeTaxValues.Keys.Where(path => path != "brackets[2].rate" && !path.EndsWith(".upTo", StringComparison.Ordinal))];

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

    private static ReferenceDocument Document(string incomeTax) => TaxationFiles.Document(File, incomeTax, IncomeTaxReference.Subject);
}
