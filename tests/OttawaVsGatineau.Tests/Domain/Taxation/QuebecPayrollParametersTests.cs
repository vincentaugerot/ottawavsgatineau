using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecPayrollParametersTests
{
    [Fact]
    public void Holds_its_year_and_the_parameters_of_the_qpp_of_the_qpip_and_of_ei_in_quebec()
    {
        var parameters = QuebecPayroll();

        parameters.Year.ShouldBe(2026);
        parameters.Qpp.ShouldBe(Qpp());
        parameters.Qpip.ShouldBe(Qpip());
        parameters.Ei.ShouldBe(QuebecEi());
        parameters.ShouldBe(QuebecPayroll());
        parameters.ShouldNotBe(new QuebecPayrollParameters(2027, Qpp(), Qpip(), QuebecEi()));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => new QuebecPayrollParameters(year, Qpp(), Qpip(), QuebecEi())).Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => new QuebecPayrollParameters(2026, null!, Qpip(), QuebecEi())).Message.ShouldContain("QPP");
        Should.Throw<DomainException>(() => new QuebecPayrollParameters(2026, Qpp(), null!, QuebecEi())).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => new QuebecPayrollParameters(2026, Qpp(), Qpip(), null!)).Message.ShouldContain("EI");
    }

    [Fact]
    public void Computes_the_contributions_to_the_qpp_and_the_premiums_of_ei_and_of_the_qpip_on_the_whole_employment_income()
    {
        var contributions = QuebecPayroll().ContributionsOn(Dollars(75000m));

        contributions.Qpp.ShouldBe(Qpp().ContributionsOn(Dollars(75000m)));
        contributions.Ei.ShouldBe(QuebecEi().PremiumOn(Dollars(75000m)));
        contributions.Qpip.ShouldBe(Qpip().PremiumOn(Dollars(75000m)));
    }
}
