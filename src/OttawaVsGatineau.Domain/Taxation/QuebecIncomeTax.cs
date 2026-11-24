namespace OttawaVsGatineau.Domain.Taxation;

// The Quebec income tax of a resident of Quebec for one year, from QuebecIncomeTaxParameters.TaxOn: each amount of the TP-1 and of its
// schedules it goes through, and their trace under the line identifiers of the reference cases (data/reference-cases/README.md).
public sealed record QuebecIncomeTax
{
    public const string EmploymentIncomeLine = "quebec.employment-income";
    public const string WorkerDeductionLine = "quebec.worker-deduction";
    public const string QppDeductionLine = "quebec.qpp-deduction";
    public const string NetIncomeLine = "quebec.net-income";
    public const string TaxableIncomeLine = "quebec.taxable-income";
    public const string TaxOnTaxableIncomeLine = "quebec.tax-on-taxable-income";
    public const string BasicPersonalAmountLine = "quebec.basic-personal-amount";
    public const string LivingAloneReductionLine = "quebec.living-alone-reduction";
    public const string LivingAloneAmountLine = "quebec.living-alone-amount";
    public const string CreditAmountsLine = "quebec.credit-amounts";
    public const string NonRefundableCreditsLine = "quebec.non-refundable-credits";
    public const string TaxAfterCreditsLine = "quebec.tax-after-credits";
    public const string HealthServicesFundLine = "quebec.health-services-fund";
    public const string DrugInsurancePremiumLine = "quebec.drug-insurance-premium";
    public const string TaxLine = "quebec.tax";

    public const string Form = "tp1";

    public const string GridsForm = "tp1-grids";

    public const string ScheduleBForm = "tp1-schedule-b";

    public const string ScheduleUForm = "tp1-schedule-u";

    public QuebecIncomeTax(
        Money employmentIncome,
        Money workerDeduction,
        Money qppDeduction,
        Money taxOnTaxableIncome,
        Money basicPersonalAmount,
        Money livingAloneReduction,
        Money livingAloneAmount,
        Money nonRefundableCredits)
    {
        foreach (var (name, amount) in new[]
        {
            ("employment income", employmentIncome),
            ("deduction for workers", workerDeduction),
            ("deduction of the QPP contributions", qppDeduction),
            ("tax on the taxable income", taxOnTaxableIncome),
            ("basic personal amount", basicPersonalAmount),
            ("reduction of the amount for a person living alone", livingAloneReduction),
            ("amount for a person living alone", livingAloneAmount),
            ("non-refundable credits", nonRefundableCredits),
        })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of the Quebec income tax, {amount}, is missing or negative.");
        }

        if (workerDeduction + qppDeduction > employmentIncome)
            throw new DomainException($"The deductions for workers, {workerDeduction}, and of the QPP contributions, {qppDeduction}, are above the employment income, {employmentIncome}.");

        EmploymentIncome = employmentIncome;
        WorkerDeduction = workerDeduction;
        QppDeduction = qppDeduction;
        TaxOnTaxableIncome = taxOnTaxableIncome;
        BasicPersonalAmount = basicPersonalAmount;
        LivingAloneReduction = livingAloneReduction;
        LivingAloneAmount = livingAloneAmount;
        NonRefundableCredits = nonRefundableCredits;
    }

    // Line 101 (box A of the relevé 1).
    public Money EmploymentIncome { get; }

    // Grille 201, then line 201.
    public Money WorkerDeduction { get; }

    // Schedule U, part B, line 23, then line 248.
    public Money QppDeduction { get; }

    // Line 275: the employment income less both deductions (line 254), without any other.
    public Money NetIncome => EmploymentIncome - WorkerDeduction - QppDeduction;

    // Line 299: the net income, without any deduction of lines 276 to 297.
    public Money TaxableIncome => NetIncome;

    // Grille 401, line 8, then line 401.
    public Money TaxOnTaxableIncome { get; }

    // Line 350.
    public Money BasicPersonalAmount { get; }

    // Schedule B, part B, line 31.
    public Money LivingAloneReduction { get; }

    // Schedule B, part B, line 32, then line 361.
    public Money LivingAloneAmount { get; }

    // Line 377.
    public Money CreditAmounts => BasicPersonalAmount + LivingAloneAmount;

    // Line 377.1, then 399.
    public Money NonRefundableCredits { get; }

    // Line 413, then 430 and 432: the tax less the credits, never negative.
    public Money TaxAfterCredits => (TaxOnTaxableIncome - NonRefundableCredits).AtLeastZero();

    // Line 446: nil without income other than employment income.
    public Money HealthServicesFund => Money.Zero;

    // Line 447: nil for an employee covered by the group plan of the employer for the whole year.
    public Money DrugInsurancePremium => Money.Zero;

    // Line 450: the tax after the credits plus both contributions.
    public Money Tax => TaxAfterCredits + HealthServicesFund + DrugInsurancePremium;

    public ComputationTrace Trace => new(
    [
        new(EmploymentIncomeLine, "Revenus d'emploi du Québec", Form, "101", EmploymentIncome),
        new(WorkerDeductionLine, "Déduction pour travailleur", GridsForm, "grille 201, lignes 1 à 9 (puis TP-1, 201)", WorkerDeduction),
        new(QppDeductionLine, "Déduction pour cotisation au RRQ", ScheduleUForm, "partie B, ligne 23 (puis TP-1, 248)", QppDeduction),
        new(NetIncomeLine, "Revenu net du Québec", Form, "275", NetIncome),
        new(TaxableIncomeLine, "Revenu imposable du Québec", Form, "299", TaxableIncome),
        new(TaxOnTaxableIncomeLine, "Impôt du Québec sur le revenu imposable", GridsForm, "grille 401, ligne 8 (puis TP-1, 401)", TaxOnTaxableIncome),
        new(BasicPersonalAmountLine, "Montant personnel de base du Québec", Form, "350", BasicPersonalAmount),
        new(LivingAloneReductionLine, "Réduction du montant pour personne vivant seule selon le revenu familial", ScheduleBForm, "partie B, ligne 31", LivingAloneReduction),
        new(LivingAloneAmountLine, "Montant pour personne vivant seule", ScheduleBForm, "partie B, ligne 32 (puis 34 et TP-1, 361)", LivingAloneAmount),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables du Québec", Form, "377", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables du Québec", Form, "377.1 (puis 399)", NonRefundableCredits),
        new(TaxAfterCreditsLine, "Impôt du Québec après les crédits non remboursables", Form, "413 (puis 430 et 432)", TaxAfterCredits),
        new(HealthServicesFundLine, "Cotisation au Fonds des services de santé", Form, "446", HealthServicesFund),
        new(DrugInsurancePremiumLine, "Cotisation au régime d'assurance médicaments du Québec", Form, "447", DrugInsurancePremium),
        new(TaxLine, "Impôt et cotisations du Québec", Form, "450", Tax),
    ]);
}
