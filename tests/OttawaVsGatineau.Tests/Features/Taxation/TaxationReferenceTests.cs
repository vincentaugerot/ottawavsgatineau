using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The cited values that the taxes and contributions of each side read, for an employer on its side or on the other (task 2.4), on the
// real data of data/2026/ as the web project embeds them, and the years whose seven files exist.
public sealed class TaxationReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Reference = TaxationReference.From(Catalog);

    // The values of the seven files that no side reads yet, by the prefix of their path, each with the task of
    // docs/product/roadmap.md that will read it and remove it from this list (phase 2, "Ce que la phase 1 apprend"): the cash flow of
    // the commuters, the transfer to Quebec, the instalments and the date of the balance.
    private static readonly (Jurisdiction Jurisdiction, string Subject, string PathPrefix, string Task)[] NotYetRead =
    [
        (Jurisdiction.Federal, PayrollReference.SettlementSubject, "$.quebecTaxTransfer.", "2.5"),
        (Jurisdiction.Federal, PayrollReference.SettlementSubject, "$.instalments.", "2.5"),
        (Jurisdiction.Quebec, PayrollReference.SettlementSubject, "$.instalments.", "2.5"),
        (Jurisdiction.Quebec, PayrollReference.SettlementSubject, "$.balanceDueDate.", "2.5"),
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
    public void Every_value_of_the_seven_files_is_read_by_one_situation_at_least_but_those_not_yet_read()
    {
        var read = Reference.OntarioResidentValues(2026)
            .Concat(Reference.QuebecResidentValues(2026))
            .Concat(Reference.QuebecCommuterValues(2026))
            .Concat(Reference.OntarioCommuterValues(2026))
            .ToHashSet();

        foreach (var (jurisdiction, subject) in Files)
        {
            foreach (var value in ValuesOf(jurisdiction, subject))
                read.ShouldContain(value.Value, $"{jurisdiction} {subject}: {value.Path}");
        }
    }

    [Fact]
    public void A_value_not_yet_read_is_in_its_file_and_read_by_no_side()
    {
        foreach (var (jurisdiction, subject, prefix, _) in NotYetRead)
        {
            var values = Catalog.Document(2026, jurisdiction, subject).Values.Where(value => value.Path.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            values.ShouldNotBeEmpty(prefix);
            foreach (var value in values)
            {
                Reference.OntarioResidentValues(2026).ShouldNotContain(value.Value);
                Reference.QuebecResidentValues(2026).ShouldNotContain(value.Value);
                Reference.QuebecCommuterValues(2026).ShouldNotContain(value.Value);
                Reference.OntarioCommuterValues(2026).ShouldNotContain(value.Value);
            }
        }
    }

    [Fact]
    public void Has_no_cited_values_for_a_year_without_its_files()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.OntarioResidentValues(2025)).Message.ShouldContain("data/2025/federal/payroll.json");
        Should.Throw<KeyNotFoundException>(() => Reference.QuebecResidentValues(2025)).Message.ShouldContain("data/2025/quebec/payroll.json");
        Should.Throw<KeyNotFoundException>(() => Reference.QuebecCommuterValues(2025)).Message.ShouldContain("data/2025/quebec/settlement.json");
        Should.Throw<KeyNotFoundException>(() => Reference.OntarioCommuterValues(2025)).Message.ShouldContain("data/2025/federal/settlement.json");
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

        read.ShouldBe(document.Values, ignoreOrder: true);
    }

    // The values of a file that a side may read, without those not yet read.
    private static IReadOnlyList<ReferenceValue> ValuesOf(Jurisdiction jurisdiction, string subject) =>
        [
            .. Catalog.Document(2026, jurisdiction, subject).Values.Where(value => !NotYetRead.Any(unread =>
                unread.Jurisdiction == jurisdiction && unread.Subject == subject && value.Path.StartsWith(unread.PathPrefix, StringComparison.Ordinal))),
        ];
}
