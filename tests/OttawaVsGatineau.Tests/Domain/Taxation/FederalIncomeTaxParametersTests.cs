using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalIncomeTaxParametersTests
{
    [Fact]
    public void Holds_its_year_its_brackets_its_credit_rate_and_its_amounts()
    {
        var parameters = FederalIncomeTax();

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.ShouldBe(Brackets());
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.10m));
        parameters.BasicPersonalAmount.ShouldBe(BasicPersonalAmount());
        parameters.CanadaEmploymentAmount.ShouldBe(Dollars(1500m));
        parameters.QuebecAbatementRate.ShouldBe(new Rate(0.15m));
        parameters.ShouldBe(FederalIncomeTax());
        parameters.ShouldNotBe(new FederalIncomeTaxParameters(2027, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m), new Rate(0.15m)));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(year, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m), new Rate(0.15m)))
            .Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, null!, new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m), new Rate(0.15m)))
            .Message.ShouldContain("brackets");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), null!, BasicPersonalAmount(), Dollars(1500m), new Rate(0.15m)))
            .Message.ShouldContain("non-refundable credits");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), null!, Dollars(1500m), new Rate(0.15m)))
            .Message.ShouldContain("basic personal amount");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), null!, new Rate(0.15m)))
            .Message.ShouldContain("Canada employment amount");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m), null!))
            .Message.ShouldContain("Quebec abatement");
    }

    [Fact]
    public void Refuses_a_negative_canada_employment_amount()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(-1m), new Rate(0.15m)))
            .Message.ShouldContain("negative");
    }

    [Fact]
    public void Computes_the_federal_income_tax_on_the_employment_income_and_its_contributions()
    {
        // Contributions on 75 000 $: base 3 325 $, deduction 665 $ + 200 $ = 865 $, EI 1 040 $. Net income 74 135 $; tax
        // 5 000 $ + 24 135 $ × 0,20 = 9 827 $; credit amounts 15 000 $ + 3 325 $ + 1 040 $ + 1 500 $ = 20 865 $, credits 2 086,50 $.
        var tax = TaxOn(75000m);

        tax.ShouldBe(new FederalIncomeTax(
            Province.Ontario, Dollars(75000m), CppAmounts(865m, 3325m, 1040m), Dollars(9827m), Dollars(15000m), false, Dollars(1500m), Dollars(2086.50m)));
        tax.NetIncome.ShouldBe(Dollars(74135m));
        tax.BasicTax.ShouldBe(Dollars(7740.50m));
    }

    [Fact]
    public void Subtracts_the_deduction_for_child_care_expenses_from_the_net_income_and_adds_the_amount_for_an_eligible_dependant()
    {
        // The same 75 000 $ with a deduction of 3 000 $ (line 21400) and an amount for an eligible dependant of 15 000 $ (line 30400):
        // net income 74 135 $ − 3 000 $ = 71 135 $; tax 5 000 $ + 21 135 $ × 0,20 = 9 227 $; credit amounts 20 865 $ + 15 000 $ =
        // 35 865 $, credits 3 586,50 $.
        var tax = FederalIncomeTax().TaxOn(Dollars(75000m), Contributions(75000m).FederalAmounts, new FederalClaims(null, Dollars(3000m), Dollars(15000m)));

        tax.NetIncome.ShouldBe(Dollars(71135m));
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(9227m));
        tax.NonRefundableCredits.ShouldBe(Dollars(3586.50m));
        tax.BasicTax.ShouldBe(Dollars(5640.50m));
        tax.OfACouple.ShouldBeFalse();
        var lines = tax.Trace.Steps.Select(step => step.LineId).ToList();
        lines.IndexOf(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.ChildcareExpenseDeductionLine).ShouldBe(lines.IndexOf(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.EmploymentIncomeLine) + 1);
        lines.IndexOf(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.EligibleDependantAmountLine).ShouldBe(lines.IndexOf(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.BasicPersonalAmountLine) + 1);
        tax.Trace.Step(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.ChildcareExpenseDeductionLine).Amount.ShouldBe(Dollars(3000m));
        tax.Trace.Step(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.EligibleDependantAmountLine).Amount.ShouldBe(Dollars(15000m));
    }

    [Fact]
    public void Gives_the_same_tax_to_a_person_alone_whatever_the_overload_and_no_line_of_a_family()
    {
        var alone = FederalIncomeTax().TaxOn(Dollars(75000m), Contributions(75000m).FederalAmounts, FederalClaims.Alone);

        alone.ShouldBe(TaxOn(75000m));
        alone.Trace.FindStep(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.ChildcareExpenseDeductionLine).ShouldBeNull();
        alone.Trace.FindStep(OttawaVsGatineau.Domain.Taxation.FederalIncomeTax.EligibleDependantAmountLine).ShouldBeNull();
    }

    [Fact]
    public void Refuses_missing_claims_and_deductions_above_the_employment_income()
    {
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(75000m), Contributions(75000m).FederalAmounts, (FederalClaims)null!))
            .Message.ShouldContain("Alone");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(75000m), Contributions(75000m).FederalAmounts, new FederalClaims(null, Dollars(75000m), null)))
            .Message.ShouldContain("above the employment income");
    }

    [Fact]
    public void Limits_the_canada_employment_amount_to_the_employment_income_and_never_gives_a_negative_tax()
    {
        // 1 000 $, under the CPP exemption: no CPP, EI 16 $, tax 100 $, credits (15 000 $ + 16 $ + 1 000 $) × 0,10 = 1 601,60 $.
        var tax = TaxOn(1000m);

        tax.EnhancedDeduction.ShouldBe(Money.Zero);
        tax.CanadaEmploymentAmount.ShouldBe(Dollars(1000m));
        tax.NonRefundableCredits.ShouldBe(Dollars(1601.60m));
        tax.BasicTax.ShouldBe(Money.Zero);
        tax.NetTax.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Reduces_the_basic_personal_amount_on_the_net_income()
    {
        // Net income of 300 000 $ − 1 065 $ = 298 935 $, above the end of the reduction: the minimum, 13 000 $.
        var tax = TaxOn(300000m);

        tax.NetIncome.ShouldBe(Dollars(298935m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(13000m));
        tax.BasicPersonalAmountReduced.ShouldBeTrue();
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(74680.50m));
        tax.BasicTax.ShouldBe(Dollars(72794m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income_and_missing_contributions()
    {
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(null!, Contributions(1000m)));
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(-1m), Contributions(1000m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(1000m), (PayrollContributions)null!)).Message.ShouldContain("payroll contributions");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(1000m), (FederalContributionAmounts)null!)).Message.ShouldContain("payroll contributions");
    }

    [Fact]
    public void Refuses_contributions_whose_deduction_is_above_the_employment_income()
    {
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(100m), Contributions(75000m)))
            .Message.ShouldContain("above the employment income");
    }

    [Fact]
    public void Computes_the_federal_income_tax_of_a_resident_of_quebec_with_the_qpp_the_qpip_and_the_abatement()
    {
        // Contributions in Quebec on 75 000 $: QPP base 3 524,50 $, deduction 665 $ + 200 $ = 865 $, EI 845 $, QPIP 375 $. Net income
        // 74 135 $; tax 9 827 $; credit amounts 15 000 $ + 3 524,50 $ + 845 $ + 375 $ + 1 500 $ = 21 244,50 $, credits 2 124,45 $;
        // basic tax 7 702,55 $, abatement 7 702,55 $ × 0,15 = 1 155,3825 $, rounded to 1 155,38 $.
        var tax = TaxOnQuebecResident(75000m);

        tax.ShouldBe(new QuebecResidentFederalIncomeTax(
            new FederalIncomeTax(
                Province.Quebec, Dollars(75000m), QppAmounts(865m, 3524.50m, 845m, 375m), Dollars(9827m), Dollars(15000m), false, Dollars(1500m), Dollars(2124.45m)),
            Dollars(1155.38m)));
        tax.BasicTax.ShouldBe(Dollars(7702.55m));
        tax.TaxAfterAbatement.ShouldBe(Dollars(6547.17m));
    }

    [Fact]
    public void Gives_a_resident_of_quebec_no_abatement_without_basic_tax()
    {
        // 1 000 $: no QPP, EI 13 $, QPIP 5 $; tax 100 $, credits (15 000 $ + 13 $ + 5 $ + 1 000 $) × 0,10 = 1 601,80 $.
        var tax = TaxOnQuebecResident(1000m);

        tax.Federal.EnhancedDeduction.ShouldBe(Money.Zero);
        tax.Federal.CanadaEmploymentAmount.ShouldBe(Dollars(1000m));
        tax.Federal.NonRefundableCredits.ShouldBe(Dollars(1601.80m));
        tax.BasicTax.ShouldBe(Money.Zero);
        tax.QuebecAbatement.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Reduces_the_basic_personal_amount_of_a_resident_of_quebec_on_the_net_income()
    {
        // Net income of 300 000 $ − 1 065 $ = 298 935 $: the minimum, 13 000 $; credit amounts 13 000 $ + 3 524,50 $ + 845 $ + 500 $ +
        // 1 500 $ = 19 369,50 $, credits 1 936,95 $; basic tax 72 743,55 $, abatement 10 911,5325 $, rounded to 10 911,53 $.
        var tax = TaxOnQuebecResident(300000m);

        tax.Federal.BasicPersonalAmount.ShouldBe(Dollars(13000m));
        tax.Federal.BasicPersonalAmountReduced.ShouldBeTrue();
        tax.Federal.TaxOnTaxableIncome.ShouldBe(Dollars(74680.50m));
        tax.BasicTax.ShouldBe(Dollars(72743.55m));
        tax.QuebecAbatement.ShouldBe(Dollars(10911.53m));
    }

    [Fact]
    public void Refuses_for_a_resident_of_quebec_a_missing_or_negative_income_missing_contributions_and_a_deduction_above_the_income()
    {
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOnQuebecResident(null!, QuebecContributions(1000m)));
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOnQuebecResident(Dollars(-1m), QuebecContributions(1000m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOnQuebecResident(Dollars(1000m), (QuebecPayrollContributions)null!)).Message.ShouldContain("payroll contributions");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOnQuebecResident(Dollars(1000m), (FederalContributionAmounts)null!)).Message.ShouldContain("payroll contributions");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOnQuebecResident(Dollars(100m), QuebecContributions(75000m)))
            .Message.ShouldContain("above the employment income");
    }

    [Fact]
    public void Computes_the_same_federal_income_tax_for_every_province_of_employment_from_the_common_form_of_the_amounts()
    {
        // The amounts of the commuter on 75 000 $: CPP base 3 325 $, deduction 865 $, EI at the rate in Quebec 845 $, QPIP payable 375 $.
        var commuter = QuebecCommuterPayroll().ContributionsOn(Dollars(75000m));
        var tax = FederalIncomeTax().TaxOnQuebecResident(Dollars(75000m), commuter.FederalAmounts);

        tax.Federal.Residence.ShouldBe(Province.Quebec);
        tax.Contributions.ShouldBe(commuter.FederalAmounts);
        tax.Federal.CreditAmounts.ShouldBe(Dollars(15000m + 3325m + 845m + 375m + 1500m));
        tax.Federal.Trace.Step("federal.qpip-outside-quebec-amount").Amount.ShouldBe(Dollars(375m));

        // The reverse case on 75 000 $: the QPP base 3 524,50 $ and EI at the rate outside Quebec, 1 040 $, without QPIP.
        var reverse = OntarioCommuterPayroll().ContributionsOn(Dollars(75000m));
        var ontarioResident = FederalIncomeTax().TaxOn(Dollars(75000m), reverse.FederalAmounts);

        ontarioResident.Residence.ShouldBe(Province.Ontario);
        ontarioResident.CreditAmounts.ShouldBe(Dollars(15000m + 3524.50m + 1040m + 1500m));
        ontarioResident.Trace.Step("federal.qpp-base-amount").Form.ShouldBe("rc381-page-8");
    }

    private static QuebecPayrollContributions QuebecContributions(decimal income) => QuebecPayroll().ContributionsOn(Dollars(income));

    private static QuebecResidentFederalIncomeTax TaxOnQuebecResident(decimal income) =>
        FederalIncomeTax().TaxOnQuebecResident(Dollars(income), QuebecContributions(income));

    private static PayrollContributions Contributions(decimal income) =>
        new FederalPayrollParameters(2026, Cpp(), Ei()).ContributionsOn(Dollars(income));

    private static FederalIncomeTax TaxOn(decimal income) => FederalIncomeTax().TaxOn(Dollars(income), Contributions(income));
}
