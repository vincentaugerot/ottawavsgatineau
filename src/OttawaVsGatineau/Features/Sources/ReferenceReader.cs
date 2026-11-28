using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Features.Sources;

// Reads the cited values of one reference document into the value objects of the domain and gathers its errors, each naming the file
// and the path at fault: a value missing, a value the domain refuses, or a rule between values reported at the path of their group.
// A group is built only when every value it needs was read, so that one error is never reported twice. Each cited value found is
// added to read, when given: the values the parameters are translated from, whose citations give the confidence of a result. It is a
// type of the contract of Sources, beside ReferenceDocument, so that each module translates its own files with it (Taxation, then
// Childcare in task 2.14), and each period of effect with the one reader of its bounds (Housing and Transportation, task 5.2).
public sealed class ReferenceReader(ReferenceDocument document, ICollection<ReferenceValue>? read = null)
{
    private readonly List<string> _errors = [];

    private bool _complete = true;

    public IReadOnlyList<string> Errors => _errors;

    public Money? Money(string path) => Read(path, value => new Money(value));

    // The amount at that path, or null without error when the file has none there, such as the ceiling of the last bracket.
    public Money? OptionalMoney(string path) =>
        document.FindValue(path) is null ? null : Money(path);

    public Rate? Rate(string path) => Read(path, value => new Rate(value));

    // The rate at that path, or null without error when the file has none there, such as the reduction of a tier of one rate.
    public Rate? OptionalRate(string path) =>
        document.FindValue(path) is null ? null : Rate(path);

    // The number at that path as the file writes it, such as a multiplier; null, with an error, when the file has none there.
    public decimal? Number(string path)
    {
        if (document.FindValue(path) is { } cited)
        {
            read?.Add(new ReferenceValue(path, cited));
            return cited.Value;
        }

        Error(path, "value missing.");
        _complete = false;
        return null;
    }

    // The number of items of the list at that path; zero, with an error, when the file has no list there.
    public int Count(string path)
    {
        try
        {
            return document.Count(path);
        }
        catch (KeyNotFoundException)
        {
            Error(path, "list missing.");
            _complete = false;
            return 0;
        }
    }

    // The period of effect of the element of a list at that group, such as $.periods[1]: its four whole numbers, effectiveFrom and
    // effectiveUntil { year, month } (data/README.md, "periods"), each cited value read; null, with an error at the path at fault, when
    // one is missing, is not a whole number, or when the domain refuses the period, such as a month 13 or an end before its start.
    public EffectivePeriod? Period(string group)
    {
        var fromYear = Number($"{group}.effectiveFrom.year");
        var fromMonth = Number($"{group}.effectiveFrom.month");
        var untilYear = Number($"{group}.effectiveUntil.year");
        var untilMonth = Number($"{group}.effectiveUntil.month");
        return Build(group, () => new EffectivePeriod(
            WholeNumber(fromYear!.Value, $"{group}.effectiveFrom.year"),
            WholeNumber(fromMonth!.Value, $"{group}.effectiveFrom.month"),
            WholeNumber(untilYear!.Value, $"{group}.effectiveUntil.year"),
            WholeNumber(untilMonth!.Value, $"{group}.effectiveUntil.month")));
    }

    // The number as an int, or a DomainException that names its path when it is not a whole number, such as a month of 3.5.
    public static int WholeNumber(decimal value, string path) =>
        value == decimal.Truncate(value) && value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new DomainException($"{path} is {value}, not a whole number.");

    public T? Build<T>(string path, Func<T> build) where T : class
    {
        if (!_complete)
            return null;

        try
        {
            return build();
        }
        catch (DomainException exception)
        {
            Error(path, exception.Message);
            _complete = false;
            return null;
        }
    }

    // The value built, or a ReferenceDataException with every error of the document.
    public T Result<T>(T? value) where T : class =>
        _errors.Count == 0 && value is not null ? value : throw new ReferenceDataException(_errors);

    private T? Read<T>(string path, Func<decimal, T> build) where T : class
    {
        if (document.FindValue(path) is not { } cited)
        {
            Error(path, "value missing.");
            _complete = false;
            return null;
        }

        read?.Add(new ReferenceValue(path, cited));
        try
        {
            return build(cited.Value);
        }
        catch (DomainException exception)
        {
            Error(path, exception.Message);
            _complete = false;
            return null;
        }
    }

    private void Error(string path, string message) => _errors.Add($"{document.File}: {path}: {message}");
}
