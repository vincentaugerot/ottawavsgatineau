using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The delivery charges of the tariff of Hydro Ottawa approved by the OEB (data/<year>/ottawa/electricity.json, $.delivery): the monthly
// charges (the service charge, the rider of the group 2 deferral accounts, the smart metering entity charge), then the charges per kWh
// (low voltage, the rider of the group 1 deferral accounts, the capacity based recovery rider, network and connection transmission).
// A rider that gives back is negative, as the tariff writes it.
public sealed record HydroOttawaDelivery
{
    public HydroOttawaDelivery(
        Money monthlyServiceCharge,
        Money monthlyGroupTwoDeferralRider,
        Money monthlySmartMeteringEntityCharge,
        decimal lowVoltageRate,
        decimal groupOneDeferralRider,
        decimal capacityBasedRecoveryRider,
        decimal networkServiceRate,
        decimal connectionServiceRate)
    {
        if (monthlyServiceCharge is null || monthlyGroupTwoDeferralRider is null || monthlySmartMeteringEntityCharge is null)
            throw new DomainException("The delivery charges of Hydro Ottawa need their three monthly charges.");
        if (monthlyServiceCharge <= Money.Zero)
            throw new DomainException($"The monthly service charge of Hydro Ottawa, {monthlyServiceCharge}, is not above zero.");

        MonthlyServiceCharge = monthlyServiceCharge;
        MonthlyGroupTwoDeferralRider = monthlyGroupTwoDeferralRider;
        MonthlySmartMeteringEntityCharge = monthlySmartMeteringEntityCharge;
        LowVoltageRate = lowVoltageRate;
        GroupOneDeferralRider = groupOneDeferralRider;
        CapacityBasedRecoveryRider = capacityBasedRecoveryRider;
        NetworkServiceRate = networkServiceRate;
        ConnectionServiceRate = connectionServiceRate;
    }

    public Money MonthlyServiceCharge { get; }
    public Money MonthlyGroupTwoDeferralRider { get; }
    public Money MonthlySmartMeteringEntityCharge { get; }
    public decimal LowVoltageRate { get; }
    public decimal GroupOneDeferralRider { get; }
    public decimal CapacityBasedRecoveryRider { get; }
    public decimal NetworkServiceRate { get; }
    public decimal ConnectionServiceRate { get; }

    // The delivery charges of a month whatever its consumption.
    public Money MonthlyCharges => MonthlyServiceCharge + MonthlyGroupTwoDeferralRider + MonthlySmartMeteringEntityCharge;

    // The delivery charges of one kWh of the metered consumption.
    public decimal PerKilowattHour => LowVoltageRate + GroupOneDeferralRider + CapacityBasedRecoveryRider + NetworkServiceRate + ConnectionServiceRate;
}
