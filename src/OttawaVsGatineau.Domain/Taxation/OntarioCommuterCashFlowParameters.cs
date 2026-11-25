namespace OttawaVsGatineau.Domain.Taxation;

// What the cash flow of the reverse case reads for one year (task 2.5): the withholdings of its employer in Quebec and the federal
// instalments of a resident outside Quebec (data/<year>/federal/settlement.json, $.instalments, otherResidentThreshold).
public sealed record OntarioCommuterCashFlowParameters
{
    public OntarioCommuterCashFlowParameters(int year, QuebecEmployerWithholdingParameters withholding, InstalmentSchedule federalInstalments)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the cash flow of the reverse case is not between 2000 and 2099.");
        Withholding = withholding ?? throw new DomainException($"The cash flow of the reverse case of {year} needs the withholdings of its employer.");
        FederalInstalments = federalInstalments
            ?? throw new DomainException($"The cash flow of the reverse case of {year} needs the federal instalments.");
        if (withholding.Year != year)
            throw new DomainException($"The withholdings of the cash flow of the reverse case are not of the year {year}.");
        if (federalInstalments.DueDates[0].Year != year)
            throw new DomainException($"The instalments of the cash flow of the reverse case are not due in the year {year}.");

        Year = year;
    }

    public int Year { get; }

    public QuebecEmployerWithholdingParameters Withholding { get; }

    public InstalmentSchedule FederalInstalments { get; }

    // The cash flow of the year of these taxes and contributions, the employment income paid in that many equal pays.
    public OntarioCommuterCashFlow CashFlowOf(OntarioCommuterTaxesAndContributions taxes, int payPeriods)
    {
        if (taxes is null)
            throw new DomainException("The cash flow of the reverse case needs its taxes and contributions.");
        return new OntarioCommuterCashFlow(this, PayWithholding.ByQuebecEmployer(Withholding, taxes.Federal.EmploymentIncome, payPeriods), taxes);
    }
}
