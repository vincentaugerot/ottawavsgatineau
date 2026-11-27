using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// Checks the estimates of a catalog (data/README.md, "Estimations"): each source of authority D, our estimate, has for address its
// method in the repository, docs/methods/<method>.md, a file that exists, and each citation that names it is an interpreted rule,
// level 3. Each error names the registry and the source, or the file and the JSON path of the value, as the catalog does.
internal static class Estimates
{
    public const string MethodsUrl = "https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/methods/";

    public static IReadOnlyList<string> ErrorsOf(ReferenceCatalog catalog, string root)
    {
        var errors = new List<string>();
        foreach (var source in catalog.Sources.Where(source => source.Authority == SourceAuthority.D))
        {
            var url = source.Url.AbsoluteUri;
            var method = url.StartsWith(MethodsUrl, StringComparison.Ordinal) ? url[MethodsUrl.Length..] : null;
            if (method is null || method.Contains('/', StringComparison.Ordinal) || !method.EndsWith(".md", StringComparison.Ordinal))
                errors.Add(
                    $"{ReferenceCatalog.SourcesFile}: {source.Id}: url {url}: an estimate has for address its method, "
                    + $"{MethodsUrl}<method>.md (data/README.md).");
            else if (!File.Exists(Path.Combine(root, "docs", "methods", method)))
                errors.Add($"{ReferenceCatalog.SourcesFile}: {source.Id}: url {url}: its method docs/methods/{method} does not exist.");
        }

        foreach (var document in catalog.Documents)
        {
            foreach (var (path, value) in document.Values)
            {
                var citation = value.Citation;
                if (citation.Source.Authority == SourceAuthority.D && citation.Interpretation.Level != InterpretationLevel.Interpreted)
                    errors.Add(
                        $"{document.File}: {path}.citation.interpretation.level: {(int)citation.Interpretation.Level}: an estimate of "
                        + $"{citation.Source.Id} applies the rule of its method, level 3 (data/README.md).");
            }
        }

        return errors;
    }
}
