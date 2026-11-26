namespace OttawaVsGatineau.Domain.Housing;

// The average monthly rents of a city (data/<year>/<city>/rent.json; decision of the maintainer of 2026-11-26, task 3.1): those of the
// whole city, read in its census subdivision (Ottawa (CV), Gatineau (V)), for every number of bedrooms, and those of each of its
// neighbourhoods, each code once, in the order of the file.
public sealed record CityRents
{
    public CityRents(City city, MonthlyRents cityAverage, IEnumerable<NeighbourhoodRents> neighbourhoods)
    {
        if (neighbourhoods is null)
            throw new DomainException("Neighbourhoods cannot be missing.");
        if (neighbourhoods.Contains(default!))
            throw new DomainException("Neighbourhoods cannot hold a missing value.");
        if (!Enum.IsDefined(city))
            throw new DomainException($"The city {(int)city} of the rents is neither Ottawa nor Gatineau.");
        if (cityAverage is null)
            throw new DomainException($"The rents of {city} need those of the whole city.");
        if (cityAverage.Published.Count != Enum.GetValues<Bedrooms>().Length)
            throw new DomainException($"The rents of the whole city of {city} miss a number of bedrooms: the average of a city publishes all four.");
        if (neighbourhoods.FirstOrDefault(rents => rents.Neighbourhood.City != city) is { } other)
            throw new DomainException($"The neighbourhood {other.Neighbourhood.Code} of {other.Neighbourhood.City} is not in {city}.");
        if (neighbourhoods.GroupBy(rents => rents.Neighbourhood.Code, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated)
            throw new DomainException($"The neighbourhood {repeated.Key} appears twice in the rents of {city}.");

        City = city;
        CityAverage = cityAverage;
        Neighbourhoods = neighbourhoods.ToList().AsReadOnly();
    }

    public City City { get; }
    public MonthlyRents CityAverage { get; }
    public IReadOnlyList<NeighbourhoodRents> Neighbourhoods { get; }

    // The rents of the neighbourhood of that code; null when the city has none of that code.
    public NeighbourhoodRents? Find(string code) =>
        Neighbourhoods.FirstOrDefault(rents => string.Equals(rents.Neighbourhood.Code, code, StringComparison.Ordinal));

    // The monthly rent of that number of bedrooms in the neighbourhood of that code, or in the whole city without one; null when the
    // city has no neighbourhood of that code, or when the neighbourhood publishes no rent for that number of bedrooms.
    public Taxation.Money? MonthlyRentOf(string? code, Bedrooms bedrooms) =>
        code is null ? CityAverage.For(bedrooms) : Find(code)?.Rents.For(bedrooms);

    // A record compares a list by reference: CityRents compares the elements of its lists, in their order, so that two
    // CityRents built from equal lists are equal.
    public bool Equals(CityRents? other) =>
        other is not null
        && Equals(City, other.City)
        && Equals(CityAverage, other.CityAverage)
        && Neighbourhoods.SequenceEqual(other.Neighbourhoods);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(City);
        hash.Add(CityAverage);
        foreach (var item in Neighbourhoods)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
