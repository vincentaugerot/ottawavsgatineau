using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The regulatory charges of the bill of Hydro Ottawa (data/<year>/ottawa/electricity.json, $.regulatory): the wholesale market service,
// the capacity based recovery and the rural or remote rate protection per kWh, and the monthly charge of the standard supply service.
public sealed record HydroOttawaRegulatory
{
    public HydroOttawaRegulatory(
        decimal wholesaleMarketServiceRate, decimal capacityBasedRecoveryRate, decimal ruralRemoteRateProtectionRate, Money monthlyStandardSupplyServiceCharge)
    {
        if (wholesaleMarketServiceRate < 0m || capacityBasedRecoveryRate < 0m || ruralRemoteRateProtectionRate < 0m)
            throw new DomainException(
                $"The regulatory charges per kWh, {wholesaleMarketServiceRate} $, {capacityBasedRecoveryRate} $ and {ruralRemoteRateProtectionRate} $, are never negative.");
        if (monthlyStandardSupplyServiceCharge is null || monthlyStandardSupplyServiceCharge < Money.Zero)
            throw new DomainException($"The monthly charge of the standard supply service, {monthlyStandardSupplyServiceCharge}, is missing or negative.");

        WholesaleMarketServiceRate = wholesaleMarketServiceRate;
        CapacityBasedRecoveryRate = capacityBasedRecoveryRate;
        RuralRemoteRateProtectionRate = ruralRemoteRateProtectionRate;
        MonthlyStandardSupplyServiceCharge = monthlyStandardSupplyServiceCharge;
    }

    public decimal WholesaleMarketServiceRate { get; }
    public decimal CapacityBasedRecoveryRate { get; }
    public decimal RuralRemoteRateProtectionRate { get; }
    public Money MonthlyStandardSupplyServiceCharge { get; }

    // The regulatory charges of one kWh of the metered consumption.
    public decimal PerKilowattHour => WholesaleMarketServiceRate + CapacityBasedRecoveryRate + RuralRemoteRateProtectionRate;
}
