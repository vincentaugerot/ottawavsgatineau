using System.Globalization;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Tests.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The translation of data/<year>/federal/payroll.json into the parameters of the domain, on files written by the tests in the format
// of data/README.md, then on the real file.
public sealed class PayrollReferenceTests
{
    private const string File = "data/2026/federal/payroll.json";

    private static readonly Dictionary<string, decimal> Valid = new(StringComparer.Ordinal)
    {
        ["cpp.maximumPensionableEarnings"] = 74600m,
        ["cpp.basicExemption"] = 3500m,
        ["cpp.baseRate"] = 0.0495m,
        ["cpp.firstEnhancementRate"] = 0.01m,
        ["cpp.additionalMaximumPensionableEarnings"] = 85000m,
        ["cpp.secondEnhancementRate"] = 0.04m,
        ["ei.maximumInsurableEarnings"] = 68900m,
        ["ei.employeeRate"] = 0.0163m,
    };

    [Fact]
    public void Translates_every_value_of_the_cpp_and_of_ei_outside_quebec()
    {
        var parameters = PayrollReference.Federal(Document(Payroll()));

        parameters.ShouldBe(new FederalPayrollParameters(
            2026,
            new CppParameters(new Money(74600m), new Money(3500m), new Rate(0.0495m), new Rate(0.01m), new Money(85000m), new Rate(0.04m)),
            new EiParameters(new Money(68900m), new Rate(0.0163m))));
    }

    [Theory]
    [InlineData("cpp.maximumPensionableEarnings")]
    [InlineData("cpp.basicExemption")]
    [InlineData("cpp.baseRate")]
    [InlineData("cpp.firstEnhancementRate")]
    [InlineData("cpp.additionalMaximumPensionableEarnings")]
    [InlineData("cpp.secondEnhancementRate")]
    [InlineData("ei.maximumInsurableEarnings")]
    [InlineData("ei.employeeRate")]
    public void Fails_on_a_missing_value_naming_its_file_and_its_path(string name)
    {
        var exception = Should.Throw<ReferenceDataException>(() => PayrollReference.Federal(Document(Payroll(without: name))));

        exception.Errors.ShouldBe([$"{File}: $.{name}: value missing."]);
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
        parameters.Ei.EmployeeRate.ShouldBe(new Rate(0.0163m));
    }

    [Fact]
    public void Gives_the_parameters_of_each_year_that_has_the_file_and_names_the_file_of_a_year_without_it()
    {
        var reference = TaxationReference.From(ReferenceCatalog.Load(ReferenceFiles.Files(Payroll(), path: File)));

        reference.FederalPayrollYears.ShouldBe([2026]);
        reference.FederalPayroll(2026).ShouldBe(PayrollReference.Federal(Document(Payroll())));
        Should.Throw<KeyNotFoundException>(() => reference.FederalPayroll(2027)).Message.ShouldContain("data/2027/federal/payroll.json");
    }

    [Fact]
    public void Gives_no_payroll_parameters_for_a_catalog_without_the_file()
    {
        TaxationReference.From(ReferenceCatalog.Load(ReferenceFiles.Files())).FederalPayrollYears.ShouldBeEmpty();
    }

    [Fact]
    public void Fails_on_the_errors_of_every_payroll_file_of_the_catalog()
    {
        var catalog = ReferenceCatalog.Load(ReferenceFiles.Files(Payroll(without: "ei.employeeRate"), path: File));

        Should.Throw<ReferenceDataException>(() => TaxationReference.From(catalog))
            .Errors.ShouldBe([$"{File}: $.ei.employeeRate: value missing."]);
    }

    private static ReferenceDocument Document(string payroll) =>
        ReferenceCatalog.Load(ReferenceFiles.Files(payroll, path: File)).Document(2026, Jurisdiction.Federal, PayrollReference.Subject);

    // The payroll file of the tests, every value cited, one of them left out or changed.
    private static string Payroll(string? without = null, (string Name, decimal Value)? changed = null)
    {
        var values = new Dictionary<string, decimal>(Valid, StringComparer.Ordinal);
        if (without is not null)
            values.Remove(without);
        if (changed is { } change)
            values[change.Name] = change.Value;

        string Group(string group) => string.Join(", ", values
            .Where(value => value.Key.StartsWith(group + ".", StringComparison.Ordinal))
            .Select(value => $"\"{value.Key[(group.Length + 1)..]}\": {ReferenceFiles.Cited(value.Value)}"));

        return $$"""
            {
              "year": 2026,
              "jurisdiction": "federal",
              "subject": "payroll",
              "cpp": { {{Group("cpp")}} },
              "ei": { {{Group("ei")}} }
            }
            """;
    }
}
