using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The tariff of a residential customer of Hydro Ottawa on the tiered plan (data/<year>/ottawa/electricity.json; decision 6 of the
// maintainer of 2026-11-26, task 3.3): the prices of the OEB by period of effect, in their order, the delivery and regulatory charges
// of the year, and the total loss factor. Its bill of a year spreads the consumption evenly over the twelve months (interpretation 3,
// task 3.4): each month, the tiers of its period on a twelfth of the year, the monthly charges, the charges per kWh on the metered
// consumption, the line losses on the electricity charges only, and the rebate at the rate of its period on the bill of the month; then
// each line rounded once, and the HST on the bill after the rebate.
public sealed record HydroOttawaTariff
{
    public HydroOttawaTariff(IEnumerable<HydroOttawaPeriod> periods, HydroOttawaDelivery delivery, HydroOttawaRegulatory regulatory, decimal totalLossFactor)
    {
        if (periods is null)
            throw new DomainException("Periods cannot be missing.");
        if (periods.Contains(default!))
            throw new DomainException("Periods cannot hold a missing value.");
        if (delivery is null)
            throw new DomainException("The tariff of Hydro Ottawa needs its delivery charges.");
        if (regulatory is null)
            throw new DomainException("The tariff of Hydro Ottawa needs its regulatory charges.");
        if (totalLossFactor < 1m)
            throw new DomainException($"The total loss factor of Hydro Ottawa, {totalLossFactor}, is below 1.");
        EffectivePeriod.CheckSequence([.. periods.Select(period => period.Period)], "tariff of Hydro Ottawa");

        Periods = periods.ToList().AsReadOnly();
        Delivery = delivery;
        Regulatory = regulatory;
        TotalLossFactor = totalLossFactor;
    }

    public IReadOnlyList<HydroOttawaPeriod> Periods { get; }
    public HydroOttawaDelivery Delivery { get; }
    public HydroOttawaRegulatory Regulatory { get; }
    public decimal TotalLossFactor { get; }

    // Whether the periods of effect cover every month of that year.
    public bool Covers(int year) => EffectivePeriod.CoverYear([.. Periods.Select(period => period.Period)], year);

    // The bills of that year for that consumption, in kWh, spread evenly over its months, with that rate of HST.
    public HydroOttawaBill BillOn(int year, decimal kilowattHours, Rate hst)
    {
        ArgumentNullException.ThrowIfNull(hst);
        if (kilowattHours < 0m)
            throw new DomainException($"The consumption of a dwelling, {kilowattHours} kWh, is negative.");
        if (!Covers(year))
            throw new DomainException($"The periods of the tariff of Hydro Ottawa do not cover every month of {year}.");

        var monthly = kilowattHours / 12m;
        var (energy, delivery, regulatory, rebate) = (0m, 0m, 0m, 0m);
        for (var month = 1; month <= 12; month++)
        {
            var prices = Periods.First(period => period.Period.Covers(year, month));
            var energyOfMonth = prices.EnergyChargeOn(monthly);
            var deliveryOfMonth = Delivery.MonthlyCharges.Amount + (monthly * Delivery.PerKilowattHour) + ((TotalLossFactor - 1m) * energyOfMonth);
            var regulatoryOfMonth = Regulatory.MonthlyStandardSupplyServiceCharge.Amount + (monthly * Regulatory.PerKilowattHour);
            energy += energyOfMonth;
            delivery += deliveryOfMonth;
            regulatory += regulatoryOfMonth;
            rebate += prices.RebateRate.Fraction * (energyOfMonth + deliveryOfMonth + regulatoryOfMonth);
        }

        var (energyLine, deliveryLine, regulatoryLine, rebateLine) = (
            Money.RoundedToCentHalfUp(energy), Money.RoundedToCentHalfUp(delivery), Money.RoundedToCentHalfUp(regulatory), Money.RoundedToCentHalfUp(rebate));
        return new HydroOttawaBill(energyLine, deliveryLine, regulatoryLine, rebateLine, hst.Of(energyLine + deliveryLine + regulatoryLine - rebateLine));
    }

    // A record compares a list by reference: HydroOttawaTariff compares the elements of its lists, in their order, so that two
    // HydroOttawaTariff built from equal lists are equal.
    public bool Equals(HydroOttawaTariff? other) =>
        other is not null
        && Periods.SequenceEqual(other.Periods)
        && Equals(Delivery, other.Delivery)
        && Equals(Regulatory, other.Regulatory)
        && Equals(TotalLossFactor, other.TotalLossFactor);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Periods)
            hash.Add(item);
        hash.Add(Delivery);
        hash.Add(Regulatory);
        hash.Add(TotalLossFactor);
        return hash.ToHashCode();
    }
}
