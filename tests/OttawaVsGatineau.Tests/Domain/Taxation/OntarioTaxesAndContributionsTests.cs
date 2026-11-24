using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioTaxesAndContributionsTests
{
    private static readonly FederalPayrollParameters Payroll = new(2026, Cpp(), Ei());

    private static OntarioTaxesAndContributions On(decimal income)
    {
        var contributions = Payroll.ContributionsOn(Dollars(income));
        var federal = FederalIncomeTax().TaxOn(Dollars(income), contributions);
        return new OntarioTaxesAndContributions(contributions, federal, OntarioIncomeTax().TaxOn(federal));
    }

    [Fact]
    public void Holds_the_contributions_the_federal_and_the_ontario_income_tax()
    {
        var contributions = Payroll.ContributionsOn(Dollars(60000m));
        var federal = FederalIncomeTax().TaxOn(Dollars(60000m), contributions);
        var ontario = OntarioIncomeTax().TaxOn(federal);

        var taxes = new OntarioTaxesAndContributions(contributions, federal, ontario);

        taxes.Contributions.ShouldBe(contributions);
        taxes.Federal.ShouldBe(federal);
        taxes.Ontario.ShouldBe(ontario);
        taxes.ShouldBe(On(60000m));
        taxes.ShouldNotBe(On(60000.01m));
    }

    [Fact]
    public void Adds_the_net_federal_tax_and_the_ontario_tax_then_the_contributions()
    {
        var taxes = On(60000m);

        taxes.IncomeTax.ShouldBe(taxes.Federal.NetTax + taxes.Ontario.Tax);
        taxes.Total.ShouldBe(taxes.IncomeTax + taxes.Contributions.Total);
        taxes.Total.ShouldBeGreaterThan(Money.Zero);
    }

    [Fact]
    public void Traces_the_contributions_the_federal_and_the_ontario_lines_then_the_three_totals()
    {
        var taxes = On(60000m);

        taxes.Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            .. taxes.Contributions.Trace.Steps.Select(step => step.LineId),
            .. taxes.Federal.Trace.Steps.Select(step => step.LineId),
            .. taxes.Ontario.Trace.Steps.Select(step => step.LineId),
            "total.contributions",
            "total.income-tax",
            "total.taxes-and-contributions",
        ]);
        taxes.Trace.Steps.TakeLast(3).Select(step => (step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            (null, null, taxes.Contributions.Total),
            ("t1", "43500", taxes.IncomeTax),
            (null, null, taxes.Total),
        ]);
    }

    [Fact]
    public void Refuses_a_missing_part()
    {
        var taxes = On(60000m);

        Should.Throw<DomainException>(() => new OntarioTaxesAndContributions(null!, taxes.Federal, taxes.Ontario));
        Should.Throw<DomainException>(() => new OntarioTaxesAndContributions(taxes.Contributions, null!, taxes.Ontario));
        Should.Throw<DomainException>(() => new OntarioTaxesAndContributions(taxes.Contributions, taxes.Federal, null!));
    }

    [Fact]
    public void Refuses_taxes_computed_on_another_income()
    {
        var taxes = On(60000m);
        var other = On(40000m);

        Should.Throw<DomainException>(() => new OntarioTaxesAndContributions(other.Contributions, taxes.Federal, taxes.Ontario))
            .Message.ShouldContain("federal income tax");
        Should.Throw<DomainException>(() => new OntarioTaxesAndContributions(taxes.Contributions, taxes.Federal, other.Ontario))
            .Message.ShouldContain("Ontario income tax");
    }
}
