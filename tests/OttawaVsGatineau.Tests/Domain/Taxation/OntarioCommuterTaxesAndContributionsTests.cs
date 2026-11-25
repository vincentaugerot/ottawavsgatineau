using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioCommuterTaxesAndContributionsTests
{
    private static readonly Money Income = Dollars(75000m);

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Contributions.ShouldBe(ValidContributions);
        value.Federal.ShouldBe(ValidFederal);
        value.Ontario.ShouldBe(ValidOntario);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Adds_the_net_federal_tax_and_the_ontario_tax_then_the_contributions()
    {
        var value = Valid();

        value.IncomeTax.ShouldBe(ValidFederal.NetTax + ValidOntario.Tax);
        value.Total.ShouldBe(value.IncomeTax + ValidContributions.Total);
    }

    [Fact]
    public void Traces_the_contributions_the_federal_tax_the_ontario_tax_then_the_totals_on_line_43500()
    {
        var steps = Valid().Trace.Steps;

        steps.Select(step => step.LineId).ShouldBe(
        [
            .. ValidContributions.Trace.Steps.Select(step => step.LineId),
            .. ValidFederal.Trace.Steps.Select(step => step.LineId),
            .. ValidOntario.Trace.Steps.Select(step => step.LineId),
            "total.contributions", "total.income-tax", "total.taxes-and-contributions",
        ]);
        (steps[^2].Form, steps[^2].FormLine).ShouldBe(("t1", "43500"));
    }

    [Fact]
    public void Refuses_missing_values_and_taxes_not_computed_on_these_contributions()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidFederal, ValidOntario));
        Should.Throw<DomainException>(() => Create(ValidContributions, null!, ValidOntario));
        Should.Throw<DomainException>(() => Create(ValidContributions, ValidFederal, null!));

        var otherFederal = FederalIncomeTax().TaxOn(Income, OntarioCommuterPayroll().ContributionsOn(Dollars(80000m)).FederalAmounts);
        Should.Throw<DomainException>(() => Create(ValidContributions, otherFederal, ValidOntario)).Message.ShouldContain("federal income tax was not computed");
        Should.Throw<DomainException>(() => Create(ValidContributions, ValidFederal, OntarioIncomeTax().TaxOn(otherFederal)))
            .Message.ShouldContain("Ontario income tax was not computed");
    }

    // A valid OntarioCommuterTaxesAndContributions, built anew at each call from the valid value of each field below.
    private static OntarioCommuterTaxesAndContributions Valid() => Create(ValidContributions, ValidFederal, ValidOntario);

    private static OntarioCommuterTaxesAndContributions Create(OntarioCommuterContributions contributions, FederalIncomeTax federal, OntarioIncomeTax ontario) =>
        new(contributions, federal, ontario);

    // The reverse case of 75 000 $ on the parameters of the tests.
    private static OntarioCommuterContributions ValidContributions => OntarioCommuterPayroll().ContributionsOn(Income);
    private static FederalIncomeTax ValidFederal => FederalIncomeTax().TaxOn(Income, ValidContributions.FederalAmounts);
    private static OntarioIncomeTax ValidOntario => OntarioIncomeTax().TaxOn(ValidFederal);
}
