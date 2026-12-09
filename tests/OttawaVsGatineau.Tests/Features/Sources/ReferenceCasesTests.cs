using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The reference cases of data/reference-cases/ and their worksheets (docs/architecture.md, D5), checked for their shape only: no
// test here computes an amount. The real cases first, then each refusal of the check on a copy of a real case, in a folder of the test.
public sealed partial class ReferenceCasesTests : IDisposable
{
    private const string Case = "data/reference-cases/2026/ottawa-single-30000.json";

    private const string Worksheet = "docs/reference-cases/2026/ottawa-single-30000.md";

    // A couple whose two adults work, with a reading of the CDRP for each and one of TaxTips.ca for the couple (task 2.7).
    private const string Couple = "data/reference-cases/2026/ottawa-couple-125000-12000.json";

    private const string CoupleWorksheet = "docs/reference-cases/2026/ottawa-couple-125000-12000.md";

    private const string CouplePdocReading = "2026-11-25-cra-cdrp-ottawa-couple-125000-12000-adult-1";

    // A couple and its two children in childcare places that are not subsidized (task 2.13).
    private const string Family = "data/reference-cases/2026/gatineau-family-unsubsidized-85000-55000.json";

    private const string FamilyWorksheet = "docs/reference-cases/2026/gatineau-family-unsubsidized-85000-55000.md";

    // A family in a dwelling of a neighbourhood above the average of Ottawa, heated with natural gas (task 3.4).
    private const string Dwelling = "data/reference-cases/2026/ottawa-housing-family-orleans-est-85000-55000.json";

    private const string DwellingWorksheet = "docs/reference-cases/2026/ottawa-housing-family-orleans-est-85000-55000.md";

    private const string DwellingBlock =
        "\"dwelling\": {\n      \"neighbourhood\": \"orleans-est\",\n      \"bedrooms\": \"three-bedrooms-or-more\",\n      \"heatingIncluded\": false,\n      \"heating\": \"natural-gas\"\n    }";

    // The single person of Ottawa whose employer is in Gatineau, without a car, who takes transit to work three days a week (task 3.13).
    private const string Transit = "data/reference-cases/2026/ottawa-transport-commuter-55000.json";

    private const string TransitWorksheet = "docs/reference-cases/2026/ottawa-transport-commuter-55000.md";

    private const string TransitBlock = ",\n        \"transit\": {\n          \"teleworkDaysPerWeek\": 2\n        }";

    // The family of Ottawa in a dwelling with two cars of 15 000 km and 8 000 km, without transit (task 3.13).
    private const string Cars = "data/reference-cases/2026/ottawa-transport-family-85000-55000.json";

    private const string CarsWorksheet = "docs/reference-cases/2026/ottawa-transport-family-85000-55000.md";

    // A single person who buys its first home in Ottawa (task 5.19).
    private const string OwnerCase = "data/reference-cases/2026/ottawa-owner-single-55000.json";

    private const string OwnerWorksheet = "docs/reference-cases/2026/ottawa-owner-single-55000.md";

    private const string HomeBlock = ",\n    \"home\": {\n      \"price\": 400000,\n      \"firstHome\": true\n    }";

    private const string PdocFlow = "\"flow\": \"cra-pdoc\",";

    private const string TaxTipsFlow = "\"flow\": \"taxtips-ontario\",";

    private const string PdocReading = "2026-11-24-cra-cdrp-ottawa-single-30000";

    private const string TaxTipsReading = "2026-11-24-taxtips-impot-ottawa-single-30000";

    // The reading of the benefits calculator of the CRA (task 2.12), and the counter-check by hand of a case counter-checked in the tests.
    private const string CfbcReading = "2026-11-25-cra-cfbc-ottawa-single-30000";

    private const string CfbcFlow = "\"flow\": \"cra-cfbc\",";

    private const string CfbcCounterCheck =
        $"{CfbcFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"note\": \"Rempli à la main : les 11 montants lus sont ceux du relevé de l'agent.\" }},";

    // A reading of the CDRP redone by the maintainer, in the tests a copy of the capture of the agent under another id.
    private const string MyPdocReading = "2026-11-25-cra-cdrp-ottawa-single-30000";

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
    public void The_five_commuters_of_Gatineau_who_work_in_Ottawa_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/gatineau-commuter-125000.json",
            "data/reference-cases/2026/gatineau-commuter-250000.json",
            "data/reference-cases/2026/gatineau-commuter-30000.json",
            "data/reference-cases/2026/gatineau-commuter-55000.json",
            "data/reference-cases/2026/gatineau-commuter-85000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_five_residents_of_Ottawa_who_work_in_Gatineau_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-commuter-125000.json",
            "data/reference-cases/2026/ottawa-commuter-250000.json",
            "data/reference-cases/2026/ottawa-commuter-30000.json",
            "data/reference-cases/2026/ottawa-commuter-55000.json",
            "data/reference-cases/2026/ottawa-commuter-85000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_four_couples_of_Ottawa_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-commuter-couple-85000-55000.json",
            "data/reference-cases/2026/ottawa-couple-125000-12000.json",
            "data/reference-cases/2026/ottawa-couple-55000-55000.json",
            "data/reference-cases/2026/ottawa-couple-85000-0.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_four_couples_of_Gatineau_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/gatineau-commuter-couple-85000-55000.json",
            "data/reference-cases/2026/gatineau-couple-125000-12000.json",
            "data/reference-cases/2026/gatineau-couple-55000-55000.json",
            "data/reference-cases/2026/gatineau-couple-85000-0.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_four_families_of_Ottawa_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-single-parent-55000.json",
            "data/reference-cases/2026/ottawa-family-subsidized-85000-55000.json",
            "data/reference-cases/2026/ottawa-family-unsubsidized-85000-55000.json",
            "data/reference-cases/2026/ottawa-family-school-age-125000-0.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_four_families_of_Gatineau_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/gatineau-single-parent-55000.json",
            "data/reference-cases/2026/gatineau-family-subsidized-85000-55000.json",
            "data/reference-cases/2026/gatineau-family-unsubsidized-85000-55000.json",
            "data/reference-cases/2026/gatineau-family-school-age-125000-0.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_eight_households_in_a_dwelling_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-housing-single-city-average-55000.json",
            "data/reference-cases/2026/ottawa-housing-single-orleans-est-55000.json",
            "data/reference-cases/2026/ottawa-housing-family-city-average-85000-55000.json",
            "data/reference-cases/2026/ottawa-housing-family-orleans-est-85000-55000.json",
            "data/reference-cases/2026/gatineau-housing-single-city-average-55000.json",
            "data/reference-cases/2026/gatineau-housing-single-le-plateau-55000.json",
            "data/reference-cases/2026/gatineau-housing-family-city-average-85000-55000.json",
            "data/reference-cases/2026/gatineau-housing-family-le-plateau-85000-55000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_four_households_of_the_transport_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-transport-commuter-55000.json",
            "data/reference-cases/2026/ottawa-transport-family-85000-55000.json",
            "data/reference-cases/2026/gatineau-transport-commuter-55000.json",
            "data/reference-cases/2026/gatineau-transport-family-85000-55000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_missing_sides_of_the_household_archetypes_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-transport-couple-55000-55000.json",
            "data/reference-cases/2026/ottawa-transport-single-55000.json",
            "data/reference-cases/2026/gatineau-transport-couple-55000-55000.json",
            "data/reference-cases/2026/gatineau-transport-single-55000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_couples_with_one_child_and_with_three_children_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-transport-family-one-child-85000-55000.json",
            "data/reference-cases/2026/ottawa-transport-family-three-children-85000-55000.json",
            "data/reference-cases/2026/gatineau-transport-family-one-child-85000-55000.json",
            "data/reference-cases/2026/gatineau-transport-family-three-children-85000-55000.json",
        ];

        ReferenceCases.CaseFiles(Repository.Root).Intersect(expected).ShouldBe(expected, ignoreOrder: true);
    }

    [Fact]
    public void The_six_owners_of_2026_have_their_case()
    {
        string[] expected =
        [
            "data/reference-cases/2026/ottawa-owner-family-120000-0.json",
            "data/reference-cases/2026/ottawa-owner-single-55000.json",
            "data/reference-cases/2026/ottawa-owner-couple-55000-55000.json",
            "data/reference-cases/2026/gatineau-owner-family-120000-0.json",
            "data/reference-cases/2026/gatineau-owner-single-55000.json",
            "data/reference-cases/2026/gatineau-owner-couple-55000-55000.json",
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

    // The line that the tests below change is one that no reading of an oracle compares with, so that only its own error is reported.
    [Fact]
    public void Reports_a_line_identifier_missing_from_the_README()
    {
        Copy(
            json => json.Replace("\"id\": \"cpp.contributory-earnings\"", "\"id\": \"cpp.pensionable-earnings\""),
            sheet => sheet.Replace("| `cpp.contributory-earnings` |", "| `cpp.pensionable-earnings` |"));

        ErrorsOfCopy().ShouldBe([$"{Case}: lines[0].id: 'cpp.pensionable-earnings' is not a line identifier of {ReferenceCases.Readme}: add it to its table first."]);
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
        Copy(json => json.Replace("\"id\": \"cpp.contributory-earnings\",\n      \"amount\": 26500.00,", "\"id\": \"cpp.contributory-earnings\",\n      \"amount\": 26500.005,"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: lines[0].amount: 26500.005 has more than two decimals: an expected amount is to the cent.",
            $"{Case}: worksheet: the row of line 'cpp.contributory-earnings' in '{Worksheet}' ends with '26 500,00 $', not with the amount of the case, '26 500,01 $'.",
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
            $"{Case}: oracles[1].lines[26].add: 'total.taxes-and-contributions' is not a line of the case.",
        ]);
    }

    [Fact]
    public void Reports_an_id_a_side_and_a_verification_outside_the_format()
    {
        Copy(json => json
            .Replace("\"id\": \"ottawa-single-30000\"", "\"id\": \"ottawa-single-30001\"")
            .Replace("\"side\": \"ottawa\"", "\"side\": \"ontario\"")
            .Replace("\"status\": \"captured\",\n    \"by\": \"agent\"", "\"status\": \"counter-checked\",\n    \"by\": \"robot\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: id: 'ottawa-single-30001' is not the name of the file, 'ottawa-single-30000'.",
            $"{Case}: side: 'ontario' is none of ottawa, gatineau.",
            $"{Case}: verification.by: 'robot' is none of agent, maintainer.",
        ]);
    }

    [Fact]
    public void Reports_a_workplace_other_than_the_city_of_the_employer()
    {
        Copy(json => json.Replace("\"workplace\": \"ottawa\"", "\"workplace\": \"remote\""));

        ErrorsOfCopy().ShouldBe([$"{Case}: household.adults[0].workplace: 'remote' is none of ottawa, gatineau."]);
    }

    [Fact]
    public void Reports_a_workplace_missing_for_an_adult_with_employment_income_and_given_to_an_adult_without_it()
    {
        Copy(json => json.Replace(",\n        \"workplace\": \"ottawa\"", ""));

        ErrorsOfCopy().ShouldBe([$"{Case}: household.adults[0].workplace: missing: an adult with employment income has the workplace of its employer."]);

        Copy(json => json.Replace("\"employmentIncome\": 30000.00", "\"employmentIncome\": 0.00"));

        ErrorsOfCopy().ShouldContain(
            $"{Case}: household.adults[0].workplace: 'ottawa' for an adult without employment income: it has no workplace, the field is absent.");
    }

    [Fact]
    public void Reports_a_line_of_an_adult_and_a_reading_of_an_adult_in_a_case_of_one_adult()
    {
        Copy(
            json => json
                .Replace("\"id\": \"cpp.contributory-earnings\"", "\"id\": \"adult-1.cpp.contributory-earnings\"")
                .Replace(PdocFlow, $"{PdocFlow}\n      \"adult\": 1,"),
            sheet => sheet.Replace("| `cpp.contributory-earnings` |", "| `adult-1.cpp.contributory-earnings` |"));

        var errors = ErrorsOfCopy();
        errors.ShouldContain($"{Case}: lines[0].id: 'adult-1.cpp.contributory-earnings' names an adult: only a case of two adults prefixes its lines.");
        errors.ShouldContain($"{Case}: oracles[0].adult: 1 is not an adult of the household: only a reading of one adult of a couple names it, 1 or 2.");
        errors.ShouldContain($"{Case}: oracles[0].capture: the capture '{PdocReading}' was taken on the whole household, not on adult 1.");
    }

    [Fact]
    public void Accepts_a_copy_of_a_real_couple()
    {
        CopyCouple();

        ErrorsOfCopy().ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_line_of_a_couple_without_its_adult_and_a_line_of_an_adult_the_couple_does_not_have()
    {
        CopyCouple(
            json => json
                .Replace("\"id\": \"adult-1.cpp.contributory-earnings\"", "\"id\": \"cpp.contributory-earnings\"")
                .Replace("\"id\": \"adult-2.cpp.base\"", "\"id\": \"adult-3.cpp.base\""),
            sheet => sheet
                .Replace("| `adult-1.cpp.contributory-earnings` |", "| `cpp.contributory-earnings` |")
                .Replace("| `adult-2.cpp.base` |", "| `adult-3.cpp.base` |"));

        var errors = ErrorsOfCopy();
        errors.ShouldContain(
            $"{Couple}: lines[0].id: 'cpp.contributory-earnings' has no adult: a line of a couple other than its totals (total.*), its benefits (benefits.*), its childcare (childcare.*), its dwelling (housing.*, electricity.*, natural-gas.*), its sales taxes (sales-tax.*), its cars (car.*), its home (property.*, purchase.*) and the transit of its adults (transit.total) starts with adult-1. or adult-2.");
        errors.ShouldContain($"{Couple}: lines[48].id: 'adult-3.cpp.base' names an adult the household does not have: a couple has adult-1. and adult-2.");
    }

    [Fact]
    public void Reports_a_benefit_of_a_couple_given_to_one_of_its_adults()
    {
        CopyCouple(
            json => json.Replace("\"id\": \"benefits.total\"", "\"id\": \"adult-1.benefits.total\""),
            sheet => sheet.Replace("| `benefits.total` |", "| `adult-1.benefits.total` |"));

        ErrorsOfCopy().ShouldContain(
            $"{Couple}: lines[{LineIndexOf(Couple, "benefits.total")}].id: 'adult-1.benefits.total' names an adult: the benefits (benefits.*), the childcare (childcare.*), the dwelling (housing.*, electricity.*, natural-gas.*), the sales taxes (sales-tax.*), the cars (car.*) and the home (property.*, purchase.*) are those of the household, without prefix.");
    }

    [Fact]
    public void Accepts_a_copy_of_a_real_family()
    {
        CopyFamily();

        ErrorsOfCopy().ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_childcare_outside_the_format_of_the_README()
    {
        CopyFamily(json => json
            .Replace("\"age\": 1,\n        \"childcare\": {\n          \"daysPerWeek\": 5,", "\"age\": 7,\n        \"childcare\": {\n          \"daysPerWeek\": 6,")
            .Replace("\"subsidized\": false,\n          \"dailyRate\": 54.0", "\"subsidized\": false,\n          \"dailyRate\": 54.005"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Family}: household.children[0].childcare: for a child of 7: a child in childcare is from 0 to 5.",
            $"{Family}: household.children[0].childcare.daysPerWeek: 6 is not a number of days from 1 to 5.",
            $"{Family}: household.children[1].childcare.dailyRate: 54.005 is not an amount in dollars and cents.",
        ]);
    }

    [Fact]
    public void Reports_a_daily_rate_given_to_a_subsidized_place_and_missing_from_a_place_that_is_not()
    {
        CopyFamily(json => json
            .Replace("\"subsidized\": false,\n          \"dailyRate\": 64.0", "\"subsidized\": true,\n          \"dailyRate\": 64.0")
            .Replace("\"subsidized\": false,\n          \"dailyRate\": 54.0", "\"subsidized\": false"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Family}: household.children[0].childcare.dailyRate: given for a subsidized place, whose fees are those of its program: the field is absent.",
            $"{Family}: household.children[1].childcare.dailyRate: missing or not more than zero: a place that is not subsidized has its daily rate.",
        ]);
    }

    [Fact]
    public void Reports_the_childcare_of_a_couple_given_to_one_of_its_adults()
    {
        CopyFamily(
            json => json.Replace("\"id\": \"childcare.total\"", "\"id\": \"adult-2.childcare.total\""),
            sheet => sheet.Replace("| `childcare.total` |", "| `adult-2.childcare.total` |"));

        var errors = ErrorsOfCopy();
        errors.ShouldContain(
            $"{Family}: lines[{LineIndexOf(Family, "childcare.total")}].id: 'adult-2.childcare.total' names an adult: the benefits (benefits.*), the childcare (childcare.*), the dwelling (housing.*, electricity.*, natural-gas.*), the sales taxes (sales-tax.*), the cars (car.*) and the home (property.*, purchase.*) are those of the household, without prefix.");
        errors.ShouldContain($"{Family}: lines: no line 'childcare.total': a household with a child in childcare gives what its childcare costs.");
    }

    [Fact]
    public void Reports_the_lines_of_the_childcare_of_a_household_without_a_child_in_childcare()
    {
        CopyFamily(json => json
            .Replace("\"age\": 1,\n        \"childcare\": {\n          \"daysPerWeek\": 5,\n          \"subsidized\": false,\n          \"dailyRate\": 64.0\n        }", "\"age\": 1")
            .Replace("\"age\": 3,\n        \"childcare\": {\n          \"daysPerWeek\": 5,\n          \"subsidized\": false,\n          \"dailyRate\": 54.0\n        }", "\"age\": 3"));

        ErrorsOfCopy().ShouldContain($"{Family}: lines: lines childcare.* for a household without a child in childcare: they are computed on the childcare of its children.");
    }

    [Fact]
    public void Reports_the_lines_of_the_rent_without_the_rent_of_the_household_and_a_rent_that_is_not_in_cents()
    {
        Copy(json => json.Replace("    \"annualRent\": 18000.00,\n", ""));

        ErrorsOfCopy().ShouldBe([$"{Case}: household.annualRent: missing: the lines benefits.ontario-energy-property.* are computed on the rent of the household."]);

        Copy(json => json.Replace("\"annualRent\": 18000.00", "\"annualRent\": -1.005"));

        ErrorsOfCopy().ShouldBe([$"{Case}: household.annualRent: -1.005 is not an amount in dollars and cents, zero or more."]);
    }

    [Fact]
    public void Accepts_a_copy_of_a_real_dwelling()
    {
        CopyDwelling();

        ErrorsOfCopy().ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_dwelling_whose_neighbourhood_or_number_of_bedrooms_is_outside_the_format()
    {
        CopyDwelling(json => json
            .Replace("\"neighbourhood\": \"orleans-est\"", "\"neighbourhood\": \"Orleans_Est\"")
            .Replace("\"bedrooms\": \"three-bedrooms-or-more\"", "\"bedrooms\": \"three-bedrooms\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.dwelling.neighbourhood: 'Orleans_Est' is not a code of a neighbourhood, lowercase words joined by single hyphens, such as orleans-est.",
            $"{Dwelling}: household.dwelling.bedrooms: 'three-bedrooms' is none of studio, one-bedroom, two-bedrooms, three-bedrooms-or-more.",
        ]);
    }

    [Fact]
    public void Reports_a_neighbourhood_that_publishes_no_rent_for_the_number_of_bedrooms_of_the_dwelling()
    {
        CopyDwelling(json => json.Replace("\"neighbourhood\": \"orleans-est\"", "\"neighbourhood\": \"kanata\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.dwelling: no rent at $.neighbourhoods.kanata.threeBedroomsOrMore of data/2026/ottawa/rent.json: the neighbourhood 'kanata' publishes none for three-bedrooms-or-more.",
        ]);

        CopyDwelling(json => json.Replace("\"neighbourhood\": \"orleans-est\"", "\"neighbourhood\": \"le-plateau\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.dwelling: no rent at $.neighbourhoods.lePlateau.threeBedroomsOrMore of data/2026/ottawa/rent.json: the neighbourhood 'le-plateau' publishes none for three-bedrooms-or-more.",
        ]);
    }

    [Fact]
    public void Reports_an_annual_rent_that_is_not_12_times_the_rent_of_the_dwelling_and_a_dwelling_without_its_rent()
    {
        CopyDwelling(json => json.Replace("\"annualRent\": 33192.00", "\"annualRent\": 18000.00"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.annualRent: 18000.00 is not 12 times the monthly rent of the dwelling, $.neighbourhoods.orleansEst.threeBedroomsOrMore of data/2026/ottawa/rent.json, 33192.",
        ]);

        CopyDwelling(json => json.Replace("\n      \"neighbourhood\": \"orleans-est\",", ""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.annualRent: 33192.00 is not 12 times the monthly rent of the dwelling, $.cityAverage.threeBedroomsOrMore of data/2026/ottawa/rent.json, 24936.",
        ]);

        CopyDwelling(json => json.Replace("    \"annualRent\": 33192.00,\n", ""));

        ErrorsOfCopy().ShouldContain($"{Dwelling}: household.annualRent: missing: a household with a dwelling pays its rent.");
    }

    [Fact]
    public void Reports_a_heating_given_with_a_rent_that_includes_it_missing_without_it_or_of_the_other_side()
    {
        CopyDwelling(json => json.Replace("\"heatingIncluded\": false", "\"heatingIncluded\": true"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.dwelling.heating: 'natural-gas' for a rent that includes the heating: the household pays none, the field is absent.",
        ]);

        CopyDwelling(json => json.Replace(",\n      \"heating\": \"natural-gas\"", ""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.dwelling.heating: missing: a household whose rent does not include the heating pays it, and the case names it.",
            $"{Dwelling}: lines: lines natural-gas.* for a dwelling that natural gas does not heat: they are its gas bill.",
        ]);

        CopyDwelling(json => json.Replace("\"heating\": \"natural-gas\"", "\"heating\": \"electricity\""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: household.dwelling.heating: 'electricity' is not the heating of the side ottawa, 'natural-gas' (decision of the maintainer of 2026-11-26, task 3.3).",
            $"{Dwelling}: lines: lines natural-gas.* for a dwelling that natural gas does not heat: they are its gas bill.",
        ]);
    }

    [Fact]
    public void Reports_the_lines_of_a_dwelling_without_it_and_a_dwelling_without_its_rent_line()
    {
        CopyDwelling(json => json.Replace($",\n    {DwellingBlock}", ""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Dwelling}: lines: lines of the dwelling (housing.*, electricity.*, natural-gas.*) for a household without one: they are computed on its dwelling, household.dwelling.",
        ]);

        CopyDwelling(
            json => json.Replace("\"id\": \"housing.rent\"", "\"id\": \"electricity.access-fee\""),
            sheet => sheet.Replace("| `housing.rent` |", "| `electricity.access-fee` |"));

        ErrorsOfCopy().ShouldBe([$"{Dwelling}: lines: no line 'housing.rent': a household with a dwelling gives its rent and its electricity and heating."]);
    }

    [Fact]
    public void Reports_a_line_of_the_dwelling_of_a_couple_given_to_one_of_its_adults()
    {
        CopyDwelling(
            json => json.Replace("\"id\": \"housing.energy\"", "\"id\": \"adult-1.housing.energy\""),
            sheet => sheet.Replace("| `housing.energy` |", "| `adult-1.housing.energy` |"));

        ErrorsOfCopy().ShouldContain(
            $"{Dwelling}: lines[{LineIndexOf(Dwelling, "housing.energy")}].id: 'adult-1.housing.energy' names an adult: the benefits (benefits.*), the childcare (childcare.*), the dwelling (housing.*, electricity.*, natural-gas.*), the sales taxes (sales-tax.*), the cars (car.*) and the home (property.*, purchase.*) are those of the household, without prefix.");
    }

    [Fact]
    public void Accepts_a_copy_of_a_real_household_in_transit_and_of_a_real_household_with_two_cars()
    {
        CopyTransit();

        ErrorsOfCopy().ShouldBeEmpty();

        CopyCars();

        ErrorsOfCopy().ShouldBeEmpty();
    }

    [Fact]
    public void Reports_more_than_two_cars_and_a_mileage_that_is_not_a_whole_number_of_kilometres_more_than_zero()
    {
        CopyCars(json => json.Replace(
            "\"annualKilometres\": 8000",
            "\"annualKilometres\": 0\n      },\n      {\n        \"annualKilometres\": 12500.5"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Cars}: household.cars: 3 cars: a household has 0, 1 or 2.",
            $"{Cars}: household.cars[1].annualKilometres: 0 is not a whole number of kilometres, more than zero.",
            $"{Cars}: household.cars[2].annualKilometres: 12500.5 is not a whole number of kilometres, more than zero.",
        ]);
    }

    [Fact]
    public void Reports_a_transit_with_telework_days_outside_0_to_5_outside_a_case_of_the_transport_or_without_a_workplace()
    {
        CopyTransit(json => json.Replace("\"teleworkDaysPerWeek\": 2", "\"teleworkDaysPerWeek\": 6"));

        ErrorsOfCopy().ShouldBe([$"{Transit}: household.adults[0].transit.teleworkDaysPerWeek: 6 is not a number of days from 0 to 5."]);

        CopyTransit(json => json.Replace(",\n    \"cars\": []", ""));

        ErrorsOfCopy().ShouldBe(
            [$"{Transit}: household.adults[0].transit: in a case without household.cars: only a case of the transport (task 3.13) gives the transport of its adults."]);

        CopyTransit(json => json.Replace(",\n        \"workplace\": \"gatineau\"", ""));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Transit}: household.adults[0].workplace: missing: an adult with employment income has the workplace of its employer.",
            $"{Transit}: household.adults[0].transit: for an adult without a workplace: only an adult who goes to work takes transit to it.",
        ]);
    }

    [Fact]
    public void Reports_the_lines_of_the_cars_of_a_household_without_a_car()
    {
        CopyCars(json => CarList().Replace(json, "\"cars\": []"));

        ErrorsOfCopy().ShouldBe([$"{Cars}: lines: lines car.* for a household without a car: they are computed on its cars, household.cars."]);
    }

    [Fact]
    public void Reports_a_car_without_its_total_and_a_line_of_the_car_of_Gatineau_in_a_case_of_Ottawa()
    {
        CopyCars(
            json => json.Replace("\"id\": \"car.total\"", "\"id\": \"car.registration-tax\""),
            sheet => sheet.Replace("| `car.total` |", "| `car.registration-tax` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Cars}: lines: no line 'car.total': a household with a car gives what its cars cost.",
            $"{Cars}: lines: line 'car.registration-tax' in a case of ottawa: it is a line of the car in Gatineau.",
        ]);
    }

    [Fact]
    public void Accepts_a_copy_of_a_real_owner()
    {
        CopyOwner();

        ErrorsOfCopy().ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_home_missing_for_an_owner_given_to_a_tenant_or_at_a_price_that_is_not_a_whole_number_of_dollars_within_its_bounds()
    {
        CopyOwner(json => json.Replace(HomeBlock, ""));

        ErrorsOfCopy().ShouldContain($"{OwnerCase}: household.home: missing: an owner gives the price of its home.");

        CopyOwner(json => json.Replace("\"housing\": \"owner\"", "\"housing\": \"tenant\""));

        ErrorsOfCopy().ShouldBe([$"{OwnerCase}: household.home: given for a tenant: only an owner has a home, household.housing owner."]);

        CopyOwner(json => json.Replace("\"price\": 400000", "\"price\": 400000.5"));

        ErrorsOfCopy().ShouldBe([$"{OwnerCase}: household.home.price: 400000.5 is not a whole number of dollars from 50000 to 10000000."]);

        CopyOwner(json => json.Replace("\"price\": 400000", "\"price\": 40000"));

        ErrorsOfCopy().ShouldBe([$"{OwnerCase}: household.home.price: 40000 is not a whole number of dollars from 50000 to 10000000."]);
    }

    [Fact]
    public void Reports_a_rent_and_a_dwelling_given_to_an_owner()
    {
        CopyOwner(json => json.Replace(
            "\"housing\": \"owner\",",
            $"\"housing\": \"owner\",\n    \"annualRent\": 18000.00,\n    {DwellingBlock},"));

        ErrorsOfCopy().ShouldContain($"{OwnerCase}: household.annualRent: given for an owner, who pays no rent: the field is absent.");
        ErrorsOfCopy().ShouldContain($"{OwnerCase}: household.dwelling: given for an owner: a dwelling is rented, an owner has its home, household.home.");
    }

    [Fact]
    public void Reports_the_lines_of_a_home_without_it()
    {
        Copy(json => json.Replace("\"id\": \"total.taxes-and-contributions\"", "\"id\": \"property.total\""),
            sheet => sheet.Replace("| `total.taxes-and-contributions` |", "| `property.total` |"));

        ErrorsOfCopy().ShouldContain($"{Case}: lines: lines of the home (property.*, purchase.*) for a household without one: they are computed on its home, household.home.");
    }

    [Fact]
    public void Reports_an_owner_without_its_property_tax_with_a_rent_or_with_a_line_of_the_property_tax_of_the_other_side()
    {
        CopyOwner(
            json => json.Replace("\"id\": \"property.total\"", "\"id\": \"housing.rent\"")
                .Replace("\"id\": \"property.water.fixed-charges\"", "\"id\": \"property.transit-tax\""),
            sheet => sheet.Replace("| `property.total` |", "| `housing.rent` |")
                .Replace("| `property.water.fixed-charges` |", "| `property.transit-tax` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{OwnerCase}: lines: no line 'property.total': an owner gives its property tax and municipal services.",
            $"{OwnerCase}: lines: line 'housing.rent' for an owner, who pays no rent.",
            $"{OwnerCase}: lines: line 'property.transit-tax' in a case of ottawa: it is a line of the property tax of gatineau.",
        ]);
    }

    [Fact]
    public void Reports_the_lines_of_a_first_home_missing_for_one_given_to_a_home_that_is_not_one_or_the_credit_of_Quebec_in_Ottawa()
    {
        CopyOwner(json => json.Replace("\"firstHome\": true", "\"firstHome\": false"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{OwnerCase}: lines: line 'purchase.first-home-refund' for a home that is not a first home: only a first home has it.",
            $"{OwnerCase}: lines: line 'purchase.federal-home-buyers-credit' for a home that is not a first home: only a first home has it.",
        ]);

        CopyOwner(
            json => json.Replace("\"id\": \"purchase.federal-home-buyers-credit\"", "\"id\": \"purchase.quebec-home-buyers-credit\""),
            sheet => sheet.Replace("| `purchase.federal-home-buyers-credit` |", "| `purchase.quebec-home-buyers-credit` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{OwnerCase}: lines: no line 'purchase.federal-home-buyers-credit': a first home gives its refund and its credits.",
            $"{OwnerCase}: lines: line 'purchase.quebec-home-buyers-credit' in a case of ottawa: it is a credit of Quebec.",
        ]);
    }

    [Fact]
    public void Reports_a_line_of_the_home_of_a_couple_given_to_one_of_its_adults()
    {
        CopyCouple(
            json => json.Replace("\"id\": \"total.taxes-and-contributions\"", "\"id\": \"adult-1.property.total\""),
            sheet => sheet.Replace("| `total.taxes-and-contributions` |", "| `adult-1.property.total` |"));

        ErrorsOfCopy().ShouldContain(
            $"{Couple}: lines[{LineIndexOf(Couple, "total.taxes-and-contributions")}].id: 'adult-1.property.total' names an adult: the benefits (benefits.*), the childcare (childcare.*), the dwelling (housing.*, electricity.*, natural-gas.*), the sales taxes (sales-tax.*), the cars (car.*) and the home (property.*, purchase.*) are those of the household, without prefix.");
    }

    [Fact]
    public void Reports_a_line_of_the_cars_of_a_couple_given_to_one_of_its_adults()
    {
        CopyCars(
            json => json.Replace("\"id\": \"car.total\"", "\"id\": \"adult-1.car.total\""),
            sheet => sheet.Replace("| `car.total` |", "| `adult-1.car.total` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Cars}: lines[{LineIndexOf(Cars, "car.total")}].id: 'adult-1.car.total' names an adult: the benefits (benefits.*), the childcare (childcare.*), the dwelling (housing.*, electricity.*, natural-gas.*), the sales taxes (sales-tax.*), the cars (car.*) and the home (property.*, purchase.*) are those of the household, without prefix.",
            $"{Cars}: lines: no line 'car.total': a household with a car gives what its cars cost.",
        ]);
    }

    [Fact]
    public void Reports_the_lines_of_the_transit_of_an_adult_without_transit_and_a_transit_without_its_total()
    {
        CopyTransit(json => json.Replace(TransitBlock, ""));

        ErrorsOfCopy().ShouldBe([$"{Transit}: lines: lines transit.* for an adult without transit: they are computed on household.adults[0].transit."]);

        CopyTransit(
            json => json.Replace("\"id\": \"transit.total\"", "\"id\": \"car.total\""),
            sheet => sheet.Replace("| `transit.total` |", "| `car.total` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Transit}: lines: lines car.* for a household without a car: they are computed on its cars, household.cars.",
            $"{Transit}: lines: no line 'transit.total': an adult who takes transit to work gives what it costs.",
        ]);
    }

    [Fact]
    public void Reports_the_transit_of_an_adult_of_a_couple_without_its_lines_and_a_transit_of_the_couple_that_is_not_the_sum_of_its_adults()
    {
        CopyCars(json => SecondAdultWorkplace().Replace(json, "$0" + TransitBlock));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Cars}: lines: no line 'adult-2.transit.total': an adult who takes transit to work gives what it costs.",
            $"{Cars}: lines: no line 'transit.total': a couple whose adult takes transit to work gives the transit of the household, the sum of that of its adults.",
        ]);

        CopyCars(
            json => SecondAdultWorkplace().Replace(json, "$0" + TransitBlock)
                .Replace("\"id\": \"car.registration\"", "\"id\": \"transit.total\"")
                .Replace("\"id\": \"car.drivers-licence\"", "\"id\": \"adult-2.transit.total\""),
            sheet => sheet
                .Replace("| `car.registration` |", "| `transit.total` |")
                .Replace("| `car.drivers-licence` |", "| `adult-2.transit.total` |"));

        ErrorsOfCopy().ShouldBe([$"{Cars}: lines: 'transit.total' is 0.00, not the sum of the 'transit.total' of the adults, 36.00."]);
    }

    [Fact]
    public void Reports_a_case_without_its_sales_taxes_and_a_sales_tax_of_the_other_side()
    {
        Copy(
            json => json.Replace("\"id\": \"sales-tax.total\"", "\"id\": \"sales-tax.gst\""),
            sheet => sheet.Replace("| `sales-tax.total` |", "| `sales-tax.gst` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: lines: no line 'sales-tax.total': every case gives the sales taxes of its household on its basket.",
            $"{Case}: lines: line 'sales-tax.gst' in a case of ottawa: it is a sales tax of gatineau, and a household pays those of the province where it lives.",
        ]);
    }

    [Fact]
    public void Reports_a_sales_tax_of_its_side_missing()
    {
        Copy(
            json => json.Replace("\"id\": \"sales-tax.hst\"", "\"id\": \"sales-tax.qst\""),
            sheet => sheet.Replace("| `sales-tax.hst` |", "| `sales-tax.qst` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: lines: line 'sales-tax.qst' in a case of ottawa: it is a sales tax of gatineau, and a household pays those of the province where it lives.",
            $"{Case}: lines: no line 'sales-tax.hst': a case of ottawa gives each sales tax of its side.",
        ]);
    }

    [Fact]
    public void Reports_a_sales_tax_of_a_couple_given_to_one_of_its_adults()
    {
        CopyCouple(
            json => json.Replace("\"id\": \"sales-tax.total\"", "\"id\": \"adult-1.sales-tax.total\""),
            sheet => sheet.Replace("| `sales-tax.total` |", "| `adult-1.sales-tax.total` |"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Couple}: lines[{LineIndexOf(Couple, "sales-tax.total")}].id: 'adult-1.sales-tax.total' names an adult: the benefits (benefits.*), the childcare (childcare.*), the dwelling (housing.*, electricity.*, natural-gas.*), the sales taxes (sales-tax.*), the cars (car.*) and the home (property.*, purchase.*) are those of the household, without prefix.",
            $"{Couple}: lines: no line 'sales-tax.total': every case gives the sales taxes of its household on its basket.",
        ]);
    }

    [Fact]
    public void Reports_a_total_of_the_couple_that_is_not_the_sum_of_the_totals_of_its_adults()
    {
        CopyCouple(
            json => json.Replace("\"id\": \"total.income-tax\",\n      \"amount\": 28405.91,", "\"id\": \"total.income-tax\",\n      \"amount\": 28405.92,"),
            sheet => sheet.Replace("= 28 405,91 $ | aucune : lignes précédentes | 28 405,91 $ |", "= 28 405,91 $ | aucune : lignes précédentes | 28 405,92 $ |"));

        ErrorsOfCopy().ShouldBe(
            [$"{Couple}: lines: 'total.income-tax' is 28405.92, not the sum of 'adult-1.total.income-tax' and 'adult-2.total.income-tax', 28405.91."]);
    }

    [Fact]
    public void Reports_a_couple_that_lives_alone()
    {
        CopyCouple(json => json.Replace("\"livesAlone\": false", "\"livesAlone\": true"));

        ErrorsOfCopy().ShouldBe([$"{Couple}: household.livesAlone: true for a household of two adults, who live together."]);
    }

    [Fact]
    public void Reports_a_reading_of_an_adult_other_than_the_adult_of_its_capture()
    {
        CopyCouple(json => json.Replace($"\"capture\": \"{CouplePdocReading}\",\n      {PdocFlow}\n      \"adult\": 1,", $"\"capture\": \"{CouplePdocReading}\",\n      {PdocFlow}\n      \"adult\": 2,"));

        ErrorsOfCopy().ShouldBe([$"{Couple}: oracles[0].capture: the capture '{CouplePdocReading}' was taken on adult 1, not on adult 2."]);

        CopyCouple(json => json.Replace($"\"capture\": \"{CouplePdocReading}\",\n      {PdocFlow}\n      \"adult\": 1,", $"\"capture\": \"{CouplePdocReading}\",\n      {PdocFlow}\n      \"adult\": 3,"));

        ErrorsOfCopy().ShouldContain($"{Couple}: oracles[0].adult: 3 is not an adult of the household: only a reading of one adult of a couple names it, 1 or 2.");
    }

    [Fact]
    public void Reports_an_unknown_field()
    {
        Copy(json => json.Replace("\"side\": \"ottawa\",", "\"side\": \"ottawa\",\n  \"province\": \"ontario\","));

        ErrorsOfCopy().ShouldHaveSingleItem().ShouldStartWith($"{Case}: ");
        ErrorsOfCopy().Single().ShouldContain("province");
    }

    [Fact]
    public void Reports_a_case_without_a_reading_of_an_oracle()
    {
        Copy(json => OracleBlock().Replace(json, "\"oracles\": [],\n  \"verification\""));

        ErrorsOfCopy().ShouldBe([$"{Case}: oracles: no reading of an oracle: every case has at least one (task 1.11)."]);
    }

    [Fact]
    public void Reports_a_gap_of_more_than_a_dollar_without_its_explanation()
    {
        Copy(json => Explanation().Replace(json, "", 1));

        ErrorsOfCopy().ShouldBe([$"{Case}: oracles[0].lines[1].explanation: a gap of 754.80 is more than a dollar, and every such gap has its explanation."]);
    }

    [Fact]
    public void Reports_an_expected_amount_and_a_gap_that_are_not_those_of_the_case()
    {
        Copy(json => json.Replace(
            "\"add\": [\"federal.net-tax\"],\n          \"expected\": 1397.37,\n          \"gap\": 0.03",
            "\"add\": [\"federal.net-tax\"],\n          \"expected\": 1397.00,\n          \"gap\": 0.03"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: oracles[0].lines[0].expected: 1397.00 is not the amount of the lines of the case it compares with, 1397.37.",
        ]);
    }

    [Fact]
    public void Reports_an_amount_that_is_not_read_in_its_capture_and_a_line_that_is_not_in_the_case()
    {
        Copy(json => json
            .Replace(
                "\"amount\": 1397.40,\n          \"from\": [\"federal-tax\"],\n          \"add\": [\"federal.net-tax\"],\n          \"expected\": 1397.37,\n          \"gap\": 0.03",
                "\"amount\": 1397.37,\n          \"from\": [\"federal-tax\"],\n          \"add\": [\"federal.net-tax\"],\n          \"expected\": 1397.37,\n          \"gap\": 0.00")
            .Replace("\"from\": [\"second-pension\"],\n          \"add\": [\"cpp.second-enhancement\"]", "\"from\": [\"cpp2\"],\n          \"add\": [\"qpp.second-enhancement\"]"));

        ErrorsOfCopy().ShouldBe(
        [
            $"{Case}: oracles[0].lines[0].amount: 1397.37 is not the sum of federal-tax in amounts.json of the capture, 1397.4.",
            $"{Case}: oracles[0].lines[4].from: 'cpp2' is not an amount of amounts.json of the capture.",
            $"{Case}: oracles[0].lines[4].add: 'qpp.second-enhancement' is not a line of the case.",
        ]);
    }

    [Fact]
    public void Reports_a_reading_whose_capture_another_flow_took_or_on_another_case()
    {
        Copy(json => json
            .Replace("\"flow\": \"cra-pdoc\"", "\"flow\": \"taxtips-ontario\"")
            .Replace("\"capture\": \"2026-11-24-taxtips-impot-ottawa-single-30000\"", "\"capture\": \"2026-11-24-taxtips-impot-ottawa-single-55000\""));

        var errors = ErrorsOfCopy();
        errors.ShouldContain($"{Case}: oracles[0].capture: the capture '2026-11-24-cra-cdrp-ottawa-single-30000' was taken by the flow 'cra-pdoc', not 'taxtips-ontario'.");
        errors.ShouldContain($"{Case}: oracles[1].capture: the capture '2026-11-24-taxtips-impot-ottawa-single-55000' was taken on the case 'data/reference-cases/2026/ottawa-single-55000.json', not '{Case}'.");
    }

    [Fact]
    public void Reports_a_case_outside_the_tree()
    {
        Copy();
        File.Copy(Path.Combine(_root, Case), Path.Combine(_root, "data", "reference-cases", "2026", "Ottawa_Single.json"));

        ErrorsOfCopy().ShouldBe(
            ["data/reference-cases/2026/Ottawa_Single.json: a reference case is data/reference-cases/<year>/<case>.json, <case> in lowercase words and digits separated by a hyphen."]);
    }

    [Fact]
    public void Accepts_the_readings_redone_by_the_maintainer_under_their_capture_and_by_hand_with_their_note()
    {
        Copy(json => CounterChecked(json
            .Replace(PdocFlow, $"{PdocFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"capture\": \"{MyPdocReading}\" }},")
            .Replace(TaxTipsFlow, $"{TaxTipsFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"note\": \"Rempli à la main : les 27 montants lus sont ceux du relevé de l'agent.\" }},")
            .Replace(CfbcFlow, CfbcCounterCheck)));
        var captures = CopyCaptures((MyPdocReading, PdocReading));

        ErrorsOfCopy(captures).ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_counter_checked_case_with_a_reading_that_was_not_redone()
    {
        Copy(json => CounterChecked(json
            .Replace(PdocFlow, $"{PdocFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"capture\": \"{MyPdocReading}\" }},")
            .Replace(CfbcFlow, CfbcCounterCheck)));
        var captures = CopyCaptures((MyPdocReading, PdocReading));

        ErrorsOfCopy(captures).ShouldBe(
        [
            $"{Case}: oracles[1].counterCheck: missing: the second reading redoes every reading of an oracle of a case before counter-checking it (docs/sources/contre-verification.md).",
        ]);
    }

    [Fact]
    public void Reports_a_reading_redone_under_the_capture_of_the_agent_by_hand_without_its_note_or_on_another_case()
    {
        const string otherCase = "2026-11-25-cra-cdrp-ottawa-single-55000";
        Copy(json => json
            .Replace(PdocFlow, $"{PdocFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"capture\": \"{PdocReading}\" }},")
            .Replace(TaxTipsFlow, $"{TaxTipsFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\" }},"));
        var captures = CopyCaptures();

        ErrorsOfCopy(captures).ShouldBe(
        [
            $"{Case}: oracles[0].counterCheck.capture: '{PdocReading}' is the capture of the agent: the second reading redoes the reading under a capture of its own.",
            $"{Case}: oracles[1].counterCheck.note: missing: a reading redone by hand, without a capture, says in its note what was read.",
        ]);

        Copy(json => json.Replace(PdocFlow, $"{PdocFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"capture\": \"{otherCase}\" }},"));
        captures = CopyCaptures((otherCase, "2026-11-24-cra-cdrp-ottawa-single-55000"));

        ErrorsOfCopy(captures).ShouldBe(
        [
            $"{Case}: oracles[0].counterCheck.capture: the capture '{otherCase}' was taken on the case 'data/reference-cases/2026/ottawa-single-55000.json', not '{Case}'.",
        ]);
    }

    [Fact]
    public void Reports_a_reading_redone_under_a_capture_that_does_not_exist_or_misses_an_amount()
    {
        Copy(json => json
            .Replace(PdocFlow, $"{PdocFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"capture\": \"{MyPdocReading}\" }},")
            .Replace(TaxTipsFlow, $"{TaxTipsFlow}\n      \"counterCheck\": {{ \"on\": \"2026-11-25\", \"capture\": \"2026-11-25-taxtips-impot-ottawa-single-30000\" }},"));
        var captures = CopyCaptures((MyPdocReading, PdocReading));
        var amounts = Path.Combine(captures, MyPdocReading, "amounts.json");
        File.WriteAllText(amounts, File.ReadAllText(amounts).Replace("\"key\": \"ei\"", "\"key\": \"employment-insurance\""));

        ErrorsOfCopy(captures).ShouldBe(
        [
            $"{Case}: oracles[0].counterCheck.capture: 'ei' is not an amount of amounts.json of the capture '{MyPdocReading}'.",
            $"{Case}: oracles[1].counterCheck.capture: no capture '2026-11-25-taxtips-impot-ottawa-single-30000' in data/captures/ (text.txt and meta.json).",
        ]);
    }

    // The readings of the oracles of a case file, up to the field that follows them.
    [GeneratedRegex("\"oracles\": \\[.*?\\n  \\],\\n  \"verification\"", RegexOptions.Singleline)]
    private static partial Regex OracleBlock();

    // The capture of a form of a case file.
    [GeneratedRegex("\"capture\": \"(?<id>2026-11-2[45]-cra-[a-z0-9-]+-202[56])\"")]
    private static partial Regex FormCapture();

    // The list of the cars of a household.
    [GeneratedRegex("\"cars\": \\[.*?\\n    \\]", RegexOptions.Singleline)]
    private static partial Regex CarList();

    // The workplace of adult 2 of a couple of 85 000 $ and 55 000 $.
    [GeneratedRegex("\"employmentIncome\": 55000.00,\\n        \"workplace\": \"ottawa\"")]
    private static partial Regex SecondAdultWorkplace();

    // An explanation of a gap, with the comma that precedes it.
    [GeneratedRegex(",\\n\\s*\"explanation\": \"[^\"]*\"")]
    private static partial Regex Explanation();

    private IReadOnlyList<string> ErrorsOfCopy() => ReferenceCases.ErrorsOf(_root, Catalog, Repository.Captures, LineIds);

    private IReadOnlyList<string> ErrorsOfCopy(string captures) => ReferenceCases.ErrorsOf(_root, Catalog, captures, LineIds);

    // The verification of a case counter-checked by the maintainer.
    private static string CounterChecked(string json) => json.Replace(
        "\"status\": \"captured\",\n    \"by\": \"agent\"",
        "\"status\": \"counter-checked\",\n    \"by\": \"maintainer\"");

    // A captures folder in the folder of the test, beside a copy of the flows: the real captures of the case, and each copy of a real
    // capture under the id of a capture of the maintainer. Its files are those of the real capture, meta.json included.
    private string CopyCaptures(params (string Id, string From)[] copies)
    {
        var captures = Path.Combine(_root, "data", "captures");
        var real = new[] { PdocReading, TaxTipsReading, CfbcReading }
            .Concat(FormCapture().Matches(File.ReadAllText(Path.Combine(Repository.Root, Case))).Select(match => match.Groups["id"].Value))
            .Select(id => (Id: id, From: id));
        foreach (var (id, from) in real.Concat(copies))
        {
            Directory.CreateDirectory(Path.Combine(captures, id));
            foreach (var file in Directory.EnumerateFiles(Path.Combine(Repository.Captures, from)))
                File.Copy(file, Path.Combine(captures, id, Path.GetFileName(file)), overwrite: true);
        }

        var flows = Path.Combine(_root, "tools", "capture", "flows");
        Directory.CreateDirectory(flows);
        foreach (var flow in Directory.EnumerateFiles(Path.Combine(Repository.Root, "tools", "capture", "flows")))
            File.Copy(flow, Path.Combine(flows, Path.GetFileName(flow)), overwrite: true);

        return captures;
    }

    // Copies the real case and its worksheet into the folder of the test, each changed by its function, the worksheet left out on demand.
    private void Copy(Func<string, string>? json = null, Func<string, string>? sheet = null, bool withoutSheet = false)
    {
        Write(Case, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Case)).ReplaceLineEndings("\n")));
        if (!withoutSheet)
            Write(Worksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Worksheet)).ReplaceLineEndings("\n")));
    }

    // Copies the real couple and its worksheet into the folder of the test, each changed by its function.
    private void CopyCouple(Func<string, string>? json = null, Func<string, string>? sheet = null)
    {
        Write(Couple, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Couple)).ReplaceLineEndings("\n")));
        Write(CoupleWorksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, CoupleWorksheet)).ReplaceLineEndings("\n")));
    }

    // Copies the real family and its worksheet into the folder of the test, each changed by its function.
    private void CopyFamily(Func<string, string>? json = null, Func<string, string>? sheet = null)
    {
        Write(Family, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Family)).ReplaceLineEndings("\n")));
        Write(FamilyWorksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, FamilyWorksheet)).ReplaceLineEndings("\n")));
    }

    // Copies the real family in a dwelling heated with natural gas and its worksheet into the folder of the test, each changed by its function.
    private void CopyDwelling(Func<string, string>? json = null, Func<string, string>? sheet = null)
    {
        Write(Dwelling, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Dwelling)).ReplaceLineEndings("\n")));
        Write(DwellingWorksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, DwellingWorksheet)).ReplaceLineEndings("\n")));
    }

    // Copies the real single person who takes transit to work and its worksheet into the folder of the test, each changed by its function.
    private void CopyTransit(Func<string, string>? json = null, Func<string, string>? sheet = null)
    {
        Write(Transit, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Transit)).ReplaceLineEndings("\n")));
        Write(TransitWorksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, TransitWorksheet)).ReplaceLineEndings("\n")));
    }

    // Copies the real family with two cars and its worksheet into the folder of the test, each changed by its function.
    private void CopyCars(Func<string, string>? json = null, Func<string, string>? sheet = null)
    {
        Write(Cars, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, Cars)).ReplaceLineEndings("\n")));
        Write(CarsWorksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, CarsWorksheet)).ReplaceLineEndings("\n")));
    }

    // Copies the real owner of a first home and its worksheet into the folder of the test, each changed by its function.
    private void CopyOwner(Func<string, string>? json = null, Func<string, string>? sheet = null)
    {
        Write(OwnerCase, (json ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, OwnerCase)).ReplaceLineEndings("\n")));
        Write(OwnerWorksheet, (sheet ?? (text => text))(File.ReadAllText(Path.Combine(Repository.Root, OwnerWorksheet)).ReplaceLineEndings("\n")));
    }

    // The index of a line in the lines of a real case, as an error names it.
    private static int LineIndexOf(string path, string id)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, path)));
        return document.RootElement.GetProperty("lines").EnumerateArray().Select(line => line.GetProperty("id").GetString()).ToList().IndexOf(id);
    }

    private void Write(string path, string text)
    {
        var file = Path.Combine(_root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, text);
    }
}
