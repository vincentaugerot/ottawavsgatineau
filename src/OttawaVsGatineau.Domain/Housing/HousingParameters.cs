using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// Every parameter of the housing of a year (task 3.6), which the household budget holds: the rents of each city, the energy that a
// dwelling uses on each side, the tariffs of Hydro Ottawa, of rate D of Hydro-Québec and of rate 1 of Enbridge Gas, each covering every
// month of the year, and the rates of the GST, the HST and the QST that their bills add. What a dwelling costs on each side: its rent,
// twelve times that of its neighbourhood, or of the city, for its number of bedrooms; its electricity, that of the appliances, the
// lighting and the cooling, plus the heating of the premises and of the water when the rent does not include it, in natural gas in
// Ottawa and in electricity in Gatineau (decision 2 of the maintainer of 2026-11-26, task 3.3). What a house costs its owner (task 5.20):
// its property tax and municipal services, and its electricity and heating, those of the average house of the province on the same
// tariffs, heated with natural gas in Ottawa and with electricity in Gatineau (decision 3 of the maintainer of 2026-11-30, task 5.17).
public sealed record HousingParameters
{
    public HousingParameters(
        int year,
        CityRents ottawaRents,
        CityRents gatineauRents,
        EnergyUse ottawaEnergyUse,
        EnergyUse gatineauEnergyUse,
        HydroOttawaTariff ottawaElectricity,
        HydroQuebecTariff gatineauElectricity,
        EnbridgeTariff ottawaNaturalGas,
        Rate gstRate,
        Rate hstRate,
        Rate qstRate,
        HomeParameters homeOwnership)
    {
        if (ottawaRents is null || gatineauRents is null)
            throw new DomainException("The parameters of the housing need the rents of each city.");
        if (ottawaRents.City != City.Ottawa || gatineauRents.City != City.Gatineau)
            throw new DomainException($"The rents of Ottawa are those of {ottawaRents.City}, and those of Gatineau those of {gatineauRents.City}.");
        if (ottawaEnergyUse is null || gatineauEnergyUse is null)
            throw new DomainException("The parameters of the housing need the energy that a dwelling uses on each side.");
        if (ottawaElectricity is null || gatineauElectricity is null || ottawaNaturalGas is null)
            throw new DomainException("The parameters of the housing need the tariffs of Hydro Ottawa, of Hydro-Québec and of Enbridge Gas.");
        if (gstRate is null || hstRate is null || qstRate is null)
            throw new DomainException("The parameters of the housing need the rates of the GST, the HST and the QST.");
        if (!ottawaElectricity.Covers(year))
            throw new DomainException($"The periods of the tariff of Hydro Ottawa do not cover every month of {year}.");
        if (!gatineauElectricity.Covers(year))
            throw new DomainException($"The periods of rate D of Hydro-Québec do not cover every month of {year}.");
        if (!ottawaNaturalGas.Covers(year))
            throw new DomainException($"The periods of rate 1 of Enbridge Gas do not cover every month of {year}.");

        if (homeOwnership is null)
            throw new DomainException("The parameters of the housing need the parameters of a house.");
        if (homeOwnership.Year != year)
            throw new DomainException($"The parameters of a house are of {homeOwnership.Year}, not of {year}.");

        Year = year;
        OttawaRents = ottawaRents;
        GatineauRents = gatineauRents;
        OttawaEnergyUse = ottawaEnergyUse;
        GatineauEnergyUse = gatineauEnergyUse;
        OttawaElectricity = ottawaElectricity;
        GatineauElectricity = gatineauElectricity;
        OttawaNaturalGas = ottawaNaturalGas;
        GstRate = gstRate;
        HstRate = hstRate;
        QstRate = qstRate;
        HomeOwnership = homeOwnership;
    }

    public int Year { get; }
    public CityRents OttawaRents { get; }
    public CityRents GatineauRents { get; }
    public EnergyUse OttawaEnergyUse { get; }
    public EnergyUse GatineauEnergyUse { get; }
    public HydroOttawaTariff OttawaElectricity { get; }
    public HydroQuebecTariff GatineauElectricity { get; }
    public EnbridgeTariff OttawaNaturalGas { get; }
    public Rate GstRate { get; }
    public Rate HstRate { get; }
    public Rate QstRate { get; }
    public HomeParameters HomeOwnership { get; }

    // The rents of that city.
    public CityRents RentsOf(City city) =>
        city switch
        {
            City.Ottawa => OttawaRents,
            City.Gatineau => GatineauRents,
            _ => throw new DomainException($"The city {(int)city} is neither Ottawa nor Gatineau."),
        };

    // The annual rent of the dwelling in that city: twelve times the monthly rent of its neighbourhood, or of the city, for its number of
    // bedrooms. A neighbourhood that the city does not have, or that publishes no rent for that number of bedrooms, is refused: the
    // simulator never estimates a rent that the SCHL suppresses (decision of task 3.6).
    public Money AnnualRentIn(City city, Dwelling dwelling)
    {
        if (dwelling is null)
            throw new DomainException("An annual rent needs its dwelling.");

        var rents = RentsOf(city);
        var code = dwelling.NeighbourhoodIn(city);
        if (code is not null && rents.Find(code) is null)
            throw new DomainException($"{city} has no neighbourhood {code}.");
        var monthly = rents.MonthlyRentOf(code, dwelling.Bedrooms)
            ?? throw new DomainException($"The neighbourhood {code} of {city} publishes no rent for {dwelling.Bedrooms}.");
        return new Money(monthly.Amount * 12m);
    }

    // What the dwelling costs in Ottawa in the year: its rent, the bills of Hydro Ottawa of the appliances, the lighting and the cooling,
    // and, when the rent does not include the heating, those of Enbridge Gas for the heating of the premises and of the water.
    public OttawaHousingCost OttawaCost(Dwelling dwelling)
    {
        var rent = AnnualRentIn(City.Ottawa, dwelling);
        return new OttawaHousingCost(
            rent,
            OttawaElectricity.BillOn(Year, EnergyUse.KilowattHoursOf(OttawaEnergyUse.ElectricOnly), HstRate),
            dwelling.HeatingIncluded ? null : OttawaNaturalGas.BillOn(Year, OttawaEnergyUse.Heating, HstRate));
    }

    // What the dwelling costs in Gatineau in the year: its rent and the bills of Hydro-Québec, of the appliances, the lighting and the
    // cooling, and of the heating of the premises and of the water when the rent does not include it.
    public GatineauHousingCost GatineauCost(Dwelling dwelling)
    {
        var rent = AnnualRentIn(City.Gatineau, dwelling);
        var gigajoules = dwelling.HeatingIncluded ? GatineauEnergyUse.ElectricOnly : GatineauEnergyUse.All;
        return new GatineauHousingCost(rent, GatineauElectricity.BillOn(Year, EnergyUse.KilowattHoursOf(gigajoules), GstRate, QstRate));
    }

    // What the house costs its owner in Ottawa in the year, for a household of that many persons: its assessed value, the municipal and
    // education taxes on it, the solid waste charge and the water bill of its persons; then the bills of Hydro Ottawa of the appliances,
    // the lighting and the cooling of the average house of Ontario, and those of Enbridge Gas for its heating of the premises and of the
    // water.
    public OttawaHomeCost OttawaHomeCost(Home home, int persons)
    {
        ArgumentNullException.ThrowIfNull(home);
        var tax = HomeOwnership.OttawaPropertyTax;
        var assessed = tax.AssessedValueOf(home.OttawaPrice);
        var energy = HomeOwnership.OttawaHouseEnergy;
        return new OttawaHomeCost(
            assessed,
            tax.MunicipalRate.Of(assessed),
            tax.EducationRate.Of(assessed),
            tax.SolidWasteCharge,
            HomeOwnership.OttawaWater.BillOn(Year, persons),
            OttawaElectricity.BillOn(Year, EnergyUse.KilowattHoursOf(energy.ElectricOnly), HstRate),
            OttawaNaturalGas.BillOn(Year, energy.Heating, HstRate));
    }

    // What the house costs its owner in Gatineau in the year: its value on the roll, the general property tax at the base rate, the
    // special taxes of the public transit and of the debt, the school tax on its standardized value and the residual materials charge;
    // then the bills of Hydro-Québec of every energy of the average house of Quebec.
    public GatineauHomeCost GatineauHomeCost(Home home)
    {
        ArgumentNullException.ThrowIfNull(home);
        var tax = HomeOwnership.GatineauPropertyTax;
        var assessed = tax.AssessedValueOf(home.GatineauPrice);
        return new GatineauHomeCost(
            assessed,
            tax.BaseRate.Of(assessed),
            tax.TransitRate.Of(assessed),
            tax.DebtRate.Of(assessed),
            HomeOwnership.QuebecSchoolTax.TaxOn(Year, tax.UniformValueOf(assessed)),
            tax.ResidualMaterialsCharge,
            GatineauElectricity.BillOn(Year, EnergyUse.KilowattHoursOf(HomeOwnership.GatineauHouseEnergy.All), GstRate, QstRate));
    }
}
