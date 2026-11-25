namespace OttawaVsGatineau.Domain.Taxation;

// The cash flow of one year of the commuter of Gatineau (task 2.5): what its employer in Ontario withholds, then what each return of the
// year asks or gives back once the instalments of an established situation are paid (decision of the maintainer: instalments required
// when the thresholds ask for them, both previous years in the same situation). The T1 transfers to Quebec, on line 43800, the least of
// the share of the tax withheld that the law allows, of the tax withheld above the federal tax after the abatement, and of the Quebec tax
// of line 450, so that neither return owes a balance because of it (interpretation 3, decision of the maintainer of 2026-11-25); the
// TP-1 credits it on line 454. The choice never changes the cost of the year, only how it is shared between both returns. A negative
// balance is a refund. The trace follows the lines of the reference cases (withholding.*, settlement.*, instalments.*).
public sealed record QuebecCommuterCashFlow
{
    public const string TaxWithheldLine = "settlement.federal.tax-withheld";
    public const string QuebecTransferLine = "settlement.federal.quebec-transfer";
    public const string FederalInstalmentLine = "instalments.federal.quarterly";
    public const string FederalBalanceLine = "settlement.federal.balance";
    public const string QuebecTransferCreditLine = "settlement.quebec.transfer";
    public const string QuebecInstalmentLine = "instalments.quebec.quarterly";
    public const string QuebecBalanceLine = "settlement.quebec.balance";

    // The page of the CRA on instalments, and the form TP-1026 of Revenu Québec.
    public const string CraInstalmentsForm = "cra-instalments";
    public const string Tp1026Form = "tp1026";

    public QuebecCommuterCashFlow(QuebecCommuterCashFlowParameters parameters, PayrollWithholdings withholdings, QuebecCommuterTaxesAndContributions taxes)
    {
        Parameters = parameters ?? throw new DomainException("The cash flow of the commuter of Gatineau needs its parameters.");
        Withholdings = withholdings ?? throw new DomainException("The cash flow of the commuter of Gatineau needs the withholdings of its employer.");
        Taxes = taxes ?? throw new DomainException("The cash flow of the commuter of Gatineau needs its taxes and contributions.");
        if (withholdings.Employer != Province.Ontario)
            throw new DomainException("The withholdings of the commuter of Gatineau are not those of an employer in Ontario.");
        if (withholdings.EmploymentIncome != taxes.Federal.EmploymentIncome)
            throw new DomainException("The withholdings and the taxes of the commuter of Gatineau were not computed on the same employment income.");
    }

    public QuebecCommuterCashFlowParameters Parameters { get; }

    public PayrollWithholdings Withholdings { get; }

    public QuebecCommuterTaxesAndContributions Taxes { get; }

    // Line 43700 of the T1: the federal and the Ontario tax withheld.
    public Money TaxWithheld => Withholdings.Total;

    // Line 43800 of the T1, and line 454 of the TP-1.
    public Money QuebecTransfer => Money.Min(
        Money.Min(Parameters.QuebecTaxTransferShare.Of(TaxWithheld), TaxWithheld - Taxes.Federal.TaxAfterAbatement),
        Taxes.Quebec.Tax).AtLeastZero();

    // The net federal tax payable of the year: the federal tax after the abatement, less the tax withheld that the T1 keeps (line 43850)
    // and the net overpayment of EI (line 45100).
    public Money FederalNetTaxPayable =>
        Taxes.Federal.TaxAfterAbatement - (TaxWithheld - QuebecTransfer) - Taxes.Contributions.NetOverpayment;

    public Money FederalInstalment => Parameters.FederalInstalments.EachFor(FederalNetTaxPayable);

    // Line 172 of the T1 (line 43500 less line 48200, the instalments of line 47600 included).
    public Money FederalBalance => FederalNetTaxPayable - Parameters.FederalInstalments.TotalFor(FederalNetTaxPayable);

    // The federal instalments due, none when the net tax does not require them.
    public IReadOnlyList<DateOnly> FederalInstalmentDueDates =>
        Parameters.FederalInstalments.AreRequiredFor(FederalNetTaxPayable) ? Parameters.FederalInstalments.DueDates : [];

    // The net Quebec tax payable of the TP-1026: the tax of line 432 less the transfer of line 454 (the QPIP of line 439 left out,
    // interpretation 3 of task 2.2).
    public Money QuebecNetTaxPayable => Taxes.Quebec.TaxAfterCredits - QuebecTransfer;

    public Money QuebecInstalment => Parameters.QuebecInstalments.EachFor(QuebecNetTaxPayable);

    // Line 470 of the TP-1: the tax of line 450 less the instalments of line 453 and the transfer of line 454.
    public Money QuebecBalance => Taxes.Quebec.Tax - (QuebecTransfer + Parameters.QuebecInstalments.TotalFor(QuebecNetTaxPayable));

    // The Quebec instalments due, none when the net tax does not require them.
    public IReadOnlyList<DateOnly> QuebecInstalmentDueDates =>
        Parameters.QuebecInstalments.AreRequiredFor(QuebecNetTaxPayable) ? Parameters.QuebecInstalments.DueDates : [];

    // The day the Quebec balance is due when there is one to pay, null for a refund or none.
    public DateOnly? QuebecBalanceDueDate => QuebecBalance > Money.Zero ? Parameters.QuebecBalanceDueDate : null;

    public ComputationTrace Trace => Withholdings.Trace.Then(new ComputationTrace(
    [
        new(TaxWithheldLine, "Impôt total retenu", FederalIncomeTax.Form, "43700 (case 22 du T4)", TaxWithheld),
        new(QuebecTransferLine, "Transfert d'impôt pour les résidents du Québec", FederalIncomeTax.Form, "43800", QuebecTransfer),
        new(FederalInstalmentLine, "Acompte provisionnel fédéral de chaque trimestre", CraInstalmentsForm, $"« Impôt net à payer en {Parameters.Year} »", FederalInstalment),
        new(FederalBalanceLine, "Solde dû (positif) ou remboursement (négatif) de la déclaration fédérale", FederalIncomeTax.Form, "172 (puis 48400 ou 48500)", FederalBalance),
        new(QuebecTransferCreditLine, "Partie transférable de l'impôt retenu pour une autre province", QuebecIncomeTax.Form, "454", QuebecTransfer),
        new(QuebecInstalmentLine, "Acompte provisionnel du Québec de chaque trimestre", Tp1026Form, "partie 3.1, ligne 52", QuebecInstalment),
        new(QuebecBalanceLine, "Solde à payer (positif) ou remboursement (négatif) de la déclaration du Québec", QuebecIncomeTax.Form, "470 (puis 474 ou 475)", QuebecBalance),
    ]));
}
