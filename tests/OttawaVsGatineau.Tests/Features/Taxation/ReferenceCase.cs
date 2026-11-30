using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// A reference case of data/reference-cases/2026/ (docs/architecture.md, D5), as the tests of the calculations read it: the employment
// income of its adult, adult 1 for a couple (task 2.8), whose adults AdultsOf reads, its lines whose identifier starts with one of the prefixes, in the order of the file, and the
// comparisons of its oracle readings. The expected amounts are read from the case, never written in a test.
internal sealed partial record ReferenceCase(
    string Id, Money EmploymentIncome, IReadOnlyList<ReferenceCase.Line> Lines, IReadOnlyList<ReferenceCase.OracleLine> OracleLines)
{
    public static TheoryData<string> Ottawa() =>
        ["ottawa-single-30000", "ottawa-single-55000", "ottawa-single-85000", "ottawa-single-125000", "ottawa-single-250000"];

    public static TheoryData<string> Gatineau() =>
        ["gatineau-single-30000", "gatineau-single-55000", "gatineau-single-85000", "gatineau-single-125000", "gatineau-single-250000"];

    // The commuter of Gatineau, a resident of Quebec whose employer is in Ottawa (workplace ottawa), task 2.3.
    public static TheoryData<string> GatineauCommuter() =>
        ["gatineau-commuter-30000", "gatineau-commuter-55000", "gatineau-commuter-85000", "gatineau-commuter-125000", "gatineau-commuter-250000"];

    // The reverse case, a resident of Ottawa whose employer is in Gatineau (workplace gatineau), task 2.3.
    public static TheoryData<string> OttawaCommuter() =>
        ["ottawa-commuter-30000", "ottawa-commuter-55000", "ottawa-commuter-85000", "ottawa-commuter-125000", "ottawa-commuter-250000"];

    // The prefixes of the lines of the cash flow of a commuter (withholding.*, settlement.*, instalments.*), which task 2.5 computes:
    // the annual taxes and contributions never read them.
    public static readonly string[] CashFlowPrefixes = ["withholding.", "settlement.", "instalments."];

    // The prefix of the benefits of the household (benefits.*, task 2.12), without the prefix of an adult in a couple, which task 2.15
    // computes on the line "Allocations et crédits remboursables": the taxes and contributions never read them.
    public const string BenefitsPrefix = "benefits.";

    public static ReferenceCase Read(string id, params string[] prefixes)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        var root = json.RootElement;
        var adult = root.GetProperty("household").GetProperty("adults").EnumerateArray().First();
        var lines = root.GetProperty("lines").EnumerateArray()
            .Select(line => new Line(
                line.GetProperty("id").GetString()!,
                line.GetProperty("amount").GetDecimal(),
                line.TryGetProperty("form", out var form) ? form.GetString() : null,
                line.TryGetProperty("formLine", out var formLine) ? formLine.GetString() : null))
            .Where(line => prefixes.Any(prefix => line.Id.StartsWith(prefix, StringComparison.Ordinal)))
            .ToArray();

        var oracleLines = root.GetProperty("oracles").EnumerateArray()
            .SelectMany(oracle => oracle.GetProperty("lines").EnumerateArray().Select(line => new OracleLine(
                oracle.GetProperty("source").GetString()!,
                line.GetProperty("label").GetString()!,
                line.GetProperty("amount").GetDecimal(),
                Strings(line, "add"),
                Strings(line, "subtract"),
                line.GetProperty("expected").GetDecimal(),
                line.TryGetProperty("explanation", out var explanation) ? explanation.GetString() : null)))
            .ToArray();

        return new ReferenceCase(id, new Money(adult.GetProperty("employmentIncome").GetDecimal()), lines, oracleLines);
    }

    // The couples of task 2.7, each compared to itself on the other side of the river (data/reference-cases/README.md, pairs).
    public static TheoryData<string> Couples() =>
    [
        "ottawa-couple-55000-55000", "ottawa-couple-85000-0", "ottawa-couple-125000-12000", "ottawa-commuter-couple-85000-55000",
        "gatineau-couple-55000-55000", "gatineau-couple-85000-0", "gatineau-couple-125000-12000", "gatineau-commuter-couple-85000-55000",
    ];

    // The families of task 2.13, each compared to itself on the other side of the river (data/reference-cases/README.md, pairs): a parent
    // alone and couples with children in care, subsidized or not, or of school age.
    public static TheoryData<string> Families() =>
    [
        "ottawa-single-parent-55000", "ottawa-family-subsidized-85000-55000", "ottawa-family-unsubsidized-85000-55000", "ottawa-family-school-age-125000-0",
        "gatineau-single-parent-55000", "gatineau-family-subsidized-85000-55000", "gatineau-family-unsubsidized-85000-55000", "gatineau-family-school-age-125000-0",
    ];

    // The children of the household of the case, in its order: the age of each and its childcare, null when it is not in care.
    public static IReadOnlyList<(int Age, (int DaysPerWeek, bool Subsidized, decimal? DailyRate)? Childcare)> ChildrenOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("household").GetProperty("children").EnumerateArray().Select(child => (
                child.GetProperty("age").GetInt32(),
                child.TryGetProperty("childcare", out var childcare)
                    ? ((int, bool, decimal?)?)(
                        childcare.GetProperty("daysPerWeek").GetInt32(),
                        childcare.GetProperty("subsidized").GetBoolean(),
                        childcare.TryGetProperty("dailyRate", out var rate) ? rate.GetDecimal() : null)
                    : null)),
        ];
    }

    // The employment income and the workplace (ottawa, gatineau or none) of each adult of the household of the case, adult 1 first.
    public static IReadOnlyList<(Money EmploymentIncome, string? Workplace)> AdultsOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("household").GetProperty("adults").EnumerateArray().Select(adult => (
                new Money(adult.GetProperty("employmentIncome").GetDecimal()),
                adult.TryGetProperty("workplace", out var workplace) ? workplace.GetString() : null)),
        ];
    }

    // The annual rent of the household of the case, in its written assumption (task 2.10), which the Ontario energy and property tax
    // credit reads; null when the case gives none.
    public static Money? AnnualRentOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        return json.RootElement.GetProperty("household").TryGetProperty("annualRent", out var rent) ? new Money(rent.GetDecimal()) : null;
    }

    // The eight households in a dwelling of task 3.4, each compared to itself on the other side of the river (data/reference-cases/README.md,
    // pairs): an adult alone and a family, in the average of the city or in a neighbourhood.
    public static TheoryData<string> Housing() =>
    [
        "ottawa-housing-single-city-average-55000", "ottawa-housing-single-orleans-est-55000",
        "ottawa-housing-family-city-average-85000-55000", "ottawa-housing-family-orleans-est-85000-55000",
        "gatineau-housing-single-city-average-55000", "gatineau-housing-single-le-plateau-55000",
        "gatineau-housing-family-city-average-85000-55000", "gatineau-housing-family-le-plateau-85000-55000",
    ];

    // The prefixes of the lines of the housing (task 3.4): the rent, the bills of electricity and of natural gas, and their total.
    public static readonly string[] HousingPrefixes = ["housing.", "electricity.", "natural-gas."];

    // The prefix of the sales taxes of the household on its basket (sales-tax.*, task 3.8), without the prefix of an adult in a couple,
    // which task 3.9 computes on the line "Taxes de vente" (SalesTaxCasesTests).
    public const string SalesTaxPrefix = "sales-tax.";

    // The dwelling of the household of the case (task 3.4): the code of its number of bedrooms, the code of its neighbourhood on the side
    // of the case (null for the average of the city), and whether its rent includes the heating; null when the case gives none.
    public static (string Bedrooms, string? Neighbourhood, bool HeatingIncluded)? DwellingOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        return json.RootElement.GetProperty("household").TryGetProperty("dwelling", out var dwelling)
            ? (
                dwelling.GetProperty("bedrooms").GetString()!,
                dwelling.TryGetProperty("neighbourhood", out var neighbourhood) ? neighbourhood.GetString() : null,
                dwelling.GetProperty("heatingIncluded").GetBoolean())
            : null;
    }

    // The eight households of the transportation, in a dwelling of the average of the city: those of task 3.13, the single adult who goes
    // to work across the river by public transit and the family with two cars; those of task 4.1, the missing sides of the household
    // archetypes, the couple with one car and the single adult who goes to work by public transit on its own side of the river.
    public static TheoryData<string> Transport() =>
    [
        "ottawa-transport-commuter-55000", "ottawa-transport-family-85000-55000",
        "gatineau-transport-commuter-55000", "gatineau-transport-family-85000-55000",
        "ottawa-transport-couple-55000-55000", "ottawa-transport-single-55000",
        "gatineau-transport-couple-55000-55000", "gatineau-transport-single-55000",
    ];

    // The prefixes of the lines of the transportation (task 3.13): the cars of the household and the public transit of an adult alone.
    public static readonly string[] TransportPrefixes = ["car.", "transit."];

    // The annual mileage of each car of the household of the case, in its order; none when the case gives no car.
    public static IReadOnlyList<int> CarsOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        return json.RootElement.GetProperty("household").TryGetProperty("cars", out var cars)
            ? [.. cars.EnumerateArray().Select(car => car.GetProperty("annualKilometres").GetInt32())]
            : [];
    }

    // The telework days per week of each adult of the household of the case who goes to work by public transit, adult 1 first, null for
    // an adult who does not.
    public static IReadOnlyList<int?> TransitOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("household").GetProperty("adults").EnumerateArray().Select(adult =>
                adult.TryGetProperty("transit", out var transit) ? (int?)transit.GetProperty("teleworkDaysPerWeek").GetInt32() : null),
        ];
    }

    // The six households that own their house of task 5.19, each compared to itself on the other side of the river at the price of the
    // house of each side: the family of the maintainer, a single adult who buys a first home, and a couple.
    public static TheoryData<string> Owners() =>
    [
        "ottawa-owner-family-120000-0", "gatineau-owner-family-120000-0",
        "ottawa-owner-single-55000", "gatineau-owner-single-55000",
        "ottawa-owner-couple-55000-55000", "gatineau-owner-couple-55000-55000",
    ];

    // The prefixes of the lines of the house of an owner (task 5.19): its property tax and municipal services, the bills of its energy and
    // their total, and its purchase.
    public static readonly string[] OwnerPrefixes = ["property.", "electricity.", "natural-gas.", "housing.", "purchase."];

    // The house of the household of the case (task 5.19): its price on the side of the case and on the other side, that of the case of
    // the same household across the river, and whether it is its first home; null when the household owns none.
    public static Home? HomeOf(string id)
    {
        static (decimal Price, bool FirstHome)? Read(string id)
        {
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
            return json.RootElement.GetProperty("household").TryGetProperty("home", out var home)
                ? (home.GetProperty("price").GetDecimal(), home.GetProperty("firstHome").GetBoolean())
                : null;
        }

        if (Read(id) is not { } own)
            return null;
        var ottawa = id.StartsWith("ottawa-", StringComparison.Ordinal);
        var other = Read(ottawa ? "gatineau-" + id["ottawa-".Length..] : "ottawa-" + id["gatineau-".Length..])
            ?? throw new InvalidOperationException($"{id}: the case of the same household across the river owns no house.");
        return ottawa
            ? new Home(new Money(own.Price), new Money(other.Price), own.FirstHome)
            : new Home(new Money(other.Price), new Money(own.Price), own.FirstHome);
    }

    // The same case without its lines whose identifier starts with one of the prefixes.
    public ReferenceCase Except(params string[] prefixes) =>
        this with { Lines = [.. Lines.Where(line => !prefixes.Any(prefix => line.Id.StartsWith(prefix, StringComparison.Ordinal)))] };

    // The label of each line identifier, from the table of data/reference-cases/README.md.
    public static IReadOnlyDictionary<string, string> Labels()
    {
        var readme = File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "README.md"));
        var section = readme[readme.IndexOf("\n## Identifiants de ligne\n", StringComparison.Ordinal)..];
        var end = section.IndexOf("\n## ", 1, StringComparison.Ordinal);
        return LineRow().Matches(end < 0 ? section : section[..end])
            .ToDictionary(row => row.Groups["id"].Value, row => row.Groups["label"].Value.Trim());
    }

    // The trace has exactly the lines of the case, in its order, each with the amount, the form and the line of the form of the case.
    public void ShouldMatch(ComputationTrace trace)
    {
        trace.Steps.Select(step => step.LineId).ShouldBe(Lines.Select(line => line.Id), Id);
        foreach (var line in Lines)
        {
            var step = trace.Step(line.Id);
            step.Amount.ShouldBe(new Money(line.Amount), $"{Id}: {line.Id}");
            step.Form.ShouldBe(line.Form, $"{Id}: {line.Id}");
            step.FormLine.ShouldBe(line.FormLine, $"{Id}: {line.Id}");
        }
    }

    private static string[] Strings(JsonElement element, string property) =>
        element.TryGetProperty(property, out var list) ? [.. list.EnumerateArray().Select(item => item.GetString()!)] : [];

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \| (?<label>[^|]+)\|", RegexOptions.Multiline)]
    private static partial Regex LineRow();

    public sealed record Line(string Id, decimal Amount, string? Form, string? FormLine);

    // One comparison of an oracle reading (data/reference-cases/README.md, oracles): the amount of the oracle, the lines of the case
    // it compares to (the sum of Add less that of Subtract), their expected sum, and the explanation of a gap above one dollar.
    public sealed record OracleLine(
        string Source, string Label, decimal Amount, IReadOnlyList<string> Add, IReadOnlyList<string> Subtract, decimal Expected, string? Explanation)
    {
        // Whether the comparison reads a line of the cash flow of a commuter, which task 2.5 computes.
        public bool ReadsTheCashFlow =>
            Add.Concat(Subtract).Any(line => CashFlowPrefixes.Any(prefix => line.StartsWith(prefix, StringComparison.Ordinal)));

        // Whether the comparison reads a benefit of the household, which task 2.15 computes: BenefitsCasesTests compares those readings.
        public bool ReadsTheBenefits =>
            Add.Concat(Subtract).Any(line => line.StartsWith(BenefitsPrefix, StringComparison.Ordinal));

        // The same comparison on other lines, such as those of the case of the same household whose employer is on its side.
        public OracleLine On(Func<string, string> line) => this with { Add = [.. Add.Select(line)], Subtract = [.. Subtract.Select(line)] };

        // The sum that this comparison covers, read from a trace.
        public Money In(ComputationTrace trace) =>
            Add.Aggregate(Money.Zero, (sum, line) => sum + trace.Step(line).Amount)
            - Subtract.Aggregate(Money.Zero, (sum, line) => sum + trace.Step(line).Amount);
    }
}
