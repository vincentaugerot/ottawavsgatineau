namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario low-income individuals and families tax credit (LIFT) of one year (data/<year>/ontario/income-tax.json,
// $.lowIncomeTaxCredit): its maximum, limited to a rate of the employment income, reduced at its rate on the adjusted net income
// above a threshold (ON428-A). A person without spouse fills part A, on the individual threshold only; the family threshold is that
// of part B, for a couple.
public sealed record LowIncomeTaxCredit
{
    public LowIncomeTaxCredit(Money maximum, Rate employmentIncomeRate, Rate reductionRate, Money individualThreshold, Money familyThreshold)
    {
        if (maximum is null || maximum < Money.Zero)
            throw new DomainException($"The maximum of the low-income tax credit, {maximum}, is missing or negative.");
        if (individualThreshold is null || individualThreshold < Money.Zero)
            throw new DomainException($"The individual threshold of the low-income tax credit, {individualThreshold}, is missing or negative.");
        if (familyThreshold is null || familyThreshold < individualThreshold)
            throw new DomainException($"The family threshold of the low-income tax credit, {familyThreshold}, is missing or below the individual one, {individualThreshold}.");

        Maximum = maximum;
        EmploymentIncomeRate = employmentIncomeRate ?? throw new DomainException("The low-income tax credit needs the rate of the employment income.");
        ReductionRate = reductionRate ?? throw new DomainException("The low-income tax credit needs the rate of its reduction.");
        IndividualThreshold = individualThreshold;
        FamilyThreshold = familyThreshold;
    }

    public Money Maximum { get; }

    public Rate EmploymentIncomeRate { get; }

    public Rate ReductionRate { get; }

    public Money IndividualThreshold { get; }

    public Money FamilyThreshold { get; }

    // The maximum credit allowed for this employment income (lines 1 to 5): the lesser of the rate of the income and the maximum.
    public Money MaximumFor(Money employmentIncome)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");

        return Money.Min(Maximum, EmploymentIncomeRate.Of(employmentIncome));
    }

    // The reduction of a person without spouse for this adjusted net income (part A, lines 15 to 19): the rate of the income above
    // the individual threshold, never negative.
    public Money ReductionFor(Money adjustedNetIncome)
    {
        if (adjustedNetIncome is null)
            throw new DomainException("The reduction of the low-income tax credit needs the adjusted net income.");

        return ReductionRate.Of((adjustedNetIncome - IndividualThreshold).AtLeastZero());
    }

    // The reduction of an adult of a couple for its adjusted net income and that of the family, both spouses (part B, lines 29 to 40):
    // the rate of the higher of the income of the adult above the individual threshold and of that of the family above the family
    // threshold, never negative.
    public Money ReductionFor(Money adjustedNetIncome, Money familyAdjustedNetIncome)
    {
        if (adjustedNetIncome is null || familyAdjustedNetIncome is null)
            throw new DomainException("The reduction of the low-income tax credit of an adult of a couple needs its adjusted net income and that of the family.");

        var excess = Money.Max(adjustedNetIncome - IndividualThreshold, familyAdjustedNetIncome - FamilyThreshold);
        return ReductionRate.Of(excess.AtLeastZero());
    }
}
