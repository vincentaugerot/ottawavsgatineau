using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecIncomeTaxTests
{
    private static QuebecIncomeTax Sample() =>
        new(Dollars(45000m), Dollars(1000m), QppDeduction(415m), Dollars(6537.75m), Dollars(18000m), Dollars(717m), Dollars(1283m), Dollars(2892.45m));

    [Fact]
    public void Holds_its_amounts_and_computes_the_lines_that_follow_from_them()
    {
        var tax = Sample();

        tax.EmploymentIncome.ShouldBe(Dollars(45000m));
        tax.WorkerDeduction.ShouldBe(Dollars(1000m));
        tax.PensionDeduction.ShouldBe(Dollars(415m));
        tax.OutsideQuebecQpipPremium.ShouldBe(Money.Zero);
        tax.NetIncome.ShouldBe(Dollars(43585m));
        tax.TaxableIncome.ShouldBe(Dollars(43585m));
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(6537.75m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(18000m));
        tax.LivingAloneReduction.ShouldBe(Dollars(717m));
        tax.LivingAloneAmount.ShouldBe(Dollars(1283m));
        tax.CreditAmounts.ShouldBe(Dollars(19283m));
        tax.NonRefundableCredits.ShouldBe(Dollars(2892.45m));
        tax.TaxAfterCredits.ShouldBe(Dollars(3645.30m));
        tax.HealthServicesFund.ShouldBe(Money.Zero);
        tax.DrugInsurancePremium.ShouldBe(Money.Zero);
        tax.Tax.ShouldBe(Dollars(3645.30m));
        tax.ShouldBe(Sample());
    }

    [Fact]
    public void Never_gives_a_negative_tax_after_the_credits()
    {
        var tax = new QuebecIncomeTax(Dollars(10000m), Dollars(500m), QppDeduction(65m), Dollars(1415.25m), Dollars(18000m), Money.Zero, Dollars(2000m), Dollars(3000m));

        tax.TaxAfterCredits.ShouldBe(Money.Zero);
        tax.Tax.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Traces_its_fifteen_lines_on_the_tp1_and_its_schedules()
    {
        Sample().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("quebec.employment-income", "tp1", "101", Dollars(45000m)),
            ("quebec.worker-deduction", "tp1-grids", "grille 201, lignes 1 à 9 (puis TP-1, 201)", Dollars(1000m)),
            ("quebec.qpp-deduction", "tp1-schedule-u", "partie B, ligne 23 (puis TP-1, 248)", Dollars(415m)),
            ("quebec.net-income", "tp1", "275", Dollars(43585m)),
            ("quebec.taxable-income", "tp1", "299", Dollars(43585m)),
            ("quebec.tax-on-taxable-income", "tp1-grids", "grille 401, ligne 8 (puis TP-1, 401)", Dollars(6537.75m)),
            ("quebec.basic-personal-amount", "tp1", "350", Dollars(18000m)),
            ("quebec.living-alone-reduction", "tp1-schedule-b", "partie B, ligne 31", Dollars(717m)),
            ("quebec.living-alone-amount", "tp1-schedule-b", "partie B, ligne 32 (puis 34 et TP-1, 361)", Dollars(1283m)),
            ("quebec.credit-amounts", "tp1", "377", Dollars(19283m)),
            ("quebec.non-refundable-credits", "tp1", "377.1 (puis 399)", Dollars(2892.45m)),
            ("quebec.tax-after-credits", "tp1", "413 (puis 430 et 432)", Dollars(3645.30m)),
            ("quebec.health-services-fund", "tp1", "446", Money.Zero),
            ("quebec.drug-insurance-premium", "tp1", "447", Money.Zero),
            ("quebec.tax", "tp1", "450", Dollars(3645.30m)),
        ]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void Refuses_a_missing_or_negative_amount(int index)
    {
        Money?[] amounts = [Dollars(45000m), Dollars(1000m), Dollars(6537.75m), Dollars(18000m), Dollars(717m), Dollars(1283m), Dollars(2892.45m)];

        amounts[index] = null;
        Should.Throw<DomainException>(() => Build(amounts));
        amounts[index] = Dollars(-0.01m);
        Should.Throw<DomainException>(() => Build(amounts)).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_deductions_above_the_employment_income()
    {
        Should.Throw<DomainException>(() =>
                new QuebecIncomeTax(Dollars(1000m), Dollars(900m), QppDeduction(100.01m), Money.Zero, Dollars(18000m), Money.Zero, Dollars(2000m), Dollars(3000m)))
            .Message.ShouldContain("above the employment income");
    }

    [Fact]
    public void Refuses_missing_amounts_of_the_contributions()
    {
        Should.Throw<DomainException>(() => new QuebecIncomeTax(Dollars(1000m), Dollars(50m), null!, Money.Zero, Dollars(18000m), Money.Zero, Dollars(2000m), Dollars(3000m)))
            .Message.ShouldContain("payroll contributions");
    }

    [Fact]
    public void Adds_the_qpip_of_schedule_r_of_an_employment_outside_quebec_to_line_450_and_traces_the_deduction_of_the_le35()
    {
        var tax = new QuebecIncomeTax(
            Dollars(45000m), Dollars(1000m), CppDeduction(415m, 138.13m), Dollars(6537.75m), Dollars(18000m), Dollars(717m), Dollars(1283m), Dollars(2892.45m));

        tax.PensionDeduction.ShouldBe(Dollars(415m));
        tax.NetIncome.ShouldBe(Dollars(43585m));
        tax.TaxAfterCredits.ShouldBe(Dollars(3645.30m));
        tax.OutsideQuebecQpipPremium.ShouldBe(Dollars(138.13m));
        tax.Tax.ShouldBe(Dollars(3783.43m));
        var steps = tax.Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine)).ToArray();
        steps[2].ShouldBe(("quebec.cpp-deduction", "le35", "partie 1.4, ligne 79 (puis TP-1, 248)"));
        steps[12].ShouldBe(("qpip.outside-quebec-premium", "tp1-schedule-r", "partie B, ligne 44 (puis TP-1, 439)"));
        steps.Length.ShouldBe(16);
    }

    private static QuebecIncomeTax Build(Money?[] amounts) =>
        new(amounts[0]!, amounts[1]!, QppDeduction(415m), amounts[2]!, amounts[3]!, amounts[4]!, amounts[5]!, amounts[6]!);
}
