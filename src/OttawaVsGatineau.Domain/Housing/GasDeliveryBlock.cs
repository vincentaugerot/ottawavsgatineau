namespace OttawaVsGatineau.Domain.Housing;

// A block of the delivery charge of rate 1 of Enbridge Gas (data/<year>/ottawa/natural-gas.json, $.periods[].deliveryBlocks[]): the
// monthly consumption up to which it applies, in m³, null for the last block, and its price per m³.
public sealed record GasDeliveryBlock
{
    public GasDeliveryBlock(decimal? upTo, decimal price)
    {
        if (upTo is not null && upTo <= 0m)
            throw new DomainException($"The ceiling of a block of delivery, {upTo} m³ a month, is not above zero.");
        if (price < 0m)
            throw new DomainException($"The price of a block of delivery, {price} $ per m³, is negative.");

        UpTo = upTo;
        Price = price;
    }

    public decimal? UpTo { get; }
    public decimal Price { get; }
}
