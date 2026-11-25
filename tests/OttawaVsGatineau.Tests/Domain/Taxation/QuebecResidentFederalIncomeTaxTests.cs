using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecResidentFederalIncomeTaxTests
{
    private static FederalIncomeTax Federal(bool reduced = false, Province residence = Province.Quebec) => new(
        residence,
        Dollars(75000m),
        QppAmounts(865m, 3524.50m, 845m, 375m),
        Dollars(9827m),
        Dollars(15000m),
        reduced,
        Dollars(1500m),
        Dollars(2124.45m));

    private static QuebecResidentFederalIncomeTax Sample(bool reduced = false) => new(Federal(reduced), Dollars(1155.38m));

    [Fact]
    public void Holds_the_federal_income_tax_of_its_t1_and_the_abatement_and_computes_the_tax_after_it()
    {
        var tax = Sample();

        tax.Federal.ShouldBe(Federal());
        tax.EmploymentIncome.ShouldBe(Dollars(75000m));
        tax.Contributions.ShouldBe(QppAmounts(865m, 3524.50m, 845m, 375m));
        tax.NetIncome.ShouldBe(Dollars(74135m));
        tax.Federal.CreditAmounts.ShouldBe(Dollars(21244.50m));
        tax.BasicTax.ShouldBe(Dollars(7702.55m));
        tax.NetTax.ShouldBe(Dollars(7702.55m));
        tax.QuebecAbatement.ShouldBe(Dollars(1155.38m));
        tax.TaxAfterAbatement.ShouldBe(Dollars(6547.17m));
        tax.ShouldBe(Sample());
        tax.ShouldNotBe(Sample(reduced: true));
    }

    [Fact]
    public void Traces_its_fifteen_lines_on_the_t1_of_a_resident_of_quebec_and_its_schedule_8()
    {
        Sample().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("federal.employment-income", "t1", "10100", Dollars(75000m)),
            ("federal.qpp-enhanced-deduction", "t1-schedule-8", "partie 2b, ligne 47 (puis T1, 22215)", Dollars(865m)),
            ("federal.net-income", "t1", "23600", Dollars(74135m)),
            ("federal.taxable-income", "t1", "26000", Dollars(74135m)),
            ("federal.tax-on-taxable-income", "t1", "étape 5, partie A, ligne 77 (puis 40400)", Dollars(9827m)),
            ("federal.basic-personal-amount", "t1", "30000", Dollars(15000m)),
            ("federal.qpp-base-amount", "t1-schedule-8", "partie 2b, ligne 35 (puis T1, 30800)", Dollars(3524.50m)),
            ("federal.ei-premium-amount", "t1", "31200", Dollars(845m)),
            ("federal.qpip-premium-amount", "t1", "31205", Dollars(375m)),
            ("federal.canada-employment-amount", "t1", "31260", Dollars(1500m)),
            ("federal.credit-amounts", "t1", "33500", Dollars(21244.50m)),
            ("federal.non-refundable-credits", "t1", "33800 (puis 35000)", Dollars(2124.45m)),
            ("federal.basic-tax", "t1", "42900", Dollars(7702.55m)),
            ("federal.net-tax", "t1", "42000", Dollars(7702.55m)),
            ("federal.quebec-abatement", "t1", "44000", Dollars(1155.38m)),
        ]);
    }

    [Fact]
    public void Refuses_a_missing_federal_income_tax_or_one_of_a_resident_of_ontario()
    {
        Should.Throw<DomainException>(() => new QuebecResidentFederalIncomeTax(null!, Money.Zero)).Message.ShouldContain("needs the tax of its T1");
        Should.Throw<DomainException>(() => new QuebecResidentFederalIncomeTax(Federal(residence: Province.Ontario), Money.Zero))
            .Message.ShouldContain("resident of Ontario");
    }

    [Fact]
    public void Refuses_a_missing_or_negative_abatement_and_an_abatement_above_the_basic_tax()
    {
        Should.Throw<DomainException>(() => new QuebecResidentFederalIncomeTax(Federal(), null!)).Message.ShouldContain("missing or negative");
        Should.Throw<DomainException>(() => new QuebecResidentFederalIncomeTax(Federal(), Dollars(-0.01m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new QuebecResidentFederalIncomeTax(Federal(), Dollars(7702.56m))).Message.ShouldContain("above the basic federal tax");
    }
}
