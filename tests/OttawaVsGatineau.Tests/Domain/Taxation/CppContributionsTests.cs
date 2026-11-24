using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class CppContributionsTests
{
    private static CppContributions Sample() =>
        new(Dollars(71100m), Dollars(10400m), Dollars(3519.45m), Dollars(711m), Dollars(416m), Treatment);

    // The treatment of the real data of 2026: the base rate gives the credit, the first enhancement is deducted, the second too.
    private static readonly CppTaxTreatment Treatment = new(new Rate(0.0495m), new Rate(0.01m), new Rate(1m));

    [Fact]
    public void Holds_its_earnings_and_its_contributions_and_equals_another_with_the_same()
    {
        var contributions = Sample();

        contributions.ContributoryEarnings.ShouldBe(Dollars(71100m));
        contributions.SecondContributoryEarnings.ShouldBe(Dollars(10400m));
        contributions.Base.ShouldBe(Dollars(3519.45m));
        contributions.FirstEnhancement.ShouldBe(Dollars(711m));
        contributions.SecondEnhancement.ShouldBe(Dollars(416m));
        contributions.TaxTreatment.ShouldBe(Treatment);
        contributions.ShouldBe(Sample());
    }

    [Fact]
    public void Totals_the_base_contribution_and_both_enhancements()
    {
        Sample().Total.ShouldBe(Dollars(4646.45m));
    }

    [Fact]
    public void Gives_the_base_amount_of_the_credit_and_the_deduction_of_the_enhancements_by_its_tax_treatment()
    {
        var contributions = Sample();

        // 71 100 $ at 0.0495; 71 100 $ at 0.01 plus the whole 416 $ of the second enhancement.
        contributions.BaseAmount.ShouldBe(Dollars(3519.45m));
        contributions.EnhancedDeduction.ShouldBe(Dollars(1127m));
    }

    [Fact]
    public void Refuses_a_missing_tax_treatment()
    {
        Should.Throw<DomainException>(() => new CppContributions(Dollars(71100m), Dollars(10400m), Dollars(3519.45m), Dollars(711m), Dollars(416m), null!))
            .Message.ShouldContain("tax treatment");
    }

    [Fact]
    public void Traces_its_five_lines_on_part_3_of_schedule_8()
    {
        var trace = Sample().Trace;

        trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("cpp.contributory-earnings", "t1-schedule-8", "partie 3, ligne 7", Dollars(71100m)),
            ("cpp.second-contributory-earnings", "t1-schedule-8", "partie 3, ligne 4", Dollars(10400m)),
            ("cpp.base", "t1-schedule-8", "partie 3, ligne 11", Dollars(3519.45m)),
            ("cpp.first-enhancement", "t1-schedule-8", "partie 3, ligne 12", Dollars(711m)),
            ("cpp.second-enhancement", "t1-schedule-8", "partie 3, ligne 22", Dollars(416m)),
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
        Money?[] amounts = [Dollars(71100m), Dollars(10400m), Dollars(3519.45m), Dollars(711m), Dollars(416m)];

        amounts[index] = null;
        Should.Throw<DomainException>(() => new CppContributions(amounts[0]!, amounts[1]!, amounts[2]!, amounts[3]!, amounts[4]!, Treatment));
        amounts[index] = Dollars(-0.01m);
        Should.Throw<DomainException>(() => new CppContributions(amounts[0]!, amounts[1]!, amounts[2]!, amounts[3]!, amounts[4]!, Treatment))
            .Message.ShouldContain("negative");
    }
}
