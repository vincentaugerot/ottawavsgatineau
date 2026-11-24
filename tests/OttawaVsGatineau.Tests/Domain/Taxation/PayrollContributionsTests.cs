using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class PayrollContributionsTests
{
    private static PayrollContributions Sample() =>
        new(Cpp().ContributionsOn(Dollars(75000m)), Ei().PremiumOn(Dollars(75000m)));

    [Fact]
    public void Holds_the_contributions_to_the_cpp_and_the_premium_of_ei()
    {
        var contributions = Sample();

        contributions.Cpp.ShouldBe(Cpp().ContributionsOn(Dollars(75000m)));
        contributions.Ei.ShouldBe(Ei().PremiumOn(Dollars(75000m)));
        contributions.ShouldBe(Sample());
    }

    [Fact]
    public void Totals_what_the_employer_withholds()
    {
        // 3 325 + 665 + 200 for the CPP, 1 040 for EI.
        Sample().Total.ShouldBe(Dollars(5230m));
    }

    [Fact]
    public void Traces_the_cpp_then_ei()
    {
        Sample().Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            "cpp.contributory-earnings",
            "cpp.second-contributory-earnings",
            "cpp.base",
            "cpp.first-enhancement",
            "cpp.second-enhancement",
            "ei.insurable-earnings",
            "ei.premium",
        ]);
    }

    [Fact]
    public void Refuses_missing_contributions()
    {
        Should.Throw<DomainException>(() => new PayrollContributions(null!, Ei().PremiumOn(Dollars(1m)))).Message.ShouldContain("CPP");
        Should.Throw<DomainException>(() => new PayrollContributions(Cpp().ContributionsOn(Dollars(1m)), null!)).Message.ShouldContain("EI");
    }
}
