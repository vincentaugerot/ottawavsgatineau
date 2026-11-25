using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// The settlement of the reverse case on the parameters of the tests and on withholdings given. At 85 000 $, its line 43500 is
// 15 358,87 $ and the overpayment of its T2204 230,00 $.
public sealed class OntarioCommuterCashFlowTests
{
    private static readonly OntarioCommuterTaxesAndContributions Taxes85000 = Taxes(85000m);

    [Fact]
    public void Gives_back_the_tax_withheld_and_the_overpayment_above_line_43500()
    {
        var cashFlow = CashFlow(9000m, 7000m);

        cashFlow.TaxWithheld.ShouldBe(Dollars(16000m));
        cashFlow.FederalNetTaxPayable.ShouldBe(Dollars(-871.13m));
        cashFlow.FederalInstalment.ShouldBe(Money.Zero);
        cashFlow.FederalInstalmentDueDates.ShouldBeEmpty();
        cashFlow.FederalBalance.ShouldBe(Dollars(-871.13m));
    }

    [Fact]
    public void Pays_federal_instalments_when_the_net_tax_is_above_the_threshold_of_a_resident_outside_quebec()
    {
        var cashFlow = CashFlow(6000m, 4000m);

        cashFlow.FederalNetTaxPayable.ShouldBe(Dollars(5128.87m));
        cashFlow.FederalInstalment.ShouldBe(Dollars(1282.22m));
        cashFlow.FederalInstalmentDueDates.ShouldBe(DueDates());
        cashFlow.FederalBalance.ShouldBe(Dollars(-0.01m));
    }

    [Fact]
    public void Traces_the_withholdings_then_the_t1()
    {
        CashFlow(9000m, 7000m).Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount.Amount)).ShouldBe(
        [
            ("withholding.federal-tax", "t4127-page-24", "étape 6, T = (T1 / P) + L des employés du Québec, 10 paies", 9000m),
            ("withholding.quebec-tax", "tp1015f", "partie 2.1.1, étapes 1 à 3, A = (Y ÷ P) + L, 10 paies", 7000m),
            ("settlement.federal.tax-withheld", "t1", "43700 (case 22 du T4 et case E du relevé 1)", 16000m),
            ("instalments.federal.quarterly", "cra-instalments", "« Impôt net à payer en 2026 »", 0m),
            ("settlement.federal.balance", "t1", "167 (puis 48400 ou 48500)", -871.13m),
        ]);
    }

    [Fact]
    public void Refuses_missing_values_withholdings_of_an_employer_in_Ontario_and_withholdings_of_another_income()
    {
        var withholdings = Withholdings(9000m, 7000m);

        Should.Throw<DomainException>(() => new OntarioCommuterCashFlow(null!, withholdings, Taxes85000)).Message.ShouldContain("parameters");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlow(OntarioCommuterCashFlow(), null!, Taxes85000)).Message.ShouldContain("withholdings");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlow(OntarioCommuterCashFlow(), withholdings, null!)).Message.ShouldContain("taxes");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlow(OntarioCommuterCashFlow(), new PayrollWithholdings(Province.Ontario, Dollars(85000m), 10, Dollars(1m), Dollars(1m)), Taxes85000))
            .Message.ShouldContain("employer in Quebec");
        Should.Throw<DomainException>(() => new OntarioCommuterCashFlow(OntarioCommuterCashFlow(), new PayrollWithholdings(Province.Quebec, Dollars(84000m), 10, Dollars(1m), Dollars(1m)), Taxes85000))
            .Message.ShouldContain("same employment income");
    }

    // The taxes and contributions of the reverse case on the parameters of the tests.
    internal static OntarioCommuterTaxesAndContributions Taxes(decimal income)
    {
        var contributions = OntarioCommuterPayroll().ContributionsOn(Dollars(income));
        var federal = FederalIncomeTax().TaxOn(Dollars(income), contributions.FederalAmounts);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, OntarioIncomeTax().TaxOn(federal));
    }

    private static PayrollWithholdings Withholdings(decimal federal, decimal quebec) =>
        new(Province.Quebec, Dollars(85000m), 10, Dollars(federal), Dollars(quebec));

    private static OntarioCommuterCashFlow CashFlow(decimal federal, decimal quebec) =>
        new(OntarioCommuterCashFlow(), Withholdings(federal, quebec), Taxes85000);
}
