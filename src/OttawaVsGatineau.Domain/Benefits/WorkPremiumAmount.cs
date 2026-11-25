using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The work premium of a household of Gatineau for a tax year (data/reference-cases/README.md, lines benefits.work-premium.*; schedule P
// of the TP-1): whether it is a couple, whose work income adds that of both spouses, its work income, the premium before its reduction,
// the reduction on its family income, and the credit, never negative.
public sealed record WorkPremiumAmount
{
    public const string WorkIncomeLine = "benefits.work-premium.work-income";
    public const string BeforeReductionLine = "benefits.work-premium.before-reduction";
    public const string ReductionLine = "benefits.work-premium.reduction";
    public const string CreditLine = "benefits.work-premium.credit";

    // Schedule P of the TP-1, the work premium.
    public const string Form = "tp1-schedule-p";

    public WorkPremiumAmount(bool couple, Money workIncome, Money beforeReduction, Money reduction)
    {
        if (workIncome is null || workIncome < Money.Zero)
            throw new DomainException($"The work income of the work premium, {workIncome}, is missing or negative.");
        if (beforeReduction is null || beforeReduction < Money.Zero)
            throw new DomainException($"The work premium before its reduction, {beforeReduction}, is missing or negative.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the work premium, {reduction}, is missing or negative.");

        Couple = couple;
        WorkIncome = workIncome;
        BeforeReduction = beforeReduction;
        Reduction = reduction;
    }

    public bool Couple { get; }

    public Money WorkIncome { get; }

    public Money BeforeReduction { get; }

    public Money Reduction { get; }

    public Money Credit => (BeforeReduction - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(WorkIncomeLine, "Revenu de travail de la prime au travail", Form, Couple ? "partie A, lignes 29 et 49 (puis partie E, ligne 64)" : "partie A, ligne 29 (puis partie E, ligne 64)", WorkIncome),
        new ComputationStep(BeforeReductionLine, "Prime au travail avant la réduction", Form, "partie E, lignes 64 à 76", BeforeReduction),
        new ComputationStep(ReductionLine, "Réduction de la prime au travail selon le revenu familial", Form, "partie E, lignes 78 à 83", Reduction),
        new ComputationStep(CreditLine, "Crédit d'impôt relatif à la prime au travail", Form, "partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456)", Credit),
    ]);
}
