using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QppParametersTests
{
    [Fact]
    public void Holds_its_maximums_its_exemption_and_its_rates()
    {
        var qpp = Qpp();

        qpp.MaximumPensionableEarnings.ShouldBe(Dollars(70000m));
        qpp.BasicExemption.ShouldBe(Dollars(3500m));
        qpp.BaseRate.ShouldBe(new Rate(0.053m));
        qpp.FirstEnhancementRate.ShouldBe(new Rate(0.01m));
        qpp.AdditionalMaximumPensionableEarnings.ShouldBe(Dollars(80000m));
        qpp.SecondEnhancementRate.ShouldBe(new Rate(0.04m));
        qpp.FederalTaxTreatment.ShouldBe(QppFederalTaxTreatment());
        qpp.QuebecTaxTreatment.ShouldBe(QppQuebecTaxTreatment());
        qpp.ShouldBe(Qpp());
        qpp.ShouldNotBe(new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(85000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new QppParameters(null!, Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), null!, new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), null!, new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), null!, Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), null!, new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), null!, QppFederalTaxTreatment(), QppQuebecTaxTreatment()))
            .Message.ShouldContain("QPP");
    }

    [Fact]
    public void Refuses_a_missing_tax_treatment()
    {
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), null!, QppQuebecTaxTreatment()))
            .Message.ShouldContain("tax treatments");
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), null!))
            .Message.ShouldContain("tax treatments");
    }

    [Theory]
    [InlineData(0.0495, 0.01)]
    [InlineData(0.053, 0.0099)]
    public void Refuses_a_federal_tax_treatment_whose_credit_and_deduction_rates_do_not_share_the_base_and_first_enhancement_rates(
        decimal creditRate, decimal deductionRate)
    {
        var treatment = new CppTaxTreatment(new Rate(creditRate), new Rate(deductionRate), new Rate(1m));

        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), treatment, QppQuebecTaxTreatment()))
            .Message.ShouldContain("do not add up");
    }

    [Fact]
    public void Refuses_a_quebec_deduction_rate_above_the_base_and_first_enhancement_rates()
    {
        var treatment = new QppQuebecTaxTreatment(new Rate(0.0631m), new Rate(1m));

        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), treatment))
            .Message.ShouldContain("would deduct more");
    }

    [Fact]
    public void Gives_its_contributions_their_federal_and_quebec_tax_treatments()
    {
        // 75 000 $: contributory 66 500 $, second enhancement 200 $. Federal credit 66 500 $ × 0,053 = 3 524,50 $; deductions
        // 665 $ + 200 $ = 865 $, federal and Quebec.
        var contributions = Qpp().ContributionsOn(Dollars(75000m));

        contributions.FederalBaseAmount.ShouldBe(Dollars(3524.50m));
        contributions.FederalEnhancedDeduction.ShouldBe(Dollars(865m));
        contributions.QuebecDeduction.ShouldBe(Dollars(865m));
    }

    [Fact]
    public void Refuses_a_negative_basic_exemption()
    {
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(-1m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()))
            .Message.ShouldContain("negative");
    }

    [Theory]
    [InlineData(3500)]
    [InlineData(2000)]
    public void Refuses_a_maximum_that_is_not_above_the_basic_exemption(decimal maximum)
    {
        Should.Throw<DomainException>(() => new QppParameters(Dollars(maximum), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()))
            .Message.ShouldContain("not above its basic exemption");
    }

    [Fact]
    public void Refuses_an_additional_maximum_below_the_maximum()
    {
        Should.Throw<DomainException>(() => new QppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.053m), new Rate(0.01m), Dollars(69999.99m), new Rate(0.04m), QppFederalTaxTreatment(), QppQuebecTaxTreatment()))
            .Message.ShouldContain("below its maximum");
    }

    [Theory]
    [InlineData(30000, 26500, 0, 1404.50, 265, 0)]
    [InlineData(70000, 66500, 0, 3524.50, 665, 0)]
    [InlineData(75000, 66500, 5000, 3524.50, 665, 200)]
    [InlineData(80000, 66500, 10000, 3524.50, 665, 400)]
    [InlineData(250000, 66500, 10000, 3524.50, 665, 400)]
    [InlineData(3500, 0, 0, 0, 0, 0)]
    [InlineData(1000, 0, 0, 0, 0, 0)]
    [InlineData(0, 0, 0, 0, 0, 0)]
    public void Computes_the_contributions_of_a_whole_year_on_part_2_of_schedule_8_of_quebec(
        decimal earnings, decimal contributory, decimal secondContributory, decimal @base, decimal first, decimal second)
    {
        var contributions = Qpp().ContributionsOn(Dollars(earnings));

        contributions.ShouldBe(new QppContributions(
            Dollars(contributory), Dollars(secondContributory), Dollars(@base), Dollars(first), Dollars(second),
            QppFederalTaxTreatment(), QppQuebecTaxTreatment()));
    }

    [Fact]
    public void Rounds_each_contribution_to_the_cent_its_half_up()
    {
        // 0,50 $ at 0.053 is 0.0265 $, and at 0.01 is 0.005 $.
        var contributions = Qpp().ContributionsOn(Dollars(3500.50m));

        contributions.ContributoryEarnings.ShouldBe(Dollars(0.50m));
        contributions.Base.ShouldBe(Dollars(0.03m));
        contributions.FirstEnhancement.ShouldBe(Dollars(0.01m));
    }

    [Fact]
    public void Refuses_missing_or_negative_earnings()
    {
        Should.Throw<DomainException>(() => Qpp().ContributionsOn(null!));
        Should.Throw<DomainException>(() => Qpp().ContributionsOn(Dollars(-1m))).Message.ShouldContain("negative");
    }
}
