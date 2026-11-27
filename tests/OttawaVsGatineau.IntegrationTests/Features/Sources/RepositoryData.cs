using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Features.Sources;

// The data of the clone that the web project embeds, by their path in the repository. Files: the reference data of the catalog,
// data/**/*.json, the captures, the reference cases and the points beyond money left out. BeyondMoneyFiles: the points beyond money,
// data/beyond-money/*.json, which the project embeds under a logical name of their own, outside the catalog and its edition (task 4.4).
// A test changes a copy of them to start the application on invalid data.
internal static class RepositoryData
{
    public static DirectoryInfo Root()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "OttawaVsGatineau.slnx")))
            root = root.Parent ?? throw new InvalidOperationException($"No OttawaVsGatineau.slnx above {AppContext.BaseDirectory}.");

        return root;
    }

    public static Dictionary<string, byte[]> Files() =>
        DataFiles()
            .Where(path => !path.StartsWith("data/captures/", StringComparison.Ordinal)
                && !path.StartsWith("data/reference-cases/", StringComparison.Ordinal)
                && !path.StartsWith(BeyondMoneyCatalog.Folder, StringComparison.Ordinal))
            .ToDictionary(path => path, path => File.ReadAllBytes(Path.Combine(Root().FullName, path)), StringComparer.Ordinal);

    public static Dictionary<string, byte[]> BeyondMoneyFiles() =>
        DataFiles()
            .Where(path => path.StartsWith(BeyondMoneyCatalog.Folder, StringComparison.Ordinal))
            .ToDictionary(path => path, path => File.ReadAllBytes(Path.Combine(Root().FullName, path)), StringComparer.Ordinal);

    private static IEnumerable<string> DataFiles()
    {
        var root = Root();
        return Directory.EnumerateFiles(Path.Combine(root.FullName, "data"), "*.json", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(root.FullName, file).Replace('\\', '/'));
    }
}
