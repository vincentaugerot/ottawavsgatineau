using System.Globalization;
using System.Text.Json.Serialization;
using FluentValidation;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Messaging;

namespace OttawaVsGatineau.Features.Comparison.CompareHouseholds;

// Compares a household on both sides of the river (docs/product/spec.md, section 3; docs/architecture.md, D7): computes one
// ComparisonDto from its filters, without stored aggregate (hardslice-query --result computed), from the household budgets that the
// module builds when the application starts, never from the database (D6). The validator knows every year a comparison covers, so
// the handler always computes one.
// Year, from the query string: nullable, so that the validator answers 400 to a request without it. A year the reference data cover.
// Income, from the query string: nullable, so that the validator answers 400 to a request without it. The gross annual employment
// income of adult 1, in dollars and cents.
// Workplace, from the query string, optional: the city of the establishment of the employer of adult 1, ottawa or gatineau
// (ComparisonNames). Without it, each side assumes an employer in its own province, and the response says so in its assumptions.
// SecondIncome, from the query string, optional (task 2.8): the gross annual employment income of adult 2, its spouse, in dollars and
// cents; without it, adult 1 lives alone. 0 is a spouse without employment income.
// SecondWorkplace, from the query string, optional: the city of the employer of adult 2, which needs SecondIncome.
// Child, from the query string, optional and repeated (task 2.14): one child of the household each, in the order given, its age at
// December 31 (0 to 17) then, for a child of 0 to 5 years in care, its days of care per week (1 to 5), then, for a place that is not
// subsidized, the daily rate the household pays for it, in dollars and cents: child=8 for a child not in care, child=1,5 for a
// subsidized place five days a week, child=3,5,54 for a place at 54 $ a day. A field of a child at fault is answered with 400 under
// child[<index>], from 0.
// Bedrooms, from the query string, optional (task 3.6): the number of bedrooms of the rented dwelling of the household, studio,
// one-bedroom, two-bedrooms or three-bedrooms-or-more (HousingNames). With it, the comparison has the lines "Loyer" and "Électricité et
// chauffage", and the Ontario energy and property tax credit reads the rent of Ottawa; without it, the response is that of phase 2.
// OttawaNeighbourhood and GatineauNeighbourhood, from the query string, optional, each needing Bedrooms: the code of the neighbourhood
// of the dwelling on that side (GET /housing/neighbourhoods), which must publish a rent for that number of bedrooms; without one, the
// average of the city.
// HeatingIncluded, from the query string, optional, needing Bedrooms: whether the rent includes the heating of the premises and of
// the water, false without it.
// Car, from the query string, optional and repeated (task 3.14): one car of the household each, in the order given, at most two, its
// annual mileage in whole kilometres, telework included, from 1 to 100 000: car=15000&car=8000. With one, the comparison has the line
// "Auto". A car at fault is answered with 400 under car[<index>], from 0.
// TransitTeleworkDays, from the query string, optional (task 3.14): adult 1 goes to work by public transit, with that many telework days
// per week, 0 to 5; it needs Workplace, the side of its office. With it, the comparison has the line "Transport en commun".
// SecondTransitTeleworkDays, from the query string, optional: the same for adult 2, which needs SecondIncome and SecondWorkplace.
// OttawaHomePrice and GatineauHomePrice, from the query string, optional and given together (task 5.20; decision of the maintainer of
// 2026-11-30, task 5.17): the household owns its house, whose price it gives on each side, in whole dollars from 50 000 to 10 000 000,
// refused with Bedrooms, a neighbourhood or HeatingIncluded, a household that owns its house paying no rent. With them, the comparison
// has the line "Impôt foncier et services municipaux" in place of the rent, the energy of a house, and the section of the purchase.
// FirstHome, from the query string, optional, needing the prices: whether the house is the first home of the household, false without it.
// Flat parameters, one per field of each adult and of the dwelling, and one token repeated per child and per car, keep the household in a
// URL that the site shares as it is (docs/product/spec.md, section 5): ?year=2026&income=85000&workplace=ottawa&secondIncome=55000
// &secondWorkplace=gatineau&child=1,5&child=3,5,54&bedrooms=three-bedrooms-or-more&ottawaNeighbourhood=orleans-est
// &gatineauNeighbourhood=le-plateau&heatingIncluded=false&car=15000&car=8000&transitTeleworkDays=2&secondTransitTeleworkDays=0, or, for an
// owner, &ottawaHomePrice=750000&gatineauHomePrice=475000&firstHome=false in place of the dwelling.
// The URL of a household without dwelling, house, car or public transit stays the same, and a 400 names the field at fault.
public sealed record CompareHouseholdsQuery(
    int? Year,
    decimal? Income,
    string? Workplace = null,
    decimal? SecondIncome = null,
    string? SecondWorkplace = null,
    string[]? Child = null,
    string? Bedrooms = null,
    string? OttawaNeighbourhood = null,
    string? GatineauNeighbourhood = null,
    bool? HeatingIncluded = null,
    string[]? Car = null,
    int? TransitTeleworkDays = null,
    int? SecondTransitTeleworkDays = null,
    int? OttawaHomePrice = null,
    int? GatineauHomePrice = null,
    bool? FirstHome = null) : IQuery<ComparisonDto>;

// Values only. The gross income of the household, that of its adults, and each adult with its income, its workplace (null without
// one) and its public transit (left out without it), each child with its age and its childcare (none without children), its dwelling
// (left out of the response without one, so that the response of a household without dwelling stays that of phase 2), its cars (left
// out without one, so that the response of a household without car stays that of task 3.9), each line on both sides with its gap (Gatineau less
// Ottawa), what is left per year and per month on each side (the gross income less the lines paid plus the lines received), the assumptions the comparison makes about the household, the cash flow of each adult who works on the other side of one of its residences (none
// without a workplace), the edition of the reference data, and the day the confidence levels were computed on. Its house and the section
// of its purchase (task 5.20), each left out without a house, so that the response of a household without house stays that of task 5.19.
public sealed record ComparisonDto(
    int Year,
    decimal GrossIncome,
    IReadOnlyList<AdultDto> Adults,
    IReadOnlyList<ChildDto> Children,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DwellingDto? Dwelling,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] HomeDto? Home,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<CarDto>? Cars,
    IReadOnlyList<LineItemDto> Lines,
    SidesDto Remaining,
    SidesDto MonthlyRemaining,
    IReadOnlyList<AssumptionDto> Assumptions,
    IReadOnlyList<CashFlowDto> CashFlows,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] LineItemDto? Purchase,
    EditionDto Edition,
    DateOnly ConfidenceOn);

// An adult of the household: its number, 1 or 2, which prefixes its lines in the trace of a couple (adult-1., adult-2.), its gross
// annual employment income, the city of its employer (ottawa or gatineau, null without one), and how it goes to work by public transit
// (left out when it does not, so that the response of a household without public transit stays that of task 3.9).
public sealed record AdultDto(
    int Number,
    decimal EmploymentIncome,
    string? Workplace,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] TransitDto? Transit = null);

// An adult who goes to work by public transit: its telework days per week.
public sealed record TransitDto(int TeleworkDaysPerWeek);

// A car of the household: its number, from 1 in the order given, and its annual mileage, in kilometres.
public sealed record CarDto(int Number, int AnnualKilometres);

// A child of the household: its number, from 1 in the order given, its age at December 31, and its childcare (null when it is not in
// care).
public sealed record ChildDto(int Number, int Age, ChildcareDto? Childcare);

// The childcare of a child for the whole year: its days of care per week, whether its place is subsidized, and the daily rate of a place
// that is not (null for a subsidized place).
public sealed record ChildcareDto(int DaysPerWeek, bool Subsidized, decimal? DailyRate);

// The rented dwelling of the household: its number of bedrooms (HousingNames), the code of its neighbourhood on each side (null for the
// average of the city), and whether its rent includes the heating.
public sealed record DwellingDto(string Bedrooms, string? OttawaNeighbourhood, string? GatineauNeighbourhood, bool HeatingIncluded);

// The house that the household owns: its price on each side, in dollars, and whether it is its first home.
public sealed record HomeDto(decimal OttawaPrice, decimal GatineauPrice, bool FirstHome);

// An amount on each side and the gap between them, Gatineau less Ottawa.
public sealed record SidesDto(decimal Ottawa, decimal Gatineau, decimal Gap);

// A line of the comparison: whether the household pays it or receives it (paid or received, task 2.15), what it pays or receives for it
// in a year on each side, the gap (Gatineau less Ottawa of the amounts shown, whatever the direction), its confidence (official, estimate or
// to-confirm, and the oldest day one of its values was recorded), its sources, and the trace of its calculation on each side. Its effect
// (task 5.26) is what it changes to what is left in Gatineau less what it changes in Ottawa: positive when the line leaves more in
// Gatineau; the effects of the lines add up to the gap of what is left.
public sealed record LineItemDto(
    string Id,
    string Label,
    string Direction,
    decimal Ottawa,
    decimal Gatineau,
    decimal Gap,
    decimal Effect,
    LineConfidenceDto Confidence,
    IReadOnlyList<LineSourceDto> Sources,
    TraceDto Trace);

public sealed record LineConfidenceDto(string Level, DateOnly OldestRecordedOn);

// A source of the registry (data/sources.json) that a line cites, and the citations of it that the line reads (task 4.6a), each once;
// GET /sources lists all its citations.
public sealed record LineSourceDto(string Id, string Publisher, string Title, string Url, string Authority, IReadOnlyList<LineCitationDto> Citations);

// A citation that a line reads (docs/architecture.md, D3): the exact text it quotes and its location in the source, the day it was
// recorded, its interpretation (1, read as is, to 3, a rule interpreted) and the status of its verification (captured, counter-checked,
// reviewed or disputed), the last day it holds for a current price (left out for a value of a tax year, which never ages), and the level
// it shows on the day of the response.
public sealed record LineCitationDto(
    string Quote,
    string Location,
    DateOnly RecordedOn,
    int Interpretation,
    string Verification,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateOnly? ValidUntil,
    string Confidence);

// The steps of the calculation on each side, under the line identifiers of the reference cases (data/reference-cases/README.md).
public sealed record TraceDto(IReadOnlyList<StepDto> Ottawa, IReadOnlyList<StepDto> Gatineau);

public sealed record StepDto(string LineId, string Label, string? Form, string? FormLine, decimal Amount);

// The cash flow of an adult who works on the other side of its residence (task 2.5), apart from the lines: the adult, 1 or 2, whose
// lines its trace prefixes in a couple, the side of its residence (ottawa or gatineau), the steps of its withholdings and of the settlement of its returns, under the line identifiers of the reference
// cases (withholding.*, settlement.*, instalments.*), its confidence and its sources, the due dates of its instalments (none when no
// instalment is required), the date its Quebec balance is due (null without one, or for the reverse case), and its notes.
public sealed record CashFlowDto(
    int Adult,
    string Side,
    IReadOnlyList<StepDto> Trace,
    LineConfidenceDto Confidence,
    IReadOnlyList<LineSourceDto> Sources,
    IReadOnlyList<DateOnly> InstalmentDueDates,
    DateOnly? BalanceDueDate,
    IReadOnlyList<AssumptionDto> Notes);

// An assumption about the household, such as the employer of each side without a workplace, or a note of the cash flow: its stable
// identifier, its sentence, and the identifiers of the lines it concerns (task 4.6a), left out for a note of the cash flow, which
// concerns none.
public sealed record AssumptionDto(
    string Id,
    string Text,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? Lines = null);

// The edition of the reference data: the tax years present and the SHA-256 fingerprint of the embedded files.
public sealed record EditionDto(IReadOnlyList<int> Years, string Fingerprint);

// Checks the filters before the handler runs: a year that the reference data cover, an income in dollars and cents between zero and
// the maximum of an adult, and a workplace, when given, among the codes of ComparisonNames, then the same for the second adult, when
// given, whose workplace needs its income, then each child, when given: its age between 0 and 17, its days of care between 1 and 5 for a
// child of 0 to 5 years only, and the daily rate of a place that is not subsidized, in dollars and cents, above zero and at most the
// maximum of a place, then the dwelling, when given: its number of bedrooms among the codes of HousingNames, and each neighbourhood and
// the heating only with it, each neighbourhood a neighbourhood of its city in the reference data of the year that publishes a rent for
// that number of bedrooms, then the cars, when given: at most two, each a whole number of kilometres from 1 to the maximum of a car, and
// the telework days of each adult who goes to work by public transit, 0 to 5, each with the workplace of its adult, adult 2 with its
// income, then the house, when given: its two prices together, each a whole number of dollars within the bounds of a house, never with
// a dwelling, and whether it is a first home only with them. The rules of the household itself stay in the domain. Its messages are in French, written for the person who fills the form
// of the site, which shows each one next to its field (task 4.6a); the field that a message is under names the parameter.
internal sealed class CompareHouseholdsValidator : AbstractValidator<CompareHouseholdsQuery>
{
    public CompareHouseholdsValidator(ComparisonReference comparisons, HousingReference housing)
    {
        var years = string.Join(", ", comparisons.Years);
        RuleFor(query => query.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage($"L'année du calcul manque : une année des données de référence, {years}.")
            .Must(year => comparisons.Years.Contains(year!.Value))
            .WithMessage($"L'année doit être une année des données de référence : {years}.");
        RuleFor(query => query.Income)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Le revenu d'emploi brut manque.")
            .InclusiveBetween(Money.Zero.Amount, Adult.MaximumEmploymentIncome.Amount)
            .WithMessage(IncomeRange)
            .Must(income => decimal.Round(income!.Value, 2) == income.Value)
            .WithMessage(IncomeCents);
        RuleFor(query => query.Workplace)
            .Must(workplace => ComparisonNames.WorkplaceOf(workplace) is not null)
            .When(query => query.Workplace is not null)
            .WithMessage(WorkplaceCodes);
        RuleFor(query => query.SecondIncome)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(Money.Zero.Amount, Adult.MaximumEmploymentIncome.Amount)
            .WithMessage(IncomeRange)
            .Must(income => decimal.Round(income!.Value, 2) == income.Value)
            .WithMessage(IncomeCents)
            .When(query => query.SecondIncome is not null);
        RuleFor(query => query.SecondWorkplace)
            .Cascade(CascadeMode.Stop)
            .Must((query, _) => query.SecondIncome is not null)
            .WithMessage("Le lieu de travail du deuxième adulte vient avec son revenu : donnez d'abord son revenu d'emploi brut.")
            .Must(workplace => ComparisonNames.WorkplaceOf(workplace) is not null)
            .WithMessage(WorkplaceCodes)
            .When(query => query.SecondWorkplace is not null);
        RuleFor(query => query.Child)
            .Must(children => children!.Length <= Household.MaximumChildren)
            .WithMessage($"Le foyer compte au plus {Household.MaximumChildren} enfants.")
            .When(query => query.Child is not null);
        RuleForEach(query => query.Child).Custom((token, context) =>
        {
            if (CompareHouseholdsHandler.ErrorOf(token) is { } error)
                context.AddFailure(error);
        });
        RuleFor(query => query.Bedrooms)
            .Must(bedrooms => HousingNames.BedroomsOf(bedrooms) is not null)
            .When(query => query.Bedrooms is not null)
            .WithMessage($"Le nombre de chambres du logement doit être l'un de ces codes : {string.Join(", ", HousingNames.AllBedrooms)}.");
        RuleFor(query => query.OttawaNeighbourhood)
            .Custom((code, context) => NeighbourhoodRule(housing, context, City.Ottawa, code))
            .When(query => query.OttawaNeighbourhood is not null);
        RuleFor(query => query.GatineauNeighbourhood)
            .Custom((code, context) => NeighbourhoodRule(housing, context, City.Gatineau, code))
            .When(query => query.GatineauNeighbourhood is not null);
        RuleFor(query => query.HeatingIncluded)
            .Must((query, _) => query.Bedrooms is not null)
            .When(query => query.HeatingIncluded is not null)
            .WithMessage("Le chauffage vient avec le logement : donnez d'abord son nombre de chambres.");
        RuleFor(query => query.Car)
            .Must(cars => cars!.Length <= Household.MaximumCars)
            .WithMessage($"Le foyer compte au plus {Household.MaximumCars} autos.")
            .When(query => query.Car is not null);
        RuleForEach(query => query.Car).Custom((token, context) =>
        {
            if (CompareHouseholdsHandler.CarErrorOf(token) is { } error)
                context.AddFailure(error);
        });
        RuleFor(query => query.TransitTeleworkDays)
            .Cascade(CascadeMode.Stop)
            .Must((query, _) => query.Workplace is not null)
            .WithMessage("Le transport en commun mène au bureau de l'employeur : donnez d'abord le lieu de travail.")
            .InclusiveBetween(0, TransitCommute.WorkingDaysPerWeek)
            .WithMessage(TeleworkRange)
            .When(query => query.TransitTeleworkDays is not null);
        RuleFor(query => query.SecondTransitTeleworkDays)
            .Cascade(CascadeMode.Stop)
            .Must((query, _) => query.SecondIncome is not null && query.SecondWorkplace is not null)
            .WithMessage("Le transport en commun du deuxième adulte mène au bureau de son employeur : donnez d'abord son revenu et son lieu de travail.")
            .InclusiveBetween(0, TransitCommute.WorkingDaysPerWeek)
            .WithMessage(TeleworkRange)
            .When(query => query.SecondTransitTeleworkDays is not null);
        HomePriceRule(query => query.OttawaHomePrice, query => query.GatineauHomePrice, "à Ottawa", "de Gatineau");
        HomePriceRule(query => query.GatineauHomePrice, query => query.OttawaHomePrice, "à Gatineau", "d'Ottawa");
        RuleFor(query => query.FirstHome)
            .Must((query, _) => query.OttawaHomePrice is not null && query.GatineauHomePrice is not null)
            .When(query => query.FirstHome is not null)
            .WithMessage("Le premier achat vient avec la maison : donnez d'abord son prix de chaque côté.");
    }

    private static readonly string HomePriceRange =
        $"Le prix de la maison va de {CompareHouseholdsHandler.Figure(Home.MinimumPrice.Amount)} $ à {CompareHouseholdsHandler.Figure(Home.MaximumPrice.Amount)} $, en dollars entiers.";

    private const string HomeWithoutRent =
        "Un propriétaire ne paie pas de loyer : donnez le prix de la maison, ou le logement loué (son nombre de chambres, ses quartiers et le chauffage), pas les deux.";

    // The price of the house on one side: given with the price of the other side, within the bounds of a house, never with a dwelling.
    private void HomePriceRule(
        System.Linq.Expressions.Expression<Func<CompareHouseholdsQuery, int?>> price, Func<CompareHouseholdsQuery, int?> other, string side, string otherSide)
    {
        var read = price.Compile();
        RuleFor(price)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage($"Le prix de la maison {side} vient avec celui {otherSide} : donnez le prix de chaque côté.")
            .InclusiveBetween((int)Home.MinimumPrice.Amount, (int)Home.MaximumPrice.Amount)
            .WithMessage(HomePriceRange)
            .Must((query, _) => query.Bedrooms is null && query.OttawaNeighbourhood is null && query.GatineauNeighbourhood is null && query.HeatingIncluded is null)
            .WithMessage(HomeWithoutRent)
            .When(query => read(query) is not null || other(query) is not null);
    }

    private static readonly string IncomeRange =
        $"Le revenu d'emploi brut doit être un montant de 0 à {CompareHouseholdsHandler.Figure(Adult.MaximumEmploymentIncome.Amount)} $ par an.";

    private const string IncomeCents = "Le revenu d'emploi brut s'écrit en dollars et en cents, deux décimales au plus.";

    private static readonly string WorkplaceCodes =
        $"Le lieu de travail doit être la ville de l'employeur, l'un de ces codes : {string.Join(", ", ComparisonNames.Workplaces)}.";

    private static readonly string TeleworkRange =
        $"Les jours de télétravail vont de 0 à {TransitCommute.WorkingDaysPerWeek} par semaine.";

    // A neighbourhood of that city given with the number of bedrooms, that the reference data of the year know and that publishes a rent
    // for it. Without a year or a number of bedrooms that the other rules accept, only the need of the number of bedrooms is checked.
    private static void NeighbourhoodRule(HousingReference housing, ValidationContext<CompareHouseholdsQuery> context, City city, string? code)
    {
        var query = context.InstanceToValidate;
        if (query.Bedrooms is null)
        {
            context.AddFailure("Le quartier vient avec le logement : donnez d'abord son nombre de chambres.");
            return;
        }

        if (query.Year is not { } year || !housing.Years.Contains(year) || HousingNames.BedroomsOf(query.Bedrooms) is not { } bedrooms)
            return;

        var rents = housing.Parameters(year).RentsOf(city);
        if (code is null || rents.Find(code) is not { } neighbourhood)
        {
            context.AddFailure(
                $"Ce quartier n'est pas un quartier {CityName(city)} en {year} (GET /housing/neighbourhoods), l'un de ces codes : {string.Join(", ", rents.Neighbourhoods.Select(rent => rent.Neighbourhood.Code))}.");
            return;
        }

        if (neighbourhood.Rents.For(bedrooms) is null)
            context.AddFailure(
                $"La SCHL ne publie aucun loyer {BedroomsName(bedrooms)} pour {HousingNames.DisplayNameOf(city, code) ?? code}, seulement {Listed([.. neighbourhood.Rents.Published.Select(BedroomsName)])} : choisissez un autre quartier, ou la moyenne de la ville.");
    }

    // Words joined by commas, the last by « et »: d'une chambre, de deux chambres et de trois chambres ou plus.
    private static string Listed(string[] words) =>
        words.Length < 2 ? string.Join("", words) : $"{string.Join(", ", words[..^1])} et {words[^1]}";

    private static string CityName(City city) => city == City.Ottawa ? "d'Ottawa" : "de Gatineau";

    private static string BedroomsName(Bedrooms bedrooms) =>
        bedrooms switch
        {
            Bedrooms.Studio => "de studio",
            Bedrooms.OneBedroom => "d'une chambre",
            Bedrooms.TwoBedrooms => "de deux chambres",
            _ => "de trois chambres ou plus",
        };
}

// Computes the comparison on the household budget of the year, loaded at startup: no database, no tracking, no write. The confidence
// of each line is that of the day in Ottawa, from the TimeProvider of the application (ConfidenceDay, HS010).
internal sealed class CompareHouseholdsHandler(ComparisonReference comparisons, TimeProvider clock)
    : IRequestHandler<CompareHouseholdsQuery, ComparisonDto>
{
    public Task<ComparisonDto> Handle(CompareHouseholdsQuery query, CancellationToken cancellationToken)
    {
        var household = HouseholdOf(query);
        var today = ConfidenceDay.Of(clock);
        var result = comparisons.Budget(household.Year).Compare(household, today);

        return Task.FromResult(new ComparisonDto(
            household.Year,
            result.GrossIncome.Amount,
            [.. household.Adults.Select((adult, index) => new AdultDto(
                index + 1,
                adult.EmploymentIncome.Amount,
                adult.Workplace is { } workplace ? ComparisonNames.NameOf(workplace) : null,
                adult.Transit is { } transit ? new TransitDto(transit.TeleworkDaysPerWeek) : null))],
            [.. household.Children.Select((child, index) => new ChildDto(
                index + 1,
                child.Age,
                child.Childcare is { } childcare ? new ChildcareDto(childcare.DaysPerWeek, childcare.Subsidized, childcare.DailyRate?.Amount) : null))],
            household.Dwelling is { } home
                ? new DwellingDto(HousingNames.NameOf(home.Bedrooms), home.OttawaNeighbourhood, home.GatineauNeighbourhood, home.HeatingIncluded)
                : null,
            household.Home is { } house ? new HomeDto(house.OttawaPrice.Amount, house.GatineauPrice.Amount, house.FirstHome) : null,
            household.Cars.Count == 0 ? null : [.. household.Cars.Select((car, index) => new CarDto(index + 1, car.AnnualKilometres))],
            [.. result.Lines.Select(line => ToDto(line, today))],
            new SidesDto(result.OttawaRemaining.Amount, result.GatineauRemaining.Amount, result.RemainingGap.Amount),
            new SidesDto(result.OttawaMonthlyRemaining.Amount, result.GatineauMonthlyRemaining.Amount, result.MonthlyRemainingGap.Amount),
            [.. result.Assumptions.Select(ToDto)],
            [.. result.CashFlows.Select(cashFlow => ToDto(cashFlow, today))],
            result.Purchase is { } purchase ? ToDto(purchase, today) : null,
            new EditionDto(result.Edition.Years, result.Edition.Fingerprint),
            today));
    }

    private static LineItemDto ToDto(LineItem line, DateOnly today) =>
        new(
            line.Id,
            line.Label,
            ComparisonNames.NameOf(line.Direction),
            line.Ottawa.Amount,
            line.Gatineau.Amount,
            line.Gap.Amount,
            line.Effect.Amount,
            new LineConfidenceDto(ReferenceNames.NameOf(line.Confidence.Level), line.Confidence.OldestRecordedOn),
            [.. line.Sources.Select(source => ToDto(source, line.Confidence, today))],
            new TraceDto(ToDto(line.OttawaTrace), ToDto(line.GatineauTrace)));

    private static CashFlowDto ToDto(CashFlow cashFlow, DateOnly today) =>
        new(
            cashFlow.Adult,
            cashFlow.Residence == Province.Quebec ? ComparisonNames.Gatineau : ComparisonNames.Ottawa,
            ToDto(cashFlow.Trace),
            new LineConfidenceDto(ReferenceNames.NameOf(cashFlow.Confidence.Level), cashFlow.Confidence.OldestRecordedOn),
            [.. cashFlow.Sources.Select(source => ToDto(source, cashFlow.Confidence, today))],
            cashFlow.InstalmentDueDates,
            cashFlow.BalanceDueDate,
            [.. cashFlow.Notes.Select(ToDto)]);

    private static AssumptionDto ToDto(Assumption assumption) =>
        new(assumption.Id, assumption.Text, assumption.Lines.Count == 0 ? null : assumption.Lines);

    // The household of a query that the validator accepted: the one that ComparisonNames.QueryOf writes as this query (task 4.2).
    internal static Household HouseholdOf(CompareHouseholdsQuery query)
    {
        Adult[] adults =
        [
            new(new Money(query.Income!.Value), ComparisonNames.WorkplaceOf(query.Workplace), TransitOf(query.TransitTeleworkDays)),
            .. query.SecondIncome is { } secondIncome
                ? [new Adult(new Money(secondIncome), ComparisonNames.WorkplaceOf(query.SecondWorkplace), TransitOf(query.SecondTransitTeleworkDays))]
                : Array.Empty<Adult>(),
        ];
        var dwelling = query.Bedrooms is { } bedrooms
            ? new Dwelling(HousingNames.BedroomsOf(bedrooms)!.Value, query.OttawaNeighbourhood, query.GatineauNeighbourhood, query.HeatingIncluded ?? false)
            : null;
        var home = query.OttawaHomePrice is { } ottawaPrice && query.GatineauHomePrice is { } gatineauPrice
            ? new Home(new Money(ottawaPrice), new Money(gatineauPrice), query.FirstHome ?? false)
            : null;
        return new Household(query.Year!.Value, adults, (query.Child ?? []).Select(ChildOf), null, dwelling, (query.Car ?? []).Select(CarOf), home);
    }

    // What is wrong with a child of the query string, for the validator, or null when the handler can build it: up to three fields
    // separated by commas, the age, the days of care per week and the daily rate.
    internal static string? ErrorOf(string? token)
    {
        var fields = (token ?? "").Split(',');
        if (fields.Length > 3 || !int.TryParse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture, out var age))
            return "Un enfant s'écrit par son âge, puis, s'il est en garde, ses jours par semaine, puis, pour une place non subventionnée, son tarif journalier, séparés par des virgules, comme 3,5,54.";
        if (age > Domain.Comparison.Child.OldestAge)
            return $"L'âge d'un enfant au 31 décembre va de 0 à {Domain.Comparison.Child.OldestAge} ans.";
        if (fields.Length == 1)
            return null;
        if (age > ChildcareNeed.OldestChild)
            return $"Seul un enfant de 0 à {ChildcareNeed.OldestChild} ans a des jours de garde : à {age} ans, il va à l'école.";
        if (!int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out var days) || days is < 1 or > ChildcareNeed.MostDaysPerWeek)
            return $"Les jours de garde d'un enfant vont de 1 à {ChildcareNeed.MostDaysPerWeek} par semaine, en nombre entier.";
        if (fields.Length == 2)
            return null;
        if (!decimal.TryParse(fields[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var rate)
            || rate <= 0m || rate > ChildcareNeed.MaximumDailyRate.Amount || decimal.Round(rate, 2) != rate)
            return $"Le tarif journalier d'une place s'écrit en dollars et en cents, plus de 0 $ et au plus {Figure(ChildcareNeed.MaximumDailyRate.Amount)} $.";
        return null;
    }

    // What is wrong with a car of the query string, for the validator, or null when the handler can build it: its annual mileage, a whole
    // number of kilometres from 1 to the maximum of a car.
    internal static string? CarErrorOf(string? token) =>
        int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out var kilometres) && kilometres is >= 1 and <= Domain.Transportation.Car.MaximumAnnualKilometres
            ? null
            : $"Le kilométrage annuel d'une auto est un nombre entier de kilomètres, de 1 à {Figure(Domain.Transportation.Car.MaximumAnnualKilometres)} km.";

    // A whole number as the messages of the validator write it, in the French format of the site: 1 000 000, with non-breaking spaces.
    internal static string Figure(decimal number) =>
        number.ToString("#,0", new NumberFormatInfo { NumberGroupSeparator = "\u00a0", NumberGroupSizes = [3] });

    // The car of a token that the validator accepted.
    private static Car CarOf(string token) => new(int.Parse(token, NumberStyles.None, CultureInfo.InvariantCulture));

    // The public transit of an adult with those telework days, none without them.
    private static TransitCommute? TransitOf(int? teleworkDays) => teleworkDays is { } days ? new TransitCommute(days) : null;

    // The child of a token that the validator accepted.
    private static Child ChildOf(string token)
    {
        var fields = token.Split(',');
        var age = int.Parse(fields[0], NumberStyles.None, CultureInfo.InvariantCulture);
        return new Child(age, fields.Length switch
        {
            1 => null,
            2 => new ChildcareNeed(int.Parse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture), subsidized: true, null),
            _ => new ChildcareNeed(
                int.Parse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture),
                subsidized: false,
                new Money(decimal.Parse(fields[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture))),
        });
    }

    private static LineSourceDto ToDto(Source source, LineConfidence confidence, DateOnly today) =>
        new(
            source.Id,
            source.Publisher,
            source.Title,
            source.Url.OriginalString,
            ReferenceNames.NameOf(source.Authority),
            [.. confidence.CitationsOf(source).Select(citation => new LineCitationDto(
                citation.Quote,
                citation.Location,
                citation.RecordedOn,
                (int)citation.Interpretation.Level,
                ReferenceNames.NameOf(citation.Verification.Status),
                citation.ValidUntil,
                ReferenceNames.NameOf(citation.ConfidenceOn(today))))]);

    private static StepDto[] ToDto(ComputationTrace trace) =>
        [.. trace.Steps.Select(step => new StepDto(step.LineId, step.Label, step.Form, step.FormLine, step.Amount.Amount))];
}

internal static class CompareHouseholdsEndpoint
{
    // [AsParameters] binds each parameter of the query from the query string, such as ?year=2026&income=85000&workplace=ottawa, and
    // for a couple &secondIncome=55000&secondWorkplace=gatineau, for each child &child=3,5,54, and for a dwelling
    // &bedrooms=one-bedroom&ottawaNeighbourhood=orleans-est&gatineauNeighbourhood=le-plateau&heatingIncluded=true, for each car
    // &car=15000, and for the public transit of each adult &transitTeleworkDays=2&secondTransitTeleworkDays=0.
    public static void Map(RouteGroupBuilder group) =>
        group.MapGet("/", async ([AsParameters] CompareHouseholdsQuery query, IMediator mediator, CancellationToken cancellationToken) =>
            TypedResults.Ok(await mediator.Send(query, cancellationToken)))
            .ProducesValidationProblem();
}
