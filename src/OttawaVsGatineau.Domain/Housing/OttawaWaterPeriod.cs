using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// A period of effect of the rates of the water bill of the City of Ottawa for a house with a 15 mm meter (data/<year>/ottawa/water.json,
// $.periods[]; task 5.18): the daily fixed charges of the water and of the wastewater, the annual charges of the fire service and of the
// stormwater of a house of the urban area connected to the network, counted by the days of the period, and the blocks of the water and
// of the wastewater consumed in a month.
public sealed record OttawaWaterPeriod
{
    public OttawaWaterPeriod(EffectivePeriod period, decimal dailyWaterCharge, decimal dailyWastewaterCharge, Money annualFireCharge, Money annualStormwaterCharge, IEnumerable<WaterBlock> waterBlocks, IEnumerable<WaterBlock> wastewaterBlocks)
    {
        if (waterBlocks is null)
            throw new DomainException("WaterBlocks cannot be missing.");
        if (waterBlocks.Contains(default!))
            throw new DomainException("WaterBlocks cannot hold a missing value.");
        if (wastewaterBlocks is null)
            throw new DomainException("WastewaterBlocks cannot be missing.");
        if (wastewaterBlocks.Contains(default!))
            throw new DomainException("WastewaterBlocks cannot hold a missing value.");
        if (period is null)
            throw new DomainException("A period of the water rates needs its period of effect.");
        if (dailyWaterCharge < 0m || dailyWastewaterCharge < 0m)
            throw new DomainException($"The daily fixed charges of the water, {dailyWaterCharge} $, and of the wastewater, {dailyWastewaterCharge} $, are never negative.");
        if (annualFireCharge is null || annualFireCharge < Money.Zero || annualStormwaterCharge is null || annualStormwaterCharge < Money.Zero)
            throw new DomainException($"The annual charges of the fire service, {annualFireCharge}, and of the stormwater, {annualStormwaterCharge}, are missing or negative.");

        Period = period;
        DailyWaterCharge = dailyWaterCharge;
        DailyWastewaterCharge = dailyWastewaterCharge;
        AnnualFireCharge = annualFireCharge;
        AnnualStormwaterCharge = annualStormwaterCharge;
        WaterBlocks = waterBlocks.ToList().AsReadOnly();
        WastewaterBlocks = wastewaterBlocks.ToList().AsReadOnly();
        WaterBlock.CheckSchedule(WaterBlocks, "blocks of the water");
        WaterBlock.CheckSchedule(WastewaterBlocks, "blocks of the wastewater");
    }

    public EffectivePeriod Period { get; }
    public decimal DailyWaterCharge { get; }
    public decimal DailyWastewaterCharge { get; }
    public Money AnnualFireCharge { get; }
    public Money AnnualStormwaterCharge { get; }
    public IReadOnlyList<WaterBlock> WaterBlocks { get; }
    public IReadOnlyList<WaterBlock> WastewaterBlocks { get; }

    // The exact fixed charges of that many days of a year of that many days: the daily charges each day, and the annual charges by the
    // share of the days of the year.
    public decimal FixedChargesOf(int days, int daysInYear) =>
        (days * (DailyWaterCharge + DailyWastewaterCharge)) + ((AnnualFireCharge.Amount + AnnualStormwaterCharge.Amount) * days / daysInYear);

    // The exact charges of the water and of the wastewater consumed in one month, in m³, each on its blocks.
    public decimal ConsumptionChargesOf(decimal cubicMetres) =>
        WaterBlock.ChargeOf(WaterBlocks, cubicMetres) + WaterBlock.ChargeOf(WastewaterBlocks, cubicMetres);

    // A record compares a list by reference: OttawaWaterPeriod compares the elements of its lists, in their order, so that two
    // OttawaWaterPeriod built from equal lists are equal.
    public bool Equals(OttawaWaterPeriod? other) =>
        other is not null
        && Equals(Period, other.Period)
        && Equals(DailyWaterCharge, other.DailyWaterCharge)
        && Equals(DailyWastewaterCharge, other.DailyWastewaterCharge)
        && Equals(AnnualFireCharge, other.AnnualFireCharge)
        && Equals(AnnualStormwaterCharge, other.AnnualStormwaterCharge)
        && WaterBlocks.SequenceEqual(other.WaterBlocks)
        && WastewaterBlocks.SequenceEqual(other.WastewaterBlocks);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Period);
        hash.Add(DailyWaterCharge);
        hash.Add(DailyWastewaterCharge);
        hash.Add(AnnualFireCharge);
        hash.Add(AnnualStormwaterCharge);
        foreach (var item in WaterBlocks)
            hash.Add(item);
        foreach (var item in WastewaterBlocks)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
