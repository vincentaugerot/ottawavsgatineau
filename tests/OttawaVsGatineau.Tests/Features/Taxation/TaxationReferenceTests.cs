using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The cited values that the taxes and contributions of each side read, on the real data of data/2026/ as the web project embeds
// them, and the years whose five files exist.
public sealed class TaxationReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Reference = TaxationReference.From(Catalog);

    // The values of the five files that no side reads yet, each with the task of docs/product/roadmap.md that will read it and
    // remove it from this list (phase 2, "Ce que la phase 1 apprend").
    private static readonly (Jurisdiction Jurisdiction, string Subject, string Path, string Task)[] NotYetRead =
    [
        (Jurisdiction.Federal, PayrollReference.Subject, "$.cpp.quebecTaxTreatment.deductionRate", "2.4"),
        (Jurisdiction.Federal, PayrollReference.Subject, "$.cpp.quebecTaxTreatment.secondEnhancementDeductedShare", "2.4"),
    ];

    [Fact]
    public void A_resident_of_Ontario_reads_the_federal_payroll_but_the_rate_in_Quebec_the_federal_income_tax_but_the_abatement_and_the_Ontario_file()
    {
        Reference.OntarioResidentValues(2026).ShouldBe(
        [
            .. ValuesOf(Jurisdiction.Federal, PayrollReference.Subject).Where(value => value.Path != PayrollReference.QuebecEmployeeRate).Select(value => value.Value),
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
    public void A_value_not_yet_read_is_in_its_file_and_read_by_no_side()
    {
        foreach (var (jurisdiction, subject, path, _) in NotYetRead)
        {
            var value = Catalog.Value(2026, jurisdiction, subject, path);
            Reference.OntarioResidentValues(2026).ShouldNotContain(value);
            Reference.QuebecResidentValues(2026).ShouldNotContain(value);
        }
    }

    [Fact]
    public void Has_no_cited_values_for_a_year_without_its_files()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.OntarioResidentValues(2025)).Message.ShouldContain("data/2025/federal/payroll.json");
        Should.Throw<KeyNotFoundException>(() => Reference.QuebecResidentValues(2025)).Message.ShouldContain("data/2025/quebec/payroll.json");
    }

    [Fact]
    public void The_taxes_and_contributions_cover_the_years_whose_five_files_exist()
    {
        Reference.TaxesAndContributionsYears.ShouldBe([2026]);

        var withoutQuebecIncomeTax = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()));
        TaxationReference.From(withoutQuebecIncomeTax).TaxesAndContributionsYears.ShouldBeEmpty();
    }

    [Fact]
    public void A_translation_adds_the_cited_values_it_reads_by_their_path()
    {
        var document = Catalog.Document(2026, Jurisdiction.Federal, IncomeTaxReference.Subject);
        var read = new List<ReferenceValue>();

        IncomeTaxReference.Federal(document, read);

        read.ShouldBe(document.Values, ignoreOrder: true);
    }

    // The values of a file that a side may read, without those not yet read.
    private static IReadOnlyList<ReferenceValue> ValuesOf(Jurisdiction jurisdiction, string subject) =>
        [
            .. Catalog.Document(2026, jurisdiction, subject).Values.Where(value => !NotYetRead.Any(unread =>
                unread.Jurisdiction == jurisdiction && unread.Subject == subject && unread.Path == value.Path)),
        ];
}
