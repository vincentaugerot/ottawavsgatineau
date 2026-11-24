namespace OttawaVsGatineau.Features.Sources;

// The reference data of data/ break the format of data/README.md: every error of every file at once, each naming its file and the
// JSON path of the faulty value, such as "data/2026/federal/income-tax.json: $.brackets[2].rate: citation missing". Thrown when
// the application starts, by the services that its modules build at start (AddSingletonBuiltAtStart), so that it never starts with
// invalid data.
public sealed class ReferenceDataException : Exception
{
    public ReferenceDataException(IReadOnlyList<string> errors)
        : base(Describe(errors)) =>
        Errors = errors;

    public IReadOnlyList<string> Errors { get; }

    private static string Describe(IReadOnlyList<string> errors) =>
        $"The reference data are invalid ({errors.Count} error{(errors.Count == 1 ? "" : "s")}, format in data/README.md):"
        + string.Concat(errors.Select(error => $"{Environment.NewLine}  {error}"));
}
