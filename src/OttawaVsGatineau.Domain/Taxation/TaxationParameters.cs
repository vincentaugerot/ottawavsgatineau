namespace OttawaVsGatineau.Domain.Taxation;

// The taxes and contributions of one year on both sides of the river (task 3.5): the parameters of the payroll contributions of each
// situation, an employee of its own province and an employee of the other side (the commuter of Gatineau, the reverse case), of the
// three income taxes, of the cash flow of each commuter, of a couple and of the dependants, and the sales taxes on the household basket
// (task 3.9), every one of the same year. The household
// budget of a year holds it whole (HouseholdBudget, through CitedTaxation), so that a new part of the taxes adds a field here and the
// budget keeps its shape.
public sealed record TaxationParameters
{
    public TaxationParameters(
        int year,
        FederalPayrollParameters federalPayroll,
        FederalIncomeTaxParameters federalIncomeTax,
        OntarioIncomeTaxParameters ontarioIncomeTax,
        QuebecPayrollParameters quebecPayroll,
        QuebecIncomeTaxParameters quebecIncomeTax,
        QuebecCommuterPayrollParameters quebecCommuterPayroll,
        OntarioCommuterPayrollParameters ontarioCommuterPayroll,
        QuebecCommuterCashFlowParameters quebecCommuterCashFlow,
        OntarioCommuterCashFlowParameters ontarioCommuterCashFlow,
        CoupleParameters couple,
        DependantParameters dependants,
        SalesTaxParameters salesTax)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of the taxes and contributions is not between 2000 and 2099.");

        Year = year;
        FederalPayroll = federalPayroll ?? throw Missing("the federal payroll parameters");
        FederalIncomeTax = federalIncomeTax ?? throw Missing("the federal income tax parameters");
        OntarioIncomeTax = ontarioIncomeTax ?? throw Missing("the Ontario income tax parameters");
        QuebecPayroll = quebecPayroll ?? throw Missing("the Quebec payroll parameters");
        QuebecIncomeTax = quebecIncomeTax ?? throw Missing("the Quebec income tax parameters");
        QuebecCommuterPayroll = quebecCommuterPayroll ?? throw Missing("the payroll parameters of the commuter of Gatineau");
        OntarioCommuterPayroll = ontarioCommuterPayroll ?? throw Missing("the payroll parameters of the reverse case");
        QuebecCommuterCashFlow = quebecCommuterCashFlow ?? throw Missing("the parameters of the cash flow of the commuter of Gatineau");
        OntarioCommuterCashFlow = ontarioCommuterCashFlow ?? throw Missing("the parameters of the cash flow of the reverse case");
        Couple = couple ?? throw Missing("the parameters of a couple");
        Dependants = dependants ?? throw Missing("the parameters of the dependants");
        SalesTax = salesTax ?? throw Missing("the parameters of the sales taxes");

        if (new[]
            {
                federalPayroll.Year, federalIncomeTax.Year, ontarioIncomeTax.Year, quebecPayroll.Year, quebecIncomeTax.Year, quebecCommuterPayroll.Year,
                ontarioCommuterPayroll.Year, quebecCommuterCashFlow.Year, ontarioCommuterCashFlow.Year, couple.Year, dependants.Year, salesTax.Year,
            }.Any(other => other != year))
            throw new DomainException($"The parameters of the taxes and contributions are not all of the year {year}.");

        DomainException Missing(string what) => new($"The parameters of the taxes and contributions of {year} need {what}.");
    }

    public int Year { get; }

    public FederalPayrollParameters FederalPayroll { get; }

    public FederalIncomeTaxParameters FederalIncomeTax { get; }

    public OntarioIncomeTaxParameters OntarioIncomeTax { get; }

    public QuebecPayrollParameters QuebecPayroll { get; }

    public QuebecIncomeTaxParameters QuebecIncomeTax { get; }

    public QuebecCommuterPayrollParameters QuebecCommuterPayroll { get; }

    public OntarioCommuterPayrollParameters OntarioCommuterPayroll { get; }

    public QuebecCommuterCashFlowParameters QuebecCommuterCashFlow { get; }

    public OntarioCommuterCashFlowParameters OntarioCommuterCashFlow { get; }

    public CoupleParameters Couple { get; }

    public DependantParameters Dependants { get; }

    public SalesTaxParameters SalesTax { get; }
}
