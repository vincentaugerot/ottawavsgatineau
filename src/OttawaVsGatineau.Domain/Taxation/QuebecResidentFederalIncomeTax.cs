namespace OttawaVsGatineau.Domain.Taxation;

// The federal income tax of a resident of Quebec for one year, from FederalIncomeTaxParameters.TaxOnQuebecResident: the federal income
// tax computed on the T1 of a resident of Quebec (5005-R), which it holds, and the refundable Quebec abatement, with their trace under
// the line identifiers of the reference cases (data/reference-cases/README.md). The federal income tax is computed once for every
// province of residence (task 2.4): this record only adds the abatement.
public sealed record QuebecResidentFederalIncomeTax
{
    public const string EmploymentIncomeLine = FederalIncomeTax.EmploymentIncomeLine;
    public const string QppEnhancedDeductionLine = "federal.qpp-enhanced-deduction";
    public const string NetIncomeLine = FederalIncomeTax.NetIncomeLine;
    public const string TaxableIncomeLine = FederalIncomeTax.TaxableIncomeLine;
    public const string TaxOnTaxableIncomeLine = FederalIncomeTax.TaxOnTaxableIncomeLine;
    public const string BasicPersonalAmountLine = FederalIncomeTax.BasicPersonalAmountLine;
    public const string QppBaseAmountLine = "federal.qpp-base-amount";
    public const string EiPremiumAmountLine = FederalIncomeTax.EiPremiumAmountLine;
    public const string QpipPremiumAmountLine = "federal.qpip-premium-amount";
    public const string CanadaEmploymentAmountLine = FederalIncomeTax.CanadaEmploymentAmountLine;
    public const string CreditAmountsLine = FederalIncomeTax.CreditAmountsLine;
    public const string NonRefundableCreditsLine = FederalIncomeTax.NonRefundableCreditsLine;
    public const string BasicTaxLine = FederalIncomeTax.BasicTaxLine;
    public const string NetTaxLine = FederalIncomeTax.NetTaxLine;
    public const string QuebecAbatementLine = "federal.quebec-abatement";

    public const string Form = FederalIncomeTax.Form;

    public const string WorksheetForm = FederalIncomeTax.WorksheetForm;

    // Schedule 8 of the T1 of a resident of Quebec (5005-S8), whose part 2b gives the lines 22215 and 30800.
    public const string QppForm = QppContributions.Form;

    public QuebecResidentFederalIncomeTax(FederalIncomeTax federal, Money quebecAbatement)
    {
        Federal = federal ?? throw new DomainException("The federal income tax of a resident of Quebec needs the tax of its T1.");
        if (federal.Residence != Province.Quebec)
            throw new DomainException($"The federal income tax of a resident of Quebec was computed for a resident of {federal.Residence}.");
        if (quebecAbatement is null || quebecAbatement < Money.Zero)
            throw new DomainException($"The Quebec abatement of the federal income tax of a resident of Quebec, {quebecAbatement}, is missing or negative.");
        if (quebecAbatement > federal.BasicTax)
            throw new DomainException($"The Quebec abatement, {quebecAbatement}, is above the basic federal tax, {federal.BasicTax}.");

        QuebecAbatement = quebecAbatement;
    }

    // The federal income tax of the T1 of a resident of Quebec, lines 10100 to 42000.
    public FederalIncomeTax Federal { get; }

    // Line 10100.
    public Money EmploymentIncome => Federal.EmploymentIncome;

    // The amounts of lines 22215, 30800, 31200 and 31205 or 31210.
    public FederalContributionAmounts Contributions => Federal.Contributions;

    // Line 23600.
    public Money NetIncome => Federal.NetIncome;

    // Line 42900.
    public Money BasicTax => Federal.BasicTax;

    // Line 42000.
    public Money NetTax => Federal.NetTax;

    // Line 44000: a refundable credit of step 6, which does not reduce line 43500.
    public Money QuebecAbatement { get; }

    // The federal income tax that the resident of Quebec pays: the net federal tax less the abatement.
    public Money TaxAfterAbatement => NetTax - QuebecAbatement;

    public ComputationTrace Trace => Federal.Trace.Then(new ComputationTrace(
    [
        new(QuebecAbatementLine, "Abattement du Québec remboursable", Form, "44000", QuebecAbatement),
    ]));
}
