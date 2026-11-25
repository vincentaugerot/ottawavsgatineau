namespace OttawaVsGatineau.Domain.Taxation;

// The Quebec income tax of a resident of Quebec for one year, from QuebecIncomeTaxParameters.TaxOn: each amount of the TP-1 and of its
// schedules it goes through, and their trace under the line identifiers of the reference cases (data/reference-cases/README.md). It reads
// the amounts of the payroll contributions in their common form, QuebecContributionAmounts (task 2.4): the deduction of the QPP from
// schedule U, or that of the CPP from the form LE-35, and for an employment outside Quebec the QPIP premium of schedule R (line 439).
// An adult of a couple (task 2.8) does not live alone: its amount for a person living alone is nil (schedule B, line 20), without its
// reduction, and the unused part of the credits passes from one spouse to the other (lines 430 to 432): its line 430 may be negative,
// the adult who transfers it reports it on its line 431, the adult who receives it writes its opposite on its own, and line 432 is
// line 430 less line 431, never negative. A person alone has none of these lines.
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
    public const string TaxBeforeTransferLine = "quebec.tax-before-transfer";
    public const string SpouseTransferLine = "quebec.spouse-transfer";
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
        Money nonRefundableCredits,
        Money? spouseTransfer = null)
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

        if (spouseTransfer is not null && (livingAloneAmount != Money.Zero || livingAloneReduction != Money.Zero))
            throw new DomainException($"An adult of a couple does not live alone: its amount for a person living alone, {livingAloneAmount}, and its reduction, {livingAloneReduction}, are nil.");
        var taxBeforeTransfer = taxOnTaxableIncome - nonRefundableCredits;
        if (spouseTransfer is not null && spouseTransfer < Money.Zero && spouseTransfer != taxBeforeTransfer)
            throw new DomainException($"The adult of a couple who transfers the unused part of its credits, {spouseTransfer}, transfers its whole line 430, {taxBeforeTransfer}.");
        if (spouseTransfer is not null && spouseTransfer > Money.Zero && taxBeforeTransfer <= Money.Zero)
            throw new DomainException($"The adult of a couple whose line 430, {taxBeforeTransfer}, is not positive receives no transfer of credits, not {spouseTransfer}.");

        EmploymentIncome = employmentIncome;
        WorkerDeduction = workerDeduction;
        SpouseTransfer = spouseTransfer;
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

    // Line 431, for an adult of a couple: the negative line 430 of the adult who transfers the unused part of its credits, its opposite
    // for the adult who receives it, nil without transfer; null for a person alone.
    public Money? SpouseTransfer { get; }

    // Whether the tax is that of an adult of a couple, whose TP-1 has lines 430 to 432 apart.
    public bool OfACouple => SpouseTransfer is not null;

    // Line 413, then 430: the tax less the credits, negative when the credits are above it (the unused part of the credits).
    public Money TaxBeforeTransfer => TaxOnTaxableIncome - NonRefundableCredits;

    // Line 432: line 430 less line 431, never negative; for a person alone, line 413 never negative.
    public Money TaxAfterCredits => (TaxBeforeTransfer - (SpouseTransfer ?? Money.Zero)).AtLeastZero();

    // The Quebec income tax of both adults of a couple once the unused part of the credits transferred (TP-1, line 431; guide of the
    // TP-1, line 431): when the line 430 of one is negative and that of the other positive, the first reports it on its line 431 and
    // the other writes its opposite on its own; otherwise neither transfers anything.
    public static (QuebecIncomeTax First, QuebecIncomeTax Second) WithSpouseTransfers(QuebecIncomeTax first, QuebecIncomeTax second)
    {
        if (first is null || second is null)
            throw new DomainException("The transfer of the credits of a couple needs the Quebec income tax of both adults.");
        if (!first.OfACouple || !second.OfACouple)
            throw new DomainException("The transfer of the credits of a couple needs the Quebec income tax of two adults of a couple.");

        if (first.TaxBeforeTransfer < Money.Zero && second.TaxBeforeTransfer > Money.Zero)
            return (first.WithSpouseTransfer(first.TaxBeforeTransfer), second.WithSpouseTransfer(Money.Zero - first.TaxBeforeTransfer));
        if (second.TaxBeforeTransfer < Money.Zero && first.TaxBeforeTransfer > Money.Zero)
            return (first.WithSpouseTransfer(Money.Zero - second.TaxBeforeTransfer), second.WithSpouseTransfer(second.TaxBeforeTransfer));

        return (first.WithSpouseTransfer(Money.Zero), second.WithSpouseTransfer(Money.Zero));
    }

    private QuebecIncomeTax WithSpouseTransfer(Money spouseTransfer) => new(
        EmploymentIncome, WorkerDeduction, Contributions, TaxOnTaxableIncome, BasicPersonalAmount, LivingAloneReduction, LivingAloneAmount, NonRefundableCredits, spouseTransfer);

    // Line 439: the QPIP premium payable on an employment income outside Quebec (schedule R, part B, line 44), nil otherwise.
    public Money OutsideQuebecQpipPremium => Contributions.OutsideQuebecQpipPremiumAmount;

    // Line 446: nil without income other than employment income.
    public Money HealthServicesFund => Money.Zero;

    // Line 447: nil for an employee covered by the group plan of the employer for the whole year.
    public Money DrugInsurancePremium => Money.Zero;

    // Line 450: the tax after the credits plus the QPIP premium of line 439 and both contributions.
    public Money Tax => TaxAfterCredits + OutsideQuebecQpipPremium + HealthServicesFund + DrugInsurancePremium;

    // The lines of the credits up to line 432: those of a person alone, or those of an adult of a couple with lines 430 and 431 apart.
    private IEnumerable<ComputationStep> CreditSteps => SpouseTransfer is { } spouseTransfer
            ?
            [
                new ComputationStep(LivingAloneAmountLine, "Montant pour personne vivant seule", ScheduleBForm, "partie B, ligne 20 (puis 32, 34 et TP-1, 361)", LivingAloneAmount),
                new ComputationStep(CreditAmountsLine, "Total des montants des crédits non remboursables du Québec", Form, "377", CreditAmounts),
                new ComputationStep(NonRefundableCreditsLine, "Crédits d'impôt non remboursables du Québec", Form, "377.1 (puis 399)", NonRefundableCredits),
                new ComputationStep(TaxBeforeTransferLine, "Impôt du Québec avant le transfert entre conjoints, négatif quand les crédits non remboursables le dépassent", Form, "430 (lignes 413 et 425)", TaxBeforeTransfer),
                new ComputationStep(SpouseTransferLine, "Crédits transférés d'un conjoint à l'autre : le négatif de la ligne 430 chez l'adulte qui transfère, le montant reçu chez l'autre", Form, "431", spouseTransfer),
                new ComputationStep(TaxAfterCreditsLine, "Impôt du Québec après les crédits non remboursables", Form, "432 (ligne 430 moins ligne 431)", TaxAfterCredits),
            ]
            :
            [
                new ComputationStep(LivingAloneReductionLine, "Réduction du montant pour personne vivant seule selon le revenu familial", ScheduleBForm, "partie B, ligne 31", LivingAloneReduction),
                new ComputationStep(LivingAloneAmountLine, "Montant pour personne vivant seule", ScheduleBForm, "partie B, ligne 32 (puis 34 et TP-1, 361)", LivingAloneAmount),
                new ComputationStep(CreditAmountsLine, "Total des montants des crédits non remboursables du Québec", Form, "377", CreditAmounts),
                new ComputationStep(NonRefundableCreditsLine, "Crédits d'impôt non remboursables du Québec", Form, "377.1 (puis 399)", NonRefundableCredits),
                new ComputationStep(TaxAfterCreditsLine, "Impôt du Québec après les crédits non remboursables", Form, "413 (puis 430 et 432)", TaxAfterCredits),
            ];

    public ComputationTrace Trace => new(
    [
        new(EmploymentIncomeLine, "Revenus d'emploi du Québec", Form, "101", EmploymentIncome),
        new(WorkerDeductionLine, "Déduction pour travailleur", GridsForm, "grille 201, lignes 1 à 9 (puis TP-1, 201)", WorkerDeduction),
        Contributions.PensionDeduction,
        new(NetIncomeLine, "Revenu net du Québec", Form, "275", NetIncome),
        new(TaxableIncomeLine, "Revenu imposable du Québec", Form, "299", TaxableIncome),
        new(TaxOnTaxableIncomeLine, "Impôt du Québec sur le revenu imposable", GridsForm, "grille 401, ligne 8 (puis TP-1, 401)", TaxOnTaxableIncome),
        new(BasicPersonalAmountLine, "Montant personnel de base du Québec", Form, "350", BasicPersonalAmount),
        .. CreditSteps,
        .. Contributions.OutsideQuebecQpipPremium is { } outsideQuebecQpipPremium ? [outsideQuebecQpipPremium] : Array.Empty<ComputationStep>(),
        new(HealthServicesFundLine, "Cotisation au Fonds des services de santé", Form, "446", HealthServicesFund),
        new(DrugInsurancePremiumLine, "Cotisation au régime d'assurance médicaments du Québec", Form, "447", DrugInsurancePremium),
        new(TaxLine, "Impôt et cotisations du Québec", Form, "450", Tax),
    ]);
}
