using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// What the household budget of a year reads of Transportation (task 3.14): the parameters of the transportation, and the cited values
// that each side reads for the line "Auto" (OttawaCarValues, GatineauCarValues) and for the line "Transport en commun", the fares of OC
// Transpo and of the STO (OttawaTransitValues, GatineauTransitValues): an adult who goes to work by transit reads the fares of both
// networks, on the side where its office is across the river. Each list holds one cited value at least, from the same reference data as
// the parameters.
public sealed record CitedTransportation
{
    public CitedTransportation(TransportationParameters parameters, IEnumerable<CitedValue> ottawaCarValues, IEnumerable<CitedValue> gatineauCarValues, IEnumerable<CitedValue> ottawaTransitValues, IEnumerable<CitedValue> gatineauTransitValues)
    {
        if (ottawaCarValues is null)
            throw new DomainException("OttawaCarValues cannot be missing.");
        if (ottawaCarValues.Contains(default!))
            throw new DomainException("OttawaCarValues cannot hold a missing value.");
        if (gatineauCarValues is null)
            throw new DomainException("GatineauCarValues cannot be missing.");
        if (gatineauCarValues.Contains(default!))
            throw new DomainException("GatineauCarValues cannot hold a missing value.");
        if (ottawaTransitValues is null)
            throw new DomainException("OttawaTransitValues cannot be missing.");
        if (ottawaTransitValues.Contains(default!))
            throw new DomainException("OttawaTransitValues cannot hold a missing value.");
        if (gatineauTransitValues is null)
            throw new DomainException("GatineauTransitValues cannot be missing.");
        if (gatineauTransitValues.Contains(default!))
            throw new DomainException("GatineauTransitValues cannot hold a missing value.");
        if (parameters is null)
            throw new DomainException("A household budget needs the parameters of the transportation.");
        foreach (var (values, what) in new[]
                 {
                     (ottawaCarValues, "the cars in Ottawa"), (gatineauCarValues, "the cars in Gatineau"),
                     (ottawaTransitValues, "the fares of OC Transpo"), (gatineauTransitValues, "the fares of the STO"),
                 })
        {
            if (!values.Any())
                throw new DomainException($"A household budget needs at least one cited value for {what}.");
        }

        Parameters = parameters;
        OttawaCarValues = ottawaCarValues.ToList().AsReadOnly();
        GatineauCarValues = gatineauCarValues.ToList().AsReadOnly();
        OttawaTransitValues = ottawaTransitValues.ToList().AsReadOnly();
        GatineauTransitValues = gatineauTransitValues.ToList().AsReadOnly();
    }

    public TransportationParameters Parameters { get; }
    public IReadOnlyList<CitedValue> OttawaCarValues { get; }
    public IReadOnlyList<CitedValue> GatineauCarValues { get; }
    public IReadOnlyList<CitedValue> OttawaTransitValues { get; }
    public IReadOnlyList<CitedValue> GatineauTransitValues { get; }

    // A record compares a list by reference: CitedTransportation compares the elements of its lists, in their order, so that two
    // CitedTransportation built from equal lists are equal.
    public bool Equals(CitedTransportation? other) =>
        other is not null
        && Equals(Parameters, other.Parameters)
        && OttawaCarValues.SequenceEqual(other.OttawaCarValues)
        && GatineauCarValues.SequenceEqual(other.GatineauCarValues)
        && OttawaTransitValues.SequenceEqual(other.OttawaTransitValues)
        && GatineauTransitValues.SequenceEqual(other.GatineauTransitValues);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Parameters);
        foreach (var item in OttawaCarValues)
            hash.Add(item);
        foreach (var item in GatineauCarValues)
            hash.Add(item);
        foreach (var item in OttawaTransitValues)
            hash.Add(item);
        foreach (var item in GatineauTransitValues)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
