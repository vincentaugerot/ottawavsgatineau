using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// Rate 1 of Enbridge Gas for one quarter (data/<year>/ottawa/natural-gas.json, $.periods[]): the monthly customer charge, the blocks of
// the delivery charge in their order, the last without ceiling, and the transportation charge, the gas supply charge and the gas cost
// adjustment (rider C, negative when it is a credit), each per m³.
public sealed record EnbridgePeriod
{
    public EnbridgePeriod(
        EffectivePeriod period,
        Money monthlyCustomerCharge,
        IEnumerable<GasDeliveryBlock> deliveryBlocks,
        decimal transportationCharge,
        decimal commodityCharge,
        decimal costAdjustment)
    {
        if (deliveryBlocks is null)
            throw new DomainException("DeliveryBlocks cannot be missing.");
        if (deliveryBlocks.Contains(default!))
            throw new DomainException("DeliveryBlocks cannot hold a missing value.");
        if (period is null)
            throw new DomainException("Rate 1 of Enbridge Gas needs its period of effect.");
        if (monthlyCustomerCharge is null || monthlyCustomerCharge < Money.Zero)
            throw new DomainException($"The monthly customer charge of Enbridge Gas, {monthlyCustomerCharge}, is missing or negative.");
        if (transportationCharge < 0m || commodityCharge < 0m)
            throw new DomainException($"The transportation and gas supply charges, {transportationCharge} $ and {commodityCharge} $ per m³, are never negative.");

        var blocks = deliveryBlocks.ToArray();
        if (blocks.Length == 0 || blocks[^1].UpTo is not null)
            throw new DomainException("The delivery charge of Enbridge Gas needs its blocks, the last one without ceiling.");
        for (var index = 0; index < blocks.Length - 1; index++)
        {
            if (blocks[index].UpTo is not { } ceiling || (index > 0 && ceiling <= blocks[index - 1].UpTo))
                throw new DomainException($"The block {index} of the delivery charge of Enbridge Gas has no ceiling above that of the block before it.");
        }

        Period = period;
        MonthlyCustomerCharge = monthlyCustomerCharge;
        DeliveryBlocks = Array.AsReadOnly(blocks);
        TransportationCharge = transportationCharge;
        CommodityCharge = commodityCharge;
        CostAdjustment = costAdjustment;
    }

    public EffectivePeriod Period { get; }
    public Money MonthlyCustomerCharge { get; }
    public IReadOnlyList<GasDeliveryBlock> DeliveryBlocks { get; }
    public decimal TransportationCharge { get; }
    public decimal CommodityCharge { get; }
    public decimal CostAdjustment { get; }

    // The delivery charge of a month of that consumption, exact: each block on the part of the consumption between its floor, the
    // ceiling of the block before it, and its own ceiling.
    public decimal DeliveryOn(decimal monthlyCubicMetres)
    {
        var (charge, floor) = (0m, 0m);
        foreach (var block in DeliveryBlocks)
        {
            var top = block.UpTo is { } ceiling ? Math.Min(monthlyCubicMetres, ceiling) : monthlyCubicMetres;
            if (top > floor)
                charge += (top - floor) * block.Price;
            if (block.UpTo is { } next)
                floor = next;
        }

        return charge;
    }

    // A record compares a list by reference: EnbridgePeriod compares the elements of its lists, in their order, so that two
    // EnbridgePeriod built from equal lists are equal.
    public bool Equals(EnbridgePeriod? other) =>
        other is not null
        && Equals(Period, other.Period)
        && Equals(MonthlyCustomerCharge, other.MonthlyCustomerCharge)
        && DeliveryBlocks.SequenceEqual(other.DeliveryBlocks)
        && Equals(TransportationCharge, other.TransportationCharge)
        && Equals(CommodityCharge, other.CommodityCharge)
        && Equals(CostAdjustment, other.CostAdjustment);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Period);
        hash.Add(MonthlyCustomerCharge);
        foreach (var item in DeliveryBlocks)
            hash.Add(item);
        hash.Add(TransportationCharge);
        hash.Add(CommodityCharge);
        hash.Add(CostAdjustment);
        return hash.ToHashCode();
    }
}
