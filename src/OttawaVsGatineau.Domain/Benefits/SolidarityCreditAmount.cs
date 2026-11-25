using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The solidarity tax credit of a household of Gatineau for a payment period (data/reference-cases/README.md, lines
// benefits.solidarity.*; schedule D of the TP-1): whether it is a couple, which chooses the part of schedule D of its QST component,
// its QST component, its housing component, the reduction on its family income, and the credit, which the floor of a single component
// may keep above the two components less the reduction.
public sealed record SolidarityCreditAmount
{
    public const string QstComponentLine = "benefits.solidarity.qst-component";
    public const string HousingComponentLine = "benefits.solidarity.housing-component";
    public const string ReductionLine = "benefits.solidarity.reduction";
    public const string CreditLine = "benefits.solidarity.credit";

    // Schedule D of the TP-1, the solidarity tax credit.
    public const string Form = "tp1-schedule-d";

    public SolidarityCreditAmount(bool couple, Money qstComponent, Money housingComponent, Money reduction, Money credit)
    {
        if (qstComponent is null || qstComponent <= Money.Zero)
            throw new DomainException($"The QST component of the solidarity tax credit, {qstComponent}, is missing or not positive.");
        if (housingComponent is null || housingComponent <= Money.Zero)
            throw new DomainException($"The housing component of the solidarity tax credit, {housingComponent}, is missing or not positive.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the solidarity tax credit, {reduction}, is missing or negative.");
        if (credit is null || credit < Money.Zero || credit > qstComponent + housingComponent)
            throw new DomainException($"The solidarity tax credit, {credit}, is missing, negative or above its two components, {qstComponent + housingComponent}.");
        if (credit < qstComponent + housingComponent - reduction)
            throw new DomainException($"The solidarity tax credit, {credit}, is below its two components less the reduction, {qstComponent + housingComponent - reduction}.");

        Couple = couple;
        QstComponent = qstComponent;
        HousingComponent = housingComponent;
        Reduction = reduction;
        Credit = credit;
    }

    public bool Couple { get; }

    public Money QstComponent { get; }

    public Money HousingComponent { get; }

    public Money Reduction { get; }

    public Money Credit { get; }

    public ComputationTrace Trace => new(
    [
        new ComputationStep(QstComponentLine, "Composante relative à la TVQ du crédit d'impôt pour solidarité", Form, Couple ? "partie B, ligne 40" : "partie A, ligne 12", QstComponent),
        new ComputationStep(HousingComponentLine, "Composante relative au logement du crédit d'impôt pour solidarité", Form, "partie A, lignes 32 et 33", HousingComponent),
        new ComputationStep(ReductionLine, "Réduction du crédit d'impôt pour solidarité selon le revenu familial", null, null, Reduction),
        new ComputationStep(CreditLine, "Crédit d'impôt pour solidarité", null, null, Credit),
    ]);
}
