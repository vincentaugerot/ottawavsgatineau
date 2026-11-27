using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// What the household budget of a year reads of Taxation (task 3.5): the parameters of its taxes and contributions, and the cited values
// that each situation reads, which give the confidence of the line "Impôts et cotisations": in Ottawa (OntarioResidentValues) and in
// Gatineau (QuebecResidentValues) for an employer of the same side, in Gatineau for the commuter (QuebecCommuterValues) and in Ottawa
// for the reverse case (OntarioCommuterValues), then what the cash flow of each reads, what a couple adds on each side, what a parent
// without spouse adds on each side and what the children add in Ottawa; and the cited values that the line "Taxes de vente" reads
// (task 3.9): those of the household basket, each with what it belongs to (SalesTaxBasketValues), of which a household reads those of
// its basket, then the rates of each side (OttawaSalesTaxValues, GatineauSalesTaxValues). Each list holds one cited value at least, from
// the same reference data as the parameters.
public sealed record CitedTaxation
{
    public CitedTaxation(TaxationParameters parameters, IEnumerable<CitedValue> ontarioResidentValues, IEnumerable<CitedValue> quebecResidentValues, IEnumerable<CitedValue> quebecCommuterValues, IEnumerable<CitedValue> ontarioCommuterValues, IEnumerable<CitedValue> quebecCommuterCashFlowValues, IEnumerable<CitedValue> ontarioCommuterCashFlowValues, IEnumerable<CitedValue> ontarioCoupleValues, IEnumerable<CitedValue> quebecCoupleValues, IEnumerable<CitedValue> ontarioSingleParentValues, IEnumerable<CitedValue> quebecSingleParentValues, IEnumerable<CitedValue> ontarioChildrenValues, IEnumerable<CitedBasketValue> salesTaxBasketValues, IEnumerable<CitedValue> ottawaSalesTaxValues, IEnumerable<CitedValue> gatineauSalesTaxValues)
    {
        if (ontarioResidentValues is null)
            throw new DomainException("OntarioResidentValues cannot be missing.");
        if (ontarioResidentValues.Contains(default!))
            throw new DomainException("OntarioResidentValues cannot hold a missing value.");
        if (quebecResidentValues is null)
            throw new DomainException("QuebecResidentValues cannot be missing.");
        if (quebecResidentValues.Contains(default!))
            throw new DomainException("QuebecResidentValues cannot hold a missing value.");
        if (quebecCommuterValues is null)
            throw new DomainException("QuebecCommuterValues cannot be missing.");
        if (quebecCommuterValues.Contains(default!))
            throw new DomainException("QuebecCommuterValues cannot hold a missing value.");
        if (ontarioCommuterValues is null)
            throw new DomainException("OntarioCommuterValues cannot be missing.");
        if (ontarioCommuterValues.Contains(default!))
            throw new DomainException("OntarioCommuterValues cannot hold a missing value.");
        if (quebecCommuterCashFlowValues is null)
            throw new DomainException("QuebecCommuterCashFlowValues cannot be missing.");
        if (quebecCommuterCashFlowValues.Contains(default!))
            throw new DomainException("QuebecCommuterCashFlowValues cannot hold a missing value.");
        if (ontarioCommuterCashFlowValues is null)
            throw new DomainException("OntarioCommuterCashFlowValues cannot be missing.");
        if (ontarioCommuterCashFlowValues.Contains(default!))
            throw new DomainException("OntarioCommuterCashFlowValues cannot hold a missing value.");
        if (ontarioCoupleValues is null)
            throw new DomainException("OntarioCoupleValues cannot be missing.");
        if (ontarioCoupleValues.Contains(default!))
            throw new DomainException("OntarioCoupleValues cannot hold a missing value.");
        if (quebecCoupleValues is null)
            throw new DomainException("QuebecCoupleValues cannot be missing.");
        if (quebecCoupleValues.Contains(default!))
            throw new DomainException("QuebecCoupleValues cannot hold a missing value.");
        if (ontarioSingleParentValues is null)
            throw new DomainException("OntarioSingleParentValues cannot be missing.");
        if (ontarioSingleParentValues.Contains(default!))
            throw new DomainException("OntarioSingleParentValues cannot hold a missing value.");
        if (quebecSingleParentValues is null)
            throw new DomainException("QuebecSingleParentValues cannot be missing.");
        if (quebecSingleParentValues.Contains(default!))
            throw new DomainException("QuebecSingleParentValues cannot hold a missing value.");
        if (ontarioChildrenValues is null)
            throw new DomainException("OntarioChildrenValues cannot be missing.");
        if (ontarioChildrenValues.Contains(default!))
            throw new DomainException("OntarioChildrenValues cannot hold a missing value.");
        if (salesTaxBasketValues is null)
            throw new DomainException("SalesTaxBasketValues cannot be missing.");
        if (salesTaxBasketValues.Contains(default!))
            throw new DomainException("SalesTaxBasketValues cannot hold a missing value.");
        if (ottawaSalesTaxValues is null)
            throw new DomainException("OttawaSalesTaxValues cannot be missing.");
        if (ottawaSalesTaxValues.Contains(default!))
            throw new DomainException("OttawaSalesTaxValues cannot hold a missing value.");
        if (gatineauSalesTaxValues is null)
            throw new DomainException("GatineauSalesTaxValues cannot be missing.");
        if (gatineauSalesTaxValues.Contains(default!))
            throw new DomainException("GatineauSalesTaxValues cannot hold a missing value.");
        if (parameters is null)
            throw new DomainException("A household budget needs the parameters of the taxes and contributions.");
        if (!ontarioResidentValues.Any())
            throw new DomainException("A household budget needs at least one cited value in Ottawa.");
        if (!quebecResidentValues.Any())
            throw new DomainException("A household budget needs at least one cited value in Gatineau.");
        if (!quebecCommuterValues.Any())
            throw new DomainException("A household budget needs at least one cited value in Gatineau for an employer in Ottawa.");
        if (!ontarioCommuterValues.Any())
            throw new DomainException("A household budget needs at least one cited value in Ottawa for an employer in Gatineau.");
        if (!quebecCommuterCashFlowValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the cash flow of the commuter of Gatineau.");
        if (!ontarioCommuterCashFlowValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the cash flow of the reverse case.");
        if (!ontarioCoupleValues.Any())
            throw new DomainException("A household budget needs at least one cited value for a couple in Ottawa.");
        if (!quebecCoupleValues.Any())
            throw new DomainException("A household budget needs at least one cited value for a couple in Gatineau.");
        if (!ontarioSingleParentValues.Any())
            throw new DomainException("A household budget needs at least one cited value for a parent without spouse in Ottawa.");
        if (!quebecSingleParentValues.Any())
            throw new DomainException("A household budget needs at least one cited value for a parent without spouse in Gatineau.");
        if (!ontarioChildrenValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the children in Ottawa.");
        if (!salesTaxBasketValues.Any())
            throw new DomainException("A household budget needs at least one cited value of the household basket.");
        if (!ottawaSalesTaxValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the sales taxes in Ottawa.");
        if (!gatineauSalesTaxValues.Any())
            throw new DomainException("A household budget needs at least one cited value for the sales taxes in Gatineau.");

        Parameters = parameters;
        OntarioResidentValues = ontarioResidentValues.ToList().AsReadOnly();
        QuebecResidentValues = quebecResidentValues.ToList().AsReadOnly();
        QuebecCommuterValues = quebecCommuterValues.ToList().AsReadOnly();
        OntarioCommuterValues = ontarioCommuterValues.ToList().AsReadOnly();
        QuebecCommuterCashFlowValues = quebecCommuterCashFlowValues.ToList().AsReadOnly();
        OntarioCommuterCashFlowValues = ontarioCommuterCashFlowValues.ToList().AsReadOnly();
        OntarioCoupleValues = ontarioCoupleValues.ToList().AsReadOnly();
        QuebecCoupleValues = quebecCoupleValues.ToList().AsReadOnly();
        OntarioSingleParentValues = ontarioSingleParentValues.ToList().AsReadOnly();
        QuebecSingleParentValues = quebecSingleParentValues.ToList().AsReadOnly();
        OntarioChildrenValues = ontarioChildrenValues.ToList().AsReadOnly();
        SalesTaxBasketValues = salesTaxBasketValues.ToList().AsReadOnly();
        OttawaSalesTaxValues = ottawaSalesTaxValues.ToList().AsReadOnly();
        GatineauSalesTaxValues = gatineauSalesTaxValues.ToList().AsReadOnly();
    }

    public TaxationParameters Parameters { get; }
    public IReadOnlyList<CitedValue> OntarioResidentValues { get; }
    public IReadOnlyList<CitedValue> QuebecResidentValues { get; }
    public IReadOnlyList<CitedValue> QuebecCommuterValues { get; }
    public IReadOnlyList<CitedValue> OntarioCommuterValues { get; }
    public IReadOnlyList<CitedValue> QuebecCommuterCashFlowValues { get; }
    public IReadOnlyList<CitedValue> OntarioCommuterCashFlowValues { get; }
    public IReadOnlyList<CitedValue> OntarioCoupleValues { get; }
    public IReadOnlyList<CitedValue> QuebecCoupleValues { get; }
    public IReadOnlyList<CitedValue> OntarioSingleParentValues { get; }
    public IReadOnlyList<CitedValue> QuebecSingleParentValues { get; }
    public IReadOnlyList<CitedValue> OntarioChildrenValues { get; }
    public IReadOnlyList<CitedBasketValue> SalesTaxBasketValues { get; }
    public IReadOnlyList<CitedValue> OttawaSalesTaxValues { get; }
    public IReadOnlyList<CitedValue> GatineauSalesTaxValues { get; }

    // The cited values of the household basket that that basket reads: those of every basket, of the quintiles it interpolates and of
    // its type of household on the categories of the children it takes from it.
    public IReadOnlyList<CitedValue> BasketValuesOf(SalesTaxBasket basket) =>
        [.. SalesTaxBasketValues.Where(value => value.IsReadBy(basket)).Select(value => value.Value)];

    // A record compares a list by reference: CitedTaxation compares the elements of its lists, in their order, so that two
    // CitedTaxation built from equal lists are equal.
    public bool Equals(CitedTaxation? other) =>
        other is not null
        && Equals(Parameters, other.Parameters)
        && OntarioResidentValues.SequenceEqual(other.OntarioResidentValues)
        && QuebecResidentValues.SequenceEqual(other.QuebecResidentValues)
        && QuebecCommuterValues.SequenceEqual(other.QuebecCommuterValues)
        && OntarioCommuterValues.SequenceEqual(other.OntarioCommuterValues)
        && QuebecCommuterCashFlowValues.SequenceEqual(other.QuebecCommuterCashFlowValues)
        && OntarioCommuterCashFlowValues.SequenceEqual(other.OntarioCommuterCashFlowValues)
        && OntarioCoupleValues.SequenceEqual(other.OntarioCoupleValues)
        && QuebecCoupleValues.SequenceEqual(other.QuebecCoupleValues)
        && OntarioSingleParentValues.SequenceEqual(other.OntarioSingleParentValues)
        && QuebecSingleParentValues.SequenceEqual(other.QuebecSingleParentValues)
        && OntarioChildrenValues.SequenceEqual(other.OntarioChildrenValues)
        && SalesTaxBasketValues.SequenceEqual(other.SalesTaxBasketValues)
        && OttawaSalesTaxValues.SequenceEqual(other.OttawaSalesTaxValues)
        && GatineauSalesTaxValues.SequenceEqual(other.GatineauSalesTaxValues);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Parameters);
        foreach (var item in OntarioResidentValues)
            hash.Add(item);
        foreach (var item in QuebecResidentValues)
            hash.Add(item);
        foreach (var item in QuebecCommuterValues)
            hash.Add(item);
        foreach (var item in OntarioCommuterValues)
            hash.Add(item);
        foreach (var item in QuebecCommuterCashFlowValues)
            hash.Add(item);
        foreach (var item in OntarioCommuterCashFlowValues)
            hash.Add(item);
        foreach (var item in OntarioCoupleValues)
            hash.Add(item);
        foreach (var item in QuebecCoupleValues)
            hash.Add(item);
        foreach (var item in OntarioSingleParentValues)
            hash.Add(item);
        foreach (var item in QuebecSingleParentValues)
            hash.Add(item);
        foreach (var item in OntarioChildrenValues)
            hash.Add(item);
        foreach (var item in SalesTaxBasketValues)
            hash.Add(item);
        foreach (var item in OttawaSalesTaxValues)
            hash.Add(item);
        foreach (var item in GatineauSalesTaxValues)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
