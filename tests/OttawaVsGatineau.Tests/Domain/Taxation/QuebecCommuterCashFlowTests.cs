using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// The settlement of the commuter of Gatineau on the parameters of the tests and on withholdings given, each one reaching another
// branch of the transfer. At 85 000 $, its federal tax after the abatement is 8 225,87 $, its Quebec tax of line 432 11 387,00 $ and of
// line 450 11 617,00 $ (with the QPIP of line 439), without net overpayment of EI.
public sealed class QuebecCommuterCashFlowTests
{
    private static readonly QuebecCommuterTaxesAndContributions Taxes85000 = Taxes(85000m);

    [Fact]
    public void Transfers_its_share_of_the_tax_withheld_when_it_is_the_least_and_pays_the_quebec_instalments_it_leaves()
    {
        var cashFlow = CashFlow(10000m, 5000m);

        cashFlow.TaxWithheld.ShouldBe(Dollars(15000m));
        cashFlow.QuebecTransfer.ShouldBe(Dollars(6750m));
        cashFlow.FederalNetTaxPayable.ShouldBe(Dollars(-24.13m));
        cashFlow.FederalInstalment.ShouldBe(Money.Zero);
        cashFlow.FederalInstalmentDueDates.ShouldBeEmpty();
        cashFlow.FederalBalance.ShouldBe(Dollars(-24.13m));
        cashFlow.QuebecNetTaxPayable.ShouldBe(Dollars(4637m));
        cashFlow.QuebecInstalment.ShouldBe(Dollars(1159.25m));
        cashFlow.QuebecInstalmentDueDates.ShouldBe(DueDates());
        cashFlow.QuebecBalance.ShouldBe(Dollars(230m));
        cashFlow.QuebecBalanceDueDate.ShouldBe(new DateOnly(2027, 4, 30));
    }

    [Fact]
    public void Transfers_the_tax_withheld_above_the_federal_tax_when_it_is_the_least_so_that_the_t1_owes_nothing()
    {
        var cashFlow = CashFlow(7000m, 3000m);

        cashFlow.QuebecTransfer.ShouldBe(Dollars(1774.13m));
        cashFlow.FederalBalance.ShouldBe(Money.Zero);
        cashFlow.QuebecInstalment.ShouldBe(Dollars(2403.22m));
        cashFlow.QuebecBalance.ShouldBe(Dollars(229.99m));
    }

    [Fact]
    public void Transfers_at_most_the_quebec_tax_of_line_450_so_that_the_tp1_asks_nothing()
    {
        var cashFlow = CashFlow(30000m, 10000m);

        cashFlow.QuebecTransfer.ShouldBe(Dollars(11617m));
        cashFlow.FederalBalance.ShouldBe(Dollars(-20157.13m));
        cashFlow.QuebecNetTaxPayable.ShouldBe(Dollars(-230m));
        cashFlow.QuebecInstalment.ShouldBe(Money.Zero);
        cashFlow.QuebecInstalmentDueDates.ShouldBeEmpty();
        cashFlow.QuebecBalance.ShouldBe(Money.Zero);
        cashFlow.QuebecBalanceDueDate.ShouldBeNull();
    }

    [Fact]
    public void Without_tax_withheld_transfers_nothing_and_pays_instalments_on_both_sides()
    {
        var cashFlow = CashFlow(0m, 0m);

        cashFlow.QuebecTransfer.ShouldBe(Money.Zero);
        cashFlow.FederalInstalment.ShouldBe(Dollars(2056.47m));
        cashFlow.FederalInstalmentDueDates.ShouldBe(DueDates());
        cashFlow.FederalBalance.ShouldBe(Dollars(-0.01m));
        cashFlow.QuebecInstalment.ShouldBe(Dollars(2846.75m));
        cashFlow.QuebecBalance.ShouldBe(Dollars(230m));
    }

    [Fact]
    public void Traces_the_withholdings_then_the_federal_return_then_the_quebec_return()
    {
        var cashFlow = CashFlow(10000m, 5000m);

        cashFlow.Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount.Amount)).ShouldBe(
        [
            ("withholding.federal-tax", "t4127-page-24", "étape 6, T = [(T1 + T2) / P] + L, formule générale de T1, 10 paies", 10000m),
            ("withholding.ontario-tax", "t4127-page-24", "étape 6, T = [(T1 + T2) / P] + L, facteur T2 de l'Ontario, 10 paies", 5000m),
            ("settlement.federal.tax-withheld", "t1", "43700 (case 22 du T4)", 15000m),
            ("settlement.federal.quebec-transfer", "t1", "43800", 6750m),
            ("instalments.federal.quarterly", "cra-instalments", "« Impôt net à payer en 2026 »", 0m),
            ("settlement.federal.balance", "t1", "172 (puis 48400 ou 48500)", -24.13m),
            ("settlement.quebec.transfer", "tp1", "454", 6750m),
            ("instalments.quebec.quarterly", "tp1026", "partie 3.1, ligne 52", 1159.25m),
            ("settlement.quebec.balance", "tp1", "470 (puis 474 ou 475)", 230m),
        ]);
    }

    [Fact]
    public void Refuses_missing_values_withholdings_of_an_employer_in_Quebec_and_withholdings_of_another_income()
    {
        var withholdings = Withholdings(10000m, 5000m);

        Should.Throw<DomainException>(() => new QuebecCommuterCashFlow(null!, withholdings, Taxes85000)).Message.ShouldContain("parameters");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlow(QuebecCommuterCashFlow(), null!, Taxes85000)).Message.ShouldContain("withholdings");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlow(QuebecCommuterCashFlow(), withholdings, null!)).Message.ShouldContain("taxes");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlow(QuebecCommuterCashFlow(), new PayrollWithholdings(Province.Quebec, Dollars(85000m), 10, Dollars(1m), Dollars(1m)), Taxes85000))
            .Message.ShouldContain("employer in Ontario");
        Should.Throw<DomainException>(() => new QuebecCommuterCashFlow(QuebecCommuterCashFlow(), new PayrollWithholdings(Province.Ontario, Dollars(84000m), 10, Dollars(1m), Dollars(1m)), Taxes85000))
            .Message.ShouldContain("same employment income");
    }

    // The taxes and contributions of the commuter of Gatineau on the parameters of the tests.
    internal static QuebecCommuterTaxesAndContributions Taxes(decimal income)
    {
        var contributions = QuebecCommuterPayroll().ContributionsOn(Dollars(income));
        return new QuebecCommuterTaxesAndContributions(
            contributions,
            FederalIncomeTax().TaxOnQuebecResident(Dollars(income), contributions.FederalAmounts),
            QuebecIncomeTax().TaxOn(Dollars(income), contributions.QuebecAmounts));
    }

    private static PayrollWithholdings Withholdings(decimal federal, decimal ontario) =>
        new(Province.Ontario, Dollars(85000m), 10, Dollars(federal), Dollars(ontario));

    private static QuebecCommuterCashFlow CashFlow(decimal federal, decimal ontario) =>
        new(QuebecCommuterCashFlow(), Withholdings(federal, ontario), Taxes85000);
}
