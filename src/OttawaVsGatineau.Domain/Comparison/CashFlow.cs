using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The cash flow of the adult who works on the other side of the river from its residence (docs/product/spec.md, section 3; task 2.5),
// a part of the result apart from its lines: what is left per year never reads it. It holds the province of residence of the adult,
// whose side of the comparison it belongs to (Quebec for Gatineau, Ontario for Ottawa), the trace of its withholdings and of the
// settlement of its returns under the line identifiers of the reference cases (withholding.*, settlement.*, instalments.*), the
// confidence of every cited value it uses, the due dates of its instalments, the date of the balance to pay when its date is cited,
// and the notes on what it assumes, which the site shows with it. In a couple (task 2.8), each adult who works on the other side of its
// residence has its own, which names the adult, 1 or 2, and whose trace puts its lines under the prefix of the adult (adult-1.,
// adult-2.); an adult alone is adult 1, without prefix.
public sealed record CashFlow
{
    public CashFlow(
        Province residence,
        ComputationTrace trace,
        LineConfidence confidence,
        IEnumerable<DateOnly> instalmentDueDates,
        DateOnly? balanceDueDate,
        IEnumerable<Assumption> notes,
        int adult = 1)
    {
        if (adult is < 1 or > Household.MaximumAdults)
            throw new DomainException($"The adult {adult} of a cash flow is neither 1 nor 2.");
        if (!Enum.IsDefined(residence))
            throw new DomainException($"The province of residence of a cash flow, {(int)residence}, is not a province.");
        Trace = trace ?? throw new DomainException("A cash flow needs the trace of its calculation.");
        if (trace.Steps.Count == 0)
            throw new DomainException("A cash flow needs one step at least in its trace.");
        Confidence = confidence ?? throw new DomainException("A cash flow needs its confidence.");
        var dates = instalmentDueDates?.ToArray() ?? throw new DomainException("A cash flow needs the due dates of its instalments, none when it has none.");
        for (var index = 1; index < dates.Length; index++)
        {
            if (dates[index] <= dates[index - 1])
                throw new DomainException($"The due date {index + 1} of the instalments of a cash flow, {dates[index]:yyyy-MM-dd}, is not after the one before.");
        }

        var all = notes?.ToArray() ?? throw new DomainException("A cash flow needs its notes, none when it has none.");
        if (all.Any(note => note is null))
            throw new DomainException("A note of a cash flow is missing.");
        if (all.GroupBy(note => note.Id, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } twice)
            throw new DomainException($"The note {twice.Key} appears twice in a cash flow.");

        Adult = adult;
        Residence = residence;
        InstalmentDueDates = Array.AsReadOnly(dates);
        BalanceDueDate = balanceDueDate;
        Notes = Array.AsReadOnly(all);
    }

    // The adult of the household whose cash flow it is: 1 or 2.
    public int Adult { get; }

    public Province Residence { get; }

    public ComputationTrace Trace { get; }

    // The weakest level of the values the cash flow uses, the oldest day one of them was recorded, and their sources.
    public LineConfidence Confidence { get; }

    // Every source the cash flow cites, once each, ordered by id.
    public IReadOnlyList<Source> Sources => Confidence.Sources;

    // The due dates of the instalments of either return, ascending, none when no instalment is required.
    public IReadOnlyList<DateOnly> InstalmentDueDates { get; }

    // The day the balance of the Quebec return is due when there is one to pay, null otherwise.
    public DateOnly? BalanceDueDate { get; }

    // The notes the site shows with the cash flow, in their order.
    public IReadOnlyList<Assumption> Notes { get; }

    public bool Equals(CashFlow? other) =>
        other is not null && Adult == other.Adult && Residence == other.Residence && Trace == other.Trace && Confidence == other.Confidence
        && InstalmentDueDates.SequenceEqual(other.InstalmentDueDates) && BalanceDueDate == other.BalanceDueDate && Notes.SequenceEqual(other.Notes);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Adult);
        hash.Add(Residence);
        hash.Add(Trace);
        hash.Add(Confidence);
        foreach (var date in InstalmentDueDates)
            hash.Add(date);
        hash.Add(BalanceDueDate);
        foreach (var note in Notes)
            hash.Add(note);
        return hash.ToHashCode();
    }
}
