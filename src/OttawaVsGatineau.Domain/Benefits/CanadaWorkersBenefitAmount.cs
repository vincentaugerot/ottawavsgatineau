using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The basic Canada workers benefit of a household of Ottawa for a tax year (data/reference-cases/README.md, lines benefits.workers.*;
// schedule 6 of the T1): the working income of the family, its adjusted net income, the benefit before its reduction, the reduction,
// and the benefit, never negative.
public sealed record CanadaWorkersBenefitAmount
{
    public const string WorkingIncomeLine = "benefits.workers.working-income";
    public const string AdjustedNetIncomeLine = "benefits.workers.adjusted-net-income";
    public const string PhaseInLine = "benefits.workers.phase-in";
    public const string ReductionLine = "benefits.workers.reduction";
    public const string BenefitLine = "benefits.workers.benefit";

    // Schedule 6 of the T1, outside Quebec (5000-S6).
    public const string Form = "t1-schedule-6";

    public CanadaWorkersBenefitAmount(Money workingIncome, Money adjustedNetIncome, Money phaseIn, Money reduction)
    {
        WorkingIncome = NotNegative(workingIncome, "working income");
        AdjustedNetIncome = NotNegative(adjustedNetIncome, "adjusted net income");
        PhaseIn = NotNegative(phaseIn, "benefit before its reduction");
        Reduction = NotNegative(reduction, "reduction");
    }

    public Money WorkingIncome { get; }

    public Money AdjustedNetIncome { get; }

    public Money PhaseIn { get; }

    public Money Reduction { get; }

    public Money Benefit => (PhaseIn - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(WorkingIncomeLine, "Revenu de travail familial de l'ACT", Form, "étape 1, partie A, ligne 6 (puis ligne 16)", WorkingIncome),
        new ComputationStep(AdjustedNetIncomeLine, "Revenu familial net rajusté de l'ACT", Form, "étape 1, partie B, ligne 15 (puis ligne 23)", AdjustedNetIncome),
        new ComputationStep(PhaseInLine, "ACT de base avant la réduction", Form, "étape 2, lignes 16 à 22", PhaseIn),
        new ComputationStep(ReductionLine, "Réduction de l'ACT selon le revenu familial net rajusté", Form, "étape 2, lignes 23 à 27", Reduction),
        new ComputationStep(BenefitLine, "Allocation canadienne pour les travailleurs de base", Form, "étape 2, ligne 28 (puis T1, ligne 45300)", Benefit),
    ]);

    private static Money NotNegative(Money amount, string what) =>
        amount is not null && amount >= Money.Zero
            ? amount
            : throw new DomainException($"The {what} of the Canada workers benefit, {amount}, is missing or negative.");
}
