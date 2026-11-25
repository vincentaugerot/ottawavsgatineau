namespace OttawaVsGatineau.Domain.Taxation;

// The income tax that an employer withholds on the pays of one year (task 2.5), from PayWithholding: the province of the employer, the
// employment income paid in equal pays, their number, the federal tax and the tax of the province withheld on all of them, and their
// trace under the line identifiers of the reference cases (withholding.*). An employer in Ontario withholds the Ontario tax (T4127,
// factor T2), an employer in Quebec the Quebec tax (TP-1015.F).
public sealed record PayrollWithholdings
{
    public const string FederalTaxLine = "withholding.federal-tax";
    public const string OntarioTaxLine = "withholding.ontario-tax";
    public const string QuebecTaxLine = "withholding.quebec-tax";

    // Page 24 of the T4127, step 6, which gives the withholding of each pay.
    public const string T4127Form = "t4127-page-24";

    // The TP-1015.F, formulas of the withholdings of Revenu Québec.
    public const string Tp1015fForm = "tp1015f";

    public PayrollWithholdings(Province employer, Money employmentIncome, int payPeriods, Money federalTax, Money provincialTax)
    {
        if (!Enum.IsDefined(employer))
            throw new DomainException($"The province of the employer of the withholdings, {(int)employer}, is not a province.");
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income of the withholdings, {employmentIncome}, is missing or negative.");
        if (payPeriods < 1)
            throw new DomainException($"The withholdings need one pay at least, not {payPeriods}.");
        if (federalTax is null || federalTax < Money.Zero)
            throw new DomainException($"The federal tax withheld, {federalTax}, is missing or negative.");
        if (provincialTax is null || provincialTax < Money.Zero)
            throw new DomainException($"The provincial tax withheld, {provincialTax}, is missing or negative.");

        Employer = employer;
        EmploymentIncome = employmentIncome;
        PayPeriods = payPeriods;
        FederalTax = federalTax;
        ProvincialTax = provincialTax;
    }

    public Province Employer { get; }

    public Money EmploymentIncome { get; }

    public int PayPeriods { get; }

    // The federal tax withheld on every pay of the year.
    public Money FederalTax { get; }

    // The tax of the province of the employer withheld on every pay of the year: of Ontario or of Quebec.
    public Money ProvincialTax { get; }

    // The income tax withheld in all, line 43700 of the T1 (box 22 of the T4, with box E of the RL-1 for an employer in Quebec).
    public Money Total => FederalTax + ProvincialTax;

    public ComputationTrace Trace => Employer == Province.Ontario
        ? new(
        [
            new(FederalTaxLine, "Impôt fédéral retenu sur la paie", T4127Form, $"étape 6, T = [(T1 + T2) / P] + L, formule générale de T1, {PayPeriods} paies", FederalTax),
            new(OntarioTaxLine, "Impôt de l'Ontario retenu sur la paie", T4127Form, $"étape 6, T = [(T1 + T2) / P] + L, facteur T2 de l'Ontario, {PayPeriods} paies", ProvincialTax),
        ])
        : new(
        [
            new(FederalTaxLine, "Impôt fédéral retenu sur la paie", T4127Form, $"étape 6, T = (T1 / P) + L des employés du Québec, {PayPeriods} paies", FederalTax),
            new(QuebecTaxLine, "Impôt du Québec retenu sur la paie", Tp1015fForm, $"partie 2.1.1, étapes 1 à 3, A = (Y ÷ P) + L, {PayPeriods} paies", ProvincialTax),
        ]);
}
