using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Tests.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Taxation.TaxationFiles;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The translation of data/<year>/federal/payroll.json and data/<year>/quebec/payroll.json into the parameters of the domain, on files
// written by the tests in the format of data/README.md, then on the real files.
public sealed class PayrollReferenceTests
{
    private const string File = PayrollFile;

    [Fact]
    public void Translates_every_value_of_the_cpp_with_its_tax_treatment_and_of_ei_outside_quebec()
    {
        var parameters = PayrollReference.Federal(Document(Payroll()));

        parameters.ShouldBe(new FederalPayrollParameters(
            2026,
            new CppParameters(
                new Money(74600m), new Money(3500m), new Rate(0.0495m), new Rate(0.01m), new Money(85000m), new Rate(0.04m),
                new CppTaxTreatment(new Rate(0.0495m), new Rate(0.01m), new Rate(1m))),
            new EiParameters(new Money(68900m), new Rate(0.0163m))));
    }

    // The paths that the parameters outside Quebec read: the rate in Quebec is read by those in Quebec, the Quebec tax treatment of the
    // CPP by those of the commuter of Gatineau.
    public static TheoryData<string> PayrollPaths() =>
        [.. PayrollValues.Keys.Where(path => path != "ei.quebecEmployeeRate" && !path.StartsWith("cpp.quebecTaxTreatment.", StringComparison.Ordinal))];

    [Theory]
    [MemberData(nameof(PayrollPaths))]
    public void Fails_on_a_missing_value_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => PayrollReference.Federal(Document(Payroll(without: name))));

        exception.Errors.ShouldBe([$"{File}: $.{name}: value missing."]);
    }

    [Fact]
    public void Reads_no_rate_in_quebec_for_the_parameters_outside_quebec()
    {
        PayrollReference.Federal(Document(Payroll(without: "ei.quebecEmployeeRate"))).Ei.EmployeeRate.ShouldBe(new Rate(0.0163m));
    }

    [Fact]
    public void Fails_on_a_value_that_the_domain_refuses_naming_its_path()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Federal(Document(Payroll(changed: ("cpp.baseRate", 4.95m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.cpp.baseRate: The rate 4.95 is not a fraction between 0 and 1.");
    }

    [Fact]
    public void Fails_on_an_amount_with_more_than_two_decimals()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Federal(Document(Payroll(changed: ("ei.maximumInsurableEarnings", 68900.005m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.ei.maximumInsurableEarnings: The amount 68900.005 $ has more than two decimals");
    }

    [Fact]
    public void Fails_on_a_rule_between_values_naming_their_group()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Federal(Document(Payroll(changed: ("cpp.basicExemption", 80000m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.cpp: The maximum pensionable earnings of the CPP");
    }

    [Fact]
    public void Fails_on_a_tax_treatment_that_does_not_share_the_contributions_at_the_base_rate_and_the_rate_of_the_first_enhancement()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Federal(Document(Payroll(changed: ("cpp.taxTreatment.deductionRate", 0.0595m)))));

        exception.Errors.Single().ShouldStartWith($"{File}: $.cpp: The credit rate and the deduction rate of the tax treatment of the CPP do not add up");
    }

    [Fact]
    public void Gathers_every_error_of_the_file_at_once()
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Federal(Document(Payroll(without: "cpp.baseRate", changed: ("ei.employeeRate", -0.0163m)))));

        exception.Errors.Count.ShouldBe(2);
        exception.Errors[0].ShouldBe($"{File}: $.cpp.baseRate: value missing.");
        exception.Errors[1].ShouldStartWith($"{File}: $.ei.employeeRate: The rate -0.0163");
        exception.Message.ShouldContain("2 errors");
    }

    [Fact]
    public void Refuses_a_document_that_is_not_the_federal_payroll_file()
    {
        var catalog = ReferenceCatalog.Load(ReferenceFiles.Files());

        Should.Throw<ArgumentException>(() => PayrollReference.Federal(catalog.Document(2026, Jurisdiction.Federal, "income-tax")))
            .Message.ShouldContain("not the federal payroll file");
    }

    [Fact]
    public void Translates_the_real_payroll_file_of_2026()
    {
        var parameters = PayrollReference.Federal(ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Federal, PayrollReference.Subject));

        parameters.Year.ShouldBe(2026);
        parameters.Cpp.MaximumPensionableEarnings.ShouldBe(new Money(74600m));
        parameters.Cpp.TaxTreatment.ShouldBe(new CppTaxTreatment(new Rate(0.0495m), new Rate(0.01m), new Rate(1m)));
        parameters.Ei.EmployeeRate.ShouldBe(new Rate(0.0163m));
    }

    [Fact]
    public void Gives_the_parameters_of_each_year_that_has_the_file_and_names_the_file_of_a_year_without_it()
    {
        var reference = TaxationReference.From(Catalog((File, Payroll())));

        reference.FederalPayrollYears.ShouldBe([2026]);
        reference.FederalPayroll(2026).ShouldBe(PayrollReference.Federal(Document(Payroll())));
        Should.Throw<KeyNotFoundException>(() => reference.FederalPayroll(2027)).Message.ShouldContain("data/2027/federal/payroll.json");
    }

    [Fact]
    public void Gives_no_payroll_parameters_for_a_catalog_without_the_file()
    {
        TaxationReference.From(Catalog((IncomeTaxFile, IncomeTax()))).FederalPayrollYears.ShouldBeEmpty();
    }

    [Fact]
    public void Fails_on_the_errors_of_every_payroll_file_of_the_catalog()
    {
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(Catalog((File, Payroll(without: "ei.employeeRate")))))
            .Errors.ShouldBe([$"{File}: $.ei.employeeRate: value missing."]);
    }

    [Fact]
    public void Translates_every_value_of_the_qpp_and_of_the_qpip_and_ei_at_the_rate_in_quebec()
    {
        var parameters = PayrollReference.Quebec(QuebecDocument(QuebecPayroll()), Document(Payroll()));

        parameters.ShouldBe(new QuebecPayrollParameters(
            2026,
            new QppParameters(
                new Money(74600m), new Money(3500m), new Rate(0.053m), new Rate(0.01m), new Money(85000m), new Rate(0.04m),
                new CppTaxTreatment(new Rate(0.053m), new Rate(0.01m), new Rate(1m)),
                new QppQuebecTaxTreatment(new Rate(0.01m), new Rate(1m))),
            new QpipParameters(new Money(103000m), new Rate(0.0043m), new Rate(1m)),
            new EiParameters(new Money(68900m), new Rate(0.013m))));
    }

    public static TheoryData<string> QuebecPayrollPaths() => [.. QuebecPayrollValues.Keys];

    [Theory]
    [MemberData(nameof(QuebecPayrollPaths))]
    public void Fails_on_a_missing_value_of_the_quebec_file_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Quebec(QuebecDocument(QuebecPayroll(without: name)), Document(Payroll())));

        exception.Errors.ShouldBe([$"{QuebecPayrollFile}: $.{name}: value missing."]);
    }

    [Theory]
    [InlineData("ei.maximumInsurableEarnings")]
    [InlineData("ei.quebecEmployeeRate")]
    public void Fails_on_a_missing_value_of_ei_in_the_federal_file_naming_that_file(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Quebec(QuebecDocument(QuebecPayroll()), Document(Payroll(without: name))));

        exception.Errors.ShouldBe([$"{File}: $.{name}: value missing."]);
    }

    [Fact]
    public void Reads_nothing_of_the_cpp_nor_the_rate_outside_quebec_for_the_parameters_in_quebec()
    {
        var federal = Document(Payroll(without: "ei.employeeRate"));

        PayrollReference.Quebec(QuebecDocument(QuebecPayroll()), federal).Ei.EmployeeRate.ShouldBe(new Rate(0.013m));
    }

    [Theory]
    [InlineData("qpp.baseRate", 5.3, "$.qpp.baseRate", "The rate 5.3 is not a fraction between 0 and 1.")]
    [InlineData("qpip.maximumInsurableEarnings", 103000.005, "$.qpip.maximumInsurableEarnings", "The amount 103000.005 $ has more than two decimals")]
    [InlineData("qpp.basicExemption", 80000, "$.qpp", "The maximum pensionable earnings of the QPP")]
    [InlineData("qpp.additionalMaximumPensionableEarnings", 70000, "$.qpp", "The additional maximum pensionable earnings of the QPP")]
    [InlineData("qpip.maximumInsurableEarnings", 0, "$.qpip", "The maximum insurable earnings of the QPIP")]
    [InlineData("qpp.federalTaxTreatment.creditRate", 0.0495, "$.qpp", "The credit rate and the deduction rate of the federal tax treatment of the QPP")]
    [InlineData("qpp.quebecTaxTreatment.deductionRate", 0.07, "$.qpp", "The deduction rate of the Quebec tax treatment of the QPP")]
    [InlineData("qpip.federalTaxTreatment.creditShare", 1.5, "$.qpip.federalTaxTreatment.creditShare", "The rate 1.5 is not a fraction between 0 and 1.")]
    public void Fails_on_a_value_or_a_rule_that_the_domain_refuses_naming_its_path_or_its_group(string name, double value, string path, string message)
    {
        var exception = Should.Throw<ReferenceDataException>(() =>
            PayrollReference.Quebec(QuebecDocument(QuebecPayroll(changed: (name, (decimal)value))), Document(Payroll())));

        exception.Errors.Single().ShouldStartWith($"{QuebecPayrollFile}: {path}: {message}");
    }

    [Fact]
    public void Gathers_every_error_of_both_files_at_once()
    {
        var exception = Should.Throw<ReferenceDataException>(() => PayrollReference.Quebec(
            QuebecDocument(QuebecPayroll(without: "qpp.baseRate", changed: ("qpip.employeeRate", -0.0043m))),
            Document(Payroll(without: "ei.quebecEmployeeRate"))));

        exception.Errors.Count.ShouldBe(3);
        exception.Errors[0].ShouldBe($"{QuebecPayrollFile}: $.qpp.baseRate: value missing.");
        exception.Errors[1].ShouldStartWith($"{QuebecPayrollFile}: $.qpip.employeeRate: The rate -0.0043");
        exception.Errors[2].ShouldBe($"{File}: $.ei.quebecEmployeeRate: value missing.");
    }

    [Fact]
    public void Refuses_documents_that_are_not_both_payroll_files_of_the_same_year()
    {
        var quebec = QuebecDocument(QuebecPayroll());
        var federal = Document(Payroll());
        var federal2027 = TaxationFiles.Catalog(("data/2027/federal/payroll.json", Payroll().Replace("\"year\": 2026", "\"year\": 2027", StringComparison.Ordinal)))
            .Document(2027, Jurisdiction.Federal, PayrollReference.Subject);

        Should.Throw<ArgumentException>(() => PayrollReference.Quebec(federal, federal)).Message.ShouldContain("not the Quebec payroll file");
        Should.Throw<ArgumentException>(() => PayrollReference.Quebec(quebec, quebec)).Message.ShouldContain("not the federal payroll file");
        Should.Throw<ArgumentException>(() => PayrollReference.Quebec(quebec, federal2027)).Message.ShouldContain("not of the year of");
    }

    [Fact]
    public void Translates_the_real_payroll_files_of_2026_for_an_employee_in_quebec()
    {
        var catalog = ReferenceCatalog.LoadEmbedded();

        var parameters = PayrollReference.Quebec(
            catalog.Document(2026, Jurisdiction.Quebec, PayrollReference.Subject), catalog.Document(2026, Jurisdiction.Federal, PayrollReference.Subject));

        parameters.Year.ShouldBe(2026);
        parameters.Qpp.BaseRate.ShouldBe(new Rate(0.053m));
        parameters.Qpp.FederalTaxTreatment.ShouldBe(new CppTaxTreatment(new Rate(0.053m), new Rate(0.01m), new Rate(1m)));
        parameters.Qpp.QuebecTaxTreatment.ShouldBe(new QppQuebecTaxTreatment(new Rate(0.01m), new Rate(1m)));
        parameters.Qpip.MaximumInsurableEarnings.ShouldBe(new Money(103000m));
        parameters.Qpip.FederalCreditShare.ShouldBe(new Rate(1m));
        parameters.Ei.ShouldBe(new EiParameters(new Money(68900m), new Rate(0.013m)));
    }

    [Fact]
    public void Gives_the_quebec_parameters_of_each_year_that_has_the_file_and_names_the_file_of_a_year_without_it()
    {
        var reference = TaxationReference.From(Catalog((File, Payroll()), (QuebecPayrollFile, QuebecPayroll())));

        reference.QuebecPayrollYears.ShouldBe([2026]);
        reference.QuebecPayroll(2026).ShouldBe(PayrollReference.Quebec(QuebecDocument(QuebecPayroll()), Document(Payroll())));
        Should.Throw<KeyNotFoundException>(() => reference.QuebecPayroll(2027)).Message.ShouldContain("data/2027/quebec/payroll.json");
    }

    [Fact]
    public void Gives_no_quebec_parameters_for_a_catalog_without_the_quebec_file()
    {
        TaxationReference.From(Catalog((File, Payroll()))).QuebecPayrollYears.ShouldBeEmpty();
    }

    [Fact]
    public void Fails_on_a_quebec_file_without_the_federal_file_of_its_year()
    {
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(Catalog((QuebecPayrollFile, QuebecPayroll()))))
            .Errors.ShouldBe(
            [
                $"{QuebecPayrollFile}: the payroll parameters of an employee in Quebec read $.ei.maximumInsurableEarnings and $.ei.quebecEmployeeRate of {File}, which is missing.",
            ]);
    }

    [Fact]
    public void Reports_once_an_error_of_ei_that_both_payroll_parameters_read()
    {
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(
                Catalog((File, Payroll(without: "ei.maximumInsurableEarnings")), (QuebecPayrollFile, QuebecPayroll(without: "qpip.employeeRate")))))
            .Errors.ShouldBe(
            [
                $"{File}: $.ei.maximumInsurableEarnings: value missing.",
                $"{QuebecPayrollFile}: $.qpip.employeeRate: value missing.",
            ]);
    }

    [Fact]
    public void Translates_the_payroll_of_the_commuter_of_gatineau_from_both_payroll_files_and_both_settlement_files()
    {
        var parameters = PayrollReference.QuebecCommuter(Document(Payroll()), QuebecDocument(QuebecPayroll()), FederalSettlementDocument(), QuebecSettlementDocument());

        parameters.ShouldBe(new QuebecCommuterPayrollParameters(
            2026,
            PayrollReference.Federal(Document(Payroll())).Cpp,
            new EiParameters(new Money(68900m), new Rate(0.0163m)),
            new EiParameters(new Money(68900m), new Rate(0.013m)),
            new QpipParameters(new Money(103000m), new Rate(0.0043m), new Rate(1m)),
            new QppQuebecTaxTreatment(new Rate(0.01m), new Rate(1m)),
            new Money(2000m),
            new Money(2000m)));
    }

    [Fact]
    public void Translates_the_payroll_of_the_reverse_case_from_both_payroll_files_and_the_federal_settlement_file()
    {
        var parameters = PayrollReference.OntarioCommuter(QuebecDocument(QuebecPayroll()), Document(Payroll()), FederalSettlementDocument());

        parameters.ShouldBe(new OntarioCommuterPayrollParameters(
            2026,
            PayrollReference.Quebec(QuebecDocument(QuebecPayroll()), Document(Payroll())).Qpp,
            new EiParameters(new Money(68900m), new Rate(0.013m)),
            new QpipParameters(new Money(103000m), new Rate(0.0043m), new Rate(1m)),
            new EiParameters(new Money(68900m), new Rate(0.0163m)),
            new Money(2000m)));
    }

    [Theory]
    [InlineData("cpp.quebecTaxTreatment.deductionRate", PayrollFile)]
    [InlineData("cpp.quebecTaxTreatment.secondEnhancementDeductedShare", PayrollFile)]
    [InlineData("ei.quebecEmployeeRate", PayrollFile)]
    [InlineData("eiOverpayment.minimumInsurableEarnings", FederalSettlementFile)]
    [InlineData("qpipOutsideQuebec.minimumWorkIncome", QuebecSettlementFile)]
    [InlineData("qpip.employeeRate", QuebecPayrollFile)]
    public void Fails_on_a_missing_value_of_the_payroll_of_the_commuter_naming_its_file_and_its_path(string name, string file)
    {
        var exception = Should.Throw<ReferenceDataException>(() => PayrollReference.QuebecCommuter(
            Document(file == PayrollFile ? Payroll(without: name) : Payroll()),
            QuebecDocument(file == QuebecPayrollFile ? QuebecPayroll(without: name) : QuebecPayroll()),
            FederalSettlementDocument(file == FederalSettlementFile ? name : null),
            QuebecSettlementDocument(file == QuebecSettlementFile ? name : null)));

        exception.Errors.ShouldBe([$"{file}: $.{name}: value missing."]);
    }

    [Theory]
    [InlineData("qpp.baseRate", QuebecPayrollFile)]
    [InlineData("ei.employeeRate", PayrollFile)]
    [InlineData("ei.quebecEmployeeRate", PayrollFile)]
    [InlineData("eiOverpayment.minimumInsurableEarnings", FederalSettlementFile)]
    public void Fails_on_a_missing_value_of_the_payroll_of_the_reverse_case_naming_its_file_and_its_path(string name, string file)
    {
        var exception = Should.Throw<ReferenceDataException>(() => PayrollReference.OntarioCommuter(
            QuebecDocument(file == QuebecPayrollFile ? QuebecPayroll(without: name) : QuebecPayroll()),
            Document(file == PayrollFile ? Payroll(without: name) : Payroll()),
            FederalSettlementDocument(file == FederalSettlementFile ? name : null)));

        exception.Errors.ShouldBe([$"{file}: $.{name}: value missing."]);
    }

    [Fact]
    public void Reads_nothing_of_the_qpp_for_the_commuter_nor_of_the_cpp_for_the_reverse_case()
    {
        PayrollReference.QuebecCommuter(Document(Payroll()), QuebecDocument(QuebecPayroll(without: "qpp.baseRate")), FederalSettlementDocument(), QuebecSettlementDocument())
            .Cpp.BaseRate.ShouldBe(new Rate(0.0495m));
        PayrollReference.OntarioCommuter(QuebecDocument(QuebecPayroll()), Document(Payroll(without: "cpp.baseRate")), FederalSettlementDocument())
            .Qpp.BaseRate.ShouldBe(new Rate(0.053m));
    }

    [Fact]
    public void Gathers_every_error_of_the_four_files_of_the_commuter_at_once()
    {
        var exception = Should.Throw<ReferenceDataException>(() => PayrollReference.QuebecCommuter(
            Document(Payroll(changed: ("cpp.quebecTaxTreatment.deductionRate", 1.5m))),
            QuebecDocument(QuebecPayroll(without: "qpip.maximumInsurableEarnings")),
            FederalSettlementDocument("eiOverpayment.minimumInsurableEarnings"),
            Settlement(QuebecSettlementFile, QuebecSettlement(changed: ("qpipOutsideQuebec.minimumWorkIncome", 2000.001m)), Jurisdiction.Quebec)));

        exception.Errors.Count.ShouldBe(4);
        exception.Errors[0].ShouldStartWith($"{File}: $.cpp.quebecTaxTreatment.deductionRate: The rate 1.5");
        exception.Errors[1].ShouldBe($"{QuebecPayrollFile}: $.qpip.maximumInsurableEarnings: value missing.");
        exception.Errors[2].ShouldBe($"{FederalSettlementFile}: $.eiOverpayment.minimumInsurableEarnings: value missing.");
        exception.Errors[3].ShouldStartWith($"{QuebecSettlementFile}: $.qpipOutsideQuebec.minimumWorkIncome: The amount 2000.001 $ has more than two decimals");
    }

    [Fact]
    public void Refuses_documents_of_the_commuters_that_are_not_their_files_of_the_same_year()
    {
        var federal2027 = TaxationFiles.Catalog(("data/2027/federal/payroll.json", Payroll().Replace("\"year\": 2026", "\"year\": 2027", StringComparison.Ordinal)))
            .Document(2027, Jurisdiction.Federal, PayrollReference.Subject);

        Should.Throw<ArgumentException>(() => PayrollReference.QuebecCommuter(Document(Payroll()), QuebecDocument(QuebecPayroll()), QuebecSettlementDocument(), QuebecSettlementDocument()))
            .Message.ShouldContain("not the federal settlement file");
        Should.Throw<ArgumentException>(() => PayrollReference.QuebecCommuter(federal2027, QuebecDocument(QuebecPayroll()), FederalSettlementDocument(), QuebecSettlementDocument()))
            .Message.ShouldContain("not of the year of");
        Should.Throw<ArgumentException>(() => PayrollReference.OntarioCommuter(Document(Payroll()), Document(Payroll()), FederalSettlementDocument()))
            .Message.ShouldContain("not the Quebec payroll file");
    }

    [Fact]
    public void Translates_the_payroll_of_the_commuters_of_the_real_files_of_2026_when_the_application_starts()
    {
        var reference = TaxationReference.From(ReferenceCatalog.LoadEmbedded());

        reference.QuebecCommuterPayrollYears.ShouldBe([2026]);
        reference.OntarioCommuterPayrollYears.ShouldBe([2026]);
        reference.QuebecCommuterPayroll(2026).CppQuebecTaxTreatment.ShouldBe(new QppQuebecTaxTreatment(new Rate(0.01m), new Rate(1m)));
        reference.QuebecCommuterPayroll(2026).QpipMinimumWorkIncome.ShouldBe(new Money(2000m));
        reference.OntarioCommuterPayroll(2026).MinimumInsurableEarnings.ShouldBe(new Money(2000m));
    }

    [Fact]
    public void Fails_on_a_settlement_file_without_the_payroll_files_of_its_year()
    {
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(Catalog((FederalSettlementFile, FederalSettlement()))))
            .Errors.ShouldBe(
            [
                $"{FederalSettlementFile}: the payroll parameters of the reverse case read {QuebecPayrollFile}, which is missing.",
            ]);
        Should.Throw<ReferenceDataException>(() => TaxationReference.From(Catalog((File, Payroll()), (QuebecPayrollFile, QuebecPayroll()), (QuebecSettlementFile, QuebecSettlement()))))
            .Errors.ShouldBe(
            [
                $"{QuebecSettlementFile}: the payroll parameters of the commuter of Gatineau read {FederalSettlementFile}, which is missing.",
            ]);
    }

    private static ReferenceDocument Document(string payroll) => TaxationFiles.Document(File, payroll, PayrollReference.Subject);

    private static ReferenceDocument FederalSettlementDocument(string? without = null) =>
        Settlement(FederalSettlementFile, FederalSettlement(without), Jurisdiction.Federal);

    private static ReferenceDocument QuebecSettlementDocument(string? without = null) =>
        Settlement(QuebecSettlementFile, QuebecSettlement(without), Jurisdiction.Quebec);

    private static ReferenceDocument Settlement(string file, string content, Jurisdiction jurisdiction) =>
        TaxationFiles.Document(file, content, PayrollReference.SettlementSubject, jurisdiction);

    private static ReferenceDocument QuebecDocument(string payroll) =>
        TaxationFiles.Document(QuebecPayrollFile, payroll, PayrollReference.Subject, Jurisdiction.Quebec);
}
