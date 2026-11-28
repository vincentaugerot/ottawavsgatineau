using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.IntegrationTests.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests;

// The responses of the API kept by a test (task 5.2, journal of the frictions, entry 64): each test class *ResponsesTests sends its
// requests to one instance of the application and compares each response, its status, its content type and its body, byte for byte
// with the file of the request in the folder Responses/ next to it, at the path of its slice (HS018). Only two values are masked, the
// same in the file: edition.fingerprint, which follows every change of data/, and the traceId of a 400. Each difference is reported
// with the request, its file and the JSON paths at fault; a file that no request of the class writes any more fails too.
//
// A task that changes a response on purpose regenerates the files, then says which and why in its "Résultat":
//   OTTAWAVSGATINEAU_UPDATE_RESPONSES=1 dotnet test tests/OttawaVsGatineau.IntegrationTests --filter "FullyQualifiedName~ResponsesTests"
// ($env:OTTAWAVSGATINEAU_UPDATE_RESPONSES = "1" first in PowerShell). The files then written are those whose response changed, each
// with the paths that changed in the output of its test (--output detailed shows it), and the files of a request removed are deleted;
// git status lists them.
//
// The clock of the application is fixed at Instant, a day of 2026 in Ottawa, so that the confidence of the day of every citation is the
// one the site served in 2026 and never moves with the date of the run. The limits of requests by address are lifted: one class sends
// more requests than the limit of one minute.
internal static partial class ApiResponses
{
    public const string UpdateVariable = "OTTAWAVSGATINEAU_UPDATE_RESPONSES";

    public const string Folder = "Responses";

    public const string Masked = "masked";

    // 2026-11-28 at noon in Ottawa (UTC-5), the day the snapshot was first taken.
    public static readonly DateTimeOffset Instant = new(2026, 11, 28, 17, 0, 0, TimeSpan.Zero);

    private static readonly Regex Fingerprint = FingerprintPattern();

    private static readonly Regex TraceId = TraceIdPattern();

    public static bool Updating => Environment.GetEnvironmentVariable(UpdateVariable) == "1";

    // The application of the snapshot: its clock at Instant, its limits of requests lifted.
    public static WebApplicationFactory<Program> App(AppFactory app) =>
        app.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("RateLimiting:PermitLimit", "100000");
            builder.UseSetting("RateLimiting:WritePermitLimit", "100000");
            builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(new FakeTimeProvider(Instant)));
        });

    // Sends each request, then compares its response with its file, or writes the file when updating. Throws with every difference.
    public static Task VerifyAsync(PostgresDatabase database, Type tests, IReadOnlyList<ApiRequest> requests) =>
        VerifyAsync(database, tests, _ => requests);

    // As above, with requests that some of come from the services of the application, such as the query of each household archetype.
    public static async Task VerifyAsync(PostgresDatabase database, Type tests, Func<IServiceProvider, IReadOnlyList<ApiRequest>> requestsOf)
    {
        await using var factory = new AppFactory(database);
        await using var app = App(factory);
        using var client = app.CreateClient();
        var requests = requestsOf(app.Services);
        var names = requests.GroupBy(request => request.Name).Where(group => group.Count() > 1).Select(group => group.Key).ToList();
        if (names.Count > 0)
            throw new InvalidOperationException($"Two requests of {tests.Name} have the same name: {string.Join(", ", names)}.");

        var folder = FolderOf(tests);
        var differences = new List<string>();
        foreach (var request in requests)
        {
            var actual = await SnapshotOfAsync(client, request);
            var file = Path.Combine(folder.FullName, request.FileName);
            if (Updating)
            {
                var before = File.Exists(file) ? File.ReadAllBytes(file) : null;
                if (before is null || !before.AsSpan().SequenceEqual(actual))
                {
                    Directory.CreateDirectory(folder.FullName);
                    await File.WriteAllBytesAsync(file, actual, TestContext.Current.CancellationToken);
                    TestContext.Current.TestOutputHelper?.WriteLine(
                        $"{Relative(file)} written: {(before is null ? "a new request." : Difference(before, actual))}");
                }

                continue;
            }

            if (!File.Exists(file))
                differences.Add($"{request}: no file {Relative(file)}: run the command of ApiResponses to write it.");
            else if (Difference(File.ReadAllBytes(file), actual) is { } difference)
                differences.Add($"{request} ({Relative(file)}): {difference}");
        }

        var expected = requests.Select(request => request.FileName).ToHashSet(StringComparer.Ordinal);
        var orphans = folder.Exists
            ? folder.EnumerateFiles().Where(file => !expected.Contains(file.Name)).ToList()
            : [];
        foreach (var orphan in orphans)
        {
            if (Updating)
            {
                orphan.Delete();
                TestContext.Current.TestOutputHelper?.WriteLine($"{Relative(orphan.FullName)} deleted.");
            }
            else
                differences.Add($"{Relative(orphan.FullName)}: no request of {tests.Name} writes it any more: run the command of ApiResponses to delete it.");
        }

        if (differences.Count > 0)
            throw new ResponsesChangedException(
                $"{differences.Count} response(s) of {tests.Name} changed. A change on purpose is regenerated with "
                + $"{UpdateVariable}=1 (see ApiResponses) and said in the \"Résultat\" of its task.{Environment.NewLine}"
                + string.Join(Environment.NewLine, differences));
    }

    // The file of one response: the request line, the status and the content type, an empty line, then the body as served, its two
    // masked values aside.
    public static async Task<byte[]> SnapshotOfAsync(HttpClient client, ApiRequest request)
    {
        using var message = new HttpRequestMessage(request.Method, request.Path);
        if (request.Body is not null)
            message.Content = new StringContent(request.Body, Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(message, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);
        var head = $"{request.Method} {request.Path}\n{(int)response.StatusCode} {response.Content.Headers.ContentType}\n\n";
        return [.. Encoding.UTF8.GetBytes(head), .. Mask(body)];
    }

    // The body with edition.fingerprint and the traceId of a problem replaced by "masked"; every other byte as served.
    public static byte[] Mask(byte[] body)
    {
        var text = Encoding.UTF8.GetString(body);
        var masked = TraceId.Replace(Fingerprint.Replace(text, $"${{prefix}}{Masked}\""), $"\"traceId\":\"{Masked}\"");
        return masked == text ? body : Encoding.UTF8.GetBytes(masked);
    }

    // The JSON paths reported for one response at most: enough to tell a change on purpose, such as edition.years, from another.
    public const int MaxPaths = 5;

    // Null when both files are the same bytes; otherwise where they differ: the line of the head, or the JSON paths of the body whose
    // value differs, in the order of the expected file, MaxPaths at most, with the offset of the first byte that differs.
    public static string? Difference(byte[] expected, byte[] actual)
    {
        if (expected.AsSpan().SequenceEqual(actual))
            return null;

        var offset = expected.AsSpan().CommonPrefixLength(actual);
        var (expectedHead, expectedBody) = Split(expected);
        var (actualHead, actualBody) = Split(actual);
        if (expectedHead != actualHead)
            return $"the head changed, from \"{expectedHead.Replace('\n', ' ')}\" to \"{actualHead.Replace('\n', ' ')}\".";

        var at = $"byte {offset} differs";
        try
        {
            using var expectedJson = JsonDocument.Parse(expectedBody);
            using var actualJson = JsonDocument.Parse(actualBody);
            var paths = new List<string>();
            Compare(expectedJson.RootElement, actualJson.RootElement, "$", paths);
            return paths.Count switch
            {
                0 => $"{at}, the same JSON written otherwise.",
                > MaxPaths => $"{at}, at {string.Join("; ", paths.Take(MaxPaths))}; and more.",
                _ => $"{at}, at {string.Join("; ", paths)}.",
            };
        }
        catch (JsonException)
        {
            return $"{at}.";
        }
    }

    private static (string Head, byte[] Body) Split(byte[] file)
    {
        var end = file.AsSpan().IndexOf("\n\n"u8);
        return end < 0 ? (Encoding.UTF8.GetString(file), []) : (Encoding.UTF8.GetString(file, 0, end), file[(end + 2)..]);
    }

    // Adds each path, in the order of the expected document, where the two documents differ, and how, until it has one more than
    // MaxPaths.
    private static void Compare(JsonElement expected, JsonElement actual, string path, List<string> paths)
    {
        if (paths.Count > MaxPaths)
            return;

        if (expected.ValueKind != actual.ValueKind)
        {
            paths.Add($"{path}: {Describe(expected)} became {Describe(actual)}");
            return;
        }

        switch (expected.ValueKind)
        {
            case JsonValueKind.Object:
                var expectedNames = expected.EnumerateObject().Select(property => property.Name).ToList();
                var actualNames = actual.EnumerateObject().Select(property => property.Name).ToList();
                foreach (var property in expected.EnumerateObject())
                {
                    var child = $"{path}.{property.Name}";
                    if (!actual.TryGetProperty(property.Name, out var value))
                        paths.Add($"{child}: removed");
                    else
                        Compare(property.Value, value, child, paths);
                }

                paths.AddRange(actualNames.Except(expectedNames).Select(name => $"{path}.{name}: added"));
                var kept = actualNames.Intersect(expectedNames).ToList();
                if (paths.Count == 0 && !kept.SequenceEqual(expectedNames.Intersect(actualNames)))
                    paths.Add($"{path}: its properties moved");
                return;
            case JsonValueKind.Array:
                var expectedItems = expected.EnumerateArray().ToList();
                var actualItems = actual.EnumerateArray().ToList();
                for (var index = 0; index < Math.Min(expectedItems.Count, actualItems.Count); index++)
                    Compare(expectedItems[index], actualItems[index], $"{path}[{index}]", paths);
                if (expectedItems.Count != actualItems.Count)
                    paths.Add($"{path}: {expectedItems.Count} items became {actualItems.Count}");
                return;
            default:
                if (expected.GetRawText() != actual.GetRawText())
                    paths.Add($"{path}: {Describe(expected)} became {Describe(actual)}");
                return;
        }
    }

    private static string Describe(JsonElement element) =>
        element.ValueKind switch
        {
            JsonValueKind.Object => "an object",
            JsonValueKind.Array => "an array",
            _ => element.GetRawText() is { Length: > 80 } text ? text[..80] + "..." : element.GetRawText(),
        };

    // Responses/ next to the tests, at the path of their namespace: tests/OttawaVsGatineau.IntegrationTests/Features/<Module>/<Slice>/.
    private static DirectoryInfo FolderOf(Type tests)
    {
        const string Root = "OttawaVsGatineau.IntegrationTests";
        var relative = tests.Namespace![Root.Length..].TrimStart('.').Replace('.', Path.DirectorySeparatorChar);
        return new DirectoryInfo(Path.Combine(RepositoryData.Root().FullName, "tests", Root, relative, Folder));
    }

    private static string Relative(string file) => Path.GetRelativePath(RepositoryData.Root().FullName, file).Replace('\\', '/');

    [GeneratedRegex("(?<prefix>\"edition\":\\{\"years\":\\[[0-9,]*\\],\"fingerprint\":\")[0-9a-f]{64}\"")]
    private static partial Regex FingerprintPattern();

    [GeneratedRegex("\"traceId\":\"[^\"]*\"")]
    private static partial Regex TraceIdPattern();
}

// One request of a snapshot: its name, which names its file, its method, its path and query string, and its JSON body if any.
internal sealed record ApiRequest(string Name, HttpMethod Method, string Path, string? Body = null)
{
    public static ApiRequest Get(string name, string path) => new(name, HttpMethod.Get, path);

    public static ApiRequest Post(string name, string path, string body) => new(name, HttpMethod.Post, path, body);

    public string FileName => $"{Name}.txt";

    public override string ToString() => $"{Method} {Path}";
}

internal sealed class ResponsesChangedException(string message) : Exception(message);
