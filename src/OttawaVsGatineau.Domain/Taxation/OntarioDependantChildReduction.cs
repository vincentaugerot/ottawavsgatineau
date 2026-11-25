namespace OttawaVsGatineau.Domain.Taxation;

// The part of the Ontario tax reduction of one year for each dependent child under 19 (data/<year>/ontario/income-tax.json,
// $.taxReduction.dependantChildAmount; task 2.9): an amount per child, added to the basic amount of the reduction before its
// multiplier (ON428, part C, line 75; T4127, formula S, factor Y). Only one spouse of a couple claims it.
public sealed record OntarioDependantChildReduction
{
    public OntarioDependantChildReduction(Money amountPerChild)
    {
        if (amountPerChild is null || amountPerChild < Money.Zero)
            throw new DomainException($"The amount per dependent child of the Ontario tax reduction, {amountPerChild}, is missing or negative.");

        AmountPerChild = amountPerChild;
    }

    public Money AmountPerChild { get; }

    // Line 75: the amount per child times the dependent children under 19 of the claimant.
    public Money For(int dependantChildren)
    {
        if (dependantChildren < 0)
            throw new DomainException($"The number of dependent children of the Ontario tax reduction, {dependantChildren}, is negative.");

        return new Money(AmountPerChild.Amount * dependantChildren);
    }
}
