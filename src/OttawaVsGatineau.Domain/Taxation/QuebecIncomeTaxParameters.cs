namespace OttawaVsGatineau.Domain.Taxation;

// The Quebec income tax parameters of one year (data/<year>/quebec/income-tax.json): the brackets, the rate of the non-refundable
// credits, the basic personal amount, the deduction for workers and the amount for a person living alone.
public sealed record QuebecIncomeTaxParameters
{
    public QuebecIncomeTaxParameters(
        int year,
        BracketSchedule brackets,
        Rate nonRefundableCreditRate,
        Money basicPersonalAmount,
        WorkerDeduction workerDeduction,
        LivingAloneAmount livingAloneAmount)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of Quebec income tax parameters is not between 2000 and 2099.");
        if (basicPersonalAmount is null || basicPersonalAmount < Money.Zero)
            throw new DomainException($"The Quebec basic personal amount of {year}, {basicPersonalAmount}, is missing or negative.");

        Year = year;
        Brackets = brackets ?? throw new DomainException($"The Quebec income tax parameters of {year} need their brackets.");
        NonRefundableCreditRate = nonRefundableCreditRate
            ?? throw new DomainException($"The Quebec income tax parameters of {year} need the rate of the non-refundable credits.");
        BasicPersonalAmount = basicPersonalAmount;
        WorkerDeduction = workerDeduction
            ?? throw new DomainException($"The Quebec income tax parameters of {year} need the deduction for workers.");
        LivingAloneAmount = livingAloneAmount
            ?? throw new DomainException($"The Quebec income tax parameters of {year} need the amount for a person living alone.");
    }

    public int Year { get; }

    public BracketSchedule Brackets { get; }

    public Rate NonRefundableCreditRate { get; }

    public Money BasicPersonalAmount { get; }

    public WorkerDeduction WorkerDeduction { get; }

    public LivingAloneAmount LivingAloneAmount { get; }

    // The Quebec income tax of a resident of Quebec under 65, without spouse, who lives alone, whose only income is this employment
    // income for the whole year, with these contributions withheld on it, as the TP-1 computes it: the deduction for workers (201) and
    // the deduction of the QPP contributions (248) give the net income (275), which is also the taxable income (299); the tax on it by
    // the brackets (grille 401, then 401); the basic personal amount (350) and the amount for a person living alone on the net income
    // (361, schedule B) make the credit amounts (377), at the rate of the credits (377.1, then 399); the tax after the credits (413,
    // then 430 and 432), never negative. The contribution to the health services fund (446) is nil without income other than
    // employment income, and the premium of the prescription drug insurance plan (447) nil for an employee covered by the group plan
    // of the employer for the whole year (data/reference-cases/README.md and the worksheets of the cases).
    public QuebecIncomeTax TaxOn(Money employmentIncome, QuebecPayrollContributions contributions) =>
        TaxOn(employmentIncome, contributions?.QuebecAmounts!);

    // The same Quebec income tax on the amounts that the TP-1 takes from the payroll contributions, whatever the province of
    // employment (task 2.4): the deduction of line 248, of the QPP or of the CPP, and the QPIP premium of line 439 that an employment
    // outside Quebec adds to line 450.
    public QuebecIncomeTax TaxOn(Money employmentIncome, QuebecContributionAmounts contributions) => Compute(employmentIncome, contributions, livesAlone: true);

    // The same Quebec income tax of an adult of a couple (task 2.8), who does not live alone: no amount for a person living alone
    // (schedule B, line 20), and no transfer of credits yet, which QuebecIncomeTax.WithSpouseTransfers settles with the tax of the
    // other adult.
    public QuebecIncomeTax TaxOnAdultOfACouple(Money employmentIncome, QuebecContributionAmounts contributions) =>
        Compute(employmentIncome, contributions, livesAlone: false);

    private QuebecIncomeTax Compute(Money employmentIncome, QuebecContributionAmounts contributions, bool livesAlone)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");
        if (contributions is null)
            throw new DomainException("The Quebec income tax needs the payroll contributions of the employment income.");

        var workerDeduction = WorkerDeduction.For(employmentIncome);
        var pensionDeduction = contributions.PensionDeduction.Amount;
        if (workerDeduction + pensionDeduction > employmentIncome)
            throw new DomainException($"The deductions for workers, {workerDeduction}, and of the pension contributions, {pensionDeduction}, are above the employment income, {employmentIncome}.");

        var netIncome = employmentIncome - workerDeduction - pensionDeduction;
        var livingAloneAmount = livesAlone ? LivingAloneAmount.For(netIncome) : Money.Zero;

        return new QuebecIncomeTax(
            employmentIncome,
            workerDeduction,
            contributions,
            Brackets.TaxOn(netIncome),
            BasicPersonalAmount,
            livesAlone ? LivingAloneAmount.ReductionFor(netIncome) : Money.Zero,
            livingAloneAmount,
            NonRefundableCreditRate.Of(BasicPersonalAmount + livingAloneAmount),
            livesAlone ? null : Money.Zero);
    }
}
