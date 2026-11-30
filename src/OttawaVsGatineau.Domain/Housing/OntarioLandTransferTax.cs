using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The land transfer tax of Ontario on land with one or two single family residences (data/<year>/ontario/land-transfer-tax.json; task
// 5.18): its brackets on the value of the consideration, the price of an existing house, and the most that the refund of a first-time
// home buyer gives back. Ottawa levies no municipal land transfer tax.
public sealed record OntarioLandTransferTax
{
    public OntarioLandTransferTax(IEnumerable<TransferTaxBracket> brackets, Money firstTimeBuyerRefundMaximum)
    {
        if (brackets is null)
            throw new DomainException("Brackets cannot be missing.");
        if (brackets.Contains(default!))
            throw new DomainException("Brackets cannot hold a missing value.");
        if (firstTimeBuyerRefundMaximum is null || firstTimeBuyerRefundMaximum < Money.Zero)
            throw new DomainException($"The most that the refund of a first-time home buyer gives back, {firstTimeBuyerRefundMaximum}, is missing or negative.");

        Brackets = brackets.ToList().AsReadOnly();
        TransferTaxBracket.CheckSchedule(Brackets, "land transfer tax of Ontario");
        FirstTimeBuyerRefundMaximum = firstTimeBuyerRefundMaximum;
    }

    public IReadOnlyList<TransferTaxBracket> Brackets { get; }
    public Money FirstTimeBuyerRefundMaximum { get; }

    // The tax on a house of that price.
    public Money TaxOn(Money price) => TransferTaxBracket.DutiesOn(Brackets, price);

    // The refund of a first-time home buyer who paid that tax: the tax, at most the maximum.
    public Money FirstTimeBuyerRefundOf(Money tax) => Money.Min(tax, FirstTimeBuyerRefundMaximum);

    // A record compares a list by reference: OntarioLandTransferTax compares the elements of its lists, in their order, so that two
    // OntarioLandTransferTax built from equal lists are equal.
    public bool Equals(OntarioLandTransferTax? other) =>
        other is not null
        && Brackets.SequenceEqual(other.Brackets)
        && Equals(FirstTimeBuyerRefundMaximum, other.FirstTimeBuyerRefundMaximum);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Brackets)
            hash.Add(item);
        hash.Add(FirstTimeBuyerRefundMaximum);
        return hash.ToHashCode();
    }
}
