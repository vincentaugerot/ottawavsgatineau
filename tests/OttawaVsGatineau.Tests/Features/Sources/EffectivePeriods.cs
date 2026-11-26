using System.Text.RegularExpressions;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// Checks the periods of effect of a catalog (data/README.md, docs/architecture.md D6): amounts that change during a payment period are
// a list named periods, each element bounded by its first and last month, effectiveFrom and effectiveUntil { year, month }, in order and
// without gap. A bound may name its day too, { year, month, day }, for a change that takes effect during a month (the QST of
// July 15, 2026): without it, a period starts on the first day of its first month and ends on the last day of its last month. Whether the periods cover what a calculation needs is the rule of the module that translates the file. Each error names
// the file and the JSON path of the value, as the catalog does.
internal static partial class EffectivePeriods
{
    private const string Format =
        "a period of effect is an element of a list named periods, with effectiveFrom and effectiveUntil { year, month }, "
        + "and their day if any (data/README.md)";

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
        PeriodBound? previousUntil = null;
        for (var index = 0; index < document.Count(list); index++)
        {
            var element = $"{list}[{index}]";
            var from = BoundOf(document, $"{element}.effectiveFrom", isEnd: false, errors);
            var until = BoundOf(document, $"{element}.effectiveUntil", isEnd: true, errors);
            if (from is null || until is null)
            {
                previousUntil = null;
                continue;
            }

            if (until.Day < from.Day)
                errors.Add($"{document.File}: {element}.effectiveUntil: {until} is before effectiveFrom {from}.");
            if (previousUntil is not null && from.Day != previousUntil.Day.AddDays(1))
                errors.Add(
                    $"{document.File}: {element}.effectiveFrom: {from} does not follow the end of the previous period, "
                    + $"{previousUntil}: the periods follow each other in order, without gap nor overlap.");

            previousUntil = until;
        }
    }

    // A bound of a period: the day it stands for (the first or the last day of its month without a day of its own), written as the
    // file writes it, a month or a day.
    private sealed record PeriodBound(DateOnly Day, string Text)
    {
        public override string ToString() => Text;
    }

    private static PeriodBound? BoundOf(ReferenceDocument document, string bound, bool isEnd, List<string> errors)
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

        var first = new DateOnly((int)year.Value, (int)month.Value, 1);
        var day = document.FindValue($"{bound}.day");
        if (day is null)
            return new PeriodBound(isEnd ? first.AddMonths(1).AddDays(-1) : first, $"{first:yyyy-MM}");

        var daysInMonth = DateTime.DaysInMonth(first.Year, first.Month);
        if (day.Value != decimal.Truncate(day.Value) || day.Value < 1 || day.Value > daysInMonth)
        {
            errors.Add($"{document.File}: {bound}.day: {day.Value} is not a day of {first:yyyy-MM}.");
            return null;
        }

        var date = first.AddDays((int)day.Value - 1);
        return new PeriodBound(date, $"{date:yyyy-MM-dd}");
    }

    // A value of an element of a list named periods, such as $.familyAllowance.periods[0].maximumPerChild.
    [GeneratedRegex(@"^(?<list>.*\.periods)\[\d+\]\.")]
    private static partial Regex PeriodElement();

    // A bound of a period of effect, such as $.familyAllowance.periods[0].effectiveFrom.month.
    [GeneratedRegex(@"^.*\.periods\[\d+\]\.(effectiveFrom|effectiveUntil)\.(year|month|day)$")]
    private static partial Regex Bound();
}
