using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecPayrollContributionsTests
{
    private static QuebecPayrollContributions Sample() =>
        new(Qpp().ContributionsOn(Dollars(75000m)), QuebecEi().PremiumOn(Dollars(75000m)), Qpip().PremiumOn(Dollars(75000m)));

    [Fact]
    public void Holds_the_contributions_to_the_qpp_and_the_premiums_of_ei_and_of_the_qpip()
    {
        var contributions = Sample();

        contributions.Qpp.ShouldBe(Qpp().ContributionsOn(Dollars(75000m)));
        contributions.Ei.ShouldBe(QuebecEi().PremiumOn(Dollars(75000m)));
        contributions.Qpip.ShouldBe(Qpip().PremiumOn(Dollars(75000m)));
        contributions.ShouldBe(Sample());
    }

    [Fact]
    public void Totals_what_the_employer_withholds()
    {
        // 3 524,50 + 665 + 200 for the QPP, 845 for EI, 375 for the QPIP.
        Sample().Total.ShouldBe(Dollars(5609.50m));
    }

    [Fact]
    public void Traces_the_qpp_then_ei_then_the_qpip()
    {
        Sample().Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            "qpp.contributory-earnings",
            "qpp.second-contributory-earnings",
            "qpp.base",
            "qpp.first-enhancement",
            "qpp.second-enhancement",
            "ei.insurable-earnings",
            "ei.premium",
            "qpip.insurable-earnings",
            "qpip.premium",
        ]);
    }

    [Fact]
    public void Refuses_missing_contributions()
    {
        Should.Throw<DomainException>(() => new QuebecPayrollContributions(null!, QuebecEi().PremiumOn(Dollars(1m)), Qpip().PremiumOn(Dollars(1m))))
            .Message.ShouldContain("QPP");
        Should.Throw<DomainException>(() => new QuebecPayrollContributions(Qpp().ContributionsOn(Dollars(1m)), null!, Qpip().PremiumOn(Dollars(1m))))
            .Message.ShouldContain("EI");
        Should.Throw<DomainException>(() => new QuebecPayrollContributions(Qpp().ContributionsOn(Dollars(1m)), QuebecEi().PremiumOn(Dollars(1m)), null!))
            .Message.ShouldContain("QPIP");
    }
}
