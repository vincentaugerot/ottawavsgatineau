using FluentValidation;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Housing.GetNeighbourhoods;

// Lists the neighbourhoods that a household may choose on each side of the river for its dwelling (task 3.6; decision of the maintainer
// of 2026-11-26): computes the list of the NeighbourhoodDto from its filter, without stored aggregate (hardslice-query --result
// computed-many), from the parameters of the housing that the module builds when the application starts, never from the database (D6).
// The form of the site offers them, with the average of each city, and sends their codes to GET /comparisons.
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year the reference data of the
// housing cover.
public sealed record GetNeighbourhoodsQuery(int? Year) : IQuery<IReadOnlyList<NeighbourhoodDto>>;

// One neighbourhood, values only: its city (ottawa or gatineau, HousingNames), its code, which GET /comparisons reads in
// ottawaNeighbourhood or gatineauNeighbourhood, the name that the site shows, and the numbers of bedrooms whose rent the SCHL publishes
// there (HousingNames), the only ones that GET /comparisons accepts with it.
public sealed record NeighbourhoodDto(string City, string Code, string Name, IReadOnlyList<string> Bedrooms);

// Checks the filter before the handler runs: a year that the reference data of the housing cover.
internal sealed class GetNeighbourhoodsValidator : AbstractValidator<GetNeighbourhoodsQuery>
{
    public GetNeighbourhoodsValidator(HousingReference housing)
    {
        RuleFor(query => query.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(year => housing.Years.Contains(year!.Value))
            .WithMessage($"'year' must be a year of the reference data of the housing: {string.Join(", ", housing.Years)}.");
    }
}

// Computes the list on the parameters of the housing of the year, loaded at startup: the neighbourhoods of Ottawa, then those of
// Gatineau, each in the order of its rent file. It reads no database, never saves, and runs outside any transaction.
internal sealed class GetNeighbourhoodsHandler(HousingReference housing) : IRequestHandler<GetNeighbourhoodsQuery, IReadOnlyList<NeighbourhoodDto>>
{
    public Task<IReadOnlyList<NeighbourhoodDto>> Handle(GetNeighbourhoodsQuery query, CancellationToken cancellationToken)
    {
        var parameters = housing.Parameters(query.Year!.Value);
        IReadOnlyList<NeighbourhoodDto> neighbourhoods =
        [
            .. Enum.GetValues<City>().SelectMany(city => parameters.RentsOf(city).Neighbourhoods.Select(rents => new NeighbourhoodDto(
                HousingNames.NameOf(city),
                rents.Neighbourhood.Code,
                rents.Neighbourhood.Name,
                [.. rents.Rents.Published.Select(HousingNames.NameOf)]))),
        ];
        return Task.FromResult(neighbourhoods);
    }
}

internal static class GetNeighbourhoodsEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/neighbourhoods", async ([AsParameters] GetNeighbourhoodsQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)));
}
