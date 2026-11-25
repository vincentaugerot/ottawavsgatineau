using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioCommuterPayrollParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Year.ShouldBe(ValidYear);
        value.Qpp.ShouldBe(ValidQpp);
        value.Ei.ShouldBe(ValidEi);
        value.Qpip.ShouldBe(ValidQpip);
        value.OutsideQuebecEi.ShouldBe(ValidOutsideQuebecEi);
        value.MinimumInsurableEarnings.ShouldBe(ValidMinimumInsurableEarnings);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Computes_the_qpp_ei_and_the_qpip_withheld_in_quebec_and_what_the_t2204_compares_them_to()
    {
        // 75 000 $: EI at the rate in Quebec 845 $, QPIP 375 $; EI outside Quebec 1 040 $; 65 000 $ − 2 000 $ = 63 000 $ of line 7.
        var contributions = Valid().ContributionsOn(Dollars(75000m));

        contributions.Qpp.ShouldBe(ValidQpp.ContributionsOn(Dollars(75000m)));
        contributions.Ei.ShouldBe(new EiPremium(Dollars(65000m), Dollars(845m)));
        contributions.Qpip.ShouldBe(ValidQpip.PremiumOn(Dollars(75000m)));
        contributions.RequiredPremium.ShouldBe(Dollars(1040m));
        contributions.EarningsAboveMinimum.ShouldBe(Dollars(63000m));
        Valid().ContributionsOn(Dollars(1500m)).EarningsAboveMinimum.ShouldBe(Money.Zero);
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => Create(year, ValidQpp, ValidEi, ValidQpip, ValidOutsideQuebecEi, ValidMinimumInsurableEarnings))
            .Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_a_missing_value_a_negative_threshold_and_ei_outside_quebec_of_another_maximum()
    {
        Should.Throw<DomainException>(() => Create(ValidYear, null!, ValidEi, ValidQpip, ValidOutsideQuebecEi, ValidMinimumInsurableEarnings)).Message.ShouldContain("QPP");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidQpp, null!, ValidQpip, ValidOutsideQuebecEi, ValidMinimumInsurableEarnings)).Message.ShouldContain("in Quebec");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidQpp, ValidEi, null!, ValidOutsideQuebecEi, ValidMinimumInsurableEarnings)).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidQpp, ValidEi, ValidQpip, null!, ValidMinimumInsurableEarnings)).Message.ShouldContain("outside Quebec");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidQpp, ValidEi, ValidQpip, ValidOutsideQuebecEi, Dollars(-1m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidQpp, ValidEi, ValidQpip, new EiParameters(Dollars(64999.99m), new Rate(0.016m)), ValidMinimumInsurableEarnings))
            .Message.ShouldContain("maximum insurable earnings");
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income()
    {
        Should.Throw<DomainException>(() => Valid().ContributionsOn(null!));
        Should.Throw<DomainException>(() => Valid().ContributionsOn(Dollars(-1m))).Message.ShouldContain("negative");
    }

    // A valid OntarioCommuterPayrollParameters, built anew at each call from the valid value of each field below.
    private static OntarioCommuterPayrollParameters Valid() => Create(ValidYear, ValidQpp, ValidEi, ValidQpip, ValidOutsideQuebecEi, ValidMinimumInsurableEarnings);

    private static OntarioCommuterPayrollParameters Create(int year, QppParameters qpp, EiParameters ei, QpipParameters qpip, EiParameters outsideQuebecEi, Money minimumInsurableEarnings) =>
        new(year, qpp, ei, qpip, outsideQuebecEi, minimumInsurableEarnings);

    private static int ValidYear => 2026;
    private static QppParameters ValidQpp => Qpp();
    private static EiParameters ValidEi => QuebecEi();
    private static QpipParameters ValidQpip => Qpip();
    private static EiParameters ValidOutsideQuebecEi => Ei();
    private static Money ValidMinimumInsurableEarnings => Dollars(2000m);
}
