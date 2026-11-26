using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class TaxationParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Parameters();

        value.Year.ShouldBe(2026);
        value.FederalPayroll.ShouldBe(FederalPayroll());
        value.FederalIncomeTax.ShouldBe(FederalIncomeTax());
        value.OntarioIncomeTax.ShouldBe(OntarioIncomeTax());
        value.QuebecPayroll.ShouldBe(QuebecPayroll());
        value.QuebecIncomeTax.ShouldBe(QuebecIncomeTax());
        value.QuebecCommuterPayroll.ShouldBe(QuebecCommuterPayroll());
        value.OntarioCommuterPayroll.ShouldBe(OntarioCommuterPayroll());
        value.QuebecCommuterCashFlow.ShouldBe(QuebecCommuterCashFlow());
        value.OntarioCommuterCashFlow.ShouldBe(OntarioCommuterCashFlow());
        value.Couple.ShouldBe(Couple());
        value.Dependants.ShouldBe(Dependants());
        value.SalesTax.ShouldBe(SalesTaxSamples.Parameters());
        value.ShouldBe(Parameters());
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_out_of_range(int year)
    {
        Should.Throw<DomainException>(() => Create(year: year)).Message.ShouldContain(year.ToString());
    }

    [Fact]
    public void Refuses_parts_of_another_year()
    {
        var quebecIncomeTax2027 = new QuebecIncomeTaxParameters(2027, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), WorkerDeduction(), LivingAloneAmount());
        var commuter2027 = new QuebecCommuterPayrollParameters(2027, Cpp(), Ei(), QuebecEi(), Qpip(), QppQuebecTaxTreatment(), Dollars(2000m), Dollars(2000m));
        var reverse2027 = new OntarioCommuterPayrollParameters(2027, Qpp(), QuebecEi(), Qpip(), Ei(), Dollars(2000m));

        Should.Throw<DomainException>(() => Create(quebecIncomeTax: quebecIncomeTax2027)).Message.ShouldContain("not all of the year 2026");
        Should.Throw<DomainException>(() => Create(quebecCommuterPayroll: commuter2027)).Message.ShouldContain("not all of the year 2026");
        Should.Throw<DomainException>(() => Create(ontarioCommuterPayroll: reverse2027)).Message.ShouldContain("not all of the year 2026");
        Should.Throw<DomainException>(() => Create(couple: new CoupleParameters(2027, FederalSpouseAmount(), OntarioSpouseAmount())))
            .Message.ShouldContain("not all of the year 2026");
        var paper2027 = new SalesTaxPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31), new Rate(0.09975m));
        var salesTax2027 = new SalesTaxParameters(
            2027, SalesTaxSamples.Spending(), SalesTaxSamples.Ontario(), new QuebecSalesTaxRates(new Rate(0.05m), new Rate(0.09975m), new Rate(0m), [paper2027]));
        Should.Throw<DomainException>(() => Create(salesTax: salesTax2027)).Message.ShouldContain("not all of the year 2026");
    }

    [Fact]
    public void Refuses_a_missing_part()
    {
        object[] valid =
        [
            FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), QuebecPayroll(), QuebecIncomeTax(), QuebecCommuterPayroll(),
            OntarioCommuterPayroll(), QuebecCommuterCashFlow(), OntarioCommuterCashFlow(), Couple(), Dependants(), SalesTaxSamples.Parameters(),
        ];
        string[] messages =
        [
            "federal payroll", "federal income tax", "Ontario income tax", "Quebec payroll", "Quebec income tax", "commuter of Gatineau",
            "payroll parameters of the reverse case", "cash flow of the commuter", "cash flow of the reverse case", "couple", "dependants",
            "sales taxes",
        ];

        for (var index = 0; index < valid.Length; index++)
        {
            var arguments = (object?[])valid.Clone();
            arguments[index] = null;
            Should.Throw<DomainException>(() => Construct(arguments), $"part {index}").Message.ShouldContain(messages[index]);
        }
    }

    // The constructor on its parts after the year, in their order.
    private static TaxationParameters Construct(object?[] a) => new(
        2026, (FederalPayrollParameters)a[0]!, (FederalIncomeTaxParameters)a[1]!, (OntarioIncomeTaxParameters)a[2]!, (QuebecPayrollParameters)a[3]!,
        (QuebecIncomeTaxParameters)a[4]!, (QuebecCommuterPayrollParameters)a[5]!, (OntarioCommuterPayrollParameters)a[6]!,
        (QuebecCommuterCashFlowParameters)a[7]!, (OntarioCommuterCashFlowParameters)a[8]!, (CoupleParameters)a[9]!, (DependantParameters)a[10]!,
        (SalesTaxParameters)a[11]!);

    // Valid parameters of 2026, each part replaced by the one given.
    private static TaxationParameters Create(
        int year = 2026,
        QuebecIncomeTaxParameters? quebecIncomeTax = null,
        QuebecCommuterPayrollParameters? quebecCommuterPayroll = null,
        OntarioCommuterPayrollParameters? ontarioCommuterPayroll = null,
        CoupleParameters? couple = null,
        SalesTaxParameters? salesTax = null) =>
        new(
            year, FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), QuebecPayroll(), quebecIncomeTax ?? QuebecIncomeTax(),
            quebecCommuterPayroll ?? QuebecCommuterPayroll(), ontarioCommuterPayroll ?? OntarioCommuterPayroll(), QuebecCommuterCashFlow(),
            OntarioCommuterCashFlow(), couple ?? Couple(), Dependants(), salesTax ?? SalesTaxSamples.Parameters());
}
