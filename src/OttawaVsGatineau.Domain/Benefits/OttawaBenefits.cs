using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The benefits and refundable credits that a household of Ottawa receives for the payment period of a year (task 2.15;
// data/reference-cases/README.md, lines benefits.*): its adjusted family net income, the Canada child benefit and the Ontario child
// benefit of its children (none without children), the groceries and essentials benefit, the basic Canada workers benefit, the Ontario
// sales tax credit, and the Ontario energy and property tax credit when its rent is known (none otherwise, decision of the maintainer,
// task 2.10); the total that it receives, which adds to what is left.
public sealed record OttawaBenefits
{
    public const string AdjustedFamilyNetIncomeLine = "benefits.adjusted-family-net-income";
    public const string TotalLine = "benefits.total";

    public const string AdjustedFamilyNetIncomeLabel = "Revenu familial net rajusté des prestations de l'ARC";
    public const string TotalLabel = "Allocations et crédits remboursables reçus";

    public OttawaBenefits(
        Money adjustedFamilyNetIncome,
        CanadaChildBenefitAmount? canadaChild,
        GroceriesBenefitAmount groceries,
        CanadaWorkersBenefitAmount workers,
        OntarioChildBenefitAmount? ontarioChild,
        OntarioSalesTaxCreditAmount ontarioSalesTax,
        OntarioEnergyAndPropertyTaxCreditAmount? ontarioEnergyProperty)
    {
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the benefits of a household of Ottawa, {adjustedFamilyNetIncome}, is missing or negative.");
        if ((canadaChild is null) != (ontarioChild is null))
            throw new DomainException("A household of Ottawa with children has both the Canada child benefit and the Ontario child benefit, and one without children has neither.");

        AdjustedFamilyNetIncome = adjustedFamilyNetIncome;
        CanadaChild = canadaChild;
        Groceries = groceries ?? throw new DomainException("The benefits of a household of Ottawa need its groceries and essentials benefit.");
        Workers = workers ?? throw new DomainException("The benefits of a household of Ottawa need its Canada workers benefit.");
        OntarioChild = ontarioChild;
        OntarioSalesTax = ontarioSalesTax ?? throw new DomainException("The benefits of a household of Ottawa need its Ontario sales tax credit.");
        OntarioEnergyProperty = ontarioEnergyProperty;
    }

    public Money AdjustedFamilyNetIncome { get; }

    // The Canada child benefit; null without children.
    public CanadaChildBenefitAmount? CanadaChild { get; }

    public GroceriesBenefitAmount Groceries { get; }

    public CanadaWorkersBenefitAmount Workers { get; }

    // The Ontario child benefit; null without children.
    public OntarioChildBenefitAmount? OntarioChild { get; }

    public OntarioSalesTaxCreditAmount OntarioSalesTax { get; }

    // The Ontario energy and property tax credit; null when the rent of the household is not known.
    public OntarioEnergyAndPropertyTaxCreditAmount? OntarioEnergyProperty { get; }

    // Every benefit and refundable credit that the household receives.
    public Money Total =>
        (CanadaChild?.Benefit ?? Money.Zero) + Groceries.Benefit + Workers.Benefit + (OntarioChild?.Benefit ?? Money.Zero)
        + OntarioSalesTax.Credit + (OntarioEnergyProperty?.Credit ?? Money.Zero);

    public ComputationTrace Trace => new ComputationTrace([new ComputationStep(AdjustedFamilyNetIncomeLine, AdjustedFamilyNetIncomeLabel, null, null, AdjustedFamilyNetIncome)])
        .Then(CanadaChild?.Trace ?? ComputationTrace.Empty)
        .Then(Groceries.Trace)
        .Then(Workers.Trace)
        .Then(OntarioChild?.Trace ?? ComputationTrace.Empty)
        .Then(OntarioSalesTax.Trace)
        .Then(OntarioEnergyProperty?.Trace ?? ComputationTrace.Empty)
        .Then(new ComputationTrace([new ComputationStep(TotalLine, TotalLabel, null, null, Total)]));
}
