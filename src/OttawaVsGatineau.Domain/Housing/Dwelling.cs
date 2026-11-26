namespace OttawaVsGatineau.Domain.Housing;

// The rented dwelling of a household (docs/product/spec.md, section 3; data/reference-cases/README.md, dwelling): its number of
// bedrooms, its neighbourhood on each side, by its code, or the average of the city without one, and whether its rent includes the
// heating of the premises and of the water. The rent does not change with the heating (decision of the maintainer of 2026-11-26, task
// 3.1): only the electricity and the heating read it. The parameters of the year check that each neighbourhood exists and publishes a
// rent for that number of bedrooms.
public sealed record Dwelling
{
    public Dwelling(Bedrooms bedrooms, string? ottawaNeighbourhood, string? gatineauNeighbourhood, bool heatingIncluded)
    {
        if (ottawaNeighbourhood is not null && string.IsNullOrWhiteSpace(ottawaNeighbourhood))
            throw new DomainException("OttawaNeighbourhood cannot be blank.");
        if (gatineauNeighbourhood is not null && string.IsNullOrWhiteSpace(gatineauNeighbourhood))
            throw new DomainException("GatineauNeighbourhood cannot be blank.");
        if (!Enum.IsDefined(bedrooms))
            throw new DomainException($"The number of bedrooms {(int)bedrooms} of a dwelling is not one of the columns of the rents.");
        foreach (var code in new[] { ottawaNeighbourhood, gatineauNeighbourhood })
        {
            if (code is not null && !Neighbourhood.IsCode(code))
                throw new DomainException($"The code '{code}' of a neighbourhood is not words of lowercase letters and digits joined by single hyphens, such as orleans-est.");
        }

        Bedrooms = bedrooms;
        OttawaNeighbourhood = ottawaNeighbourhood;
        GatineauNeighbourhood = gatineauNeighbourhood;
        HeatingIncluded = heatingIncluded;
    }

    public Bedrooms Bedrooms { get; }
    public string? OttawaNeighbourhood { get; }
    public string? GatineauNeighbourhood { get; }
    public bool HeatingIncluded { get; }

    // The code of the neighbourhood of the dwelling in that city; null for the average of the city.
    public string? NeighbourhoodIn(City city) =>
        city switch
        {
            City.Ottawa => OttawaNeighbourhood,
            City.Gatineau => GatineauNeighbourhood,
            _ => throw new DomainException($"The city {(int)city} is neither Ottawa nor Gatineau."),
        };
}
