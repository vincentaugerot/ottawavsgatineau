namespace OttawaVsGatineau.Domain.Taxation;

// The Quebec income tax of a resident of Quebec for one year, from QuebecIncomeTaxParameters.TaxOn: each amount of the TP-1 and of its
// schedules it goes through, and their trace under the line identifiers of the reference cases (data/reference-cases/README.md). It reads
// the amounts of the payroll contributions in their common form, QuebecContributionAmounts (task 2.4): the deduction of the QPP from
// schedule U, or that of the CPP from the form LE-35, and for an employment outside Quebec the QPIP premium of schedule R (line 439).
public sealed record QuebecIncomeTax
{
    public const string EmploymentIncomeLine = "quebec.employment-income";
    public const string WorkerDeductionLine = "quebec.worker-deduction";
    public const string QppDeductionLine = "quebec.qpp-deduction";
    public const string CppDeductionLine = "quebec.cpp-deduction";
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
    public const string OutsideQuebecQpipPremiumLine = "qpip.outside-quebec-premium";
    public const string TaxLine = "quebec.tax";

    public const string Form = "tp1";

    public const string GridsForm = "tp1-grids";

    public const string ScheduleBForm = "tp1-schedule-b";

    public const string ScheduleUForm = "tp1-schedule-u";

    // The form LE-35 of a resident of Quebec who contributed to the CPP, whose part 1.4 gives the deduction of line 248.
    public const string Le35Form = "le35";

    // Schedule R of the TP-1, whose part B computes the QPIP premium payable on an employment income outside Quebec.
    public const string ScheduleRForm = "tp1-schedule-r";

    public QuebecIncomeTax(
        Money employmentIncome,
        Money workerDeduction,
        QuebecContributionAmounts contributions,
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

        Contributions = contributions ?? throw new DomainException("The Quebec income tax needs the amounts of the payroll contributions.");
        if (workerDeduction + contributions.PensionDeduction.Amount > employmentIncome)
            throw new DomainException($"The deductions for workers, {workerDeduction}, and of the pension contributions, {contributions.PensionDeduction.Amount}, are above the employment income, {employmentIncome}.");

        EmploymentIncome = employmentIncome;
        WorkerDeduction = workerDeduction;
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

    // The amounts of lines 248 and, for an employment outside Quebec, 439.
    public QuebecContributionAmounts Contributions { get; }

    // Line 248: schedule U, part B, line 23 for the QPP, or the form LE-35, part 1.4, line 79 for the CPP.
    public Money PensionDeduction => Contributions.PensionDeduction.Amount;

    // Line 275: the employment income less both deductions (line 254), without any other.
    public Money NetIncome => EmploymentIncome - WorkerDeduction - PensionDeduction;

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

    // Line 439: the QPIP premium payable on an employment income outside Quebec (schedule R, part B, line 44), nil otherwise.
    public Money OutsideQuebecQpipPremium => Contributions.OutsideQuebecQpipPremiumAmount;

    // Line 446: nil without income other than employment income.
    public Money HealthServicesFund => Money.Zero;

    // Line 447: nil for an employee covered by the group plan of the employer for the whole year.
    public Money DrugInsurancePremium => Money.Zero;

    // Line 450: the tax after the credits plus the QPIP premium of line 439 and both contributions.
    public Money Tax => TaxAfterCredits + OutsideQuebecQpipPremium + HealthServicesFund + DrugInsurancePremium;

    public ComputationTrace Trace => new(
    [
        new(EmploymentIncomeLine, "Revenus d'emploi du Québec", Form, "101", EmploymentIncome),
        new(WorkerDeductionLine, "Déduction pour travailleur", GridsForm, "grille 201, lignes 1 à 9 (puis TP-1, 201)", WorkerDeduction),
        Contributions.PensionDeduction,
        new(NetIncomeLine, "Revenu net du Québec", Form, "275", NetIncome),
        new(TaxableIncomeLine, "Revenu imposable du Québec", Form, "299", TaxableIncome),
        new(TaxOnTaxableIncomeLine, "Impôt du Québec sur le revenu imposable", GridsForm, "grille 401, ligne 8 (puis TP-1, 401)", TaxOnTaxableIncome),
        new(BasicPersonalAmountLine, "Montant personnel de base du Québec", Form, "350", BasicPersonalAmount),
        new(LivingAloneReductionLine, "Réduction du montant pour personne vivant seule selon le revenu familial", ScheduleBForm, "partie B, ligne 31", LivingAloneReduction),
        new(LivingAloneAmountLine, "Montant pour personne vivant seule", ScheduleBForm, "partie B, ligne 32 (puis 34 et TP-1, 361)", LivingAloneAmount),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables du Québec", Form, "377", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables du Québec", Form, "377.1 (puis 399)", NonRefundableCredits),
        new(TaxAfterCreditsLine, "Impôt du Québec après les crédits non remboursables", Form, "413 (puis 430 et 432)", TaxAfterCredits),
        .. Contributions.OutsideQuebecQpipPremium is { } outsideQuebecQpipPremium ? [outsideQuebecQpipPremium] : Array.Empty<ComputationStep>(),
        new(HealthServicesFundLine, "Cotisation au Fonds des services de santé", Form, "446", HealthServicesFund),
        new(DrugInsurancePremiumLine, "Cotisation au régime d'assurance médicaments du Québec", Form, "447", DrugInsurancePremium),
        new(TaxLine, "Impôt et cotisations du Québec", Form, "450", Tax),
    ]);
}
