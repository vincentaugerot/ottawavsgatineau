namespace OttawaVsGatineau.Domain.Taxation;

// What a resident of Quebec whose employer is outside Quebec, the commuter of Gatineau, pays for one year (task 2.4): its payroll
// contributions once the T1 and the TP-1 have reconciled them, the federal income tax of a resident of Quebec after the Quebec abatement
// and the Quebec income tax, with the totals of the reference cases (total.*) and the trace of every line in their order. The QPIP of
// line 439, which the TP-1 collects, counts with the contributions, not with the income tax.
public sealed record QuebecCommuterTaxesAndContributions
{
    public QuebecCommuterTaxesAndContributions(QuebecCommuterContributions contributions, QuebecResidentFederalIncomeTax federal, QuebecIncomeTax quebec)
    {
        Contributions = contributions ?? throw new DomainException("The taxes and contributions need the payroll contributions.");
        Federal = federal ?? throw new DomainException("The taxes and contributions need the federal income tax.");
        Quebec = quebec ?? throw new DomainException("The taxes and contributions need the Quebec income tax.");

        if (federal.Contributions != contributions.FederalAmounts)
            throw new DomainException("The federal income tax was not computed on these payroll contributions.");
        if (quebec.Contributions != contributions.QuebecAmounts)
            throw new DomainException("The Quebec income tax was not computed on these payroll contributions.");
        if (quebec.EmploymentIncome != federal.EmploymentIncome)
            throw new DomainException("The Quebec income tax and the federal income tax were not computed on the same employment income.");
    }

    public QuebecCommuterContributions Contributions { get; }

    public QuebecResidentFederalIncomeTax Federal { get; }

    public QuebecIncomeTax Quebec { get; }

    // The income tax paid: the net federal tax less the Quebec abatement, plus the Quebec tax of line 450 without the QPIP of line 439.
    public Money IncomeTax => Federal.TaxAfterAbatement + Quebec.Tax - Quebec.OutsideQuebecQpipPremium;

    // The total "impôts et cotisations" of the simulator.
    public Money Total => IncomeTax + Contributions.Total;

    public ComputationTrace Trace => Contributions.Trace
        .Then(Federal.Trace)
        .Then(new ComputationTrace([Contributions.NetOverpaymentStep]))
        .Then(Quebec.Trace)
        .Then(new ComputationTrace(
        [
            new(QuebecTaxesAndContributions.ContributionsLine, "Cotisations retenues sur le salaire", null, null, Contributions.Total),
            new(QuebecTaxesAndContributions.IncomeTaxLine, "Impôts sur le revenu", null, null, IncomeTax),
            new(QuebecTaxesAndContributions.TaxesAndContributionsLine, "Impôts et cotisations", null, null, Total),
        ]));
}
