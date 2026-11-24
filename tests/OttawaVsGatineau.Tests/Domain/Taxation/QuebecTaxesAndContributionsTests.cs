using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecTaxesAndContributionsTests
{
    [Fact]
    public void Totals_the_federal_tax_after_the_abatement_the_quebec_tax_and_the_contributions()
    {
        // 75 000 $: contributions 4 389,50 $ + 845 $ + 375 $ = 5 609,50 $; federal 7 702,55 $ − 1 155,38 $ = 6 547,17 $; Quebec 9 427 $.
        var taxes = TaxesOn(75000m);

        taxes.Contributions.Total.ShouldBe(Dollars(5609.50m));
        taxes.Federal.TaxAfterAbatement.ShouldBe(Dollars(6547.17m));
        taxes.Quebec.Tax.ShouldBe(Dollars(9427m));
        taxes.IncomeTax.ShouldBe(Dollars(15974.17m));
        taxes.Total.ShouldBe(Dollars(21583.67m));
        taxes.ShouldBe(TaxesOn(75000m));
    }

    [Fact]
    public void Traces_the_contributions_the_federal_tax_the_quebec_tax_then_the_three_totals()
    {
        var taxes = TaxesOn(75000m);
        var trace = taxes.Trace;

        trace.Steps.Take(9).ShouldBe(taxes.Contributions.Trace.Steps);
        trace.Steps.Skip(9).Take(15).ShouldBe(taxes.Federal.Trace.Steps);
        trace.Steps.Skip(24).Take(15).ShouldBe(taxes.Quebec.Trace.Steps);
        trace.Steps.Skip(39).Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("total.contributions", null, null, Dollars(5609.50m)),
            ("total.income-tax", null, null, Dollars(15974.17m)),
            ("total.taxes-and-contributions", null, null, Dollars(21583.67m)),
        ]);
    }

    [Fact]
    public void Refuses_a_missing_part()
    {
        var contributions = Contributions(75000m);
        var federal = FederalIncomeTax().TaxOnQuebecResident(Dollars(75000m), contributions);
        var quebec = QuebecIncomeTax().TaxOn(Dollars(75000m), contributions);

        Should.Throw<DomainException>(() => new QuebecTaxesAndContributions(null!, federal, quebec)).Message.ShouldContain("payroll contributions");
        Should.Throw<DomainException>(() => new QuebecTaxesAndContributions(contributions, null!, quebec)).Message.ShouldContain("federal");
        Should.Throw<DomainException>(() => new QuebecTaxesAndContributions(contributions, federal, null!)).Message.ShouldContain("Quebec");
    }

    [Fact]
    public void Refuses_taxes_computed_on_other_contributions_or_another_income()
    {
        var contributions = Contributions(75000m);
        var federal = FederalIncomeTax().TaxOnQuebecResident(Dollars(75000m), contributions);
        var quebec = QuebecIncomeTax().TaxOn(Dollars(75000m), contributions);

        Should.Throw<DomainException>(() => new QuebecTaxesAndContributions(
                contributions, FederalIncomeTax().TaxOnQuebecResident(Dollars(30000m), Contributions(30000m)), quebec))
            .Message.ShouldContain("federal income tax was not computed on these payroll contributions");
        Should.Throw<DomainException>(() => new QuebecTaxesAndContributions(
                contributions, federal, QuebecIncomeTax().TaxOn(Dollars(30000m), Contributions(30000m))))
            .Message.ShouldContain("Quebec income tax was not computed on these payroll contributions");
        Should.Throw<DomainException>(() => new QuebecTaxesAndContributions(
                contributions, federal, QuebecIncomeTax().TaxOn(Dollars(76000m), contributions)))
            .Message.ShouldContain("same employment income");
    }

    private static QuebecPayrollContributions Contributions(decimal income) => QuebecPayroll().ContributionsOn(Dollars(income));

    private static QuebecTaxesAndContributions TaxesOn(decimal income)
    {
        var contributions = Contributions(income);
        return new QuebecTaxesAndContributions(
            contributions,
            FederalIncomeTax().TaxOnQuebecResident(Dollars(income), contributions),
            QuebecIncomeTax().TaxOn(Dollars(income), contributions));
    }
}
