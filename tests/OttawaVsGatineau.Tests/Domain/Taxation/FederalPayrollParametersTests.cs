using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalPayrollParametersTests
{
    [Fact]
    public void Holds_its_year_and_the_parameters_of_the_cpp_and_of_ei()
    {
        var parameters = new FederalPayrollParameters(2026, Cpp(), Ei());

        parameters.Year.ShouldBe(2026);
        parameters.Cpp.ShouldBe(Cpp());
        parameters.Ei.ShouldBe(Ei());
        parameters.ShouldBe(new FederalPayrollParameters(2026, Cpp(), Ei()));
        parameters.ShouldNotBe(new FederalPayrollParameters(2027, Cpp(), Ei()));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => new FederalPayrollParameters(year, Cpp(), Ei())).Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => new FederalPayrollParameters(2026, null!, Ei())).Message.ShouldContain("CPP");
        Should.Throw<DomainException>(() => new FederalPayrollParameters(2026, Cpp(), null!)).Message.ShouldContain("EI");
    }

    [Fact]
    public void Computes_the_contributions_to_the_cpp_and_the_premium_of_ei_on_the_whole_employment_income()
    {
        var contributions = new FederalPayrollParameters(2026, Cpp(), Ei()).ContributionsOn(Dollars(75000m));

        contributions.Cpp.ShouldBe(Cpp().ContributionsOn(Dollars(75000m)));
        contributions.Ei.ShouldBe(Ei().PremiumOn(Dollars(75000m)));
    }
}
