using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The prices of the tiered plan of the Regulated Price Plan of the OEB for one period of effect (data/<year>/ottawa/electricity.json,
// $.periods[]; decision 3 of the maintainer of 2026-11-26, task 3.3): the monthly threshold of tier 1 in kWh, which changes with the
// season, the prices of tier 1 and tier 2 in dollars per kWh, and the rate of the Ontario Electricity Rebate of the period.
public sealed record HydroOttawaPeriod
{
    public HydroOttawaPeriod(EffectivePeriod period, decimal tierOneThreshold, decimal tierOnePrice, decimal tierTwoPrice, Rate rebateRate)
    {
        if (period is null)
            throw new DomainException("The prices of the tiered plan need their period of effect.");
        if (tierOneThreshold <= 0m)
            throw new DomainException($"The monthly threshold of tier 1, {tierOneThreshold} kWh, is not above zero.");
        if (tierOnePrice < 0m || tierTwoPrice < 0m)
            throw new DomainException($"The prices of the tiers, {tierOnePrice} $ and {tierTwoPrice} $ per kWh, are never negative.");
        if (rebateRate is null)
            throw new DomainException("The prices of the tiered plan need the rate of the Ontario Electricity Rebate of their period.");

        Period = period;
        TierOneThreshold = tierOneThreshold;
        TierOnePrice = tierOnePrice;
        TierTwoPrice = tierTwoPrice;
        RebateRate = rebateRate;
    }

    public EffectivePeriod Period { get; }
    public decimal TierOneThreshold { get; }
    public decimal TierOnePrice { get; }
    public decimal TierTwoPrice { get; }
    public Rate RebateRate { get; }

    // The electricity charge of a month of that consumption, exact: tier 1 up to the threshold, tier 2 above it.
    public decimal EnergyChargeOn(decimal monthlyKilowattHours) =>
        (Math.Min(monthlyKilowattHours, TierOneThreshold) * TierOnePrice) + (Math.Max(0m, monthlyKilowattHours - TierOneThreshold) * TierTwoPrice);
}
