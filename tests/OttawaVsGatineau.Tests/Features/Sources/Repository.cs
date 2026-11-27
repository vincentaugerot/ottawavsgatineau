namespace OttawaVsGatineau.Tests.Features.Sources;

// The clone of the repository the tests run from: the folder of OttawaVsGatineau.slnx, above the output of the tests.
internal static class Repository
{
    public static readonly string Root = FindRoot();

    public static string Data => Path.Combine(Root, "data");

    public static string Captures => Path.Combine(Root, "data", "captures");

    // The JSON files of data/ that the catalog reads, embedded under their path in the repository: data/**/*.json, the captures, the
    // reference cases and the points beyond money left out (the web project embeds those under a logical name of their own,
    // BeyondMoney.FilesOf, task 4.4).
    public static Dictionary<string, byte[]> EmbeddedDataFiles() =>
        Directory.EnumerateFiles(Data, "*.json", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(Root, file).Replace('\\', '/'))
            .Where(path => !path.StartsWith("data/captures/", StringComparison.Ordinal)
                && !path.StartsWith("data/reference-cases/", StringComparison.Ordinal)
                && !path.StartsWith(BeyondMoney.Folder, StringComparison.Ordinal))
            .ToDictionary(path => path, path => File.ReadAllBytes(Path.Combine(Root, path)), StringComparer.Ordinal);

    private static string FindRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "OttawaVsGatineau.slnx")))
                return folder.FullName;
        }

        throw new InvalidOperationException($"No OttawaVsGatineau.slnx above {AppContext.BaseDirectory}: run the tests from a clone of the repository.");
    }
}
