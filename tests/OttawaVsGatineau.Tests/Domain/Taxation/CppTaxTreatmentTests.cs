using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class CppTaxTreatmentTests
{
    [Fact]
    public void Holds_its_rates_and_equals_another_with_the_same()
    {
        var treatment = CppTaxTreatment();

        treatment.CreditRate.ShouldBe(new Rate(0.05m));
        treatment.DeductionRate.ShouldBe(new Rate(0.01m));
        treatment.SecondEnhancementDeductedShare.ShouldBe(new Rate(1m));
        treatment.ShouldBe(CppTaxTreatment());
        treatment.ShouldNotBe(new CppTaxTreatment(new Rate(0.05m), new Rate(0.01m), new Rate(0.5m)));
    }

    [Fact]
    public void Refuses_a_missing_rate()
    {
        Should.Throw<DomainException>(() => new CppTaxTreatment(null!, new Rate(0.01m), new Rate(1m))).Message.ShouldContain("credit rate");
        Should.Throw<DomainException>(() => new CppTaxTreatment(new Rate(0.05m), null!, new Rate(1m))).Message.ShouldContain("deduction rate");
        Should.Throw<DomainException>(() => new CppTaxTreatment(new Rate(0.05m), new Rate(0.01m), null!)).Message.ShouldContain("second enhancement");
    }

    [Theory]
    [InlineData(30000, 1325, 265)]
    [InlineData(75000, 3325, 865)]
    [InlineData(250000, 3325, 1065)]
    [InlineData(0, 0, 0)]
    public void Gives_the_base_amount_of_the_credit_and_the_deduction_of_the_enhancements(decimal earnings, decimal baseAmount, decimal deduction)
    {
        // Contributory earnings of 26 500 $, 66 500 $ and 66 500 $; second enhancements of 0 $, 200 $ and 400 $.
        var contributions = Cpp().ContributionsOn(Dollars(earnings));

        CppTaxTreatment().BaseAmountOf(contributions).ShouldBe(Dollars(baseAmount));
        CppTaxTreatment().EnhancedDeductionOf(contributions).ShouldBe(Dollars(deduction));
    }

    [Theory]
    [InlineData(30000, 1404.50, 265)]
    [InlineData(75000, 3524.50, 865)]
    [InlineData(250000, 3524.50, 1065)]
    public void Treats_the_contributions_to_the_qpp_the_same_way_for_the_federal_income_tax(decimal earnings, decimal baseAmount, decimal deduction)
    {
        // Contributory earnings of 26 500 $, 66 500 $ and 66 500 $ at 0.053; second enhancements of 0 $, 200 $ and 400 $.
        var contributions = Qpp().ContributionsOn(Dollars(earnings));

        QppFederalTaxTreatment().BaseAmountOf(contributions).ShouldBe(Dollars(baseAmount));
        QppFederalTaxTreatment().EnhancedDeductionOf(contributions).ShouldBe(Dollars(deduction));
    }

    [Fact]
    public void Deducts_only_its_share_of_the_second_enhancement_rounded_to_the_cent()
    {
        var treatment = new CppTaxTreatment(new Rate(0.05m), new Rate(0.01m), new Rate(0.333m));

        // 66 500 $ at 0.01 = 665 $, plus 200 $ at 0.333 = 66,60 $.
        treatment.EnhancedDeductionOf(Cpp().ContributionsOn(Dollars(75000m))).ShouldBe(Dollars(731.60m));
    }

    [Fact]
    public void Rounds_the_base_amount_to_the_cent_its_half_up()
    {
        var treatment = new CppTaxTreatment(new Rate(0.0495m), new Rate(0.0105m), new Rate(1m));

        // 10,10 $ at 0.0495 = 0,49995 $.
        treatment.BaseAmountOf(Cpp().ContributionsOn(Dollars(3510.10m))).ShouldBe(Dollars(0.50m));
    }
}
