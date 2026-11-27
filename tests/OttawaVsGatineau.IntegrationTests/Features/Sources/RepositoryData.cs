namespace OttawaVsGatineau.IntegrationTests.Features.Sources;

// The reference data of the clone that the web project embeds: data/**/*.json, the captures, the reference cases and the points beyond
// money left out, by their path in the repository. A test changes a copy of them to start the application on invalid data.
internal static class RepositoryData
{
    public static Dictionary<string, byte[]> Files()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "OttawaVsGatineau.slnx")))
            root = root.Parent ?? throw new InvalidOperationException($"No OttawaVsGatineau.slnx above {AppContext.BaseDirectory}.");

        return Directory.EnumerateFiles(Path.Combine(root.FullName, "data"), "*.json", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(root.FullName, file).Replace('\\', '/'))
            .Where(path => !path.StartsWith("data/captures/", StringComparison.Ordinal)
                && !path.StartsWith("data/reference-cases/", StringComparison.Ordinal)
                && !path.StartsWith("data/beyond-money/", StringComparison.Ordinal))
            .ToDictionary(path => path, path => File.ReadAllBytes(Path.Combine(root.FullName, path)), StringComparer.Ordinal);
    }
}
