using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The shape of the reference cases of data/reference-cases/<year>/<case>.json and of their worksheets
// docs/reference-cases/<year>/<case>.md (docs/architecture.md, D5; format in data/reference-cases/README.md), checked without any
// calculation: the code that computes them is tested against their amounts, so their shape is all a test may check here. Every error
// names the file of the case and the field at fault, and all the errors of all the cases are gathered at once.
internal static partial class ReferenceCases
{
    public const string Readme = "data/reference-cases/README.md";

    public static readonly IReadOnlySet<string> Sides = new HashSet<string>(StringComparer.Ordinal) { "ottawa", "gatineau" };

    private static readonly IReadOnlySet<string> Ages = new HashSet<string>(StringComparer.Ordinal) { "under-65" };

    private static readonly IReadOnlySet<string> Workplaces = new HashSet<string>(StringComparer.Ordinal) { "ottawa", "gatineau", "remote" };

    private static readonly IReadOnlySet<string> Housings = new HashSet<string>(StringComparer.Ordinal) { "tenant" };

    private const string Total = "total.taxes-and-contributions";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    // The line identifiers of the table of the section "Identifiants de ligne" of data/reference-cases/README.md.
    public static IReadOnlyList<string> LineIdsOf(string readme)
    {
        var section = LineIdsSection().Match(readme);
        if (!section.Success)
            throw new InvalidOperationException($"{Readme} has no section \"## Identifiants de ligne\".");

        return [.. LineIdRow().Matches(section.Groups["table"].Value).Select(row => row.Groups["id"].Value)];
    }

    // The cases of data/reference-cases/ under the root of a clone, by their path in it.
    public static IReadOnlyList<string> CaseFiles(string root)
    {
        var folder = Path.Combine(root, "data", "reference-cases");
        return Directory.Exists(folder)
            ? [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
                .Where(path => path != Readme)
                .Order(StringComparer.Ordinal)]
            : [];
    }

    // Every error of every case under the root of a clone: its cases, its worksheets, against a catalog for the sources and the values
    // of data/, the captures of a folder and the line identifiers of the README.
    public static IReadOnlyList<string> ErrorsOf(string root, ReferenceCatalog catalog, string capturesFolder, IReadOnlyCollection<string> lineIds)
    {
        var errors = new List<string>();
        var known = new HashSet<string>(lineIds, StringComparer.Ordinal);
        foreach (var file in CaseFiles(root))
        {
            var path = CasePath().Match(file);
            if (!path.Success)
            {
                errors.Add($"{file}: a reference case is data/reference-cases/<year>/<case>.json, <case> in lowercase words and digits separated by a hyphen.");
                continue;
            }

            CaseFile? @case;
            try
            {
                @case = JsonSerializer.Deserialize<CaseFile>(File.ReadAllBytes(Path.Combine(root, file)), Options);
            }
            catch (JsonException exception)
            {
                errors.Add($"{file}: {exception.Message}");
                continue;
            }

            if (@case is null)
            {
                errors.Add($"{file}: the case is null.");
                continue;
            }

            var check = new Check(file, root, catalog, capturesFolder, known);
            check.Case(@case, int.Parse(path.Groups["year"].Value, CultureInfo.InvariantCulture), path.Groups["id"].Value);
            errors.AddRange(check.Errors);
        }

        return errors;
    }

    // An amount as the worksheets write it, in the Canadian format: 1 311,75 $.
    public static string Canadian(decimal amount)
    {
        var text = Math.Abs(amount).ToString("0.00", CultureInfo.InvariantCulture);
        var units = text[..^3];
        var grouped = new StringBuilder();
        for (var index = 0; index < units.Length; index++)
        {
            if (index > 0 && (units.Length - index) % 3 == 0)
                grouped.Append(' ');
            grouped.Append(units[index]);
        }

        return $"{(amount < 0 ? "-" : "")}{grouped},{text[^2..]} $";
    }

    private sealed class Check(string file, string root, ReferenceCatalog catalog, string capturesFolder, HashSet<string> lineIds)
    {
        public List<string> Errors { get; } = [];

        private void Error(string field, string message) => Errors.Add($"{file}: {field}: {message}");

        public void Case(CaseFile @case, int year, string id)
        {
            if (@case.Id != id)
                Error("id", $"'{@case.Id}' is not the name of the file, '{id}'.");
            if (@case.Year != year)
                Error("year", $"{@case.Year} is not the year of the folder, {year}.");
            if (!Sides.Contains(@case.Side))
                Error("side", $"'{@case.Side}' is none of {string.Join(", ", Sides)}.");

            Household(@case.Household);
            var forms = Forms(@case.Forms);
            var worksheet = $"docs/reference-cases/{year}/{id}.md";
            if (@case.Worksheet != worksheet)
                Error("worksheet", $"'{@case.Worksheet}' is not '{worksheet}'.");

            Lines(@case.Lines, forms, year);
            Worksheet(worksheet, @case.Lines);
            Oracles(@case.Oracles, @case.Lines, $"data/reference-cases/{year}/{id}.json");
            var status = Verification(@case.Verification);
            if (status is VerificationStatus.CounterChecked or VerificationStatus.Reviewed)
            {
                for (var index = 0; index < @case.Oracles.Count; index++)
                {
                    if (@case.Oracles[index].CounterCheck is null)
                        Error($"oracles[{index}].counterCheck", "missing: the maintainer redoes every reading of an oracle of a case before counter-checking it (docs/sources/contre-verification.md).");
                }
            }
        }

        private void Household(HouseholdEntry household)
        {
            if (string.IsNullOrWhiteSpace(household.Description))
                Error("household.description", "empty.");
            if (household.Adults.Count is < 1 or > 2)
                Error("household.adults", $"{household.Adults.Count} adults: a household has one or two.");
            for (var index = 0; index < household.Adults.Count; index++)
            {
                var adult = household.Adults[index];
                if (!Ages.Contains(adult.Age))
                    Error($"household.adults[{index}].age", $"'{adult.Age}' is none of {string.Join(", ", Ages)}.");
                if (adult.EmploymentIncome < 0 || !IsInCents(adult.EmploymentIncome))
                    Error($"household.adults[{index}].employmentIncome", $"{adult.EmploymentIncome} is not an amount in dollars and cents, zero or more.");
                if (!Workplaces.Contains(adult.Workplace))
                    Error($"household.adults[{index}].workplace", $"'{adult.Workplace}' is none of {string.Join(", ", Workplaces)}.");
            }

            for (var index = 0; index < household.Children.Count; index++)
            {
                if (household.Children[index].Age is < 0 or > 17)
                    Error($"household.children[{index}].age", $"{household.Children[index].Age} is not an age from 0 to 17.");
            }

            if (!Housings.Contains(household.Housing))
                Error("household.housing", $"'{household.Housing}' is none of {string.Join(", ", Housings)}.");
        }

        private HashSet<string> Forms(IReadOnlyList<FormEntry> forms)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < forms.Count; index++)
            {
                var form = forms[index];
                if (!ids.Add(form.Id))
                    Error($"forms[{index}].id", $"'{form.Id}' is declared twice.");
                if (!catalog.Sources.Any(source => source.Id == form.Source))
                    Error($"forms[{index}].source", $"'{form.Source}' is not in data/sources.json.");
                Capture($"forms[{index}].capture", form.Capture);
            }

            return ids;
        }

        private void Lines(IReadOnlyList<LineEntry> lines, HashSet<string> forms, int year)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var field = $"lines[{index}]";
                if (!lineIds.Contains(line.Id))
                    Error($"{field}.id", $"'{line.Id}' is not a line identifier of {Readme}: add it to its table first.");
                if (!ids.Add(line.Id))
                    Error($"{field}.id", $"'{line.Id}' is there twice.");
                if (!IsInCents(line.Amount))
                    Error($"{field}.amount", $"{line.Amount} has more than two decimals: an expected amount is to the cent.");
                if (line.Form is not null && !forms.Contains(line.Form))
                    Error($"{field}.form", $"'{line.Form}' is none of the forms of the case.");
                if ((line.Form is null) != string.IsNullOrWhiteSpace(line.FormLine))
                    Error($"{field}.formLine", "a line of a form is given with its form, and only then.");

                for (var reference = 0; reference < line.Data.Count; reference++)
                    Value($"{field}.data[{reference}]", line.Data[reference], year);
            }

            if (!ids.Contains(Total))
                Error("lines", $"no line '{Total}': every case gives its total of taxes and contributions.");
        }

        private void Value(string field, DataEntry data, int year)
        {
            var document = catalog.Documents.SingleOrDefault(document => document.File == data.File);
            if (document is null)
                Error($"{field}.file", $"'{data.File}' is not a reference file of data/.");
            else if (document.Year != year)
                Error($"{field}.file", $"'{data.File}' is a file of {document.Year}, not of the year of the case, {year}.");
            else if (document.FindValue(data.Path) is null)
                Error($"{field}.path", $"'{data.Path}' is not a cited value of {data.File}.");
        }

        // Each line of the case has one row of the worksheet, which starts with its identifier, cites its form and its data and ends
        // with its amount; each row of the worksheet is a line of the case.
        private void Worksheet(string worksheet, IReadOnlyList<LineEntry> lines)
        {
            var path = Path.Combine(root, worksheet);
            if (!File.Exists(path))
            {
                Error("worksheet", $"no worksheet '{worksheet}'.");
                return;
            }

            var rows = File.ReadAllLines(path)
                .Select(row => WorksheetRow().Match(row))
                .Where(row => row.Success)
                .ToList();
            foreach (var line in lines)
            {
                var matching = rows.Where(row => row.Groups["id"].Value == line.Id).ToList();
                if (matching.Count != 1)
                {
                    Error("worksheet", $"{matching.Count} rows of '{worksheet}' for line '{line.Id}': one row per line, which starts with | `{line.Id}` |.");
                    continue;
                }

                var cells = matching[0].Groups["cells"].Value.Split('|').Select(cell => cell.Trim()).ToList();
                if (cells.Count != 5 || cells.Any(cell => cell.Length == 0))
                    Error("worksheet", $"the row of line '{line.Id}' in '{worksheet}' does not have its five cells after the line: label, form, calculation, data, amount.");
                else if (cells[^1] != Canadian(line.Amount))
                    Error("worksheet", $"the row of line '{line.Id}' in '{worksheet}' ends with '{cells[^1]}', not with the amount of the case, '{Canadian(line.Amount)}'.");
            }

            foreach (var extra in rows.Select(row => row.Groups["id"].Value).Where(id => lines.All(line => line.Id != id)).Distinct())
                Error("worksheet", $"the row of line '{extra}' in '{worksheet}' is not a line of the case.");
        }

        // Each case has at least one reading of an oracle (docs/architecture.md, D5), taken by a flow of tools/capture/flows/ on that case.
        // Each amount of a reading is the sum of amounts of the amounts.json of its capture, as shown without their sign, and compares
        // with the lines of the case it adds and subtracts: its expected amount and its gap are those lines, and a gap of more than a
        // dollar has its explanation.
        private void Oracles(IReadOnlyList<OracleEntry> oracles, IReadOnlyList<LineEntry> lines, string caseFile)
        {
            if (oracles.Count == 0)
                Error("oracles", "no reading of an oracle: every case has at least one (task 1.11).");

            var amounts = lines.GroupBy(line => line.Id, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First().Amount, StringComparer.Ordinal);
            for (var index = 0; index < oracles.Count; index++)
            {
                var oracle = oracles[index];
                var field = $"oracles[{index}]";
                if (!catalog.Sources.Any(source => source.Id == oracle.Source))
                    Error($"{field}.source", $"'{oracle.Source}' is not in data/sources.json.");
                Capture($"{field}.capture", oracle.Capture);
                // The flows of the clone whose data/captures/ these are.
                if (!File.Exists(Path.Combine(capturesFolder, "..", "..", "tools", "capture", "flows", $"{oracle.Flow}.ts")))
                    Error($"{field}.flow", $"'{oracle.Flow}' is not a flow of tools/capture/flows/.");
                var read = FlowCapture($"{field}.capture", oracle.Capture, oracle.Flow, caseFile);
                if (oracle.Lines.Count == 0)
                    Error($"{field}.lines", "no amount: a reading compares at least one amount of the oracle with the case.");

                for (var line = 0; line < oracle.Lines.Count; line++)
                    OracleLine($"{field}.lines[{line}]", oracle.Lines[line], amounts, read);
                if (oracle.CounterCheck is { } counterCheck)
                    CounterCheck($"{field}.counterCheck", counterCheck, oracle, caseFile);
            }
        }

        // The reading of an oracle redone by the maintainer to counter-check the case (docs/sources/contre-verification.md): a capture of
        // its own, taken by the same flow on the same case, never the capture of the agent, in which every amount the reading compares is
        // read; or, for a calculator the flow can no longer replay, a reading by hand, whose note says what was read.
        private void CounterCheck(string field, CounterCheckEntry counterCheck, OracleEntry oracle, string caseFile)
        {
            if (counterCheck.Note is { } note && string.IsNullOrWhiteSpace(note))
                Error($"{field}.note", "empty.");
            if (counterCheck.Capture is null)
            {
                if (string.IsNullOrWhiteSpace(counterCheck.Note))
                    Error($"{field}.note", "missing: a reading redone by hand, without a capture, says in its note what was read.");
                return;
            }

            if (counterCheck.Capture == oracle.Capture)
            {
                Error($"{field}.capture", $"'{counterCheck.Capture}' is the capture of the agent: the maintainer redoes the reading under a capture of their own.");
                return;
            }

            Capture($"{field}.capture", counterCheck.Capture);
            var read = FlowCapture($"{field}.capture", counterCheck.Capture, oracle.Flow, caseFile);
            if (read is null)
                return;

            var missing = oracle.Lines.SelectMany(line => line.From).Distinct(StringComparer.Ordinal).Where(key => !read.ContainsKey(key)).ToList();
            if (missing.Count > 0)
                Error($"{field}.capture", $"'{string.Join("', '", missing)}' is not an amount of amounts.json of the capture '{counterCheck.Capture}'.");
        }

        private void OracleLine(string field, OracleLineEntry line, Dictionary<string, decimal> amounts, IReadOnlyDictionary<string, decimal?>? read)
        {
            if (string.IsNullOrWhiteSpace(line.Label))
                Error($"{field}.label", "empty.");
            if (!IsInCents(line.Amount))
                Error($"{field}.amount", $"{line.Amount} has more than two decimals.");
            if (line.From.Count == 0)
                Error($"{field}.from", "empty: an amount is read from amounts.json of its capture.");
            else if (read is not null)
            {
                var missing = line.From.Where(key => !read.ContainsKey(key)).ToList();
                if (missing.Count > 0)
                    Error($"{field}.from", $"'{string.Join("', '", missing)}' is not an amount of amounts.json of the capture.");
                else if (line.From.Sum(key => Math.Abs(read[key] ?? 0m)) != line.Amount)
                    Error($"{field}.amount", $"{line.Amount} is not the sum of {string.Join(", ", line.From)} in amounts.json of the capture, {line.From.Sum(key => Math.Abs(read[key] ?? 0m))}.");
            }

            if (line.Add.Count == 0)
                Error($"{field}.add", "empty: an amount of an oracle compares with at least one line of the case.");
            var unknown = line.Add.Concat(line.Subtract ?? []).Where(id => !amounts.ContainsKey(id)).ToList();
            if (unknown.Count > 0)
            {
                Error($"{field}.add", $"'{string.Join("', '", unknown)}' is not a line of the case.");
                return;
            }

            var expected = line.Add.Sum(id => amounts[id]) - (line.Subtract ?? []).Sum(id => amounts[id]);
            if (line.Expected != expected)
                Error($"{field}.expected", $"{line.Expected} is not the amount of the lines of the case it compares with, {expected}.");
            if (line.Gap != line.Amount - expected)
                Error($"{field}.gap", $"{line.Gap} is not the amount of the oracle less the expected amount, {line.Amount - expected}.");
            if (line.Explanation is { } explanation && string.IsNullOrWhiteSpace(explanation))
                Error($"{field}.explanation", "empty.");
            if (Math.Abs(line.Amount - expected) > 1m && string.IsNullOrWhiteSpace(line.Explanation))
                Error($"{field}.explanation", $"a gap of {line.Amount - expected} is more than a dollar, and every such gap has its explanation.");
        }

        // The amounts of the amounts.json of a capture taken by a flow, after checking that its meta.json names that flow and that case.
        private IReadOnlyDictionary<string, decimal?>? FlowCapture(string field, string id, string flow, string caseFile)
        {
            var folder = Path.Combine(capturesFolder, id);
            var metaFile = Path.Combine(folder, "meta.json");
            var amountsFile = Path.Combine(folder, "amounts.json");
            if (!File.Exists(metaFile))
                return null;
            if (!File.Exists(amountsFile))
            {
                Error(field, $"the capture '{id}' has no amounts.json: an oracle is read by a flow of tools/capture.");
                return null;
            }

            using (var meta = JsonDocument.Parse(File.ReadAllBytes(metaFile)))
            {
                if (!meta.RootElement.TryGetProperty("flow", out var run) || run.ValueKind != JsonValueKind.Object)
                {
                    Error(field, $"the meta.json of the capture '{id}' names no flow.");
                    return null;
                }

                if (run.GetProperty("name").GetString() != flow)
                    Error(field, $"the capture '{id}' was taken by the flow '{run.GetProperty("name").GetString()}', not '{flow}'.");
                if (run.GetProperty("case").GetString() != caseFile)
                    Error(field, $"the capture '{id}' was taken on the case '{run.GetProperty("case").GetString()}', not '{caseFile}'.");
            }

            using var amounts = JsonDocument.Parse(File.ReadAllBytes(amountsFile));
            return amounts.RootElement.GetProperty("amounts").EnumerateArray().ToDictionary(
                amount => amount.GetProperty("key").GetString()!,
                amount => amount.GetProperty("amount").ValueKind == JsonValueKind.Null ? (decimal?)null : amount.GetProperty("amount").GetDecimal(),
                StringComparer.Ordinal);
        }

        private VerificationStatus? Verification(VerificationEntry verification)
        {
            var status = ReferenceDataReader.StatusOf(verification.Status);
            var by = Enum.GetValues<Verifier>().Where(verifier => ReferenceDataReader.NameOf(verifier) == verification.By).Cast<Verifier?>().SingleOrDefault();
            if (status is null)
                Error("verification.status", $"'{verification.Status}' is none of {string.Join(", ", ReferenceDataReader.StatusNames)}.");
            if (by is null)
                Error("verification.by", $"'{verification.By}' is none of agent, maintainer.");
            if (status is null || by is null)
                return null;

            try
            {
                _ = new Verification(status.Value, by.Value, verification.On, verification.Note);
                return status;
            }
            catch (DomainException exception)
            {
                Error("verification", exception.Message);
                return null;
            }
        }

        private void Capture(string field, string id)
        {
            var folder = Path.Combine(capturesFolder, id);
            if (!File.Exists(Path.Combine(folder, "text.txt")) || !File.Exists(Path.Combine(folder, "meta.json")))
                Error(field, $"no capture '{id}' in data/captures/ (text.txt and meta.json).");
        }

        private static bool IsInCents(decimal amount) => decimal.Round(amount, 2) == amount;
    }

    [GeneratedRegex(@"^data/reference-cases/(?<year>\d{4})/(?<id>[a-z0-9]+(?:-[a-z0-9]+)*)\.json$")]
    private static partial Regex CasePath();

    [GeneratedRegex(@"^## Identifiants de ligne\r?\n(?<table>.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex LineIdsSection();

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \|", RegexOptions.Multiline)]
    private static partial Regex LineIdRow();

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \|(?<cells>.*)\|\s*$")]
    private static partial Regex WorksheetRow();

    private sealed record CaseFile(
        string Id,
        int Year,
        string Side,
        HouseholdEntry Household,
        string Worksheet,
        IReadOnlyList<FormEntry> Forms,
        IReadOnlyList<LineEntry> Lines,
        IReadOnlyList<OracleEntry> Oracles,
        VerificationEntry Verification);

    private sealed record HouseholdEntry(
        string Description,
        IReadOnlyList<AdultEntry> Adults,
        IReadOnlyList<ChildEntry> Children,
        bool LivesAlone,
        string Housing);

    private sealed record AdultEntry(string Age, decimal EmploymentIncome, string Workplace);

    private sealed record ChildEntry(int Age);

    private sealed record FormEntry(string Id, string Source, string Capture);

    private sealed record LineEntry(string Id, decimal Amount, IReadOnlyList<DataEntry> Data, string? Form = null, string? FormLine = null);

    private sealed record DataEntry(string File, string Path);

    private sealed record OracleEntry(string Source, string Capture, string Flow, IReadOnlyList<OracleLineEntry> Lines, CounterCheckEntry? CounterCheck = null);

    private sealed record CounterCheckEntry(DateOnly On, string? Capture = null, string? Note = null);

    private sealed record OracleLineEntry(
        string Label,
        decimal Amount,
        IReadOnlyList<string> From,
        IReadOnlyList<string> Add,
        decimal Expected,
        decimal Gap,
        IReadOnlyList<string>? Subtract = null,
        string? Explanation = null);

    private sealed record VerificationEntry(string Status, string By, DateOnly On, string? Note = null);
}
