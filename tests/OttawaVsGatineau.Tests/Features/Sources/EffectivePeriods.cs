using System.Text.RegularExpressions;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// Checks the periods of effect of a catalog (data/README.md, docs/architecture.md D6): amounts that change during a payment period are
// a list named periods, each element bounded by its first and last month, effectiveFrom and effectiveUntil { year, month }, in order and
// without gap. Whether the periods cover what a calculation needs is the rule of the module that translates the file. Each error names
// the file and the JSON path of the value, as the catalog does.
internal static partial class EffectivePeriods
{
    private const string Format = "a period of effect is an element of a list named periods, with effectiveFrom and effectiveUntil { year, month } (data/README.md)";

    public static IReadOnlyList<string> ErrorsOf(ReferenceCatalog catalog)
    {
        var errors = new List<string>();
        foreach (var document in catalog.Documents)
        {
            var lists = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var (path, _) in document.Values)
            {
                var element = PeriodElement().Match(path);
                if (element.Success)
                    lists.Add(element.Groups["list"].Value);

                if ((path.Contains(".effectiveFrom.", StringComparison.Ordinal) || path.Contains(".effectiveUntil.", StringComparison.Ordinal))
                    && !Bound().IsMatch(path))
                    errors.Add($"{document.File}: {path}: {Format}.");
            }

            foreach (var list in lists)
                CheckList(document, list, errors);
        }

        return errors;
    }

    private static void CheckList(ReferenceDocument document, string list, List<string> errors)
    {
        DateOnly? previousUntil = null;
        for (var index = 0; index < document.Count(list); index++)
        {
            var element = $"{list}[{index}]";
            var from = Month(document, $"{element}.effectiveFrom", errors);
            var until = Month(document, $"{element}.effectiveUntil", errors);
            if (from is null || until is null)
            {
                previousUntil = null;
                continue;
            }

            if (until < from)
                errors.Add($"{document.File}: {element}.effectiveUntil: {until:yyyy-MM} is before effectiveFrom {from:yyyy-MM}.");
            if (previousUntil is not null && from != previousUntil.Value.AddMonths(1))
                errors.Add(
                    $"{document.File}: {element}.effectiveFrom: {from:yyyy-MM} does not follow the end of the previous period, "
                    + $"{previousUntil:yyyy-MM}: the periods follow each other in order, without gap nor overlap.");

            previousUntil = until;
        }
    }

    private static DateOnly? Month(ReferenceDocument document, string bound, List<string> errors)
    {
        var year = document.FindValue($"{bound}.year");
        var month = document.FindValue($"{bound}.month");
        if (year is null || month is null)
        {
            errors.Add($"{document.File}: {bound}: missing its year or its month: {Format}.");
            return null;
        }

        if (year.Value != decimal.Truncate(year.Value) || year.Value is < 1 or > 9999)
        {
            errors.Add($"{document.File}: {bound}.year: {year.Value} is not a year.");
            return null;
        }

        if (month.Value != decimal.Truncate(month.Value) || month.Value is < 1 or > 12)
        {
            errors.Add($"{document.File}: {bound}.month: {month.Value} is not a month from 1 to 12.");
            return null;
        }

        return new DateOnly((int)year.Value, (int)month.Value, 1);
    }

    // A value of an element of a list named periods, such as $.familyAllowance.periods[0].maximumPerChild.
    [GeneratedRegex(@"^(?<list>.*\.periods)\[\d+\]\.")]
    private static partial Regex PeriodElement();

    // A bound of a period of effect, such as $.familyAllowance.periods[0].effectiveFrom.month.
    [GeneratedRegex(@"^.*\.periods\[\d+\]\.(effectiveFrom|effectiveUntil)\.(year|month)$")]
    private static partial Regex Bound();
}
