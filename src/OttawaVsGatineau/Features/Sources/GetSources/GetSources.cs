using FluentValidation;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Sources.GetSources;

// Lists the sources of the registry with their citations, so that the maintainer knows what waits for a cross-check
// (docs/architecture.md, D3; docs/sources/contre-verification.md). Written by hand on the form of hardslice-query --result filtered,
// which requires a stored aggregate: this query reads the reference catalog, never the database (D6).
// Year, from the query string: optional, the tax year of the reference files whose citations it keeps.
// Status, from the query string: optional, the verification status of the citations it keeps, as the files write it (captured,
// counter-checked, reviewed, disputed). With a filter, a source that keeps no citation is left out.
public sealed record GetSourcesQuery(int? Year, string? Status) : IQuery<IReadOnlyList<SourceDto>>;

// A source of the registry and its citations, the interpretations 3 first. The sources come in the same order: those whose
// citations reach the highest interpretation level first, then in the order of the registry.
public sealed record SourceDto(
    string Id,
    string Publisher,
    string Title,
    string Url,
    string Authority,
    string AuthorityJustification,
    string Language,
    IReadOnlyList<CitationDto> Citations);

// A cited value of a reference file: where it is (its file, its year and its JSON path), its value, its citation as the file writes
// it, and the level the site shows today (official, estimate or to-confirm), which the domain computes.
public sealed record CitationDto(
    string File,
    int Year,
    string Path,
    decimal Value,
    string Quote,
    string Location,
    string Capture,
    DateOnly RecordedOn,
    InterpretationDto Interpretation,
    VerificationDto Verification,
    DateOnly? ValidUntil,
    string Confidence);

public sealed record InterpretationDto(int Level, string Justification);

public sealed record VerificationDto(string Status, string By, DateOnly On, string? Note);

// Checks the shape of the filters only, before the handler runs: a year of the format of the reference files, and a status that they
// can write. A year without reference files is valid, and lists nothing.
internal sealed class GetSourcesValidator : AbstractValidator<GetSourcesQuery>
{
    public GetSourcesValidator()
    {
        RuleFor(query => query.Year).InclusiveBetween(2000, 2099);
        RuleFor(query => query.Status)
            .Must(status => ReferenceDataReader.StatusOf(status!) is not null)
            .When(query => query.Status is not null)
            .WithMessage($"'status' must be one of {string.Join(", ", ReferenceDataReader.StatusNames)}.");
    }
}

// Reads the catalog loaded at startup: no database, no tracking, no write. The level of each citation is that of the day in Ottawa
// (America/Toronto), where the site's households live, from the TimeProvider of the application (HS010).
internal sealed class GetSourcesHandler(ReferenceCatalog catalog, TimeProvider clock) : IRequestHandler<GetSourcesQuery, IReadOnlyList<SourceDto>>
{
    private static readonly TimeZoneInfo Ottawa = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

    public Task<IReadOnlyList<SourceDto>> Handle(GetSourcesQuery query, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Ottawa).DateTime);
        var status = query.Status is { } code ? ReferenceDataReader.StatusOf(code) : null;
        var citations = catalog.Documents
            .Where(document => query.Year is null || document.Year == query.Year)
            .SelectMany(document => document.Values.Select(value => ToDto(document, value, today)))
            .Where(citation => status is null || citation.Status == status)
            .ToLookup(citation => citation.SourceId, citation => citation.Dto);
        var filtered = query.Year is not null || query.Status is not null;

        IReadOnlyList<SourceDto> sources = catalog.Sources
            .Where(source => !filtered || citations.Contains(source.Id))
            .Select(source => ToDto(source, [.. citations[source.Id].OrderByDescending(citation => citation.Interpretation.Level)]))
            .OrderByDescending(source => source.Citations.Count == 0 ? 0 : source.Citations.Max(citation => citation.Interpretation.Level))
            .ToList();
        return Task.FromResult(sources);
    }

    private static SourceDto ToDto(Source source, IReadOnlyList<CitationDto> citations) =>
        new(
            source.Id,
            source.Publisher,
            source.Title,
            source.Url.OriginalString,
            ReferenceDataReader.NameOf(source.Authority),
            source.AuthorityJustification,
            source.Language,
            citations);

    private static (string SourceId, VerificationStatus Status, CitationDto Dto) ToDto(ReferenceDocument document, ReferenceValue value, DateOnly today)
    {
        var citation = value.Value.Citation;
        var verification = citation.Verification;
        var dto = new CitationDto(
            document.File,
            document.Year,
            value.Path,
            value.Value.Value,
            citation.Quote,
            citation.Location,
            citation.Capture,
            citation.RecordedOn,
            new InterpretationDto((int)citation.Interpretation.Level, citation.Interpretation.Justification),
            new VerificationDto(ReferenceDataReader.NameOf(verification.Status), ReferenceDataReader.NameOf(verification.By), verification.On, verification.Note),
            citation.ValidUntil,
            NameOf(citation.ConfidenceOn(today)));
        return (citation.Source.Id, verification.Status, dto);
    }

    private static string NameOf(ConfidenceLevel level) =>
        level switch
        {
            ConfidenceLevel.Official => "official",
            ConfidenceLevel.Estimate => "estimate",
            _ => "to-confirm",
        };
}

internal static class GetSourcesEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026&status=captured.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", async ([AsParameters] GetSourcesQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)));
}
