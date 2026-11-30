using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// What the household budget of a year reads of Benefits (task 3.5): the parameters of the benefits, and the cited values that the line
// "Allocations et crédits remboursables" reads in Ottawa for every household (OttawaValues), for a household with children
// (OttawaChildrenValues), with a rent (OttawaRentValues) and with the property tax of an owner (OttawaPropertyTaxValues, task 5.20,
// the same credit without the share of the rent), and in Gatineau for every household (GatineauValues) and for a household
// with children (GatineauChildrenValues). Each list holds one cited value at least, from the same reference data as the parameters.
public sealed record CitedBenefits
{
    public CitedBenefits(BenefitsParameters parameters, IEnumerable<CitedValue> ottawaValues, IEnumerable<CitedValue> ottawaChildrenValues, IEnumerable<CitedValue> ottawaRentValues, IEnumerable<CitedValue> ottawaPropertyTaxValues, IEnumerable<CitedValue> gatineauValues, IEnumerable<CitedValue> gatineauChildrenValues)
    {
        if (ottawaValues is null)
            throw new DomainException("OttawaValues cannot be missing.");
        if (ottawaValues.Contains(default!))
            throw new DomainException("OttawaValues cannot hold a missing value.");
        if (ottawaChildrenValues is null)
            throw new DomainException("OttawaChildrenValues cannot be missing.");
        if (ottawaChildrenValues.Contains(default!))
            throw new DomainException("OttawaChildrenValues cannot hold a missing value.");
        if (ottawaRentValues is null)
            throw new DomainException("OttawaRentValues cannot be missing.");
        if (ottawaRentValues.Contains(default!))
            throw new DomainException("OttawaRentValues cannot hold a missing value.");
        if (ottawaPropertyTaxValues is null)
            throw new DomainException("OttawaPropertyTaxValues cannot be missing.");
        if (ottawaPropertyTaxValues.Contains(default!))
            throw new DomainException("OttawaPropertyTaxValues cannot hold a missing value.");
        if (gatineauValues is null)
            throw new DomainException("GatineauValues cannot be missing.");
        if (gatineauValues.Contains(default!))
            throw new DomainException("GatineauValues cannot hold a missing value.");
        if (gatineauChildrenValues is null)
            throw new DomainException("GatineauChildrenValues cannot be missing.");
        if (gatineauChildrenValues.Contains(default!))
            throw new DomainException("GatineauChildrenValues cannot hold a missing value.");
        if (parameters is null)
            throw new DomainException("A household budget needs the parameters of the benefits.");
        if (!ottawaValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the benefits in Ottawa.");
        if (!ottawaChildrenValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the benefits of the children in Ottawa.");
        if (!ottawaRentValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the benefits of a rent in Ottawa.");
        if (!ottawaPropertyTaxValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the benefits of the property tax of an owner in Ottawa.");
        if (!gatineauValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the benefits in Gatineau.");
        if (!gatineauChildrenValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the benefits of the children in Gatineau.");

        Parameters = parameters;
        OttawaValues = ottawaValues.ToList().AsReadOnly();
        OttawaChildrenValues = ottawaChildrenValues.ToList().AsReadOnly();
        OttawaRentValues = ottawaRentValues.ToList().AsReadOnly();
        OttawaPropertyTaxValues = ottawaPropertyTaxValues.ToList().AsReadOnly();
        GatineauValues = gatineauValues.ToList().AsReadOnly();
        GatineauChildrenValues = gatineauChildrenValues.ToList().AsReadOnly();
    }

    public BenefitsParameters Parameters { get; }
    public IReadOnlyList<CitedValue> OttawaValues { get; }
    public IReadOnlyList<CitedValue> OttawaChildrenValues { get; }
    public IReadOnlyList<CitedValue> OttawaRentValues { get; }
    public IReadOnlyList<CitedValue> OttawaPropertyTaxValues { get; }
    public IReadOnlyList<CitedValue> GatineauValues { get; }
    public IReadOnlyList<CitedValue> GatineauChildrenValues { get; }

    // A record compares a list by reference: CitedBenefits compares the elements of its lists, in their order, so that two
    // CitedBenefits built from equal lists are equal.
    public bool Equals(CitedBenefits? other) =>
        other is not null
        && Equals(Parameters, other.Parameters)
        && OttawaValues.SequenceEqual(other.OttawaValues)
        && OttawaChildrenValues.SequenceEqual(other.OttawaChildrenValues)
        && OttawaRentValues.SequenceEqual(other.OttawaRentValues)
        && OttawaPropertyTaxValues.SequenceEqual(other.OttawaPropertyTaxValues)
        && GatineauValues.SequenceEqual(other.GatineauValues)
        && GatineauChildrenValues.SequenceEqual(other.GatineauChildrenValues);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Parameters);
        foreach (var item in OttawaValues)
            hash.Add(item);
        foreach (var item in OttawaChildrenValues)
            hash.Add(item);
        foreach (var item in OttawaRentValues)
            hash.Add(item);
        foreach (var item in OttawaPropertyTaxValues)
            hash.Add(item);
        foreach (var item in GatineauValues)
            hash.Add(item);
        foreach (var item in GatineauChildrenValues)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
