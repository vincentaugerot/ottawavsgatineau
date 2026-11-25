namespace OttawaVsGatineau.Domain.Taxation;

// What the cash flow of the commuter of Gatineau reads for one year (task 2.5): the withholdings of its employer in Ontario, the share of
// the tax withheld outside Quebec that line 43800 of the T1 may transfer to Quebec (data/<year>/federal/settlement.json,
// $.quebecTaxTransfer.maximumShare), the federal instalments of a resident of Quebec ($.instalments, quebecResidentThreshold), the Quebec
// instalments (data/<year>/quebec/settlement.json, $.instalments) and the date the Quebec balance is due, in the year after
// ($.balanceDueDate).
public sealed record QuebecCommuterCashFlowParameters
{
    public QuebecCommuterCashFlowParameters(
        int year,
        OntarioEmployerWithholdingParameters withholding,
        Rate quebecTaxTransferShare,
        InstalmentSchedule federalInstalments,
        InstalmentSchedule quebecInstalments,
        DateOnly quebecBalanceDueDate)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the cash flow of the commuter of Gatineau is not between 2000 and 2099.");
        Withholding = withholding ?? throw new DomainException($"The cash flow of the commuter of Gatineau of {year} needs the withholdings of its employer.");
        QuebecTaxTransferShare = quebecTaxTransferShare
            ?? throw new DomainException($"The cash flow of the commuter of Gatineau of {year} needs the share of the tax withheld transferable to Quebec.");
        FederalInstalments = federalInstalments
            ?? throw new DomainException($"The cash flow of the commuter of Gatineau of {year} needs the federal instalments.");
        QuebecInstalments = quebecInstalments
            ?? throw new DomainException($"The cash flow of the commuter of Gatineau of {year} needs the Quebec instalments.");
        if (withholding.Year != year)
            throw new DomainException($"The withholdings of the cash flow of the commuter of Gatineau are not of the year {year}.");
        if (federalInstalments.DueDates[0].Year != year || quebecInstalments.DueDates[0].Year != year)
            throw new DomainException($"The instalments of the cash flow of the commuter of Gatineau are not due in the year {year}.");
        if (quebecBalanceDueDate.Year <= year)
            throw new DomainException($"The Quebec balance of the year {year} is due on {quebecBalanceDueDate:yyyy-MM-dd}, not after the year.");

        Year = year;
        QuebecBalanceDueDate = quebecBalanceDueDate;
    }

    public int Year { get; }

    public OntarioEmployerWithholdingParameters Withholding { get; }

    public Rate QuebecTaxTransferShare { get; }

    public InstalmentSchedule FederalInstalments { get; }

    public InstalmentSchedule QuebecInstalments { get; }

    public DateOnly QuebecBalanceDueDate { get; }

    // The cash flow of the year of these taxes and contributions, the employment income paid in that many equal pays.
    public QuebecCommuterCashFlow CashFlowOf(QuebecCommuterTaxesAndContributions taxes, int payPeriods)
    {
        if (taxes is null)
            throw new DomainException("The cash flow of the commuter of Gatineau needs its taxes and contributions.");
        return new QuebecCommuterCashFlow(this, PayWithholding.ByOntarioEmployer(Withholding, taxes.Federal.EmploymentIncome, payPeriods), taxes);
    }
}
