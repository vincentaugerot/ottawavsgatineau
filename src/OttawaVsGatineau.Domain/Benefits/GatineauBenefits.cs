using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The benefits and refundable credits that a household of Gatineau receives for the payment period of a year (task 2.15;
// data/reference-cases/README.md, lines benefits.*): its adjusted family net income, that of the federal returns, the Canada child
// benefit of its children (none without children), the groceries and essentials benefit, its Quebec family income (line 275 of both
// spouses), the solidarity tax credit, the work premium, and the supplement for school supplies of its children of school age (none
// without one); the total that it receives, which adds to what is left. No Canada workers benefit: its parameters of Quebec for 2026 are
// not published (decision of the maintainer of 2026-11-25), nor the family allowance, whose amounts of January to June 2027 are not
// published (decision of the maintainer, task 2.13).
public sealed record GatineauBenefits
{
    public const string QuebecFamilyIncomeLine = "benefits.quebec-family-income";
    public const string SchoolSuppliesLine = "benefits.school-supplies";

    public GatineauBenefits(
        Money adjustedFamilyNetIncome,
        CanadaChildBenefitAmount? canadaChild,
        GroceriesBenefitAmount groceries,
        Money quebecFamilyIncome,
        SolidarityCreditAmount solidarity,
        WorkPremiumAmount workPremium,
        Money? schoolSupplies)
    {
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the benefits of a household of Gatineau, {adjustedFamilyNetIncome}, is missing or negative.");
        if (quebecFamilyIncome is null || quebecFamilyIncome < Money.Zero)
            throw new DomainException($"The Quebec family income of the benefits of a household of Gatineau, {quebecFamilyIncome}, is missing or negative.");
        if (schoolSupplies is not null && (schoolSupplies <= Money.Zero || canadaChild is null))
            throw new DomainException($"The supplement for school supplies, {schoolSupplies}, is not positive or belongs to a household without children.");
        if (solidarity is not null && workPremium is not null && solidarity.Couple != workPremium.Couple)
            throw new DomainException("The solidarity tax credit and the work premium of a household of Gatineau are not of the same situation, a couple or an adult alone.");

        AdjustedFamilyNetIncome = adjustedFamilyNetIncome;
        CanadaChild = canadaChild;
        Groceries = groceries ?? throw new DomainException("The benefits of a household of Gatineau need its groceries and essentials benefit.");
        QuebecFamilyIncome = quebecFamilyIncome;
        Solidarity = solidarity ?? throw new DomainException("The benefits of a household of Gatineau need its solidarity tax credit.");
        WorkPremium = workPremium ?? throw new DomainException("The benefits of a household of Gatineau need its work premium.");
        SchoolSupplies = schoolSupplies;
    }

    public Money AdjustedFamilyNetIncome { get; }

    // The Canada child benefit; null without children.
    public CanadaChildBenefitAmount? CanadaChild { get; }

    public GroceriesBenefitAmount Groceries { get; }

    public Money QuebecFamilyIncome { get; }

    public SolidarityCreditAmount Solidarity { get; }

    public WorkPremiumAmount WorkPremium { get; }

    // The supplement for school supplies; null without a child of its ages.
    public Money? SchoolSupplies { get; }

    // Every benefit and refundable credit that the household receives.
    public Money Total =>
        (CanadaChild?.Benefit ?? Money.Zero) + Groceries.Benefit + Solidarity.Credit + WorkPremium.Credit + (SchoolSupplies ?? Money.Zero);

    public ComputationTrace Trace => new ComputationTrace(
        [new ComputationStep(OttawaBenefits.AdjustedFamilyNetIncomeLine, OttawaBenefits.AdjustedFamilyNetIncomeLabel, null, null, AdjustedFamilyNetIncome)])
        .Then(CanadaChild?.Trace ?? ComputationTrace.Empty)
        .Then(Groceries.Trace)
        .Then(new ComputationTrace(
        [
            new ComputationStep(
                QuebecFamilyIncomeLine, "Revenu familial du Québec", WorkPremiumAmount.Form, Solidarity.Couple ? "partie C, ligne 54" : "partie C, ligne 54 (ligne 52)", QuebecFamilyIncome),
        ]))
        .Then(Solidarity.Trace)
        .Then(WorkPremium.Trace)
        .Then(new ComputationTrace(SchoolSupplies is { } supplies
            ? [new ComputationStep(SchoolSuppliesLine, "Supplément pour l'achat de fournitures scolaires", null, null, supplies)]
            : []))
        .Then(new ComputationTrace([new ComputationStep(OttawaBenefits.TotalLine, OttawaBenefits.TotalLabel, null, null, Total)]));
}
