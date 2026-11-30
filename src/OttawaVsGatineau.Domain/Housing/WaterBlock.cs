namespace OttawaVsGatineau.Domain.Housing;

// A block of the consumption charge of the water bill of the City of Ottawa, for the water or for the wastewater
// (data/<year>/ottawa/water.json, $.periods[].waterBlocks[] and wastewaterBlocks[]; task 5.18): the monthly consumption up to which it
// applies, in m³, null for the last block, and its price per m³.
public sealed record WaterBlock
{
    public WaterBlock(decimal? upTo, decimal price)
    {
        if (upTo is not null && upTo <= 0m)
            throw new DomainException($"The ceiling of a block of water, {upTo} m³ a month, is not above zero.");
        if (price < 0m)
            throw new DomainException($"The price of a block of water, {price} $ per m³, is negative.");

        UpTo = upTo;
        Price = price;
    }

    public decimal? UpTo { get; }
    public decimal Price { get; }

    // Refuses blocks that are not in their order: at least one, each ceiling above the one before, the last one alone without ceiling.
    public static void CheckSchedule(IReadOnlyList<WaterBlock> blocks, string what)
    {
        if (blocks.Count == 0)
            throw new DomainException($"The {what} need at least one block.");
        for (var index = 0; index < blocks.Count; index++)
        {
            var last = index == blocks.Count - 1;
            if (last != (blocks[index].UpTo is null))
                throw new DomainException($"The block {index} of the {what} {(last ? "is the last one: it has no ceiling" : "has no ceiling, though it is not the last one")}.");
            if (index > 0 && !last && blocks[index].UpTo <= blocks[index - 1].UpTo)
                throw new DomainException($"The ceiling of the block {index} of the {what}, {blocks[index].UpTo} m³, is not above the one before, {blocks[index - 1].UpTo} m³.");
        }
    }

    // The exact charge of a monthly consumption, in m³, on those blocks: each part of the consumption at the price of its block, never
    // rounded.
    public static decimal ChargeOf(IReadOnlyList<WaterBlock> blocks, decimal cubicMetres)
    {
        var charge = 0m;
        var floor = 0m;
        foreach (var block in blocks)
        {
            var ceiling = block.UpTo ?? decimal.MaxValue;
            if (cubicMetres > floor)
                charge += (Math.Min(cubicMetres, ceiling) - floor) * block.Price;
            floor = ceiling;
        }

        return charge;
    }
}
