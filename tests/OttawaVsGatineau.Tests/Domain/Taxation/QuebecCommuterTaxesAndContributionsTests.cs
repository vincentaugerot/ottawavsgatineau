using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecCommuterTaxesAndContributionsTests
{
    private static readonly Money Income = Dollars(75000m);

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Contributions.ShouldBe(ValidContributions);
        value.Federal.ShouldBe(ValidFederal);
        value.Quebec.ShouldBe(ValidQuebec);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Counts_the_qpip_of_line_439_with_the_contributions_and_not_with_the_income_tax()
    {
        var value = Valid();

        value.Quebec.OutsideQuebecQpipPremium.ShouldBe(Dollars(180m));
        value.IncomeTax.ShouldBe(ValidFederal.TaxAfterAbatement + ValidQuebec.TaxAfterCredits);
        value.Total.ShouldBe(value.IncomeTax + ValidContributions.Total);
    }

    [Fact]
    public void Traces_the_contributions_the_federal_tax_the_net_overpayment_the_quebec_tax_then_the_totals()
    {
        var steps = Valid().Trace.Steps.Select(step => step.LineId).ToArray();

        steps[..8].ShouldBe(ValidContributions.Trace.Steps.Select(step => step.LineId));
        steps[8..23].ShouldBe(ValidFederal.Trace.Steps.Select(step => step.LineId));
        steps[23].ShouldBe("ei.net-overpayment");
        steps[24..40].ShouldBe(ValidQuebec.Trace.Steps.Select(step => step.LineId));
        steps[40..].ShouldBe(["total.contributions", "total.income-tax", "total.taxes-and-contributions"]);
    }

    [Fact]
    public void Refuses_missing_values_and_taxes_not_computed_on_these_contributions()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidFederal, ValidQuebec));
        Should.Throw<DomainException>(() => Create(ValidContributions, null!, ValidQuebec));
        Should.Throw<DomainException>(() => Create(ValidContributions, ValidFederal, null!));

        var other = QuebecCommuterPayroll().ContributionsOn(Dollars(80000m));
        Should.Throw<DomainException>(() => Create(ValidContributions, FederalIncomeTax().TaxOnQuebecResident(Income, other.FederalAmounts), ValidQuebec))
            .Message.ShouldContain("federal income tax was not computed");
        Should.Throw<DomainException>(() => Create(ValidContributions, ValidFederal, QuebecIncomeTax().TaxOn(Income, other.QuebecAmounts)))
            .Message.ShouldContain("Quebec income tax was not computed");
    }

    // A valid QuebecCommuterTaxesAndContributions, built anew at each call from the valid value of each field below.
    private static QuebecCommuterTaxesAndContributions Valid() => Create(ValidContributions, ValidFederal, ValidQuebec);

    private static QuebecCommuterTaxesAndContributions Create(QuebecCommuterContributions contributions, QuebecResidentFederalIncomeTax federal, QuebecIncomeTax quebec) =>
        new(contributions, federal, quebec);

    // The commuter of 75 000 $ on the parameters of the tests.
    private static QuebecCommuterContributions ValidContributions => QuebecCommuterPayroll().ContributionsOn(Income);
    private static QuebecResidentFederalIncomeTax ValidFederal => FederalIncomeTax().TaxOnQuebecResident(Income, ValidContributions.FederalAmounts);
    private static QuebecIncomeTax ValidQuebec => QuebecIncomeTax().TaxOn(Income, ValidContributions.QuebecAmounts);
}
