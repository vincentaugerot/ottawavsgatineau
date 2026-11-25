using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioCommuterCashFlowParametersTests
{
    [Fact]
    public void Holds_the_withholdings_of_its_employer_in_Quebec_and_the_federal_instalments()
    {
        var parameters = OntarioCommuterCashFlow();

        parameters.Year.ShouldBe(2026);
        parameters.Withholding.ShouldBe(QuebecEmployerWithholding());
        parameters.FederalInstalments.ShouldBe(Instalments(3000m));
        parameters.ShouldBe(OntarioCommuterCashFlow());
    }

    [Fact]
    public void Refuses_a_year_out_of_range_missing_parameters_and_parameters_of_another_year()
    {
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlowParameters(1999, QuebecEmployerWithholding(), Instalments(3000m))).Message.ShouldContain("1999");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlowParameters(2026, null!, Instalments(3000m))).Message.ShouldContain("withholdings");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlowParameters(2026, QuebecEmployerWithholding(), null!)).Message.ShouldContain("federal instalments");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlowParameters(2027, QuebecEmployerWithholding(), Instalments(3000m))).Message.ShouldContain("withholdings");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlowParameters(2026, QuebecEmployerWithholding(), new InstalmentSchedule(Dollars(3000m), [new DateOnly(2027, 3, 15)])))
            .Message.ShouldContain("not due in the year 2026");
    }

    [Fact]
    public void Computes_the_cash_flow_of_the_taxes_with_the_withholdings_of_its_employer_in_Quebec()
    {
        var taxes = OntarioCommuterCashFlowTests.Taxes(85000m);

        var cashFlow = OntarioCommuterCashFlow().CashFlowOf(taxes, 10);

        cashFlow.ShouldBe(new OntarioCommuterCashFlow(OntarioCommuterCashFlow(), PayWithholding.ByQuebecEmployer(QuebecEmployerWithholding(), Dollars(85000m), 10), taxes));
        Should.Throw<DomainException>(() => OntarioCommuterCashFlow().CashFlowOf(null!, 10)).Message.ShouldContain("taxes");
    }
}
