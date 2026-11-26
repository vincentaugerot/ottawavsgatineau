using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// What the household budget of a year reads of Childcare (task 3.5): the parameters of the childcare, and the cited values that its
// federal deduction adds to the income taxes (FederalValues) and that the line "Garde des enfants" reads in Ottawa (OttawaValues) and
// in Gatineau (GatineauValues). Each list holds one cited value at least, from the same reference data as the parameters.
public sealed record CitedChildcare
{
    public CitedChildcare(ChildcareParameters parameters, IEnumerable<CitedValue> federalValues, IEnumerable<CitedValue> ottawaValues, IEnumerable<CitedValue> gatineauValues)
    {
        if (federalValues is null)
            throw new DomainException("FederalValues cannot be missing.");
        if (federalValues.Contains(default!))
            throw new DomainException("FederalValues cannot hold a missing value.");
        if (ottawaValues is null)
            throw new DomainException("OttawaValues cannot be missing.");
        if (ottawaValues.Contains(default!))
            throw new DomainException("OttawaValues cannot hold a missing value.");
        if (gatineauValues is null)
            throw new DomainException("GatineauValues cannot be missing.");
        if (gatineauValues.Contains(default!))
            throw new DomainException("GatineauValues cannot hold a missing value.");
        if (parameters is null)
            throw new DomainException("A household budget needs the parameters of the childcare.");
        if (!federalValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the federal deduction for child care expenses.");
        if (!ottawaValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the childcare in Ottawa.");
        if (!gatineauValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the childcare in Gatineau.");

        Parameters = parameters;
        FederalValues = federalValues.ToList().AsReadOnly();
        OttawaValues = ottawaValues.ToList().AsReadOnly();
        GatineauValues = gatineauValues.ToList().AsReadOnly();
    }

    public ChildcareParameters Parameters { get; }
    public IReadOnlyList<CitedValue> FederalValues { get; }
    public IReadOnlyList<CitedValue> OttawaValues { get; }
    public IReadOnlyList<CitedValue> GatineauValues { get; }

    // A record compares a list by reference: CitedChildcare compares the elements of its lists, in their order, so that two
    // CitedChildcare built from equal lists are equal.
    public bool Equals(CitedChildcare? other) =>
        other is not null
        && Equals(Parameters, other.Parameters)
        && FederalValues.SequenceEqual(other.FederalValues)
        && OttawaValues.SequenceEqual(other.OttawaValues)
        && GatineauValues.SequenceEqual(other.GatineauValues);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Parameters);
        foreach (var item in FederalValues)
            hash.Add(item);
        foreach (var item in OttawaValues)
            hash.Add(item);
        foreach (var item in GatineauValues)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
