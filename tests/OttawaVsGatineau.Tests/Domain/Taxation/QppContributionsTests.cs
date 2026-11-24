using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QppContributionsTests
{
    private static QppContributions Sample() =>
        new(Dollars(71100m), Dollars(10400m), Dollars(3768.30m), Dollars(711m), Dollars(416m), QppFederalTaxTreatment(), QppQuebecTaxTreatment());

    [Fact]
    public void Holds_its_earnings_and_its_contributions_and_equals_another_with_the_same()
    {
        var contributions = Sample();

        contributions.ContributoryEarnings.ShouldBe(Dollars(71100m));
        contributions.SecondContributoryEarnings.ShouldBe(Dollars(10400m));
        contributions.Base.ShouldBe(Dollars(3768.30m));
        contributions.FirstEnhancement.ShouldBe(Dollars(711m));
        contributions.SecondEnhancement.ShouldBe(Dollars(416m));
        contributions.ShouldBe(Sample());
        contributions.ShouldNotBe(new QppContributions(Dollars(71100m), Dollars(10400m), Dollars(3768.30m), Dollars(711m), Dollars(415m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
    }

    [Fact]
    public void Gives_the_federal_credit_and_the_federal_and_quebec_deductions_of_its_tax_treatments()
    {
        // Credit 71 100 $ × 0,053 = 3 768,30 $; deductions 71 100 $ × 0,01 + 416 $ = 1 127 $.
        var contributions = Sample();

        contributions.FederalTaxTreatment.ShouldBe(QppFederalTaxTreatment());
        contributions.QuebecTaxTreatment.ShouldBe(QppQuebecTaxTreatment());
        contributions.FederalBaseAmount.ShouldBe(Dollars(3768.30m));
        contributions.FederalEnhancedDeduction.ShouldBe(Dollars(1127m));
        contributions.QuebecDeduction.ShouldBe(Dollars(1127m));
    }

    [Fact]
    public void Refuses_a_missing_tax_treatment()
    {
        Should.Throw<DomainException>(() => new QppContributions(Dollars(71100m), Dollars(10400m), Dollars(3768.30m), Dollars(711m), Dollars(416m), null!, QppQuebecTaxTreatment()))
            .Message.ShouldContain("federal tax treatment");
        Should.Throw<DomainException>(() => new QppContributions(Dollars(71100m), Dollars(10400m), Dollars(3768.30m), Dollars(711m), Dollars(416m), QppFederalTaxTreatment(), null!))
            .Message.ShouldContain("Quebec tax treatment");
    }

    [Fact]
    public void Totals_the_base_contribution_and_both_enhancements()
    {
        Sample().Total.ShouldBe(Dollars(4895.30m));
    }

    [Fact]
    public void Traces_its_five_lines_on_part_2_of_schedule_8_of_quebec()
    {
        var trace = Sample().Trace;

        trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("qpp.contributory-earnings", "t1-schedule-8", "partie 2, ligne 7", Dollars(71100m)),
            ("qpp.second-contributory-earnings", "t1-schedule-8", "partie 2, ligne 4", Dollars(10400m)),
            ("qpp.base", "t1-schedule-8", "partie 2, ligne 11", Dollars(3768.30m)),
            ("qpp.first-enhancement", "t1-schedule-8", "partie 2, ligne 12", Dollars(711m)),
            ("qpp.second-enhancement", "t1-schedule-8", "partie 2, ligne 22", Dollars(416m)),
        ]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Refuses_a_missing_or_negative_amount(int index)
    {
        Money?[] amounts = [Dollars(71100m), Dollars(10400m), Dollars(3768.30m), Dollars(711m), Dollars(416m)];

        amounts[index] = null;
        Should.Throw<DomainException>(() => new QppContributions(amounts[0]!, amounts[1]!, amounts[2]!, amounts[3]!, amounts[4]!, QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
        amounts[index] = Dollars(-0.01m);
        Should.Throw<DomainException>(() => new QppContributions(amounts[0]!, amounts[1]!, amounts[2]!, amounts[3]!, amounts[4]!, QppFederalTaxTreatment(), QppQuebecTaxTreatment()))
            .Message.ShouldContain("negative");
    }
}
