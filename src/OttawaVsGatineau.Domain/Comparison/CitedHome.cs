using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// What the household budget of a year reads of Housing for the house of an owner (task 5.20): the cited values that each line of the
// house reads on each side, "Impôt foncier et services municipaux" (OttawaPropertyValues, GatineauPropertyValues) and "Électricité et
// chauffage" of the average house (OttawaEnergyValues, GatineauEnergyValues), and those of the purchase, the duties (OttawaPurchaseValues,
// GatineauPurchaseValues) and what a first home adds (OttawaFirstHomeValues, GatineauFirstHomeValues). Each list holds one cited value at
// least.
public sealed record CitedHome
{
    public CitedHome(IEnumerable<CitedValue> ottawaPropertyValues, IEnumerable<CitedValue> gatineauPropertyValues, IEnumerable<CitedValue> ottawaEnergyValues, IEnumerable<CitedValue> gatineauEnergyValues, IEnumerable<CitedValue> ottawaPurchaseValues, IEnumerable<CitedValue> gatineauPurchaseValues, IEnumerable<CitedValue> ottawaFirstHomeValues, IEnumerable<CitedValue> gatineauFirstHomeValues)
    {
        if (ottawaPropertyValues is null)
            throw new DomainException("OttawaPropertyValues cannot be missing.");
        if (ottawaPropertyValues.Contains(default!))
            throw new DomainException("OttawaPropertyValues cannot hold a missing value.");
        if (gatineauPropertyValues is null)
            throw new DomainException("GatineauPropertyValues cannot be missing.");
        if (gatineauPropertyValues.Contains(default!))
            throw new DomainException("GatineauPropertyValues cannot hold a missing value.");
        if (ottawaEnergyValues is null)
            throw new DomainException("OttawaEnergyValues cannot be missing.");
        if (ottawaEnergyValues.Contains(default!))
            throw new DomainException("OttawaEnergyValues cannot hold a missing value.");
        if (gatineauEnergyValues is null)
            throw new DomainException("GatineauEnergyValues cannot be missing.");
        if (gatineauEnergyValues.Contains(default!))
            throw new DomainException("GatineauEnergyValues cannot hold a missing value.");
        if (ottawaPurchaseValues is null)
            throw new DomainException("OttawaPurchaseValues cannot be missing.");
        if (ottawaPurchaseValues.Contains(default!))
            throw new DomainException("OttawaPurchaseValues cannot hold a missing value.");
        if (gatineauPurchaseValues is null)
            throw new DomainException("GatineauPurchaseValues cannot be missing.");
        if (gatineauPurchaseValues.Contains(default!))
            throw new DomainException("GatineauPurchaseValues cannot hold a missing value.");
        if (ottawaFirstHomeValues is null)
            throw new DomainException("OttawaFirstHomeValues cannot be missing.");
        if (ottawaFirstHomeValues.Contains(default!))
            throw new DomainException("OttawaFirstHomeValues cannot hold a missing value.");
        if (gatineauFirstHomeValues is null)
            throw new DomainException("GatineauFirstHomeValues cannot be missing.");
        if (gatineauFirstHomeValues.Contains(default!))
            throw new DomainException("GatineauFirstHomeValues cannot hold a missing value.");
        foreach (var (values, what) in new[]
                 {
                     (ottawaPropertyValues, "the property tax of a house of Ottawa"), (gatineauPropertyValues, "the property tax of a house of Gatineau"),
                     (ottawaEnergyValues, "the energy of a house of Ottawa"), (gatineauEnergyValues, "the energy of a house of Gatineau"),
                     (ottawaPurchaseValues, "the purchase of a house of Ottawa"), (gatineauPurchaseValues, "the purchase of a house of Gatineau"),
                     (ottawaFirstHomeValues, "a first home in Ottawa"), (gatineauFirstHomeValues, "a first home in Gatineau"),
                 })
        {
            if (!values.Any())
                throw new DomainException($"A household budget needs at least one cited value for {what}.");
        }

        OttawaPropertyValues = ottawaPropertyValues.ToList().AsReadOnly();
        GatineauPropertyValues = gatineauPropertyValues.ToList().AsReadOnly();
        OttawaEnergyValues = ottawaEnergyValues.ToList().AsReadOnly();
        GatineauEnergyValues = gatineauEnergyValues.ToList().AsReadOnly();
        OttawaPurchaseValues = ottawaPurchaseValues.ToList().AsReadOnly();
        GatineauPurchaseValues = gatineauPurchaseValues.ToList().AsReadOnly();
        OttawaFirstHomeValues = ottawaFirstHomeValues.ToList().AsReadOnly();
        GatineauFirstHomeValues = gatineauFirstHomeValues.ToList().AsReadOnly();
    }

    public IReadOnlyList<CitedValue> OttawaPropertyValues { get; }
    public IReadOnlyList<CitedValue> GatineauPropertyValues { get; }
    public IReadOnlyList<CitedValue> OttawaEnergyValues { get; }
    public IReadOnlyList<CitedValue> GatineauEnergyValues { get; }
    public IReadOnlyList<CitedValue> OttawaPurchaseValues { get; }
    public IReadOnlyList<CitedValue> GatineauPurchaseValues { get; }
    public IReadOnlyList<CitedValue> OttawaFirstHomeValues { get; }
    public IReadOnlyList<CitedValue> GatineauFirstHomeValues { get; }

    // A record compares a list by reference: CitedHome compares the elements of its lists, in their order, so that two
    // CitedHome built from equal lists are equal.
    public bool Equals(CitedHome? other) =>
        other is not null
        && OttawaPropertyValues.SequenceEqual(other.OttawaPropertyValues)
        && GatineauPropertyValues.SequenceEqual(other.GatineauPropertyValues)
        && OttawaEnergyValues.SequenceEqual(other.OttawaEnergyValues)
        && GatineauEnergyValues.SequenceEqual(other.GatineauEnergyValues)
        && OttawaPurchaseValues.SequenceEqual(other.OttawaPurchaseValues)
        && GatineauPurchaseValues.SequenceEqual(other.GatineauPurchaseValues)
        && OttawaFirstHomeValues.SequenceEqual(other.OttawaFirstHomeValues)
        && GatineauFirstHomeValues.SequenceEqual(other.GatineauFirstHomeValues);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in OttawaPropertyValues)
            hash.Add(item);
        foreach (var item in GatineauPropertyValues)
            hash.Add(item);
        foreach (var item in OttawaEnergyValues)
            hash.Add(item);
        foreach (var item in GatineauEnergyValues)
            hash.Add(item);
        foreach (var item in OttawaPurchaseValues)
            hash.Add(item);
        foreach (var item in GatineauPurchaseValues)
            hash.Add(item);
        foreach (var item in OttawaFirstHomeValues)
            hash.Add(item);
        foreach (var item in GatineauFirstHomeValues)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
