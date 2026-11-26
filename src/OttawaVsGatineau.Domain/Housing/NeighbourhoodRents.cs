namespace OttawaVsGatineau.Domain.Housing;

// A neighbourhood and its average monthly rents by number of bedrooms: at least one, since a neighbourhood of the portal of the SCHL
// that publishes no rent is not offered (decision of the maintainer of 2026-11-26, task 3.1).
public sealed record NeighbourhoodRents
{
    public NeighbourhoodRents(Neighbourhood neighbourhood, MonthlyRents rents)
    {
        if (neighbourhood is null)
            throw new DomainException("The rents of a neighbourhood need their neighbourhood.");
        if (rents is null)
            throw new DomainException($"The neighbourhood {neighbourhood.Code} needs its rents.");
        if (rents.Published.Count == 0)
            throw new DomainException($"The neighbourhood {neighbourhood.Code} publishes no rent.");

        Neighbourhood = neighbourhood;
        Rents = rents;
    }

    public Neighbourhood Neighbourhood { get; }
    public MonthlyRents Rents { get; }
}
