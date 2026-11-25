using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Childcare;

// The translation of the three childcare files (task 2.14): on the real data of data/2026/ as the web project embeds them, every value
// read once, the values of each side apart; on the files of the tests, the errors of every file at once, each with its file and path.
public sealed class ChildcareReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly ChildcareReference Reference = ChildcareReference.From(Catalog);

    [Fact]
    public void Translates_the_three_files_of_2026_into_the_parameters_of_the_domain()
    {
        Reference.Years.ShouldBe([2026]);
        var parameters = Reference.Parameters(2026);

        parameters.Year.ShouldBe(2026);
        parameters.Deduction.ShouldBe(new ChildcareExpenseDeduction(new Money(Value(Jurisdiction.Federal, ChildcareReference.DeductionAnnualLimitUnder7)), 2, 3));
        parameters.OntarioFee.DailyMaximum.Amount.ShouldBe(Value(Jurisdiction.Ontario, ChildcareReference.OntarioFeeDailyMaximum));
        parameters.OntarioCredit.Rates.Tiers.Count.ShouldBe(Catalog.Document(2026, Jurisdiction.Ontario, ChildcareReference.Subject).Count(ChildcareReference.CreditRates));
        parameters.OntarioCredit.Rates.Tiers[1].ReductionPerStep!.Fraction.ShouldBe(Value(Jurisdiction.Ontario, ChildcareReference.CreditReductionPerStep(1)));
        parameters.OntarioCredit.Rates.Tiers[^1].UpTo.ShouldBeNull();
        parameters.QuebecContribution.DailyRate.Amount.ShouldBe(Value(Jurisdiction.Quebec, ChildcareReference.QuebecContributionDailyRate));
        parameters.QuebecContribution.MaximumDaysPerYear.ShouldBe((int)Value(Jurisdiction.Quebec, ChildcareReference.QuebecContributionMaximumDaysPerYear));
        parameters.QuebecCredit.ExpenseLimitUnder7.Amount.ShouldBe(Value(Jurisdiction.Quebec, ChildcareReference.QuebecCreditExpenseLimitUnder7));
        parameters.QuebecCredit.Rates.Tiers[0].ReductionPerStep.ShouldBeNull();
    }

    [Fact]
    public void Keeps_the_cited_values_of_each_file_the_deduction_on_both_sides()
    {
        Reference.FederalValues(2026).ShouldBe(Values(Jurisdiction.Federal));
        Reference.OttawaValues(2026).ShouldBe([.. Values(Jurisdiction.Federal), .. Values(Jurisdiction.Ontario)]);
        Reference.GatineauValues(2026).ShouldBe([.. Values(Jurisdiction.Federal), .. Values(Jurisdiction.Quebec)]);
    }

    [Fact]
    public void Has_no_parameters_for_a_year_without_its_three_files()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.Parameters(2025)).Message.ShouldContain("data/2025/federal/childcare.json");
        Should.Throw<KeyNotFoundException>(() => Reference.OttawaValues(2025)).Message.ShouldContain("childcare");

        ChildcareReference.From(TaxationFiles.Catalog(
            (ChildcareFiles.FederalFile, ChildcareFiles.Federal()), (ChildcareFiles.OntarioFile, ChildcareFiles.Ontario()))).Years.ShouldBeEmpty();
        ChildcareReference.From(ChildcareFiles.AllFiles()).Years.ShouldBe([2026]);
    }

    [Theory]
    [InlineData(ChildcareFiles.FederalFile, "childcareExpenseDeduction.annualLimitUnder7")]
    [InlineData(ChildcareFiles.FederalFile, "childcareExpenseDeduction.earnedIncomeLimit.denominator")]
    [InlineData(ChildcareFiles.OntarioFile, "cwelccBaseFee.dailyMaximum")]
    [InlineData(ChildcareFiles.OntarioFile, "childcareTaxCredit.rates[0].rate")]
    [InlineData(ChildcareFiles.QuebecFile, "reducedContribution.dailyRate")]
    [InlineData(ChildcareFiles.QuebecFile, "childcareTaxCredit.expenseLimitUnder7")]
    public void Names_the_file_and_the_path_of_a_missing_value(string file, string path)
    {
        var exception = Should.Throw<ReferenceDataException>(() => ChildcareReference.From(ChildcareFiles.AllFiles((file, Without(file, path)))));

        exception.Errors.ShouldContain($"{file}: $.{path}: value missing.");
    }

    [Fact]
    public void Reports_the_errors_of_every_file_at_once_a_rule_at_the_path_of_its_group()
    {
        var exception = Should.Throw<ReferenceDataException>(() => ChildcareReference.From(ChildcareFiles.AllFiles(
            (ChildcareFiles.FederalFile, ChildcareFiles.Federal(changed: ("childcareExpenseDeduction.earnedIncomeLimit.numerator", 4m))),
            (ChildcareFiles.OntarioFile, ChildcareFiles.Ontario(changed: ("childcareTaxCredit.rates[1].upTo", 10000m))),
            (ChildcareFiles.QuebecFile, ChildcareFiles.Quebec(changed: ("reducedContribution.maximumDaysPerYear", 260.5m))))));

        exception.Errors.Count.ShouldBe(3);
        exception.Errors.ShouldContain(error => error.StartsWith($"{ChildcareFiles.FederalFile}: {ChildcareReference.Deduction}: ", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{ChildcareFiles.OntarioFile}: {ChildcareReference.Credit}: ", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{ChildcareFiles.QuebecFile}: {ChildcareReference.QuebecContribution}: ", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_a_file_of_another_subject_or_year()
    {
        var federal = Catalog.Document(2026, Jurisdiction.Federal, ChildcareReference.Subject);
        var ontario = Catalog.Document(2026, Jurisdiction.Ontario, ChildcareReference.Subject);
        var quebec = Catalog.Document(2026, Jurisdiction.Quebec, ChildcareReference.Subject);

        Should.Throw<ArgumentException>(() => ChildcareReference.Parameters(ontario, ontario, quebec)).Message.ShouldContain("federal childcare file");
        Should.Throw<ArgumentException>(() => ChildcareReference.Parameters(federal, ontario, Catalog.Document(2026, Jurisdiction.Quebec, "income-tax")))
            .Message.ShouldContain("quebec childcare file");
    }

    private static decimal Value(Jurisdiction jurisdiction, string path) => Catalog.Value(2026, jurisdiction, ChildcareReference.Subject, path).Value;

    private static CitedValue[] Values(Jurisdiction jurisdiction) =>
        [.. Catalog.Document(2026, jurisdiction, ChildcareReference.Subject).Values.Select(value => value.Value)];

    private static string Without(string file, string path) => file switch
    {
        ChildcareFiles.FederalFile => ChildcareFiles.Federal(without: path),
        ChildcareFiles.OntarioFile => ChildcareFiles.Ontario(without: path),
        _ => ChildcareFiles.Quebec(without: path),
    };
}
