using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class CppParametersTests
{
    [Fact]
    public void Holds_its_maximums_its_exemption_and_its_rates()
    {
        var cpp = Cpp();

        cpp.MaximumPensionableEarnings.ShouldBe(Dollars(70000m));
        cpp.BasicExemption.ShouldBe(Dollars(3500m));
        cpp.BaseRate.ShouldBe(new Rate(0.05m));
        cpp.FirstEnhancementRate.ShouldBe(new Rate(0.01m));
        cpp.AdditionalMaximumPensionableEarnings.ShouldBe(Dollars(80000m));
        cpp.SecondEnhancementRate.ShouldBe(new Rate(0.04m));
        cpp.ShouldBe(Cpp());
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new CppParameters(null!, Dollars(3500m), new Rate(0.05m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m)));
        Should.Throw<DomainException>(() => new CppParameters(Dollars(70000m), Dollars(3500m), null!, new Rate(0.01m), Dollars(80000m), new Rate(0.04m)));
    }

    [Fact]
    public void Refuses_a_negative_basic_exemption()
    {
        Should.Throw<DomainException>(() => new CppParameters(Dollars(70000m), Dollars(-1m), new Rate(0.05m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m)))
            .Message.ShouldContain("negative");
    }

    [Theory]
    [InlineData(3500)]
    [InlineData(2000)]
    public void Refuses_a_maximum_that_is_not_above_the_basic_exemption(decimal maximum)
    {
        Should.Throw<DomainException>(() => new CppParameters(Dollars(maximum), Dollars(3500m), new Rate(0.05m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m)))
            .Message.ShouldContain("not above its basic exemption");
    }

    [Fact]
    public void Refuses_an_additional_maximum_below_the_maximum()
    {
        Should.Throw<DomainException>(() => new CppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.05m), new Rate(0.01m), Dollars(69999.99m), new Rate(0.04m)))
            .Message.ShouldContain("below its maximum");
    }

    [Theory]
    [InlineData(30000, 26500, 0, 1325, 265, 0)]
    [InlineData(70000, 66500, 0, 3325, 665, 0)]
    [InlineData(75000, 66500, 5000, 3325, 665, 200)]
    [InlineData(80000, 66500, 10000, 3325, 665, 400)]
    [InlineData(250000, 66500, 10000, 3325, 665, 400)]
    [InlineData(3500, 0, 0, 0, 0, 0)]
    [InlineData(1000, 0, 0, 0, 0, 0)]
    [InlineData(0, 0, 0, 0, 0, 0)]
    public void Computes_the_contributions_of_a_whole_year_on_part_3_of_schedule_8(
        decimal earnings, decimal contributory, decimal secondContributory, decimal @base, decimal first, decimal second)
    {
        var contributions = Cpp().ContributionsOn(Dollars(earnings));

        contributions.ShouldBe(new CppContributions(
            Dollars(contributory), Dollars(secondContributory), Dollars(@base), Dollars(first), Dollars(second)));
    }

    [Fact]
    public void Rounds_each_contribution_to_the_cent_its_half_up()
    {
        var cpp = new CppParameters(Dollars(70000m), Dollars(3500m), new Rate(0.0495m), new Rate(0.01m), Dollars(80000m), new Rate(0.04m));

        var contributions = cpp.ContributionsOn(Dollars(3510.10m));

        contributions.ContributoryEarnings.ShouldBe(Dollars(10.10m));
        contributions.Base.ShouldBe(Dollars(0.50m));
        contributions.FirstEnhancement.ShouldBe(Dollars(0.10m));
    }

    [Fact]
    public void Refuses_missing_or_negative_earnings()
    {
        Should.Throw<DomainException>(() => Cpp().ContributionsOn(null!));
        Should.Throw<DomainException>(() => Cpp().ContributionsOn(Dollars(-1m))).Message.ShouldContain("negative");
    }
}
