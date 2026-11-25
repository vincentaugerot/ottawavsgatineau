namespace OttawaVsGatineau.Domain.Taxation;

// The cash flow of one year of the reverse case, a resident of Ontario whose employer is in Gatineau (task 2.5): what its employer in
// Quebec withholds, the federal and the Quebec tax, then what the T1 asks or gives back once the federal instalments of an established
// situation are paid. The T1 of a resident of Ontario credits the Quebec tax withheld with the federal one (line 43700, box E of the
// RL-1), and the overpayment of the T2204 (line 45000): the Quebec tax that the employer withheld comes back with the federal refund. A
// negative balance is a refund. The trace follows the lines of the reference cases (withholding.*, settlement.*, instalments.*).
public sealed record OntarioCommuterCashFlow
{
    public OntarioCommuterCashFlow(OntarioCommuterCashFlowParameters parameters, PayrollWithholdings withholdings, OntarioCommuterTaxesAndContributions taxes)
    {
        Parameters = parameters ?? throw new DomainException("The cash flow of the reverse case needs its parameters.");
        Withholdings = withholdings ?? throw new DomainException("The cash flow of the reverse case needs the withholdings of its employer.");
        Taxes = taxes ?? throw new DomainException("The cash flow of the reverse case needs its taxes and contributions.");
        if (withholdings.Employer != Province.Quebec)
            throw new DomainException("The withholdings of the reverse case are not those of an employer in Quebec.");
        if (withholdings.EmploymentIncome != taxes.Federal.EmploymentIncome)
            throw new DomainException("The withholdings and the taxes of the reverse case were not computed on the same employment income.");
    }

    public OntarioCommuterCashFlowParameters Parameters { get; }

    public PayrollWithholdings Withholdings { get; }

    public OntarioCommuterTaxesAndContributions Taxes { get; }

    // Line 43700 of the T1: the federal and the Quebec tax withheld.
    public Money TaxWithheld => Withholdings.Total;

    // The net tax payable of the year: line 43500, the federal and the Ontario tax, less the tax withheld and the overpayment of EI and
    // of the QPIP of the T2204 (line 45000).
    public Money FederalNetTaxPayable => Taxes.IncomeTax - TaxWithheld - Taxes.Contributions.Overpayment;

    public Money FederalInstalment => Parameters.FederalInstalments.EachFor(FederalNetTaxPayable);

    // Line 167 of the T1 of a resident of Ontario (line 43500 less line 48200, the instalments of line 47600 included).
    public Money FederalBalance => FederalNetTaxPayable - Parameters.FederalInstalments.TotalFor(FederalNetTaxPayable);

    // The federal instalments due, none when the net tax does not require them.
    public IReadOnlyList<DateOnly> FederalInstalmentDueDates =>
        Parameters.FederalInstalments.AreRequiredFor(FederalNetTaxPayable) ? Parameters.FederalInstalments.DueDates : [];

    public ComputationTrace Trace => Withholdings.Trace.Then(new ComputationTrace(
    [
        new(QuebecCommuterCashFlow.TaxWithheldLine, "Impôt total retenu", FederalIncomeTax.Form, "43700 (case 22 du T4 et case E du relevé 1)", TaxWithheld),
        new(QuebecCommuterCashFlow.FederalInstalmentLine, "Acompte provisionnel fédéral de chaque trimestre", QuebecCommuterCashFlow.CraInstalmentsForm, $"« Impôt net à payer en {Parameters.Year} »", FederalInstalment),
        new(QuebecCommuterCashFlow.FederalBalanceLine, "Solde dû (positif) ou remboursement (négatif) de la déclaration fédérale", FederalIncomeTax.Form, "167 (puis 48400 ou 48500)", FederalBalance),
    ]));
}
