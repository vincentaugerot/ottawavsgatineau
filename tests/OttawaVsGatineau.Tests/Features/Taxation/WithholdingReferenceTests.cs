using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using static OttawaVsGatineau.Tests.Features.Taxation.TaxationFiles;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The translation of the withholding and settlement files into the cash flow of the commuter and of the reverse case (task 2.5), on the
// files of the tests in the format of data/README.md: every error at the path of its file, all of them at once.
public sealed class WithholdingReferenceTests
{
    [Fact]
    public void Translates_the_constants_of_each_withholding_file_with_the_brackets_of_its_income_tax()
    {
        var reference = TaxationReference.From(AllFiles());

        var commuter = reference.QuebecCommuterCashFlow(2026);
        commuter.Withholding.FederalBrackets.Brackets.ShouldBe(reference.FederalIncomeTax(2026).Brackets);
        commuter.Withholding.FederalBrackets.Constants.Select(constant => constant.Amount).ShouldBe([0m, 3804m, 10241m]);
        commuter.Withholding.OntarioBrackets.Constants.Select(constant => constant.Amount).ShouldBe([0m, 2210m, 4376m]);
        commuter.FederalInstalments.Threshold.Amount.ShouldBe(1800m);
        commuter.QuebecInstalments.DueDates.ShouldBe([new DateOnly(2026, 3, 15), new DateOnly(2026, 6, 15), new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 15)]);
        commuter.QuebecBalanceDueDate.ShouldBe(new DateOnly(2027, 4, 30));
        var reverse = reference.OntarioCommuterCashFlow(2026);
        reverse.Withholding.QuebecBrackets.Constants.Select(constant => constant.Amount).ShouldBe([0m, 2717m, 8151m, 10465m]);
        reverse.FederalInstalments.Threshold.Amount.ShouldBe(3000m);
    }

    [Fact]
    public void Refuses_a_withholding_file_without_one_constant_per_bracket()
    {
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(AllFiles((QuebecWithholdingFile, QuebecWithholding(without: "taxConstants[3]")))))
            .Errors.ShouldBe([$"{QuebecWithholdingFile}: $.taxConstants: The brackets of the withholdings have 3 constants for 4 brackets: one per bracket, in the same order."]);
    }

    [Fact]
    public void Reports_every_error_of_the_files_of_one_cash_flow_at_once()
    {
        var catalog = AllFiles(
            (OntarioWithholdingFile, OntarioWithholding(changed: ("taxConstants[1]", -1m))),
            (QuebecSettlementFile, QuebecSettlement(changed: ("instalments.dueDates[1].day", 31m))),
            (FederalSettlementFile, FederalSettlement(without: "quebecTaxTransfer.maximumShare")));

        Should.Throw<ReferenceDataException>(() => TaxationReference.From(catalog)).Errors.ShouldBe(
        [
            $"{OntarioWithholdingFile}: $.taxConstants: A constant of the brackets of the withholdings is negative.",
            $"{FederalSettlementFile}: $.quebecTaxTransfer.maximumShare: value missing.",
            $"{QuebecSettlementFile}: $.instalments.dueDates[1]: The day 31 is not a day of the month 6 of 2026.",
        ],
        ignoreOrder: true);
    }

    [Fact]
    public void Refuses_a_quebec_balance_without_its_date_and_a_due_date_in_a_month_that_does_not_exist()
    {
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(AllFiles((QuebecSettlementFile, QuebecSettlement(without: "balanceDueDate.day")))))
            .Errors.ShouldBe([$"{QuebecSettlementFile}: $.balanceDueDate.day: value missing."]);
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(AllFiles((FederalSettlementFile, FederalSettlement(changed: ("instalments.dueDates[0].month", 13m))))))
            .Errors.ShouldBe([$"{FederalSettlementFile}: $.instalments.dueDates[0]: The month 13 is not a month from 1 to 12."]);
    }

    [Fact]
    public void Names_the_file_that_a_cash_flow_reads_when_it_is_missing()
    {
        var catalog = Catalog(
            (PayrollFile, Payroll()),
            (QuebecPayrollFile, QuebecPayroll()),
            (IncomeTaxFile, IncomeTax()),
            (OntarioIncomeTaxFile, OntarioIncomeTax()),
            (QuebecIncomeTaxFile, QuebecIncomeTax()),
            (FederalSettlementFile, FederalSettlement()),
            (QuebecSettlementFile, QuebecSettlement()),
            (OntarioWithholdingFile, OntarioWithholding()),
            (QuebecWithholdingFile, QuebecWithholding()));

        Should.Throw<ReferenceDataException>(() => TaxationReference.From(catalog)).Errors.ShouldBe(
        [
            $"{OntarioWithholdingFile}: the cash flow of the commuter of Gatineau read {FederalWithholdingFile}, which is missing.",
            $"{QuebecWithholdingFile}: the cash flow of the reverse case read {FederalWithholdingFile}, which is missing.",
        ]);
    }

    [Fact]
    public void A_translation_adds_the_cited_values_it_reads_and_refuses_a_file_of_another_subject()
    {
        var catalog = ReferenceCatalog.LoadEmbedded();
        Document Of(Jurisdiction jurisdiction, string subject) => new(catalog.Document(2026, jurisdiction, subject));
        var read = new List<ReferenceValue>();

        WithholdingReference.OntarioCommuter(
            Of(Jurisdiction.Federal, WithholdingReference.Subject).Value,
            Of(Jurisdiction.Quebec, WithholdingReference.Subject).Value,
            Of(Jurisdiction.Federal, IncomeTaxReference.Subject).Value,
            Of(Jurisdiction.Quebec, IncomeTaxReference.Subject).Value,
            Of(Jurisdiction.Quebec, PayrollReference.Subject).Value,
            Of(Jurisdiction.Federal, PayrollReference.Subject).Value,
            Of(Jurisdiction.Federal, PayrollReference.SettlementSubject).Value,
            read);

        read.ShouldContain(new ReferenceValue(WithholdingReference.TaxConstant(3), catalog.Value(2026, Jurisdiction.Quebec, WithholdingReference.Subject, WithholdingReference.TaxConstant(3))));
        read.Select(value => value.Path).ShouldContain(WithholdingReference.OtherResidentInstalmentThreshold);
        Should.Throw<ArgumentException>(() => WithholdingReference.OntarioCommuter(
            Of(Jurisdiction.Federal, IncomeTaxReference.Subject).Value,
            Of(Jurisdiction.Quebec, WithholdingReference.Subject).Value,
            Of(Jurisdiction.Federal, IncomeTaxReference.Subject).Value,
            Of(Jurisdiction.Quebec, IncomeTaxReference.Subject).Value,
            Of(Jurisdiction.Quebec, PayrollReference.Subject).Value,
            Of(Jurisdiction.Federal, PayrollReference.Subject).Value,
            Of(Jurisdiction.Federal, PayrollReference.SettlementSubject).Value)).Message.ShouldContain("withholding");
    }

    private sealed record Document(ReferenceDocument Value);
}
