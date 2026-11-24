using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The reference cases of data/reference-cases/ and their worksheets (docs/architecture.md, D5), checked for their shape only: no
// test here computes an amount. The real cases first, then each refusal of the check on a copy of a real case, in a folder of the test.
public sealed class ReferenceCasesTests : IDisposable
{
    private const string Case = "data/reference-cases/2026/ottawa-single-30000.json";

    private const string Worksheet = "docs/reference-cases/2026/ottawa-single-30000.md";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly IReadOnlyList<string> LineIds =
        ReferenceCases.LineIdsOf(File.ReadAllText(Path.Combine(Repository.Root, ReferenceCases.Readme)));

    private readonly string _root = Directory.CreateTempSubdirectory("reference-cases-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Every_reference_case_has_the_shape_of_the_README()
    {
        ReferenceCases.ErrorsOf(Repository.Root, Catalog, Repository.Captures, LineIds).ShouldBeEmpty();
    }

    [Fact]
    public void The_five_single_persons_of_Ottawa_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-single-125000.json",
            "data/reference-cases/2026/ottawa-single-250000.json",
            "data/reference-cases/2026/ottawa-single-30000.json",
            "data/reference-cases/2026/ottawa-single-55000.json",
            "data/reference-cases/2026/ottawa-single-85000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_five_single_persons_of_Gatineau_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/gatineau-single-125000.json",
            "data/reference-cases/2026/gatineau-single-250000.json",
            "data/reference-cases/2026/gatineau-single-30000.json",
            "data/reference-cases/2026/gatineau-single-55000.json",
            "data/reference-cases/2026/gatineau-single-85000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_line_identifiers_of_the_README_are_listed_once_each()
    {
        LineIds.ShouldContain("cpp.base");
        LineIds.ShouldContain("qpp.base");
        LineIds.ShouldContain("quebec.tax");
        LineIds.ShouldContain("federal.quebec-abatement");
        LineIds.ShouldContain("total.taxes-and-contributions");
        LineIds.ShouldBeUnique();
    }

    [Theory]
    [InlineData(0, "0,00 $")]
    [InlineData(489, "489,00 $")]
    [InlineData(1311.75, "1 311,75 $")]
    [InlineData(93454.42, "93 454,42 $")]
    [InlineData(250000, "250 000,00 $")]
    [InlineData(1234567.8, "1 234 567,80 $")]
    public void Writes_an_amount_in_the_Canadian_format_of_the_worksheets(decimal amount, string expected)
    {
        ReferenceCases.Canadian(amount).ShouldBe(expected);
    }

    [Fact]
    public void Accepts_a_copy_of_a_real_case()
    {
        Copy();

        ErrorsOfCopy().ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_line_identifier_missing_from_the_README()
    {
        Copy(json => json.Replace("\"id\": \"cpp.base\"", "\"id\": \"cpp.basic\""), sheet => sheet.Replace("| `cpp.base` |", "| `cpp.basic` |"));

        ErrorsOfCopy().ShouldBe([$"{Case}: lines[2].id: 'cpp.basic' is not a line identifier of {ReferenceCases.Readme}: add it to its table first."]);
    }

    [Fact]
    public void Reports_a_missing_worksheet()
    {
        Copy(withoutSheet: true);

        ErrorsOfCopy().ShouldBe([$"{Case}: worksheet: no worksheet '{Worksheet}'."]);
    }

    [Fact]
    public void Reports_a_path_of_data_that_does_not_exist()
    {
        Copy(json => json.Replace("\"path\": \"$.cpp.baseRate\"", "\"path\": \"$.cpp.basicRate\""));

        ErrorsOfCopy().ShouldBe([$"{Case}: lines[2].data[0].path: '$.cpp.basicRate' is not a cited value of data/2026/federal/payroll.json."]);
    }

    [Fact]
    public void Reports_a_file_of_data_that_does_not_exist()
    {
        Copy(json => json.Replace("\"file\": \"data/2026/federal/payroll.json\",\n          \"path\": \"$.cpp.baseRate\"", "\"file\": \"data/2026/federal/cpp.json\",\n          \"path\": \"$.cpp.baseRate\""));

        ErrorsOfCopy().ShouldBe([$"{Case}: lines[2].data[0].file: 'data/2026/federal/cpp.json' is not a reference file of data/."]);
    }

    [Fact]
    public void Reports_a_form_whose_capture_or_source_is_missing()
    {
        Copy(json => json
            .Replace("\"capture\": \"2026-11-24-cra-on428-2025\"", "\"capture\": \"2026-11-24-cra-on428-2026\"")
            .Replace("\"source\": \"cra-on428-a-2025\"", "\"source\": \"cra-on428-a-2026\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: forms[3].capture: no capture '2026-11-24-cra-on428-2026' in data/captures/ (text.txt and meta.json).",
            $"{Case}: forms[4].source: 'cra-on428-a-2026' is not in data/sources.json.",
        ]);
    }

    [Fact]
    public void Reports_an_amount_of_more_than_two_decimals_and_a_worksheet_that_disagrees()
    {
        Copy(json => json.Replace("\"id\": \"cpp.base\",\n      \"amount\": 1311.75,", "\"id\": \"cpp.base\",\n      \"amount\": 1311.755,"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: lines[2].amount: 1311.755 has more than two decimals: an expected amount is to the cent.",
            $"{Case}: worksheet: the row of line 'cpp.base' in '{Worksheet}' ends with '1 311,75 $', not with the amount of the case, '1 311,76 $'.",
        ]);
    }

    [Fact]
    public void Reports_a_line_without_its_row_and_a_row_without_its_line()
    {
        Copy(sheet: sheet => sheet.Replace("| `ei.premium` |", "| `ei.premiums` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: worksheet: 0 rows of '{Worksheet}' for line 'ei.premium': one row per line, which starts with | `ei.premium` |.",
            $"{Case}: worksheet: the row of line 'ei.premiums' in '{Worksheet}' is not a line of the case.",
        ]);
    }

    [Fact]
    public void Reports_a_case_without_its_total()
    {
        Copy(
            json => json.Replace("\"id\": \"total.taxes-and-contributions\"", "\"id\": \"total.income-tax-and-contributions\""),
            sheet => sheet.Replace("| `total.taxes-and-contributions` |", "| `total.income-tax-and-contributions` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: lines[40].id: 'total.income-tax-and-contributions' is not a line identifier of {ReferenceCases.Readme}: add it to its table first.",
            $"{Case}: lines: no line 'total.taxes-and-contributions': every case gives its total of taxes and contributions.",
        ]);
    }

    [Fact]
    public void Reports_an_id_a_side_and_a_verification_outside_the_format()
    {
        Copy(json => json
            .Replace("\"id\": \"ottawa-single-30000\"", "\"id\": \"ottawa-single-30001\"")
            .Replace("\"side\": \"ottawa\"", "\"side\": \"ontario\"")
            .Replace("\"status\": \"captured\"", "\"status\": \"counter-checked\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: id: 'ottawa-single-30001' is not the name of the file, 'ottawa-single-30000'.",
            $"{Case}: side: 'ontario' is none of ottawa, gatineau.",
            $"{Case}: verification: Only the maintainer can set the verification status CounterChecked.",
        ]);
    }

    [Fact]
    public void Reports_an_unknown_field()
    {
        Copy(json => json.Replace("\"side\": \"ottawa\",", "\"side\": \"ottawa\",\n  \"province\": \"ontario\","));

        ErrorsOfCopy().ShouldHaveSingleItem().ShouldStartWith($"{Case}: ");
        ErrorsOfCopy().Single().ShouldContain("province");
    }

    [Fact]
    public void Reports_a_case_outside_the_tree()
    {
        Copy();
        File.Copy(Path.Combine(_root, Case), Path.Combine(_root, "data", "reference-cases", "2026", "Ottawa_Single.json"));

        ErrorsOfCopy().ShouldBe(
            ["data/reference-cases/2026/Ottawa_Single.json: a reference case is data/reference-cases/<year>/<case>.json, <case> in lowercase words and digits separated by a hyphen."]);
    }

    private IReadOnlyList<string> ErrorsOfCopy() => ReferenceCases.ErrorsOf(_root, Catalog, Repository.Captures, LineIds);

    // Copies the real case and its worksheet into the folder of the test, each changed by its function, the worksheet left out on demand.
    private void Copy(Func<string, string>? json = null, Func<string, string>? sheet = null, bool withoutSheet = false)
    {
        Write(Case, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Case)).ReplaceLineEndings("\n")));
        if (!withoutSheet)
            Write(Worksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Worksheet)).ReplaceLineEndings("\n")));
    }

    private void Write(string path, string text)
    {
        var file = Path.Combine(_root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }
}
