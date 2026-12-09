using System.Text.Json.Serialization;
using FluentValidation;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Housing.GetCities;

// Lists the average rents of each city (task 4.8), the rent that GET /comparisons reads for a dwelling without neighbourhood, for the
// page of the average of each city on the site, beside the pages of its neighbourhoods (GET /housing/neighbourhoods). Generated with
// hardslice-query --result computed-many --parameters Year:int --dto CityDto: it computes its list from the parameters of the housing
// that the module builds when the application starts, never from the database (D6).
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year the reference data of the
// housing cover.
public sealed record GetCitiesQuery(int? Year) : IQuery<IReadOnlyList<CityDto>>;

// A city, values only: its code (ottawa or gatineau, HousingNames), which GET /comparisons reads in workplace, and its average rent for
// each number of bedrooms, which the SCHL publishes for every number in each city, in the order of the enumeration.
public sealed record CityDto(string City, IReadOnlyList<CityRentDto> Rents);

// An average rent of the city: its number of bedrooms (HousingNames), the average monthly rent, in dollars, as the table of the SCHL
// writes it, the reliability grade of the SCHL that ends its quote (a to d), the level the site shows today (official, estimate or
// to-confirm), which the domain computes (D3), and its source with its citation.
public sealed record CityRentDto(string Bedrooms, decimal MonthlyRent, string Grade, string Confidence, CityRentSourceDto Source);

// The source of a rent in the registry (data/sources.json), with the citation of the rent, as GET /comparisons writes the sources of a
// line: its id, its publisher, its title, its address, its authority (A to D) and its citations, one for a rent.
public sealed record CityRentSourceDto(string Id, string Publisher, string Title, string Url, string Authority, IReadOnlyList<CityRentCitationDto> Citations);

// The citation of a rent (docs/architecture.md, D3): the exact text it quotes, the row of the table of the SCHL, and its location, the
// day it was recorded, its interpretation (1 to 3), the status of its verification (captured, counter-checked, reviewed or disputed),
// the last day it holds, a current price, left out without one, and the level it shows on the day of the response.
public sealed record CityRentCitationDto(
    string Quote,
    string Location,
    DateOnly RecordedOn,
    int Interpretation,
    string Verification,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? ValidUntil,
    string Confidence);

// Checks the filter before the handler runs: a year that the reference data of the housing cover.
internal sealed class GetCitiesValidator : AbstractValidator<GetCitiesQuery>
{
    public GetCitiesValidator(HousingReference housing)
    {
        RuleFor(query => query.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(year => housing.Years.Contains(year!.Value))
            .WithMessage($"'year' must be a year of the reference data of the housing: {string.Join(", ", housing.Years)}.");
    }
}

// Computes the list on the parameters of the housing of the year, loaded at startup: Ottawa, then Gatineau, each rent with the cited
// value it comes from (HousingReference.Rents). The level of each rent is that of the day in Ottawa (America/Toronto), from the
// TimeProvider of the application (ConfidenceDay, HS010), as GET /comparisons computes it. It reads no database, never saves, and runs
// outside any transaction.
internal sealed class GetCitiesHandler(HousingReference housing, TimeProvider clock) : IRequestHandler<GetCitiesQuery, IReadOnlyList<CityDto>>
{
    public Task<IReadOnlyList<CityDto>> Handle(GetCitiesQuery query, CancellationToken cancellationToken)
    {
        var year = query.Year!.Value;
        var parameters = housing.Parameters(year);
        var cited = housing.Rents(year);
        var today = ConfidenceDay.Of(clock);
        IReadOnlyList<CityDto> cities =
        [
            .. Enum.GetValues<City>().Select(city =>
            {
                var average = parameters.RentsOf(city).CityAverage;
                return new CityDto(
                    HousingNames.NameOf(city),
                    [
                        .. average.Published.Select(bedrooms => ToDto(
                            bedrooms,
                            average.For(bedrooms)!,
                            cited.Single(rent => rent.City == city && rent.Neighbourhood is null && rent.Bedrooms == bedrooms),
                            today)),
                    ]);
            }),
        ];
        return Task.FromResult(cities);
    }

    private static CityRentDto ToDto(Bedrooms bedrooms, Money monthlyRent, RentValue rent, DateOnly today)
    {
        var citation = rent.Value.Citation;
        return new CityRentDto(
            HousingNames.NameOf(bedrooms),
            monthlyRent.Amount,
            rent.Grade,
            ReferenceNames.NameOf(rent.Value.ConfidenceOn(today)),
            new CityRentSourceDto(
                citation.Source.Id,
                citation.Source.Publisher,
                citation.Source.Title,
                citation.Source.Url.OriginalString,
                ReferenceNames.NameOf(citation.Source.Authority),
                [
                    new CityRentCitationDto(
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

internal static class GetCitiesEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/cities", async ([AsParameters] GetCitiesQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)))
            .ProducesValidationProblem();
}
