using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecCommuterPayrollParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Year.ShouldBe(ValidYear);
        value.Cpp.ShouldBe(ValidCpp);
        value.Ei.ShouldBe(ValidEi);
        value.QuebecEi.ShouldBe(ValidQuebecEi);
        value.Qpip.ShouldBe(ValidQpip);
        value.CppQuebecTaxTreatment.ShouldBe(ValidCppQuebecTaxTreatment);
        value.MinimumInsurableEarnings.ShouldBe(ValidMinimumInsurableEarnings);
        value.QpipMinimumWorkIncome.ShouldBe(ValidQpipMinimumWorkIncome);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Computes_the_cpp_and_ei_withheld_outside_quebec_ei_at_the_rate_in_quebec_and_the_qpip_payable()
    {
        // 75 000 $: CPP 3 325 $ + 665 $ + 200 $; EI withheld 65 000 $ × 1,6 % = 1 040 $, at the rate in Quebec 845 $; QPIP 375 $.
        var contributions = Valid().ContributionsOn(Dollars(75000m));

        contributions.Cpp.ShouldBe(ValidCpp.ContributionsOn(Dollars(75000m)));
        contributions.Ei.ShouldBe(new EiPremium(Dollars(65000m), Dollars(1040m)));
        contributions.QuebecRatePremium.ShouldBe(Dollars(845m));
        contributions.QpipPayable.ShouldBe(ValidQpip.PremiumOn(Dollars(75000m)));
        contributions.CppQuebecTaxTreatment.ShouldBe(ValidCppQuebecTaxTreatment);
    }

    [Theory]
    [InlineData(2000, 0, 10)]
    [InlineData(2000.01, 26, 10)]
    [InlineData(1999.99, 0, 0)]
    public void Refunds_every_ei_premium_at_or_under_the_minimum_and_asks_no_qpip_under_its_minimum(decimal income, decimal quebecRate, decimal qpip)
    {
        var contributions = Valid().ContributionsOn(Dollars(income));

        contributions.QuebecRatePremium.ShouldBe(Dollars(quebecRate));
        contributions.QpipPayable.Premium.ShouldBe(Dollars(qpip));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => Create(year, ValidCpp, ValidEi, ValidQuebecEi, ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome))
            .Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_a_missing_value_and_a_negative_threshold()
    {
        Should.Throw<DomainException>(() => Create(ValidYear, null!, ValidEi, ValidQuebecEi, ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome)).Message.ShouldContain("CPP");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, null!, ValidQuebecEi, ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome)).Message.ShouldContain("outside Quebec");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, ValidEi, null!, ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome)).Message.ShouldContain("in Quebec");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, ValidEi, ValidQuebecEi, null!, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome)).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, ValidEi, ValidQuebecEi, ValidQpip, null!, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome)).Message.ShouldContain("tax treatment");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, ValidEi, ValidQuebecEi, ValidQpip, ValidCppQuebecTaxTreatment, Dollars(-1m), ValidQpipMinimumWorkIncome)).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, ValidEi, ValidQuebecEi, ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, null!)).Message.ShouldContain("missing");
    }

    [Fact]
    public void Refuses_ei_in_quebec_of_another_maximum_than_outside_quebec()
    {
        Should.Throw<DomainException>(() => Create(ValidYear, ValidCpp, ValidEi, new EiParameters(Dollars(65000.01m), new Rate(0.013m)), ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome))
            .Message.ShouldContain("maximum insurable earnings");
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income()
    {
        Should.Throw<DomainException>(() => Valid().ContributionsOn(null!));
        Should.Throw<DomainException>(() => Valid().ContributionsOn(Dollars(-1m))).Message.ShouldContain("negative");
    }

    // A valid QuebecCommuterPayrollParameters, built anew at each call from the valid value of each field below.
    private static QuebecCommuterPayrollParameters Valid() => Create(ValidYear, ValidCpp, ValidEi, ValidQuebecEi, ValidQpip, ValidCppQuebecTaxTreatment, ValidMinimumInsurableEarnings, ValidQpipMinimumWorkIncome);

    private static QuebecCommuterPayrollParameters Create(int year, CppParameters cpp, EiParameters ei, EiParameters quebecEi, QpipParameters qpip, QppQuebecTaxTreatment cppQuebecTaxTreatment, Money minimumInsurableEarnings, Money qpipMinimumWorkIncome) =>
        new(year, cpp, ei, quebecEi, qpip, cppQuebecTaxTreatment, minimumInsurableEarnings, qpipMinimumWorkIncome);

    private static int ValidYear => 2026;
    private static CppParameters ValidCpp => Cpp();
    private static EiParameters ValidEi => Ei();
    private static EiParameters ValidQuebecEi => QuebecEi();
    private static QpipParameters ValidQpip => Qpip();
    private static QppQuebecTaxTreatment ValidCppQuebecTaxTreatment => QppQuebecTaxTreatment();
    private static Money ValidMinimumInsurableEarnings => Dollars(2000m);
    private static Money ValidQpipMinimumWorkIncome => Dollars(2000m);
}
