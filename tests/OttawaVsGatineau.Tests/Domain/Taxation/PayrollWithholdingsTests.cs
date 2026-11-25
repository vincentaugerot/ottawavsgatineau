using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class PayrollWithholdingsTests
{
    [Fact]
    public void Holds_the_employer_the_income_the_pays_and_the_tax_withheld_on_each_side()
    {
        var withholdings = Withholdings();

        withholdings.Employer.ShouldBe(Province.Ontario);
        withholdings.EmploymentIncome.ShouldBe(Dollars(85000m));
        withholdings.PayPeriods.ShouldBe(10);
        withholdings.FederalTax.ShouldBe(Dollars(10000m));
        withholdings.ProvincialTax.ShouldBe(Dollars(5000.50m));
        withholdings.Total.ShouldBe(Dollars(15000.50m));
        withholdings.ShouldBe(Withholdings());
        withholdings.ShouldNotBe(Withholdings(payPeriods: 12));
    }

    [Fact]
    public void Traces_the_withholdings_of_an_employer_in_Ontario_on_the_t4127()
    {
        Withholdings().Trace.Steps.ShouldBe(
        [
            new ComputationStep("withholding.federal-tax", "Impôt fédéral retenu sur la paie", "t4127-page-24", "étape 6, T = [(T1 + T2) / P] + L, formule générale de T1, 10 paies", Dollars(10000m)),
            new ComputationStep("withholding.ontario-tax", "Impôt de l'Ontario retenu sur la paie", "t4127-page-24", "étape 6, T = [(T1 + T2) / P] + L, facteur T2 de l'Ontario, 10 paies", Dollars(5000.50m)),
        ]);
    }

    [Fact]
    public void Traces_the_withholdings_of_an_employer_in_Quebec_on_the_t4127_and_the_tp1015f()
    {
        Withholdings(Province.Quebec, payPeriods: 26).Trace.Steps.ShouldBe(
        [
            new ComputationStep("withholding.federal-tax", "Impôt fédéral retenu sur la paie", "t4127-page-24", "étape 6, T = (T1 / P) + L des employés du Québec, 26 paies", Dollars(10000m)),
            new ComputationStep("withholding.quebec-tax", "Impôt du Québec retenu sur la paie", "tp1015f", "partie 2.1.1, étapes 1 à 3, A = (Y ÷ P) + L, 26 paies", Dollars(5000.50m)),
        ]);
    }

    [Fact]
    public void Refuses_a_province_it_does_not_define()
    {
        Should.Throw<DomainException>(() => Withholdings((Province)7)).Message.ShouldContain("not a province");
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income_or_tax_and_no_pay()
    {
        Should.Throw<DomainException>(() => new PayrollWithholdings(Province.Ontario, null!, 10, Dollars(1m), Dollars(1m))).Message.ShouldContain("employment income");
        Should.Throw<DomainException>(() => new PayrollWithholdings(Province.Ontario, Dollars(-1m), 10, Dollars(1m), Dollars(1m))).Message.ShouldContain("employment income");
        Should.Throw<DomainException>(() => Withholdings(payPeriods: 0)).Message.ShouldContain("one pay at least");
        Should.Throw<DomainException>(() => new PayrollWithholdings(Province.Ontario, Dollars(1m), 10, null!, Dollars(1m))).Message.ShouldContain("federal tax");
        Should.Throw<DomainException>(() => new PayrollWithholdings(Province.Ontario, Dollars(1m), 10, Dollars(-1m), Dollars(1m))).Message.ShouldContain("federal tax");
        Should.Throw<DomainException>(() => new PayrollWithholdings(Province.Ontario, Dollars(1m), 10, Dollars(1m), null!)).Message.ShouldContain("provincial tax");
        Should.Throw<DomainException>(() => new PayrollWithholdings(Province.Ontario, Dollars(1m), 10, Dollars(1m), Dollars(-1m))).Message.ShouldContain("provincial tax");
    }

    private static PayrollWithholdings Withholdings(Province employer = Province.Ontario, int payPeriods = 10) =>
        new(employer, Dollars(85000m), payPeriods, Dollars(10000m), Dollars(5000.50m));
}
