using System.Text.Json.Serialization;
using FluentValidation;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Housing.GetNeighbourhoods;

// Lists the neighbourhoods that a household may choose on each side of the river for its dwelling (task 3.6; decision of the maintainer
// of 2026-11-26): computes the list of the NeighbourhoodDto from its filter, without stored aggregate (hardslice-query --result
// computed-many), from the parameters of the housing that the module builds when the application starts, never from the database (D6).
// The form of the site offers them, with the average of each city, and sends their codes to GET /comparisons; the page of each
// neighbourhood shows its rents (task 4.8), with their grade, their confidence and their source.
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year the reference data of the
// housing cover.
public sealed record GetNeighbourhoodsQuery(int? Year) : IQuery<IReadOnlyList<NeighbourhoodDto>>;

// One neighbourhood, values only: its city (ottawa or gatineau, HousingNames), its code, which GET /comparisons reads in
// ottawaNeighbourhood or gatineauNeighbourhood, the name that the site shows, and the numbers of bedrooms whose rent the SCHL publishes
// there (HousingNames), the only ones that GET /comparisons accepts with it, then each of those rents (task 4.8), in the same order,
// and the code of the neighbourhood across the river, in the other city, that the site compares it with (HousingNames.AcrossPairs, an
// editorial choice of the maintainer), left out without one.
public sealed record NeighbourhoodDto(
    string City,
    string Code,
    string Name,
    IReadOnlyList<string> Bedrooms,
    IReadOnlyList<NeighbourhoodRentDto> Rents,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Across = null);

// A rent that the SCHL publishes in the neighbourhood (task 4.8): its number of bedrooms (HousingNames), the average monthly rent, in
// dollars, as the table of the SCHL writes it, the reliability grade of the SCHL that ends its quote (a to d), the level the site
// shows today (official, estimate or to-confirm), which the domain computes (D3), and its source with its citation.
public sealed record NeighbourhoodRentDto(string Bedrooms, decimal MonthlyRent, string Grade, string Confidence, NeighbourhoodRentSourceDto Source);

// The source of a rent in the registry (data/sources.json), with the citation of the rent, as GET /comparisons writes the sources of a
// line: its id, its publisher, its title, its address, its authority (A to D) and its citations, one for a rent.
public sealed record NeighbourhoodRentSourceDto(string Id, string Publisher, string Title, string Url, string Authority, IReadOnlyList<NeighbourhoodRentCitationDto> Citations);

// The citation of a rent (docs/architecture.md, D3): the exact text it quotes, the row of the table of the SCHL, and its location, the
// day it was recorded, its interpretation (1 to 3), the status of its verification (captured, counter-checked, reviewed or disputed),
// the last day it holds, a current price, left out without one, and the level it shows on the day of the response.
public sealed record NeighbourhoodRentCitationDto(
    string Quote,
    string Location,
    DateOnly RecordedOn,
    int Interpretation,
    string Verification,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? ValidUntil,
    string Confidence);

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
// Gatineau, each in the order of its rent file, each rent with the cited value it comes from (HousingReference.Rents). The level of
// each rent is that of the day in Ottawa (America/Toronto), from the TimeProvider of the application (ConfidenceDay, HS010), as GET
// /comparisons computes it. It reads no database, never saves, and runs outside any transaction.
internal sealed class GetNeighbourhoodsHandler(HousingReference housing, TimeProvider clock) : IRequestHandler<GetNeighbourhoodsQuery, IReadOnlyList<NeighbourhoodDto>>
{
    public Task<IReadOnlyList<NeighbourhoodDto>> Handle(GetNeighbourhoodsQuery query, CancellationToken cancellationToken)
    {
        var year = query.Year!.Value;
        var parameters = housing.Parameters(year);
        var cited = housing.Rents(year);
        var today = ConfidenceDay.Of(clock);
        IReadOnlyList<NeighbourhoodDto> neighbourhoods =
        [
            .. Enum.GetValues<City>().SelectMany(city => parameters.RentsOf(city).Neighbourhoods.Select(rents => new NeighbourhoodDto(
                HousingNames.NameOf(city),
                rents.Neighbourhood.Code,
                rents.Neighbourhood.Name,
                [.. rents.Rents.Published.Select(HousingNames.NameOf)],
                [
                    .. rents.Rents.Published.Select(bedrooms => ToDto(
                        bedrooms,
                        rents.Rents.For(bedrooms)!,
                        cited.Single(rent => rent.City == city && rent.Neighbourhood == rents.Neighbourhood.Code && rent.Bedrooms == bedrooms),
                        today)),
                ],
                HousingNames.AcrossOf(city, rents.Neighbourhood.Code)))),
        ];
        return Task.FromResult(neighbourhoods);
    }

    private static NeighbourhoodRentDto ToDto(Bedrooms bedrooms, Money monthlyRent, RentValue rent, DateOnly today)
    {
        var citation = rent.Value.Citation;
        return new NeighbourhoodRentDto(
            HousingNames.NameOf(bedrooms),
            monthlyRent.Amount,
            rent.Grade,
            ReferenceNames.NameOf(rent.Value.ConfidenceOn(today)),
            new NeighbourhoodRentSourceDto(
                citation.Source.Id,
                citation.Source.Publisher,
                citation.Source.Title,
                citation.Source.Url.OriginalString,
                ReferenceNames.NameOf(citation.Source.Authority),
                [
                    new NeighbourhoodRentCitationDto(
                        citation.Quote,
                        citation.Location,
                        citation.RecordedOn,
                        (int)citation.Interpretation.Level,
                        ReferenceNames.NameOf(citation.Verification.Status),
                        citation.ValidUntil,
                        ReferenceNames.NameOf(citation.ConfidenceOn(today))),
                ]));
    }
}

internal static class GetNeighbourhoodsEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/neighbourhoods", async ([AsParameters] GetNeighbourhoodsQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)))
            .ProducesValidationProblem();
}
