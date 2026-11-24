namespace OttawaVsGatineau.Domain.Taxation;

// What a resident of Quebec, employee in Quebec, pays for one year: the payroll contributions of the QPP, EI and the QPIP, the federal
// income tax after the Quebec abatement and the Quebec income tax, with the totals of the reference cases (total.*) and the trace of
// every line in their order.
public sealed record QuebecTaxesAndContributions
{
    public const string ContributionsLine = OntarioTaxesAndContributions.ContributionsLine;
    public const string IncomeTaxLine = OntarioTaxesAndContributions.IncomeTaxLine;
    public const string TaxesAndContributionsLine = OntarioTaxesAndContributions.TaxesAndContributionsLine;

    public QuebecTaxesAndContributions(QuebecPayrollContributions contributions, QuebecResidentFederalIncomeTax federal, QuebecIncomeTax quebec)
    {
        Contributions = contributions ?? throw new DomainException("The taxes and contributions need the payroll contributions.");
        Federal = federal ?? throw new DomainException("The taxes and contributions need the federal income tax.");
        Quebec = quebec ?? throw new DomainException("The taxes and contributions need the Quebec income tax.");

        if (federal.QppBaseAmount != contributions.Qpp.FederalBaseAmount || federal.QppEnhancedDeduction != contributions.Qpp.FederalEnhancedDeduction
            || federal.EiPremiumAmount != contributions.Ei.Premium || federal.QpipPremiumAmount != contributions.Qpip.FederalCreditAmount)
            throw new DomainException("The federal income tax was not computed on these payroll contributions.");
        if (quebec.QppDeduction != contributions.Qpp.QuebecDeduction)
            throw new DomainException("The Quebec income tax was not computed on these payroll contributions.");
        if (quebec.EmploymentIncome != federal.EmploymentIncome)
            throw new DomainException("The Quebec income tax and the federal income tax were not computed on the same employment income.");
    }

    public QuebecPayrollContributions Contributions { get; }

    public QuebecResidentFederalIncomeTax Federal { get; }

    public QuebecIncomeTax Quebec { get; }

    // The income tax paid: the net federal tax (T1, line 42000, then 43500) less the Quebec abatement (44000), plus the Quebec tax
    // (TP-1, line 450).
    public Money IncomeTax => Federal.TaxAfterAbatement + Quebec.Tax;

    // The total "impôts et cotisations" of the simulator.
    public Money Total => IncomeTax + Contributions.Total;

    public ComputationTrace Trace => Contributions.Trace
        .Then(Federal.Trace)
        .Then(Quebec.Trace)
        .Then(new ComputationTrace(
        [
            new(ContributionsLine, "Cotisations retenues sur le salaire", null, null, Contributions.Total),
            new(IncomeTaxLine, "Impôts sur le revenu", null, null, IncomeTax),
            new(TaxesAndContributionsLine, "Impôts et cotisations", null, null, Total),
        ]));
}
