using System.Text;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.ReferenceFiles;

namespace OttawaVsGatineau.Tests.Features.Sources;

public sealed class ReferenceCatalogTests
{
    private static IReadOnlyList<string> ErrorsOf(Dictionary<string, byte[]> files) =>
        Should.Throw<ReferenceDataException>(() => ReferenceCatalog.Load(files)).Errors;

    [Fact]
    public void Loads_the_sources_of_the_registry()
    {
        var catalog = ReferenceCatalog.Load(Files());

        var source = catalog.Sources.ShouldHaveSingleItem();
        source.ShouldBe(catalog.Source(SourceId));
        source.Id.ShouldBe(SourceId);
        source.Publisher.ShouldBe("Agence du revenu du Canada");
        source.Title.ShouldBe("Taux d’imposition et tranches de revenu pour l’année en cours (2026)");
        source.Url.ShouldBe(new Uri("https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/taux-imposition-tranches-revenu/annee-en-cours.html"));
        source.Authority.ShouldBe(SourceAuthority.A);
        source.AuthorityJustification.ShouldBe("L’ARC publie les taux fédéraux, établis par le gouvernement du Canada.");
        source.Language.ShouldBe("fr");
    }

    [Fact]
    public void Loads_each_cited_value_of_a_document_by_its_JSON_path()
    {
        var catalog = ReferenceCatalog.Load(Files());

        var document = catalog.Document(2026, Jurisdiction.Federal, "income-tax");
        document.ShouldBeSameAs(catalog.Documents.ShouldHaveSingleItem());
        document.File.ShouldBe(Document);
        document.Year.ShouldBe(2026);
        document.Jurisdiction.ShouldBe(Jurisdiction.Federal);
        document.Subject.ShouldBe("income-tax");
        document.Values.Select(value => value.Path).ShouldBe(["$.brackets[0].upTo", "$.brackets[0].rate", "$.brackets[1].rate"]);
        document.Count("$.brackets").ShouldBe(2);
        document.Value("$.brackets[0].upTo").Value.ShouldBe(58523m);
        catalog.Value(2026, Jurisdiction.Federal, "income-tax", "$.brackets[1].rate").Value.ShouldBe(0.33m);

        var citation = document.Value("$.brackets[0].rate").Citation;
        citation.Source.ShouldBe(catalog.Source(SourceId));
        citation.Quote.ShouldBe("0 $ 58 523 $ 14 %");
        citation.Location.ShouldBe("Tableau « Taux fédéral : 2026 », première ligne");
        citation.Capture.ShouldBe("2026-11-24-cra-taux-federaux");
        citation.RecordedOn.ShouldBe(new DateOnly(2026, 11, 24));
        citation.Interpretation.ShouldBe(new Interpretation(InterpretationLevel.ReadAsIs, "Lu tel quel dans le tableau."));
        citation.Verification.ShouldBe(new Verification(VerificationStatus.Captured, Verifier.Agent, new DateOnly(2026, 11, 24)));
        citation.ValidUntil.ShouldBeNull();
    }

    [Fact]
    public void Gives_the_years_and_the_edition_of_the_files_it_read()
    {
        var files = Files().With("data/2027/ontario/income-tax.json", IncomeTax().Replace("2026,", "2027,").Replace("\"federal\"", "\"ontario\""));

        var catalog = ReferenceCatalog.Load(files);

        catalog.Years.ShouldBe([2026, 2027]);
        catalog.Files.ShouldBe(["data/2026/federal/income-tax.json", "data/2027/ontario/income-tax.json", "data/sources.json"]);
        catalog.Edition.ShouldBe(new ReferenceEdition([2026, 2027], ReferenceEdition.FingerprintOf(files)));
        catalog.Documents.Select(document => document.File).ShouldBe(["data/2026/federal/income-tax.json", "data/2027/ontario/income-tax.json"]);
    }

    [Fact]
    public void Loads_a_registry_without_any_reference_file_yet()
    {
        var catalog = ReferenceCatalog.Load(new Dictionary<string, byte[]> { ["data/sources.json"] = Encoding.UTF8.GetBytes(Registry) });

        catalog.Years.ShouldBeEmpty();
        catalog.Documents.ShouldBeEmpty();
        catalog.Sources.ShouldHaveSingleItem();
    }

    [Fact]
    public void Reads_a_bracket_without_a_ceiling_as_a_missing_value()
    {
        var document = ReferenceCatalog.Load(Files()).Document(2026, Jurisdiction.Federal, "income-tax");

        document.FindValue("$.brackets[1].upTo").ShouldBeNull();
        document.FindValue("$.brackets[1].rate").ShouldNotBeNull();
        Should.Throw<KeyNotFoundException>(() => document.Value("$.brackets[1].upTo"))
            .Message.ShouldBe("data/2026/federal/income-tax.json: $.brackets[1].upTo: no cited value at this path.");
    }

    [Fact]
    public void Names_the_file_and_the_path_of_a_list_or_a_document_that_is_missing()
    {
        var catalog = ReferenceCatalog.Load(Files());

        Should.Throw<KeyNotFoundException>(() => catalog.Document(2026, Jurisdiction.Federal, "income-tax").Count("$.brackets[0]"))
            .Message.ShouldBe("data/2026/federal/income-tax.json: $.brackets[0]: no list at this path.");
        Should.Throw<KeyNotFoundException>(() => catalog.Document(2026, Jurisdiction.Quebec, "payroll"))
            .Message.ShouldBe("data/2026/quebec/payroll.json: no such reference file (years present: 2026).");
        Should.Throw<KeyNotFoundException>(() => catalog.Value(2027, Jurisdiction.Federal, "income-tax", "$.brackets[0].rate"))
            .Message.ShouldBe("data/2027/federal/income-tax.json: no such reference file (years present: 2026).");
        Should.Throw<KeyNotFoundException>(() => catalog.Source("rq-taux-2026")).Message.ShouldBe("data/sources.json: no source 'rq-taux-2026'.");
        catalog.FindDocument(2026, Jurisdiction.Ontario, "income-tax").ShouldBeNull();
    }

    [Fact]
    public void Refuses_a_value_without_its_citation()
    {
        var document = IncomeTax().Replace("""
            "brackets": [
            """, """
            "brackets": [
                { "upTo": { "value": 1 }, "rate": { "value": 0.5 } },
            """);

        var errors = ErrorsOf(Files(document));

        errors.ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].upTo: citation missing.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate: citation missing.",
        ]);
    }

    [Fact]
    public void Refuses_a_citation_without_its_value_in_the_words_of_the_example_of_the_task()
    {
        var errors = ErrorsOf(Files(IncomeTax().Replace("""
            "brackets": [
            """, $$"""
            "brackets": [
                { "rate": { "value": 0.1 } }, { "rate": { "citation": {{Citation()}} } },
            """)));

        errors.ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate: citation missing.",
            "data/2026/federal/income-tax.json: $.brackets[1].rate: value missing.",
        ]);
    }

    [Fact]
    public void Refuses_a_citation_of_a_source_missing_from_the_registry()
    {
        var errors = ErrorsOf(Files(IncomeTax(firstRate: Cited(0.14m, Citation(source: "cra-indexation-2026")))));

        errors.ShouldBe(["data/2026/federal/income-tax.json: $.brackets[0].rate.citation.source: unknown source 'cra-indexation-2026': declare it in data/sources.json."]);
    }

    [Fact]
    public void Refuses_an_unknown_field_at_every_level()
    {
        var citation = Citation(extra: """, "note": "à revoir" """)
            .Replace("\"level\": 1,", "\"level\": 1, \"by\": \"agent\",")
            .Replace("\"on\": \"2026-11-24\" }", "\"on\": \"2026-11-24\", \"comment\": \"\" }");
        var document = IncomeTax(firstRate: $$"""{ "value": 0.14, "unit": "percent", "citation": {{citation}} }""");
        var registry = Registry.Replace("\"language\": \"fr\"", "\"language\": \"fr\", \"lang\": \"fr\"").Replace("\"sources\": [", "\"version\": 1, \"sources\": [");

        var errors = ErrorsOf(Files(document, registry));

        errors.ShouldBe(
        [
            "data/sources.json: $.version: unknown field, expected sources.",
            "data/sources.json: $.sources[0].lang: unknown field, expected id, publisher, title, url, authority, authorityJustification, language.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.unit: unknown field, expected value, citation.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.note: unknown field, expected source, quote, location, capture, recordedOn, interpretation, verification, validUntil.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.interpretation.by: unknown field, expected level, justification.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.verification.comment: unknown field, expected status, by, on, note.",
        ]);
    }

    [Fact]
    public void Gathers_every_error_of_every_file_at_once()
    {
        var files = Files(IncomeTax(
                firstRate: Cited(0.14m, Citation(source: "inconnue", level: "4", status: "verified")),
                extra: """, "basicPersonalAmount": 16452"""))
            .With("data/2026/ontario/income-tax.json", """{ "year": 2026, "jurisdiction": "ontario", "subject": "income-tax", "surtax": null }""")
            .With("data/2026/quebec/payroll.json", """{ "year": 2026, "jurisdiction": "quebec", "subject": "payroll" }""");

        var exception = Should.Throw<ReferenceDataException>(() => ReferenceCatalog.Load(files));

        string[] expected =
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.source: unknown source 'inconnue': declare it in data/sources.json.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.interpretation.level: expected 1, 2 or 3, found the number 4.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.verification.status: 'verified' is not one of captured, counter-checked, reviewed, disputed.",
            "data/2026/federal/income-tax.json: $.basicPersonalAmount: bare number 16452: write it as a cited value { \"value\": 16452, \"citation\": { ... } }.",
            "data/2026/ontario/income-tax.json: $.surtax: null: leave the field out instead, as the ceiling of a bracket that has none.",
            "data/2026/quebec/payroll.json: $: no value: a reference file holds at least one cited value besides year, jurisdiction and subject.",
        ];
        exception.Errors.ShouldBe(expected);
        exception.Message.ShouldStartWith("The reference data are invalid (6 errors, format in data/README.md):");
        foreach (var error in expected)
            exception.Message.ShouldContain(error);
    }

    [Fact]
    public void Reports_a_rule_of_the_domain_at_the_path_of_the_object_that_breaks_it()
    {
        var document = IncomeTax(firstRate: Cited(0.14m, Citation(capture: "cra-taux-federaux", status: "counter-checked", by: "agent")));

        var errors = ErrorsOf(Files(document));

        errors.ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.verification: An agent that sets the verification status CounterChecked names itself in its note: never the agent that captured the value.",
        ]);

        ErrorsOf(Files(IncomeTax(firstRate: Cited(0.14m, Citation(capture: "cra-taux-federaux"))))).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation: The capture 'cra-taux-federaux' of a citation of the source 'cra-taux-imposition-2026' is not <yyyy-mm-dd>-<publisher>-<subject> in lowercase letters, digits and hyphens.",
        ]);
    }

    [Fact]
    public void Reads_the_last_day_of_a_current_price_and_refuses_one_before_its_record()
    {
        var valid = ReferenceCatalog.Load(Files(IncomeTax(firstRate: Cited(0.14m, Citation(extra: """, "validUntil": "2027-05-31" """)))));

        valid.Value(2026, Jurisdiction.Federal, "income-tax", "$.brackets[0].rate").Citation.ValidUntil.ShouldBe(new DateOnly(2027, 5, 31));
        ErrorsOf(Files(IncomeTax(firstRate: Cited(0.14m, Citation(extra: """, "validUntil": "2026-11-23" """))))).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation: A citation of the source 'cra-taux-imposition-2026' cannot stop holding on 2026-11-23, before it was recorded on 2026-11-24.",
        ]);
    }

    [Fact]
    public void Reads_the_note_of_a_verification_and_refuses_a_dispute_without_one()
    {
        var disputed = Citation(status: "disputed", by: "maintainer")
            .Replace("\"on\": \"2026-11-24\" }", "\"on\": \"2026-11-24\", \"note\": \"Valeur absente de la page à cette date.\" }");
        var valid = ReferenceCatalog.Load(Files(IncomeTax(firstRate: Cited(0.14m, disputed))));

        valid.Value(2026, Jurisdiction.Federal, "income-tax", "$.brackets[0].rate").Citation.Verification.ShouldBe(
            new Verification(VerificationStatus.Disputed, Verifier.Maintainer, new DateOnly(2026, 11, 24), "Valeur absente de la page à cette date."));
        ErrorsOf(Files(IncomeTax(firstRate: Cited(0.14m, Citation(status: "disputed", by: "maintainer"))))).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.verification: A disputed citation needs a note that says what was not found in the source.",
        ]);
        ErrorsOf(Files(IncomeTax(firstRate: Cited(0.14m, disputed.Replace("\"Valeur absente de la page à cette date.\"", "12"))))).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.verification.note: expected a string, found the number 12.",
        ]);
    }

    [Theory]
    [InlineData("\"recordedOn\": \"2026-11-24\"", "\"recordedOn\": \"24/11/2026\"", "$.brackets[0].rate.citation.recordedOn: '24/11/2026' is not a date yyyy-mm-dd.")]
    [InlineData("\"quote\": \"0 $ 58 523 $ 14 %\"", "\"quote\": 14", "$.brackets[0].rate.citation.quote: expected a string, found the number 14.")]
    [InlineData("\"quote\": \"0 $ 58 523 $ 14 %\"", "\"quote\": \" \"", "$.brackets[0].rate.citation: A citation of the source 'cra-taux-imposition-2026' needs the exact text it quotes.")]
    [InlineData("\"justification\": \"Lu tel quel dans le tableau.\"", "\"justification\": \"\"", "$.brackets[0].rate.citation.interpretation: An interpretation needs a justification.")]
    [InlineData("\"by\": \"agent\"", "\"by\": \"codex\"", "$.brackets[0].rate.citation.verification.by: 'codex' is not one of agent, maintainer.")]
    [InlineData("\"level\": 1", "\"level\": \"1\"", "$.brackets[0].rate.citation.interpretation.level: expected 1, 2 or 3, found the string \"1\".")]
    [InlineData("\"interpretation\": { \"level\": 1, \"justification\": \"Lu tel quel dans le tableau.\" },", "", "$.brackets[0].rate.citation: interpretation missing.")]
    public void Refuses_a_field_of_a_citation_that_breaks_the_format(string field, string replacement, string error)
    {
        var errors = ErrorsOf(Files(IncomeTax(firstRate: Cited(0.14m, Citation().Replace(field, replacement)))));

        errors.ShouldBe([$"data/2026/federal/income-tax.json: {error}"]);
    }

    [Theory]
    [InlineData("{ \"value\": \"0.14\", \"citation\": CITATION }", "$.brackets[0].rate.value: expected a number, found the string \"0.14\".")]
    [InlineData("\"14 %\"", "$.brackets[0].rate: the string \"14 %\": every leaf of a reference file is a cited value { \"value\": <number>, \"citation\": { ... } }.")]
    [InlineData("true", "$.brackets[0].rate: true: every leaf of a reference file is a cited value { \"value\": <number>, \"citation\": { ... } }.")]
    [InlineData("0.14", "$.brackets[0].rate: bare number 0.14: write it as a cited value { \"value\": 0.14, \"citation\": { ... } }.")]
    [InlineData("null", "$.brackets[0].rate: null: leave the field out instead, as the ceiling of a bracket that has none.")]
    [InlineData("[]", "$.brackets[0].rate: empty list: leave the field out instead.")]
    [InlineData("{}", "$.brackets[0].rate: empty object: a group holds at least one named value.")]
    public void Refuses_a_leaf_that_is_not_a_cited_value(string rate, string error)
    {
        var errors = ErrorsOf(Files(IncomeTax(firstRate: rate.Replace("CITATION", Citation()))));

        errors.ShouldBe([$"data/2026/federal/income-tax.json: {error}"]);
    }

    [Fact]
    public void Reads_groups_and_lists_of_cited_values_at_any_depth()
    {
        var document = IncomeTax(extra: $$"""
            ,
            "credits": { "basicPersonalAmount": { "maximum": {{Cited(16452m)}}, "minimum": {{Cited(14829m)}} } },
            "rates": [{{Cited(0.14m)}}, {{Cited(0.205m)}}]
            """);

        var loaded = ReferenceCatalog.Load(Files(document)).Document(2026, Jurisdiction.Federal, "income-tax");

        loaded.Value("$.credits.basicPersonalAmount.maximum").Value.ShouldBe(16452m);
        loaded.Value("$.credits.basicPersonalAmount.minimum").Value.ShouldBe(14829m);
        loaded.Count("$.rates").ShouldBe(2);
        loaded.Value("$.rates[1]").Value.ShouldBe(0.205m);
    }

    [Fact]
    public void Refuses_a_name_that_is_not_camelCase_and_a_field_written_twice()
    {
        var document = IncomeTax(extra: $$"""
            , "basic-personal-amount": {{Cited(16452m)}}, "Credits": {{Cited(1m)}}, "brackets": []
            """);

        ErrorsOf(Files(document)).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $['basic-personal-amount']: the name 'basic-personal-amount' is not camelCase letters and digits, such as basicPersonalAmount.",
            "data/2026/federal/income-tax.json: $['Credits']: the name 'Credits' is not camelCase letters and digits, such as basicPersonalAmount.",
            "data/2026/federal/income-tax.json: $.brackets: duplicate field.",
        ]);
    }

    [Fact]
    public void Refuses_a_document_whose_year_jurisdiction_or_subject_does_not_repeat_its_path()
    {
        var document = IncomeTax().Replace("\"year\": 2026", "\"year\": 2027").Replace("\"federal\"", "\"quebec\"").Replace("\"income-tax\"", "\"payroll\"");

        ErrorsOf(Files(document)).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.year: 2027 does not match the path of the file, which gives 2026.",
            "data/2026/federal/income-tax.json: $.jurisdiction: quebec does not match the path of the file, which gives federal.",
            "data/2026/federal/income-tax.json: $.subject: payroll does not match the path of the file, which gives income-tax.",
        ]);
        ErrorsOf(Files(IncomeTax().Replace("\"year\": 2026,", "\"year\": \"2026\",").Replace("\"subject\": \"income-tax\",", ""))).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.year: expected 2026, the year of the path of the file, found the string \"2026\".",
            "data/2026/federal/income-tax.json: $: subject missing.",
        ]);
    }

    [Theory]
    [InlineData("data/notes.json")]
    [InlineData("data/2026/alberta/income-tax.json")]
    [InlineData("data/2026/federal/income_tax.json")]
    [InlineData("data/26/federal/income-tax.json")]
    [InlineData("data/2026/income-tax.json")]
    public void Refuses_a_file_outside_the_layout_of_the_reference_data(string path)
    {
        ErrorsOf(Files(path: path)).ShouldBe(
        [
            $"{path}: not a reference file: a file of data/ other than data/sources.json is data/<year>/<jurisdiction>/<subject>.json, "
            + "with a year of four digits, a jurisdiction among federal, ontario, quebec, ottawa, gatineau and a subject in lowercase "
            + "words separated by hyphens, such as income-tax.",
        ]);
    }

    [Fact]
    public void Refuses_a_file_that_is_not_JSON_with_its_line()
    {
        var errors = ErrorsOf(Files("{ \"year\": 2026,\n  \"jurisdiction\": \"federal\" \"subject\": \"income-tax\" }"));

        errors.ShouldHaveSingleItem().ShouldStartWith("data/2026/federal/income-tax.json: invalid JSON: ");
        errors[0].ShouldContain("LineNumber: 1");
    }

    [Fact]
    public void Refuses_data_without_their_registry()
    {
        var files = Files();
        files.Remove("data/sources.json");

        ErrorsOf(files).ShouldBe(
        [
            "data/sources.json: missing: the registry of the sources is required, even before the first reference file.",
            "data/2026/federal/income-tax.json: $.brackets[0].upTo.citation.source: unknown source 'cra-taux-imposition-2026': declare it in data/sources.json.",
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.source: unknown source 'cra-taux-imposition-2026': declare it in data/sources.json.",
            "data/2026/federal/income-tax.json: $.brackets[1].rate.citation.source: unknown source 'cra-taux-imposition-2026': declare it in data/sources.json.",
        ]);
    }

    [Fact]
    public void Refuses_a_source_declared_twice_or_that_breaks_its_rules_and_reports_it_once()
    {
        var second = Registry[(Registry.IndexOf('[') + 1)..Registry.LastIndexOf(']')];
        var registry = Registry.Replace(second, $"{second},{second.Replace("\"A\"", "\"E\"")},{second.Replace(SourceId, "rq-taux-2026").Replace("https://www.canada.ca", "http://www.canada.ca").Replace("\"title\"", "\"titre\"")}");

        ErrorsOf(Files(registry: registry)).ShouldBe(
        [
            "data/sources.json: $.sources[1].id: the source 'cra-taux-imposition-2026' is already declared at $.sources[0].",
            "data/sources.json: $.sources[1].authority: 'E' is not one of A, B, C, D.",
            "data/sources.json: $.sources[2].titre: unknown field, expected id, publisher, title, url, authority, authorityJustification, language.",
            "data/sources.json: $.sources[2]: title missing.",
        ]);

        var invalidUrl = Registry.Replace("https://www.canada.ca", "http://www.canada.ca");
        ErrorsOf(Files(registry: invalidUrl)).ShouldBe(
        [
            "data/sources.json: $.sources[0]: The URL of the source 'cra-taux-imposition-2026' is not an absolute https URL.",
        ]);
    }

    [Fact]
    public void Refuses_a_registry_that_is_not_an_object_with_a_list_of_sources()
    {
        ErrorsOf(Files(registry: "[]")).ShouldContain("data/sources.json: $: expected an object, found a list.");
        ErrorsOf(Files(registry: """{ "sources": {} }""")).ShouldContain("data/sources.json: $.sources: expected a list of sources, found an object.");
        ErrorsOf(Files(registry: """{ "sources": [ "cra" ] }""")).ShouldContain("data/sources.json: $.sources[0]: expected an object, found the string \"cra\".");
    }
}
