using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecEmployerWithholdingParametersTests
{
    [Fact]
    public void Holds_the_payroll_and_the_income_tax_parameters_that_an_employer_in_Quebec_reads()
    {
        var parameters = QuebecEmployerWithholding();

        parameters.Year.ShouldBe(2026);
        parameters.Qpp.ShouldBe(Qpp());
        parameters.Ei.ShouldBe(QuebecEi());
        parameters.Qpip.ShouldBe(Qpip());
        parameters.FederalIncomeTax.ShouldBe(FederalIncomeTax());
        parameters.FederalBrackets.ShouldBe(BracketsWithConstants());
        parameters.QuebecIncomeTax.ShouldBe(QuebecIncomeTax());
        parameters.QuebecBrackets.ShouldBe(QuebecBracketsWithConstants());
        parameters.ShouldBe(QuebecEmployerWithholding());
    }

    [Fact]
    public void Refuses_a_year_out_of_range_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2100, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants())).Message.ShouldContain("2100");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, null!, QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants())).Message.ShouldContain("QPP");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), null!, Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants())).Message.ShouldContain("EI");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), null!, FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants())).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), Qpip(), null!, BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants())).Message.ShouldContain("federal income tax");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), null!, QuebecIncomeTax(), QuebecBracketsWithConstants())).Message.ShouldContain("federal brackets");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), null!, QuebecBracketsWithConstants())).Message.ShouldContain("Quebec income tax");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), null!)).Message.ShouldContain("Quebec brackets");
    }

    [Fact]
    public void Refuses_income_tax_parameters_of_another_year()
    {
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2027, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants()))
            .Message.ShouldContain("not all of the year 2027");
    }

    [Fact]
    public void Refuses_brackets_of_the_withholdings_other_than_those_of_the_income_tax()
    {
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), QuebecBracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants()))
            .Message.ShouldContain("federal brackets of the withholdings are not those");
        Should.Throw<DomainException>(() => new QuebecEmployerWithholdingParameters(2026, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), BracketsWithConstants()))
            .Message.ShouldContain("Quebec brackets of the withholdings are not those");
    }
}
