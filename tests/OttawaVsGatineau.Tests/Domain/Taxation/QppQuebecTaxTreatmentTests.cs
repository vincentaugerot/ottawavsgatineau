using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QppQuebecTaxTreatmentTests
{
    [Fact]
    public void Holds_its_deduction_rate_and_the_deducted_share_of_the_second_enhancement()
    {
        var treatment = QppQuebecTaxTreatment();

        treatment.DeductionRate.ShouldBe(new Rate(0.01m));
        treatment.SecondEnhancementDeductedShare.ShouldBe(new Rate(1m));
        treatment.ShouldBe(QppQuebecTaxTreatment());
        treatment.ShouldNotBe(new QppQuebecTaxTreatment(new Rate(0.01m), new Rate(0.5m)));
    }

    [Fact]
    public void Refuses_a_missing_rate()
    {
        Should.Throw<DomainException>(() => new QppQuebecTaxTreatment(null!, new Rate(1m))).Message.ShouldContain("deduction rate");
        Should.Throw<DomainException>(() => new QppQuebecTaxTreatment(new Rate(0.01m), null!)).Message.ShouldContain("second enhancement");
    }

    [Theory]
    [InlineData(0.01, 1, 865)]
    [InlineData(0.01, 0.5, 765)]
    [InlineData(0, 0, 0)]
    public void Deducts_its_rate_of_the_contributory_earnings_and_its_share_of_the_second_enhancement(decimal rate, decimal share, decimal deduction)
    {
        // 75 000 $: contributory earnings 66 500 $, second enhancement 200 $.
        var contributions = Qpp().ContributionsOn(Dollars(75000m));

        new QppQuebecTaxTreatment(new Rate(rate), new Rate(share)).DeductionOf(contributions).ShouldBe(Dollars(deduction));
    }

    [Fact]
    public void Refuses_missing_contributions()
    {
        Should.Throw<ArgumentNullException>(() => QppQuebecTaxTreatment().DeductionOf(null!));
    }
}
