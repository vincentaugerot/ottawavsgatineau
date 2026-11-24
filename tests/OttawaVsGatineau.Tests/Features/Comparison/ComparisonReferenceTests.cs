using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The household budgets built from the real data of data/2026/ as the web project embeds them: each pair of reference cases of a
// single person, in Ottawa and in Gatineau, compared exact to the cent, line by line (docs/architecture.md, D5). The expected amounts
// are read from the cases, never written here.
public sealed class ComparisonReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Taxation = TaxationReference.From(Catalog);

    private static readonly ComparisonReference Reference = ComparisonReference.From(Taxation, Catalog.Edition);

    [Fact]
    public void Covers_the_years_whose_five_files_of_the_taxes_and_contributions_exist()
    {
        Reference.Years.ShouldBe([2026]);
        Reference.Budget(2026).Year.ShouldBe(2026);
        Reference.Budget(2026).Edition.ShouldBe(Catalog.Edition);
    }

    [Fact]
    public void Has_no_budget_for_a_year_it_does_not_cover()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.Budget(2025)).Message.ShouldContain("2025");
    }

    [Fact]
    public void Covers_no_year_whose_reference_data_miss_a_file_of_its_lines()
    {
        var catalog = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()));

        ComparisonReference.From(TaxationReference.From(catalog), catalog.Edition).Years.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(55000)]
    [InlineData(85000)]
    [InlineData(125000)]
    [InlineData(250000)]
    public void Compares_the_reference_cases_of_the_income_exact_to_the_cent_line_by_line(int income)
    {
        var ottawa = ReferenceCase.Read($"ottawa-single-{income}", "cpp.", "ei.", "federal.", "ontario.", "total.");
        var gatineau = ReferenceCase.Read($"gatineau-single-{income}", "qpp.", "ei.", "qpip.", "federal.", "quebec.", "total.");

        var result = Reference.Budget(2026).Compare(new Household(2026, ottawa.EmploymentIncome), SourcesSamples.Today);

        gatineau.EmploymentIncome.ShouldBe(ottawa.EmploymentIncome);
        var line = result.Lines.ShouldHaveSingleItem();
        ottawa.ShouldMatch(line.OttawaTrace);
        gatineau.ShouldMatch(line.GatineauTrace);
        line.Ottawa.ShouldBe(Total(ottawa));
        line.Gatineau.ShouldBe(Total(gatineau));
        line.Gap.ShouldBe(Total(gatineau) - Total(ottawa));
        result.OttawaRemaining.ShouldBe(ottawa.EmploymentIncome - Total(ottawa));
        result.GatineauRemaining.ShouldBe(gatineau.EmploymentIncome - Total(gatineau));
    }

    [Fact]
    public void Gives_the_line_the_confidence_of_every_value_the_taxes_and_contributions_read_on_either_side()
    {
        var line = Reference.Budget(2026).Compare(new Household(2026, new Money(85000m)), SourcesSamples.Today).Lines.Single();

        line.Confidence.ShouldBe(new LineConfidence([.. Taxation.OntarioResidentValues(2026), .. Taxation.QuebecResidentValues(2026)], SourcesSamples.Today));
        // Every value of data/2026/ is captured by an agent and waits for the cross-check of the maintainer.
        line.Confidence.Level.ShouldBe(ConfidenceLevel.ToConfirm);
    }

    private static Money Total(ReferenceCase reference) =>
        new(reference.Lines.Single(line => line.Id == OntarioTaxesAndContributions.TaxesAndContributionsLine).Amount);
}
