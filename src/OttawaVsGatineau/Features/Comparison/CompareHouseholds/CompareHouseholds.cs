using FluentValidation;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Comparison.CompareHouseholds;

// Compares a household on both sides of the river (docs/product/spec.md, section 3; docs/architecture.md, D7): computes one
// ComparisonDto from its filters, without stored aggregate (hardslice-query --result computed), from the household budgets that the
// module builds when the application starts, never from the database (D6). The validator knows every year a comparison covers, so
// the handler always computes one.
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year the reference data cover.
// Income, from the query string: nullable, so that the validator answers 400 to a request without it. The gross annual employment
// income of the single adult, in dollars and cents.
// Workplace, from the query string, optional: the city of the establishment of the employer of the adult, ottawa or gatineau
// (ComparisonNames). Without it, each side assumes an employer in its own province, and the response says so in its assumptions.
public sealed record CompareHouseholdsQuery(int? Year, decimal? Income, string? Workplace = null) : IQuery<ComparisonDto>;

// Values only. The gross income and the workplace of the household (null without one), each line on both sides with its gap
// (Gatineau less Ottawa), what is left per year and per month on each side, the assumptions the comparison makes about the household,
// the cash flow of the side where the adult would live across the river from its workplace (null without a workplace),
// the edition of the reference data, and the day the confidence levels were computed on.
public sealed record ComparisonDto(
    int Year,
    decimal GrossIncome,
    string? Workplace,
    IReadOnlyList<LineItemDto> Lines,
    SidesDto Remaining,
    SidesDto MonthlyRemaining,
    IReadOnlyList<AssumptionDto> Assumptions,
    CashFlowDto? CashFlow,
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

// The cash flow of the adult who works on the other side of its residence (task 2.5), apart from the lines: the side of its residence
// (ottawa or gatineau), the steps of its withholdings and of the settlement of its returns, under the line identifiers of the reference
// cases (withholding.*, settlement.*, instalments.*), its confidence and its sources, the due dates of its instalments (none when no
// instalment is required), the date its Quebec balance is due (null without one, or for the reverse case), and its notes.
public sealed record CashFlowDto(
    string Side,
    IReadOnlyList<StepDto> Trace,
    LineConfidenceDto Confidence,
    IReadOnlyList<LineSourceDto> Sources,
    IReadOnlyList<DateOnly> InstalmentDueDates,
    DateOnly? BalanceDueDate,
    IReadOnlyList<AssumptionDto> Notes);

// An assumption about the household, such as the employer of each side without a workplace, or a note of the cash flow: its stable
// identifier and its sentence.
public sealed record AssumptionDto(string Id, string Text);

// The edition of the reference data: the tax years present and the SHA-256 fingerprint of the embedded files.
public sealed record EditionDto(IReadOnlyList<int> Years, string Fingerprint);

// Checks the filters before the handler runs: a year that the reference data cover, an income in dollars and cents between zero and
// the maximum of a household, and a workplace, when given, among the codes of ComparisonNames. The rules of the household itself stay
// in the domain.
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
        RuleFor(query => query.Workplace)
            .Must(workplace => ComparisonNames.WorkplaceOf(workplace) is not null)
            .When(query => query.Workplace is not null)
            .WithMessage($"'workplace' must be the city of the employer: {string.Join(" or ", ComparisonNames.Workplaces)}.");
    }
}

// Computes the comparison on the household budget of the year, loaded at startup: no database, no tracking, no write. The confidence
// of each line is that of the day in Ottawa, from the TimeProvider of the application (ConfidenceDay, HS010).
internal sealed class CompareHouseholdsHandler(ComparisonReference comparisons, TimeProvider clock)
    : IRequestHandler<CompareHouseholdsQuery, ComparisonDto>
{
    public Task<ComparisonDto> Handle(CompareHouseholdsQuery query, CancellationToken cancellationToken)
    {
        var household = new Household(query.Year!.Value, new Money(query.Income!.Value), ComparisonNames.WorkplaceOf(query.Workplace));
        var today = ConfidenceDay.Of(clock);
        var result = comparisons.Budget(household.Year).Compare(household, today);

        return Task.FromResult(new ComparisonDto(
            household.Year,
            result.GrossIncome.Amount,
            household.Workplace is { } workplace ? ComparisonNames.NameOf(workplace) : null,
            [.. result.Lines.Select(ToDto)],
            new SidesDto(result.OttawaRemaining.Amount, result.GatineauRemaining.Amount, result.RemainingGap.Amount),
            new SidesDto(result.OttawaMonthlyRemaining.Amount, result.GatineauMonthlyRemaining.Amount, result.MonthlyRemainingGap.Amount),
            [.. result.Assumptions.Select(ToDto)],
            result.CashFlow is { } cashFlow ? ToDto(cashFlow) : null,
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

    private static CashFlowDto ToDto(CashFlow cashFlow) =>
        new(
            cashFlow.Residence == Province.Quebec ? ComparisonNames.Gatineau : ComparisonNames.Ottawa,
            ToDto(cashFlow.Trace),
            new LineConfidenceDto(ReferenceNames.NameOf(cashFlow.Confidence.Level), cashFlow.Confidence.OldestRecordedOn),
            [.. cashFlow.Sources.Select(ToDto)],
            cashFlow.InstalmentDueDates,
            cashFlow.BalanceDueDate,
            [.. cashFlow.Notes.Select(ToDto)]);

    private static AssumptionDto ToDto(Assumption assumption) => new(assumption.Id, assumption.Text);

    private static LineSourceDto ToDto(Source source) =>
        new(source.Id, source.Publisher, source.Title, source.Url.OriginalString, ReferenceNames.NameOf(source.Authority));

    private static StepDto[] ToDto(ComputationTrace trace) =>
        [.. trace.Steps.Select(step => new StepDto(step.LineId, step.Label, step.Form, step.FormLine, step.Amount.Amount))];
}

internal static class CompareHouseholdsEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026&income=85000&workplace=ottawa.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", async ([AsParameters] CompareHouseholdsQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)));
}
