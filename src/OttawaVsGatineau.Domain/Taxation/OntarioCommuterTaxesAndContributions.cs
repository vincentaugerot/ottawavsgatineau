namespace OttawaVsGatineau.Domain.Taxation;

// What a resident of Ontario whose employer is in Quebec, the reverse case of Ottawa, pays for one year (task 2.4): its payroll
// contributions once the T2204 has reconciled them, the federal income tax and the Ontario income tax, with the totals of the reference
// cases (total.*) and the trace of every line in their order.
public sealed record OntarioCommuterTaxesAndContributions
{
    public OntarioCommuterTaxesAndContributions(OntarioCommuterContributions contributions, FederalIncomeTax federal, OntarioIncomeTax ontario)
    {
        Contributions = contributions ?? throw new DomainException("The taxes and contributions need the payroll contributions.");
        Federal = federal ?? throw new DomainException("The taxes and contributions need the federal income tax.");
        Ontario = ontario ?? throw new DomainException("The taxes and contributions need the Ontario income tax.");

        if (federal.Contributions != contributions.FederalAmounts)
            throw new DomainException("The federal income tax was not computed on these payroll contributions.");
        if (!ontario.WasComputedOn(federal))
            throw new DomainException("The Ontario income tax was not computed on this federal income tax.");
    }

    public OntarioCommuterContributions Contributions { get; }

    public FederalIncomeTax Federal { get; }

    public OntarioIncomeTax Ontario { get; }

    // Line 43500 of the T1: the net federal tax (42000) plus the Ontario tax (42800).
    public Money IncomeTax => Federal.NetTax + Ontario.Tax;

    // The total "impôts et cotisations" of the simulator.
    public Money Total => IncomeTax + Contributions.Total;

    public ComputationTrace Trace => Contributions.Trace
        .Then(Federal.Trace)
        .Then(Ontario.Trace)
        .Then(new ComputationTrace(
        [
            new(OntarioTaxesAndContributions.ContributionsLine, "Cotisations retenues sur le salaire", null, null, Contributions.Total),
            new(OntarioTaxesAndContributions.IncomeTaxLine, "Impôts sur le revenu", FederalIncomeTax.Form, "43500", IncomeTax),
            new(OntarioTaxesAndContributions.TaxesAndContributionsLine, "Impôts et cotisations", null, null, Total),
        ]));
}
