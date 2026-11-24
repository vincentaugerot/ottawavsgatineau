namespace OttawaVsGatineau.Domain.Taxation;

// The deduction for workers of the Quebec income tax (data/<year>/quebec/income-tax.json, $.workerDeduction): a rate of the eligible
// work income, up to a maximum (grille de calcul 201, then line 201 of the TP-1).
public sealed record WorkerDeduction
{
    public WorkerDeduction(Rate rate, Money maximum)
    {
        Rate = rate ?? throw new DomainException("The deduction for workers needs its rate.");
        if (maximum is null || maximum < Money.Zero)
            throw new DomainException($"The maximum of the deduction for workers, {maximum}, is missing or negative.");

        Maximum = maximum;
    }

    public Rate Rate { get; }

    public Money Maximum { get; }

    // The deduction for this eligible work income, the employment income of an employee (grille 201, line 1): the lesser of its rate of
    // the income and of the maximum (lines 8 and 9).
    public Money For(Money workIncome)
    {
        if (workIncome is null || workIncome < Money.Zero)
            throw new DomainException($"The work income of the deduction for workers, {workIncome}, is missing or negative.");

        return Money.Min(Rate.Of(workIncome), Maximum);
    }
}
