using System.Globalization;

namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario tax reduction of one year (data/<year>/ontario/income-tax.json, $.taxReduction) for a person without dependants: its
// basic amount, multiplied by its multiplier (ON428, part C, lines 74 to 78; T4127, formula S, with Y zero). The adult who claims the
// reduction for its dependent children adds their part to the basic amount before the multiplier (task 2.14).
public sealed record OntarioTaxReduction
{
    public OntarioTaxReduction(Money basicAmount, decimal multiplier)
    {
        if (basicAmount is null || basicAmount < Money.Zero)
            throw new DomainException($"The basic amount of the Ontario tax reduction, {basicAmount}, is missing or negative.");
        if (multiplier <= 0m)
            throw new DomainException($"The multiplier of the Ontario tax reduction, {multiplier.ToString(CultureInfo.InvariantCulture)}, is not positive.");

        BasicAmount = basicAmount;
        Multiplier = multiplier;
    }

    public Money BasicAmount { get; }

    public decimal Multiplier { get; }

    // The multiplied amount of line 78, rounded to the cent.
    public Money Amount => Money.RoundedToCentHalfUp(BasicAmount.Amount * Multiplier);

    // The reduction of the Ontario tax before it (line 73, the basic tax plus the surtax): the multiplied amount less that tax, never
    // negative, and never above that tax (lines 79 and 80).
    public Money For(Money taxBeforeReduction)
    {
        if (taxBeforeReduction is null || taxBeforeReduction < Money.Zero)
            throw new DomainException($"The Ontario tax before the reduction, {taxBeforeReduction}, is missing or negative.");

        return Money.Min(taxBeforeReduction, (Amount - taxBeforeReduction).AtLeastZero());
    }

    // The same reduction of the adult who claims it for its dependent children (task 2.14): the part for its children (line 75,
    // OntarioDependantChildReduction) added to the basic amount (line 76) before the multiplier (line 77).
    public Money For(Money taxBeforeReduction, Money dependantChildrenAmount)
    {
        if (taxBeforeReduction is null || taxBeforeReduction < Money.Zero)
            throw new DomainException($"The Ontario tax before the reduction, {taxBeforeReduction}, is missing or negative.");
        if (dependantChildrenAmount is null || dependantChildrenAmount < Money.Zero)
            throw new DomainException($"The part of the Ontario tax reduction for the dependent children, {dependantChildrenAmount}, is missing or negative.");

        var amount = Money.RoundedToCentHalfUp((BasicAmount + dependantChildrenAmount).Amount * Multiplier);
        return Money.Min(taxBeforeReduction, (amount - taxBeforeReduction).AtLeastZero());
    }
}
