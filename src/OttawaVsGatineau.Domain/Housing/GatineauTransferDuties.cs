using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The transfer duties of the City of Gatineau (data/<year>/gatineau/transfer-duties.json; task 5.18): its brackets, those since February
// 25, 2026, the purchase being assumed after it, without exemption for a first buyer.
public sealed record GatineauTransferDuties
{
    public GatineauTransferDuties(IEnumerable<TransferTaxBracket> brackets)
    {
        if (brackets is null)
            throw new DomainException("Brackets cannot be missing.");
        if (brackets.Contains(default!))
            throw new DomainException("Brackets cannot hold a missing value.");

        Brackets = brackets.ToList().AsReadOnly();
        TransferTaxBracket.CheckSchedule(Brackets, "transfer duties of Gatineau");
    }

    public IReadOnlyList<TransferTaxBracket> Brackets { get; }

    // The duties on that base.
    public Money DutiesOn(Money @base) => TransferTaxBracket.DutiesOn(Brackets, @base);

    // A record compares a list by reference: GatineauTransferDuties compares the elements of its lists, in their order, so that two
    // GatineauTransferDuties built from equal lists are equal.
    public bool Equals(GatineauTransferDuties? other) =>
        other is not null
        && Brackets.SequenceEqual(other.Brackets);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Brackets)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
