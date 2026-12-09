using FluentValidation;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Comparison.GetHouseholdArchetypes;

// Lists the household archetypes of a year (docs/product/spec.md, section 5; task 4.2), from which the pages of the archetypes and the
// home page of the simulator start: computes the list of the HouseholdArchetypeDto from its filter, without stored aggregate
// (hardslice-query --result computed-many), from the household archetypes that the module builds when the application starts, never from
// the database (D6). Each archetype comes without its result: the site calls GET /comparisons with its query.
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year that a comparison covers.
public sealed record GetHouseholdArchetypesQuery(int? Year) : IQuery<IReadOnlyList<HouseholdArchetypeDto>>;

// One household archetype, values only: its code (ComparisonNames), the name and the description that the site shows, the query string
// of GET /comparisons that compares it, without its leading '?', and the identifier of the reference case of each side that checks it
// (data/reference-cases/<year>/<case>.json).
public sealed record HouseholdArchetypeDto(string Code, string Name, string Description, string Query, string OttawaCase, string GatineauCase);

// Checks the filter before the handler runs: a year that a comparison covers, the years of the household archetypes.
internal sealed class GetHouseholdArchetypesValidator : AbstractValidator<GetHouseholdArchetypesQuery>
{
    public GetHouseholdArchetypesValidator(HouseholdArchetypes archetypes)
    {
        RuleFor(query => query.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(year => archetypes.Years.Contains(year!.Value))
            .WithMessage($"'year' must be a year of the reference data: {string.Join(", ", archetypes.Years)}.");
    }
}

// Lists the household archetypes of the year, loaded at startup, in the order of ComparisonNames.Archetypes, each with its name, its
// description and its query string from the contract of the module. It reads no database, never saves, and runs outside any transaction.
internal sealed class GetHouseholdArchetypesHandler(HouseholdArchetypes archetypes)
    : IRequestHandler<GetHouseholdArchetypesQuery, IReadOnlyList<HouseholdArchetypeDto>>
{
    public Task<IReadOnlyList<HouseholdArchetypeDto>> Handle(GetHouseholdArchetypesQuery query, CancellationToken cancellationToken)
    {
        IReadOnlyList<HouseholdArchetypeDto> dtos =
        [
            .. archetypes.Of(query.Year!.Value).Select(archetype => new HouseholdArchetypeDto(
                archetype.Code,
                ComparisonNames.ArchetypeNameOf(archetype.Code)!,
                ComparisonNames.ArchetypeDescriptionOf(archetype.Code)!,
                ComparisonNames.QueryOf(archetype.Household),
                archetype.OttawaCase,
                archetype.GatineauCase)),
        ];
        return Task.FromResult(dtos);
    }
}

internal static class GetHouseholdArchetypesEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/archetypes", async ([AsParameters] GetHouseholdArchetypesQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)))
            .ProducesValidationProblem();
}
