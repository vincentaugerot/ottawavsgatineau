using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// What the household budget of a year reads of Housing (task 3.6): the parameters of the housing, each rent of the rent files with its
// grade, whose citation gives the confidence of the line "Loyer" on each side, and the cited values that the line "Électricité et
// chauffage" reads: in Ottawa, for every dwelling (OttawaElectricityValues) and for one whose rent does not include the heating
// (OttawaNaturalGasValues), in Gatineau for every dwelling (GatineauElectricityValues) and for one whose rent does not include the heating
// (GatineauHeatingValues). Each list holds one cited value at least, from the same reference data as the parameters, and every rent
// that the parameters publish has its cited rent, of the same amount. Since task 5.20, the cited values of the house of an owner (Home).
public sealed record CitedHousing
{
    public CitedHousing(HousingParameters parameters, IEnumerable<CitedRent> rents, IEnumerable<CitedValue> ottawaElectricityValues, IEnumerable<CitedValue> ottawaNaturalGasValues, IEnumerable<CitedValue> gatineauElectricityValues, IEnumerable<CitedValue> gatineauHeatingValues, CitedHome home)
    {
        if (rents is null)
            throw new DomainException("Rents cannot be missing.");
        if (rents.Contains(default!))
            throw new DomainException("Rents cannot hold a missing value.");
        if (ottawaElectricityValues is null)
            throw new DomainException("OttawaElectricityValues cannot be missing.");
        if (ottawaElectricityValues.Contains(default!))
            throw new DomainException("OttawaElectricityValues cannot hold a missing value.");
        if (ottawaNaturalGasValues is null)
            throw new DomainException("OttawaNaturalGasValues cannot be missing.");
        if (ottawaNaturalGasValues.Contains(default!))
            throw new DomainException("OttawaNaturalGasValues cannot hold a missing value.");
        if (gatineauElectricityValues is null)
            throw new DomainException("GatineauElectricityValues cannot be missing.");
        if (gatineauElectricityValues.Contains(default!))
            throw new DomainException("GatineauElectricityValues cannot hold a missing value.");
        if (gatineauHeatingValues is null)
            throw new DomainException("GatineauHeatingValues cannot be missing.");
        if (gatineauHeatingValues.Contains(default!))
            throw new DomainException("GatineauHeatingValues cannot hold a missing value.");
        if (parameters is null)
            throw new DomainException("A household budget needs the parameters of the housing.");
        if (home is null)
            throw new DomainException("A household budget needs the cited values of the house of an owner.");
        if (!rents.Any())
            throw new DomainException("A household budget needs the cited rents of the housing.");
        if (!ottawaElectricityValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the electricity in Ottawa.");
        if (!ottawaNaturalGasValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the natural gas in Ottawa.");
        if (!gatineauElectricityValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the electricity in Gatineau.");
        if (!gatineauHeatingValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the heating in Gatineau.");
        foreach (var city in Enum.GetValues<City>())
        {
            var cityRents = parameters.RentsOf(city);
            var groups = new[] { ((string?)null, cityRents.CityAverage) }
                .Concat(cityRents.Neighbourhoods.Select(neighbourhood => ((string?)neighbourhood.Neighbourhood.Code, neighbourhood.Rents)));
            foreach (var (code, monthly) in groups)
            {
                foreach (var bedrooms in monthly.Published)
                {
                    var cited = rents.FirstOrDefault(rent => rent.City == city && rent.Neighbourhood == code && rent.Bedrooms == bedrooms)
                        ?? throw new DomainException($"The rent of {bedrooms} in {code ?? "the whole city"} of {city} has no cited rent.");
                    if (cited.Value.Value != monthly.For(bedrooms)!.Amount)
                        throw new DomainException($"The cited rent of {bedrooms} in {code ?? "the whole city"} of {city}, {cited.Value.Value}, is not the rent of the parameters, {monthly.For(bedrooms)}.");
                }
            }
        }

        Parameters = parameters;
        Rents = rents.ToList().AsReadOnly();
        OttawaElectricityValues = ottawaElectricityValues.ToList().AsReadOnly();
        OttawaNaturalGasValues = ottawaNaturalGasValues.ToList().AsReadOnly();
        GatineauElectricityValues = gatineauElectricityValues.ToList().AsReadOnly();
        GatineauHeatingValues = gatineauHeatingValues.ToList().AsReadOnly();
        Home = home;
    }

    public HousingParameters Parameters { get; }
    public IReadOnlyList<CitedRent> Rents { get; }
    public IReadOnlyList<CitedValue> OttawaElectricityValues { get; }
    public IReadOnlyList<CitedValue> OttawaNaturalGasValues { get; }
    public IReadOnlyList<CitedValue> GatineauElectricityValues { get; }
    public IReadOnlyList<CitedValue> GatineauHeatingValues { get; }
    public CitedHome Home { get; }

    // The cited rent of that number of bedrooms in the neighbourhood of that code of that city, or of the whole city without one; a
    // DomainException when the parameters publish none.
    public CitedRent RentOf(City city, string? neighbourhood, Bedrooms bedrooms) =>
        Rents.FirstOrDefault(rent => rent.City == city && rent.Neighbourhood == neighbourhood && rent.Bedrooms == bedrooms)
        ?? throw new DomainException($"No rent of {bedrooms} is published in {neighbourhood ?? "the whole city"} of {city}.");

    // A record compares a list by reference: CitedHousing compares the elements of its lists, in their order, so that two
    // CitedHousing built from equal lists are equal.
    public bool Equals(CitedHousing? other) =>
        other is not null
        && Equals(Parameters, other.Parameters)
        && Rents.SequenceEqual(other.Rents)
        && OttawaElectricityValues.SequenceEqual(other.OttawaElectricityValues)
        && OttawaNaturalGasValues.SequenceEqual(other.OttawaNaturalGasValues)
        && GatineauElectricityValues.SequenceEqual(other.GatineauElectricityValues)
        && GatineauHeatingValues.SequenceEqual(other.GatineauHeatingValues)
        && Equals(Home, other.Home);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Parameters);
        foreach (var item in Rents)
            hash.Add(item);
        foreach (var item in OttawaElectricityValues)
            hash.Add(item);
        foreach (var item in OttawaNaturalGasValues)
            hash.Add(item);
        foreach (var item in GatineauElectricityValues)
            hash.Add(item);
        foreach (var item in GatineauHeatingValues)
            hash.Add(item);
        hash.Add(Home);
        return hash.ToHashCode();
    }
}
