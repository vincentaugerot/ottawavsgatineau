using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Comparison.CompareHouseholds;

// Compares a household on both sides of the river (docs/product/spec.md, section 3; docs/architecture.md, D7). Written by hand on
// the form of hardslice-query --result summary, which requires a stored aggregate: this query computes from the domain and the
// reference data loaded at startup, never from the database (D6). The validator knows every year a comparison covers, so the handler
// always computes one: no null response, no 404.
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year the reference data cover.
// Income, from the query string: nullable, so that the validator answers 400 to a request without it. The gross annual employment
// income of the single adult, in dollars and cents.
public sealed record CompareHouseholdsQuery(int? Year, decimal? Income) : IQuery<ComparisonDto>;

// Values only. The gross income, each line on both sides with its gap (Gatineau less Ottawa), what is left per year and per month on
// each side, the edition of the reference data, and the day the confidence levels were computed on.
public sealed record ComparisonDto(
    int Year,
    decimal GrossIncome,
    IReadOnlyList<LineItemDto> Lines,
    SidesDto Remaining,
    SidesDto MonthlyRemaining,
    EditionDto Edition,
    DateOnly ConfidenceOn);

// An amount on each side and the gap between them, Gatineau less Ottawa.
public sealed record SidesDto(decimal Ottawa, decimal Gatineau, decimal Gap);

// A line of the comparison: what the household pays for it in a year on each side, the gap, its confidence (official, estimate or
// to-confirm, and the oldest day one of its values was recorded), its sources, and the trace of its calculation on each side.
public sealed record LineItemDto(
    string Id,
    string Label,
    decimal Ottawa,
    decimal Gatineau,
    decimal Gap,
    LineConfidenceDto Confidence,
    IReadOnlyList<LineSourceDto> Sources,
    TraceDto Trace);

public sealed record LineConfidenceDto(string Level, DateOnly OldestRecordedOn);

// A source of the registry (data/sources.json) that a line cites; GET /sources lists its citations.
public sealed record LineSourceDto(string Id, string Publisher, string Title, string Url, string Authority);

// The steps of the calculation on each side, under the line identifiers of the reference cases (data/reference-cases/README.md).
public sealed record TraceDto(IReadOnlyList<StepDto> Ottawa, IReadOnlyList<StepDto> Gatineau);

public sealed record StepDto(string LineId, string Label, string? Form, string? FormLine, decimal Amount);

// The edition of the reference data: the tax years present and the SHA-256 fingerprint of the embedded files.
public sealed record EditionDto(IReadOnlyList<int> Years, string Fingerprint);

// Checks the filters before the handler runs: a year that the reference data cover, and an income in dollars and cents between zero
// and the maximum of a household. The rules of the household itself stay in the domain.
internal sealed class CompareHouseholdsValidator : AbstractValidator<CompareHouseholdsQuery>
{
    public CompareHouseholdsValidator(ComparisonReference comparisons)
    {
        RuleFor(query => query.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(year => comparisons.Years.Contains(year!.Value))
            .WithMessage($"'year' must be a year of the reference data: {string.Join(", ", comparisons.Years)}.");
        RuleFor(query => query.Income)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .InclusiveBetween(Money.Zero.Amount, Household.MaximumEmploymentIncome.Amount)
            .Must(income => decimal.Round(income!.Value, 2) == income.Value)
            .WithMessage("'income' must be in dollars and cents, with two decimals at most.");
    }
}

// Computes the comparison on the household budget of the year, loaded at startup: no database, no tracking, no write. The confidence
// of each line is that of the day in Ottawa, from the TimeProvider of the application (ConfidenceDay, HS010).
internal sealed class CompareHouseholdsHandler(ComparisonReference comparisons, TimeProvider clock)
    : IRequestHandler<CompareHouseholdsQuery, ComparisonDto>
{
    public Task<ComparisonDto> Handle(CompareHouseholdsQuery query, CancellationToken cancellationToken)
    {
        var household = new Household(query.Year!.Value, new Money(query.Income!.Value));
        var today = ConfidenceDay.Of(clock);
        var result = comparisons.Budget(household.Year).Compare(household, today);

        return Task.FromResult(new ComparisonDto(
            household.Year,
            result.GrossIncome.Amount,
            [.. result.Lines.Select(ToDto)],
            new SidesDto(result.OttawaRemaining.Amount, result.GatineauRemaining.Amount, result.RemainingGap.Amount),
            new SidesDto(result.OttawaMonthlyRemaining.Amount, result.GatineauMonthlyRemaining.Amount, result.MonthlyRemainingGap.Amount),
            new EditionDto(result.Edition.Years, result.Edition.Fingerprint),
            today));
    }

    private static LineItemDto ToDto(LineItem line) =>
        new(
            line.Id,
            line.Label,
            line.Ottawa.Amount,
            line.Gatineau.Amount,
            line.Gap.Amount,
            new LineConfidenceDto(ReferenceNames.NameOf(line.Confidence.Level), line.Confidence.OldestRecordedOn),
            [.. line.Sources.Select(ToDto)],
            new TraceDto(ToDto(line.OttawaTrace), ToDto(line.GatineauTrace)));

    private static LineSourceDto ToDto(Source source) =>
        new(source.Id, source.Publisher, source.Title, source.Url.OriginalString, ReferenceNames.NameOf(source.Authority));

    private static StepDto[] ToDto(ComputationTrace trace) =>
        [.. trace.Steps.Select(step => new StepDto(step.LineId, step.Label, step.Form, step.FormLine, step.Amount.Amount))];
}

internal static class CompareHouseholdsEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026&income=85000.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", async Task<Ok<ComparisonDto>> ([AsParameters] CompareHouseholdsQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)));
}
