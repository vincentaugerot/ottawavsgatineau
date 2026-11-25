using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecCommuterCashFlowParametersTests
{
    private static readonly DateOnly BalanceDueDate = new(2027, 4, 30);

    [Fact]
    public void Holds_the_withholdings_the_share_of_the_transfer_the_instalments_of_each_side_and_the_date_of_the_quebec_balance()
    {
        var parameters = QuebecCommuterCashFlow();

        parameters.Year.ShouldBe(2026);
        parameters.Withholding.ShouldBe(OntarioEmployerWithholding());
        parameters.QuebecTaxTransferShare.ShouldBe(new Rate(0.45m));
        parameters.FederalInstalments.ShouldBe(Instalments());
        parameters.QuebecInstalments.ShouldBe(Instalments());
        parameters.QuebecBalanceDueDate.ShouldBe(BalanceDueDate);
        parameters.ShouldBe(QuebecCommuterCashFlow());
    }

    [Fact]
    public void Refuses_a_year_out_of_range_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(1999, OntarioEmployerWithholding(), new Rate(0.45m), Instalments(), Instalments(), BalanceDueDate)).Message.ShouldContain("1999");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, null!, new Rate(0.45m), Instalments(), Instalments(), BalanceDueDate)).Message.ShouldContain("withholdings");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, OntarioEmployerWithholding(), null!, Instalments(), Instalments(), BalanceDueDate)).Message.ShouldContain("share");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, OntarioEmployerWithholding(), new Rate(0.45m), null!, Instalments(), BalanceDueDate)).Message.ShouldContain("federal instalments");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, OntarioEmployerWithholding(), new Rate(0.45m), Instalments(), null!, BalanceDueDate)).Message.ShouldContain("Quebec instalments");
    }

    [Fact]
    public void Refuses_withholdings_or_instalments_of_another_year_and_a_balance_due_in_the_year()
    {
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2027, OntarioEmployerWithholding(), new Rate(0.45m), Instalments(), Instalments(), new DateOnly(2028, 4, 30)))
            .Message.ShouldContain("withholdings");
        var nextYear = new InstalmentSchedule(Dollars(1800m), [new DateOnly(2027, 3, 15)]);
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, OntarioEmployerWithholding(), new Rate(0.45m), nextYear, Instalments(), BalanceDueDate))
            .Message.ShouldContain("not due in the year 2026");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, OntarioEmployerWithholding(), new Rate(0.45m), Instalments(), nextYear, BalanceDueDate))
            .Message.ShouldContain("not due in the year 2026");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlowParameters(2026, OntarioEmployerWithholding(), new Rate(0.45m), Instalments(), Instalments(), new DateOnly(2026, 12, 31)))
            .Message.ShouldContain("not after the year");
    }

    [Fact]
    public void Computes_the_cash_flow_of_the_taxes_with_the_withholdings_of_its_employer_in_Ontario()
    {
        var taxes = QuebecCommuterCashFlowTests.Taxes(85000m);

        var cashFlow = QuebecCommuterCashFlow().CashFlowOf(taxes, 10);

        cashFlow.ShouldBe(new QuebecCommuterCashFlow(QuebecCommuterCashFlow(), PayWithholding.ByOntarioEmployer(OntarioEmployerWithholding(), Dollars(85000m), 10), taxes));
        Should.Throw<DomainException>(() => QuebecCommuterCashFlow().CashFlowOf(null!, 10)).Message.ShouldContain("taxes");
    }
}
