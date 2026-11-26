using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.ReferenceFiles;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The check of the rent files that ReferenceDataTests runs on the real data, here on an Ottawa rent file written by the test.
public sealed class RentTablesTests
{
    private const string Rent = "data/2026/ottawa/rent.json";

    private const string ValidUntil = """, "validUntil": "2026-12-31" """;

    private const string NeighbourhoodCapture = "2026-11-26-schl-loyers-quartiers-ottawa";

    private static string Rented(decimal value, string quote, string capture = NeighbourhoodCapture, string validUntil = ValidUntil) =>
        Cited(value, Citation(quote: quote, capture: capture, recordedOn: "2026-11-26", extra: validUntil));

    private static readonly string CityAverage =
        $$"""{ "studio": {{Rented(1332m, "Ottawa (CV) 1 332 a", "2026-11-26-schl-loyers-subdivisions-ottawa")}} }""";

    private static ReferenceCatalog Catalog(string neighbourhoods, string? cityAverage = null) =>
        ReferenceCatalog.Load(Files(
            $$"""
            { "year": 2026, "jurisdiction": "ottawa", "subject": "rent",
              {{(cityAverage ?? $"\"cityAverage\": {CityAverage},")}}
              "neighbourhoods": {{neighbourhoods}} }
            """,
            path: Rent));

    [Fact]
    public void Accepts_rents_quoted_up_to_their_column_under_the_key_of_their_row()
    {
        var catalog = Catalog($$"""
            {
              "altaVista": { "studio": {{Rented(1292m, "Alta Vista 1 292 a")}}, "twoBedrooms": {{Rented(1907m, "Alta Vista 1 292 a 1 605 b 1 907 b")}} },
              "barrhaven": { "threeBedroomsOrMore": {{Rented(1997m, "Barrhaven/Nepean (zones rurales) ** ** ** 1 997 a")}} },
              "orleansEst": { "oneBedroom": {{Rented(2004m, "Orléans (Es)t/Ottawa (zones rurales Est) ** 2 004 a")}} }
            }
            """);

        RentTables.ErrorsOf(catalog).ShouldBeEmpty();
    }

    [Fact]
    public void Ignores_the_files_of_other_subjects()
    {
        RentTables.ErrorsOf(ReferenceCatalog.Load(Files())).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("Alta Vista", "altaVista")]
    [InlineData("Côte-de-Sable", "coteDeSable")]
    [InlineData("Orléans (Es)t/Ottawa (zones rurales Est)", "orleansEst")]
    [InlineData("Gloucester/Orléans (Ouest)", "gloucester")]
    [InlineData("Centre-ville Ouest/Fisher Park", "centreVilleOuest")]
    [InlineData("Lac-des-Fées/Mont-Bleu/Hautes-Plaines", "lacDesFees")]
    [InlineData("Du Moulin", "duMoulin")]
    public void Derives_the_key_of_a_neighbourhood_from_its_name_before_the_first_slash(string name, string key)
    {
        RentTables.KeyOf(name).ShouldBe(key);
    }

    [Fact]
    public void Reports_a_key_that_is_not_derived_from_the_name_of_its_row()
    {
        var catalog = Catalog($$"""{ "kanataStittsville": { "studio": {{Rented(1847m, "Kanata/Stittsville 1 847 a")}} } }""");

        RentTables.ErrorsOf(catalog).ShouldBe(
        [
            "data/2026/ottawa/rent.json: $.neighbourhoods.kanataStittsville: the key of the neighbourhood 'Kanata/Stittsville' is 'kanata': "
            + "the camelCase of its name before the first slash, without accents nor punctuation (data/README.md).",
        ]);
    }

    [Fact]
    public void Reports_a_value_that_is_not_the_cell_of_its_quote()
    {
        var catalog = Catalog($$"""{ "altaVista": { "oneBedroom": {{Rented(1650m, "Alta Vista 1 292 a 1 605 b")}} } }""");

        RentTables.ErrorsOf(catalog).ShouldBe(
            ["data/2026/ottawa/rent.json: $.neighbourhoods.altaVista.oneBedroom: 1650 is not the cell \"1 605 b\" of its quote \"Alta Vista 1 292 a 1 605 b\"."]);
    }

    [Fact]
    public void Reports_a_quote_that_stops_at_another_column()
    {
        var catalog = Catalog($$"""{ "altaVista": { "twoBedrooms": {{Rented(1605m, "Alta Vista 1 292 a 1 605 b")}} } }""");

        RentTables.ErrorsOf(catalog).ShouldBe(
        [
            "data/2026/ottawa/rent.json: $.neighbourhoods.altaVista.twoBedrooms.citation.quote: \"Alta Vista 1 292 a 1 605 b\" stops at the "
            + "column 2 of its row, not at the column 3 of the value: quote the row up to the column of the value.",
        ]);
    }

    [Fact]
    public void Reports_a_suppressed_cell_written_as_a_value()
    {
        var catalog = Catalog($$"""{ "altaVista": { "threeBedroomsOrMore": {{Rented(1771m, "Alta Vista 1 292 a 1 605 b 1 907 b **")}} } }""");

        RentTables.ErrorsOf(catalog).ShouldBe(
            ["data/2026/ottawa/rent.json: $.neighbourhoods.altaVista.threeBedroomsOrMore: 1771 is not the cell \"**\" of its quote \"Alta Vista 1 292 a 1 605 b 1 907 b **\"."]);
    }

    [Fact]
    public void Reports_a_quote_that_is_not_a_row_of_a_table()
    {
        var catalog = Catalog($$"""{ "altaVista": { "studio": {{Rented(1292m, "Alta Vista : 1 292 $")}} } }""");

        RentTables.ErrorsOf(catalog).ShouldBe(
        [
            "data/2026/ottawa/rent.json: $.neighbourhoods.altaVista.studio.citation.quote: \"Alta Vista : 1 292 $\" is not a row of a table of "
            + "the SCHL: the name of the row, then its cells, each one an amount and its reliability letter, or ** (data/README.md).",
        ]);
    }

    [Fact]
    public void Reports_the_rents_of_a_neighbourhood_quoted_from_two_rows()
    {
        var catalog = Catalog($$"""
            { "westboroSud": { "studio": {{Rented(1196m, "Westboro Sud 1 196 a")}}, "oneBedroom": {{Rented(1625m, "Westboro Nord/Pré Tunney 1 461 b 1 625 b")}} } }
            """);

        RentTables.ErrorsOf(catalog).ShouldBe(
        [
            "data/2026/ottawa/rent.json: $.neighbourhoods.westboroSud.oneBedroom.citation: quotes the row 'Westboro Nord/Pré Tunney' of "
            + "cra-taux-imposition-2026 (2026-11-26-schl-loyers-quartiers-ottawa), where $.neighbourhoods.westboroSud.studio quotes the row "
            + "'Westboro Sud' of cra-taux-imposition-2026 (2026-11-26-schl-loyers-quartiers-ottawa): the rents of a row share its name, its "
            + "source and its capture.",
        ]);
    }

    [Fact]
    public void Reports_a_rent_without_its_last_day()
    {
        var catalog = Catalog($$"""{ "vanier": { "studio": {{Rented(1122m, "Vanier 1 122 b", validUntil: "")}} } }""");

        RentTables.ErrorsOf(catalog).ShouldBe(
            ["data/2026/ottawa/rent.json: $.neighbourhoods.vanier.studio.citation.validUntil: missing: a rent is a current price, which holds until a given day."]);
    }

    [Theory]
    [InlineData("$.neighbourhoods.vanier.fourBedrooms", """ "neighbourhoods": { "vanier": { "fourBedrooms": RENT } } """)]
    [InlineData("$.neighbourhoods.vanier.rents.studio", """ "neighbourhoods": { "vanier": { "rents": { "studio": RENT } } } """)]
    [InlineData("$.vanier.studio", """ "vanier": { "studio": RENT }, "neighbourhoods": { "glebe": { "studio": GLEBE } } """)]
    public void Reports_a_value_outside_the_form_of_a_rent_file(string path, string body)
    {
        var json = body.Replace("RENT", Rented(1122m, "Vanier 1 122 b"), StringComparison.Ordinal)
            .Replace("GLEBE", Rented(1357m, "Glebe 1 357 b"), StringComparison.Ordinal);
        var catalog = ReferenceCatalog.Load(Files(
            $$"""{ "year": 2026, "jurisdiction": "ottawa", "subject": "rent", "cityAverage": {{CityAverage}}, {{json}} }""", path: Rent));

        RentTables.ErrorsOf(catalog).ShouldBe(
        [
            $"data/2026/ottawa/rent.json: {path}: a rent is $.cityAverage.<bedrooms> or $.neighbourhoods.<key>.<bedrooms>, <bedrooms> one of "
            + "studio, oneBedroom, twoBedrooms, threeBedroomsOrMore (data/README.md).",
        ]);
    }

    [Fact]
    public void Reports_a_rent_file_without_the_average_of_its_city()
    {
        var catalog = Catalog($$"""{ "vanier": { "studio": {{Rented(1122m, "Vanier 1 122 b")}} } }""", cityAverage: "");

        RentTables.ErrorsOf(catalog).ShouldBe(
            ["data/2026/ottawa/rent.json: $.cityAverage: missing: a rent file gives the average of the whole city."]);
    }
}
