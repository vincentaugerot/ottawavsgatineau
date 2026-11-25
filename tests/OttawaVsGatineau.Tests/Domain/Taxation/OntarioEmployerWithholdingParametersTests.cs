using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioEmployerWithholdingParametersTests
{
    [Fact]
    public void Holds_the_payroll_and_the_income_tax_parameters_that_an_employer_in_Ontario_reads()
    {
        var parameters = OntarioEmployerWithholding();

        parameters.Year.ShouldBe(2026);
        parameters.Cpp.ShouldBe(Cpp());
        parameters.Ei.ShouldBe(Ei());
        parameters.FederalIncomeTax.ShouldBe(FederalIncomeTax());
        parameters.FederalBrackets.ShouldBe(BracketsWithConstants());
        parameters.OntarioIncomeTax.ShouldBe(OntarioIncomeTax());
        parameters.OntarioBrackets.ShouldBe(OntarioBracketsWithConstants());
        parameters.ShouldBe(OntarioEmployerWithholding());
    }

    [Fact]
    public void Refuses_a_year_out_of_range_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(1999, Cpp(), Ei(), FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants())).Message.ShouldContain("1999");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, null!, Ei(), FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants())).Message.ShouldContain("CPP");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), null!, FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants())).Message.ShouldContain("EI");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), Ei(), null!, BracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants())).Message.ShouldContain("federal income tax");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), Ei(), FederalIncomeTax(), null!, OntarioIncomeTax(), OntarioBracketsWithConstants())).Message.ShouldContain("federal brackets");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), Ei(), FederalIncomeTax(), BracketsWithConstants(), null!, OntarioBracketsWithConstants())).Message.ShouldContain("Ontario income tax");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), Ei(), FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), null!)).Message.ShouldContain("Ontario brackets");
    }

    [Fact]
    public void Refuses_income_tax_parameters_of_another_year()
    {
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2027, Cpp(), Ei(), FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants()))
            .Message.ShouldContain("not all of the year 2027");
    }

    [Fact]
    public void Refuses_brackets_of_the_withholdings_other_than_those_of_the_income_tax()
    {
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), Ei(), FederalIncomeTax(), OntarioBracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants()))
            .Message.ShouldContain("federal brackets of the withholdings are not those");
        Should.Throw<DomainException>(() => new OntarioEmployerWithholdingParameters(2026, Cpp(), Ei(), FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), BracketsWithConstants()))
            .Message.ShouldContain("Ontario brackets of the withholdings are not those");
    }
}
