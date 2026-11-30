using System.Text;
using System.Text.Json.Nodes;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Tests.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Housing;

// The reference data of data/ as the web project embeds them, each file of the housing changed by the test that needs it: a value
// left out, or a number replaced, by its path without "$.", such as "cityAverage.studio" or "periods[1].tierOnePrice".
internal static class HousingData
{
    public const string OttawaRent = "data/2026/ottawa/rent.json";
    public const string GatineauRent = "data/2026/gatineau/rent.json";
    public const string OttawaEnergyUse = "data/2026/ottawa/energy-use.json";
    public const string GatineauEnergyUse = "data/2026/gatineau/energy-use.json";
    public const string OttawaElectricity = "data/2026/ottawa/electricity.json";
    public const string GatineauElectricity = "data/2026/gatineau/electricity.json";
    public const string OttawaNaturalGas = "data/2026/ottawa/natural-gas.json";
    public const string FederalSalesTax = "data/2026/federal/sales-tax.json";
    public const string OntarioSalesTax = "data/2026/ontario/sales-tax.json";
    public const string QuebecSalesTax = "data/2026/quebec/sales-tax.json";
    public const string OttawaPropertyTax = "data/2026/ottawa/property-tax.json";
    public const string OttawaWater = "data/2026/ottawa/water.json";
    public const string OntarioLandTransferTax = "data/2026/ontario/land-transfer-tax.json";
    public const string GatineauPropertyTax = "data/2026/gatineau/property-tax.json";
    public const string QuebecSchoolTax = "data/2026/quebec/school-tax.json";
    public const string GatineauTransferDuties = "data/2026/gatineau/transfer-duties.json";
    public const string QuebecHomeBuyers = "data/2026/quebec/home-buyers.json";

    // The catalog of the embedded data, each change applied to the JSON of its file.
    public static ReferenceCatalog Catalog(params (string File, Action<JsonObject> Change)[] changes)
    {
        var files = Repository.EmbeddedDataFiles();
        foreach (var (file, change) in changes)
        {
            var json = JsonNode.Parse(files[file])!.AsObject();
            change(json);
            files[file] = Encoding.UTF8.GetBytes(json.ToJsonString());
        }

        return ReferenceCatalog.Load(files);
    }

    // The catalog of the embedded data without those files.
    public static ReferenceCatalog Without(params string[] removed)
    {
        var files = Repository.EmbeddedDataFiles();
        foreach (var file in removed)
            files.Remove(file);
        return ReferenceCatalog.Load(files);
    }

    // Leaves out the cited value at that path.
    public static Action<JsonObject> Remove(string path) => json =>
    {
        var (parent, key) = Locate(json, path);
        if (key is int index)
            parent.AsArray().RemoveAt(index);
        else
            parent.AsObject().Remove((string)key);
    };

    // Replaces the number of the cited value at that path.
    public static Action<JsonObject> Change(string path, decimal value) => json =>
    {
        var (parent, key) = Locate(json, path);
        var cited = key is int index ? parent[index]! : parent[(string)key]!;
        cited["value"] = value;
    };

    // Replaces the quote of the cited value at that path.
    public static Action<JsonObject> Quote(string path, string quote) => json =>
    {
        var (parent, key) = Locate(json, path);
        var cited = key is int index ? parent[index]! : parent[(string)key]!;
        cited["citation"]!["quote"] = quote;
    };

    // The node that holds the last segment of the path, and that segment: a property name, or the index of an element.
    private static (JsonNode Parent, object Key) Locate(JsonObject json, string path)
    {
        var segments = path.Split('.').SelectMany(Segments).ToArray();
        JsonNode node = json;
        foreach (var segment in segments[..^1])
            node = segment is int index ? node[index]! : node[(string)segment]!;
        return (node, segments[^1]);
    }

    private static IEnumerable<object> Segments(string part)
    {
        var bracket = part.IndexOf('[', StringComparison.Ordinal);
        if (bracket < 0)
        {
            yield return part;
            yield break;
        }

        yield return part[..bracket];
        yield return int.Parse(part[(bracket + 1)..^1], System.Globalization.CultureInfo.InvariantCulture);
    }
}
