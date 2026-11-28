using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Tests.Features.Housing;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The reader of a period of effect of ReferenceReader (task 5.2), the only one that Housing and Transportation call: on the files of
// data/2026/ as the web project embeds them, the rate D of Hydro-Québec (two periods, April to March) and the fares of the STO (one
// period, the year), each read with its four cited values; on changed files, each error at the path at fault, never twice.
public sealed class ReferenceReaderTests
{
    [Fact]
    public void Reads_the_period_of_each_element_with_its_four_cited_values()
    {
        var document = ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Gatineau, "electricity");
        var read = new List<ReferenceValue>();
        var reader = new ReferenceReader(document, read);

        var first = reader.Period("$.periods[0]");
        var second = reader.Period("$.periods[1]");

        reader.Errors.ShouldBeEmpty();
        first.ShouldBe(PeriodOf(document, "$.periods[0]"));
        second.ShouldBe(PeriodOf(document, "$.periods[1]"));
        first!.UntilYear.ShouldBe(2026);
        second!.FromYear.ShouldBe(2026);
        read.Select(value => value.Path).ShouldBe(
        [
            "$.periods[0].effectiveFrom.year", "$.periods[0].effectiveFrom.month", "$.periods[0].effectiveUntil.year", "$.periods[0].effectiveUntil.month",
            "$.periods[1].effectiveFrom.year", "$.periods[1].effectiveFrom.month", "$.periods[1].effectiveUntil.year", "$.periods[1].effectiveUntil.month",
        ]);
    }

    [Fact]
    public void Reads_the_period_of_a_whole_year()
    {
        var document = ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Gatineau, "transit");
        var reader = new ReferenceReader(document);

        reader.Result(reader.Period("$.periods[0]")).ShouldBe(new EffectivePeriod(2026, 1, 2026, 12));
    }

    [Fact]
    public void Refuses_a_bound_missing_at_its_path()
    {
        var reader = ReaderOf(HousingData.GatineauElectricity, HousingData.Remove("periods[1].effectiveUntil.month"));

        reader.Period("$.periods[1]").ShouldBeNull();

        reader.Errors.ShouldBe([$"{HousingData.GatineauElectricity}: $.periods[1].effectiveUntil.month: value missing."]);
    }

    [Fact]
    public void Refuses_a_bound_that_is_not_a_whole_number_at_the_path_of_its_group()
    {
        var reader = ReaderOf(HousingData.GatineauElectricity, HousingData.Change("periods[0].effectiveFrom.month", 3.5m));

        reader.Period("$.periods[0]").ShouldBeNull();

        reader.Errors.ShouldBe(
            [$"{HousingData.GatineauElectricity}: $.periods[0]: $.periods[0].effectiveFrom.month is 3.5, not a whole number."]);
    }

    [Fact]
    public void Refuses_a_period_that_the_domain_refuses_at_the_path_of_its_group()
    {
        var reader = ReaderOf(HousingData.GatineauElectricity, HousingData.Change("periods[0].effectiveFrom.month", 13m));

        reader.Period("$.periods[0]").ShouldBeNull();

        reader.Errors.ShouldHaveSingleItem().ShouldStartWith($"{HousingData.GatineauElectricity}: $.periods[0]: The first month 13");
    }

    [Fact]
    public void Builds_nothing_more_once_a_bound_is_missing()
    {
        var reader = ReaderOf(HousingData.GatineauElectricity, HousingData.Remove("periods[0].effectiveFrom.year"));

        reader.Period("$.periods[0]").ShouldBeNull();
        reader.Period("$.periods[1]").ShouldBeNull();

        reader.Errors.ShouldHaveSingleItem();
        Should.Throw<ReferenceDataException>(() => reader.Result(reader.Period("$.periods[1]")));
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(-12, -12)]
    public void Keeps_a_whole_number(decimal value, int expected) =>
        ReferenceReader.WholeNumber(value, "$.years").ShouldBe(expected);

    [Theory]
    [InlineData(2.5)]
    [InlineData(3000000000)]
    public void Refuses_a_number_that_is_not_a_whole_int(decimal value) =>
        Should.Throw<OttawaVsGatineau.Domain.DomainException>(() => ReferenceReader.WholeNumber(value, "$.years"))
            .Message.ShouldBe($"$.years is {value}, not a whole number.");

    private static ReferenceReader ReaderOf(string file, Action<System.Text.Json.Nodes.JsonObject> change)
    {
        var document = HousingData.Catalog((file, change)).Documents.Single(document => document.File == file);
        return new ReferenceReader(document);
    }

    private static EffectivePeriod PeriodOf(ReferenceDocument document, string group) =>
        new(
            (int)document.Value($"{group}.effectiveFrom.year").Value,
            (int)document.Value($"{group}.effectiveFrom.month").Value,
            (int)document.Value($"{group}.effectiveUntil.year").Value,
            (int)document.Value($"{group}.effectiveUntil.month").Value);
}
