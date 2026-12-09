using System.Text.Json.Serialization;
using FluentValidation;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Sources.GetBeyondMoney;

// Lists the points beyond money of a year (docs/product/spec.md, section 5; tasks 3.15 and 4.4), for the page of the site that shows
// them: what changes from one side of the river to the other without being an amount, each rule with its citations and the level of
// each one, which only the domain computes (Citation.ConfidenceOn, D3). Generated with hardslice-query --result computed-many
// --parameters Year:int --dto BeyondMoneyPointDto: it computes its list from the points that the module loads when the application
// starts (BeyondMoneyCatalog), never from the database (D6).
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year that has a file of points.
public sealed record GetBeyondMoneyQuery(int? Year) : IQuery<IReadOnlyList<BeyondMoneyPointDto>>;

// A point beyond money, values only: its id, the anchor of the point on the site, its title, the day it was recorded, the rule of each
// side, ottawa and gatineau, or the rule alike on both sides, bothSides, the others left out, and what it changes for a newcomer.
public sealed record BeyondMoneyPointDto(
    string Id,
    string Title,
    DateOnly RecordedOn,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] BeyondMoneyRuleDto? Ottawa,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] BeyondMoneyRuleDto? Gatineau,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] BeyondMoneyRuleDto? BothSides,
    string Newcomer);

// The rule of a side, as the file writes it, and its citations in the order of the file.
public sealed record BeyondMoneyRuleDto(string Rule, IReadOnlyList<BeyondMoneyCitationDto> Citations);

// A citation of a rule: its source of the registry, its exact quote, its location, its capture (data/captures/<capture>/), the day it was
// recorded, how it was read, where its verification stands, the last day it holds for a figure that ages (left out otherwise), and the
// level the site shows today (official, estimate or to-confirm), which the domain computes.
public sealed record BeyondMoneyCitationDto(
    BeyondMoneySourceDto Source,
    string Quote,
    string Location,
    string Capture,
    DateOnly RecordedOn,
    BeyondMoneyInterpretationDto Interpretation,
    BeyondMoneyVerificationDto Verification,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? ValidUntil,
    string Confidence);

// The source of a citation, as the registry data/sources.json writes it: its id, its publisher, its title, its address and its
// authority (A to D).
public sealed record BeyondMoneySourceDto(string Id, string Publisher, string Title, string Url, string Authority);

public sealed record BeyondMoneyInterpretationDto(int Level, string Justification);

// The verification of a citation: its status (captured, counter-checked, reviewed, disputed), who set it, when, and its note, left
// out without one.
public sealed record BeyondMoneyVerificationDto(
    string Status,
    string By,
    DateOnly On,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Note);

// Checks the filter before the handler runs: a year that has a file of points beyond money.
internal sealed class GetBeyondMoneyValidator : AbstractValidator<GetBeyondMoneyQuery>
{
    public GetBeyondMoneyValidator(BeyondMoneyCatalog points)
    {
        RuleFor(query => query.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(year => points.Years.Contains(year!.Value))
            .WithMessage($"'year' must be a year of the points beyond money: {string.Join(", ", points.Years)}.");
    }
}

// Lists the points of the year, loaded at startup, in the order of their file. The level of each citation is that of the day in Ottawa
// (America/Toronto), where the site's households live, from the TimeProvider of the application (ConfidenceDay, HS010), as GET /sources
// computes it. It reads no database, never saves, and runs outside any transaction.
internal sealed class GetBeyondMoneyHandler(BeyondMoneyCatalog points, TimeProvider clock)
    : IRequestHandler<GetBeyondMoneyQuery, IReadOnlyList<BeyondMoneyPointDto>>
{
    public Task<IReadOnlyList<BeyondMoneyPointDto>> Handle(GetBeyondMoneyQuery query, CancellationToken cancellationToken)
    {
        var today = ConfidenceDay.Of(clock);
        IReadOnlyList<BeyondMoneyPointDto> dtos =
        [
            .. points.Of(query.Year!.Value).Select(point => new BeyondMoneyPointDto(
                point.Id,
                point.Title,
                point.RecordedOn,
                ToDto(point.Ottawa, today),
                ToDto(point.Gatineau, today),
                ToDto(point.BothSides, today),
                point.Newcomer)),
        ];
        return Task.FromResult(dtos);
    }

    private static BeyondMoneyRuleDto? ToDto(BeyondMoneyRule? rule, DateOnly today) =>
        rule is null ? null : new BeyondMoneyRuleDto(rule.Text, [.. rule.Citations.Select(citation => ToDto(citation, today))]);

    private static BeyondMoneyCitationDto ToDto(Citation citation, DateOnly today) =>
        new(
            new BeyondMoneySourceDto(
                citation.Source.Id,
                citation.Source.Publisher,
                citation.Source.Title,
                citation.Source.Url.OriginalString,
                ReferenceNames.NameOf(citation.Source.Authority)),
            citation.Quote,
            citation.Location,
            citation.Capture,
            citation.RecordedOn,
            new BeyondMoneyInterpretationDto((int)citation.Interpretation.Level, citation.Interpretation.Justification),
            new BeyondMoneyVerificationDto(
                ReferenceDataReader.NameOf(citation.Verification.Status),
                ReferenceDataReader.NameOf(citation.Verification.By),
                citation.Verification.On,
                citation.Verification.Note),
            citation.ValidUntil,
            ReferenceNames.NameOf(citation.ConfidenceOn(today)));
}

internal static class GetBeyondMoneyEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/beyond-money", async ([AsParameters] GetBeyondMoneyQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)))
            .ProducesValidationProblem();
}
