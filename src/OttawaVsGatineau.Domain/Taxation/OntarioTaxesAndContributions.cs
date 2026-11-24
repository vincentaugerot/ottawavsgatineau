namespace OttawaVsGatineau.Domain.Taxation;

// What a resident of Ontario, employee outside Quebec, pays for one year: the payroll contributions of the CPP and EI, the federal
// income tax and the Ontario income tax, with the totals of the reference cases (total.*) and the trace of every line in their order.
public sealed record OntarioTaxesAndContributions
{
    public const string ContributionsLine = "total.contributions";
    public const string IncomeTaxLine = "total.income-tax";
    public const string TaxesAndContributionsLine = "total.taxes-and-contributions";

    public OntarioTaxesAndContributions(PayrollContributions contributions, FederalIncomeTax federal, OntarioIncomeTax ontario)
    {
        Contributions = contributions ?? throw new DomainException("The taxes and contributions need the payroll contributions.");
        Federal = federal ?? throw new DomainException("The taxes and contributions need the federal income tax.");
        Ontario = ontario ?? throw new DomainException("The taxes and contributions need the Ontario income tax.");

        if (federal.CppBaseAmount != contributions.Cpp.BaseAmount || federal.EiPremiumAmount != contributions.Ei.Premium)
            throw new DomainException("The federal income tax was not computed on these payroll contributions.");
        if (ontario.CppBaseAmount != federal.CppBaseAmount || ontario.EiPremiumAmount != federal.EiPremiumAmount
            || ontario.AdjustedNetIncome != federal.NetIncome)
            throw new DomainException("The Ontario income tax was not computed on this federal income tax.");
    }

    public PayrollContributions Contributions { get; }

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
            new(ContributionsLine, "Cotisations retenues sur le salaire", null, null, Contributions.Total),
            new(IncomeTaxLine, "Impôts sur le revenu", FederalIncomeTax.Form, "43500", IncomeTax),
            new(TaxesAndContributionsLine, "Impôts et cotisations", null, null, Total),
        ]));
}
