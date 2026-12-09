using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The shape of the reference cases of data/reference-cases/<year>/<case>.json and of their worksheets
// docs/reference-cases/<year>/<case>.md (docs/architecture.md, D5; format in data/reference-cases/README.md), checked without any
// calculation: the code that computes them is tested against their amounts, so their shape is all a test may check here. Every error
// names the file of the case and the field at fault, and all the errors of all the cases are gathered at once.
internal static partial class ReferenceCases
{
    public const string Readme = "data/reference-cases/README.md";

    public static readonly IReadOnlySet<string> Sides = new HashSet<string>(StringComparer.Ordinal) { "ottawa", "gatineau" };

    private static readonly IReadOnlySet<string> Ages = new HashSet<string>(StringComparer.Ordinal) { "under-65" };

    private static readonly IReadOnlySet<string> Workplaces = new HashSet<string>(StringComparer.Ordinal) { "ottawa", "gatineau" };

    private const string Tenant = "tenant";

    private const string Owner = "owner";

    private static readonly IReadOnlySet<string> Housings = new HashSet<string>(StringComparer.Ordinal) { Tenant, Owner };

    private const string Total = "total.taxes-and-contributions";

    private const string TotalPrefix = "total.";

    // The benefits of the household, paid on the income of both spouses: a couple has them once, without the prefix of an adult.
    private const string BenefitsPrefix = "benefits.";

    // The childcare of the household, its fees and the credits that reduce them: a couple has them once, without the prefix of an adult.
    private const string ChildcarePrefix = "childcare.";

    private const string ChildcareTotal = "childcare.total";

    // The weekdays of a place five days a week, the most a week has.
    private const int MostDaysPerWeek = 5;

    // A child in childcare is under 6 at December 31: a place in a childcare service before school.
    private const int OldestInChildcare = 5;

    // The lines of the Ontario energy and property tax credit, computed on the rent of the household, or on the property tax of an owner
    // (task 5.19).
    private const string RentPrefix = "benefits.ontario-energy-property.";

    // The lines of the dwelling of the household (task 3.4), its rent and its electricity and heating: a couple has them once, without
    // the prefix of an adult, and only a case with a dwelling has them.
    private static readonly string[] DwellingPrefixes = ["housing.", "electricity.", "natural-gas."];

    private const string NaturalGasPrefix = "natural-gas.";

    private static readonly string[] DwellingTotals = ["housing.rent", "housing.energy"];

    // The sales taxes of the household on its basket (task 3.8): every case has them, a couple once, without the prefix of an adult;
    // the HST in Ottawa, the GST and the QST in Gatineau, the taxes of the province of residence, where the household buys.
    private const string SalesTaxPrefix = "sales-tax.";

    private const string SalesTaxTotal = "sales-tax.total";

    private static readonly IReadOnlyDictionary<string, string[]> SalesTaxesOfSide = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["ottawa"] = ["sales-tax.hst"],
        ["gatineau"] = ["sales-tax.gst", "sales-tax.qst"],
    };

    // The numbers of bedrooms of a dwelling, as a case writes them, and the key of each in data/<year>/<side>/rent.json.
    private static readonly IReadOnlyDictionary<string, string> Bedrooms = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["studio"] = "studio",
        ["one-bedroom"] = "oneBedroom",
        ["two-bedrooms"] = "twoBedrooms",
        ["three-bedrooms-or-more"] = "threeBedroomsOrMore",
    };

    // The heating a household pays when its rent does not include it: the one that prevails on each side, fixed in v1 (decision of the
    // maintainer of 2026-11-26, task 3.3).
    private static readonly IReadOnlyDictionary<string, string> HeatingOfSide = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["ottawa"] = "natural-gas",
        ["gatineau"] = "electricity",
    };

    private const int MonthsPerYear = 12;

    // The home of an owner (task 5.19): its price on the side of the case, in whole dollars within the bounds that GET /comparisons will
    // accept (task 5.20); its lines of the property tax and the municipal services (property.*) and of the purchase (purchase.*), those of
    // the household, without the prefix of an adult in a couple; the energy of a house (electricity.*, natural-gas.* in Ottawa, and
    // housing.energy) without a rent.
    private const decimal LowestHomePrice = 50_000m;

    private const decimal HighestHomePrice = 10_000_000m;

    private const string PropertyPrefix = "property.";

    private const string PropertyTotal = "property.total";

    private const string PurchasePrefix = "purchase.";

    private static readonly string[] PurchaseLines = ["purchase.transfer-tax", "purchase.total"];

    private static readonly string[] FirstHomeLines = ["purchase.first-home-refund", "purchase.federal-home-buyers-credit"];

    private const string QuebecFirstHomeLine = "purchase.quebec-home-buyers-credit";

    private static readonly IReadOnlyDictionary<string, string[]> PropertyLinesOfSide = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["ottawa"] = ["property.water.fixed-charges", "property.water.consumption-charges"],
        ["gatineau"] = ["property.transit-tax", "property.debt-tax"],
    };

    private const string HousingRent = "housing.rent";

    private const string HousingEnergy = "housing.energy";

    // The cars of the household (task 3.13): a case of the transport has 0, 1 or 2, and their lines car.* are those of the household,
    // without the prefix of an adult in a couple; the registration tax and the reduction of the registration exist only in Gatineau.
    private const int MostCars = 2;

    private const string CarPrefix = "car.";

    private const string CarTotal = "car.total";

    private static readonly string[] GatineauOnlyCarLines = ["car.registration-tax", "car.registration-reduction"];

    // The transit of an adult who goes to work by it (task 3.13): its lines transit.* are those of the adult, prefixed in a couple,
    // whose transit.total without prefix is the sum of that of its adults.
    private const string TransitPrefix = "transit.";

    private const string TransitTotal = "transit.total";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    // The line identifiers of the table of the section "Identifiants de ligne" of data/reference-cases/README.md.
    public static IReadOnlyList<string> LineIdsOf(string readme)
    {
        var section = LineIdsSection().Match(readme);
        if (!section.Success)
            throw new InvalidOperationException($"{Readme} has no section \"## Identifiants de ligne\".");

        return [.. LineIdRow().Matches(section.Groups["table"].Value).Select(row => row.Groups["id"].Value)];
    }

    // The cases of data/reference-cases/ under the root of a clone, by their path in it.
    public static IReadOnlyList<string> CaseFiles(string root)
    {
        var folder = Path.Combine(root, "data", "reference-cases");
        return Directory.Exists(folder)
            ? [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
                .Where(path => path != Readme)
                .Order(StringComparer.Ordinal)]
            : [];
    }

    // Every error of every case under the root of a clone: its cases, its worksheets, against a catalog for the sources and the values
    // of data/, the captures of a folder and the line identifiers of the README.
    public static IReadOnlyList<string> ErrorsOf(string root, ReferenceCatalog catalog, string capturesFolder, IReadOnlyCollection<string> lineIds)
    {
        var errors = new List<string>();
        var known = new HashSet<string>(lineIds, StringComparer.Ordinal);
        foreach (var file in CaseFiles(root))
        {
            var path = CasePath().Match(file);
            if (!path.Success)
            {
                errors.Add($"{file}: a reference case is data/reference-cases/<year>/<case>.json, <case> in lowercase words and digits separated by a hyphen.");
                continue;
            }

            CaseFile? @case;
            try
            {
                @case = JsonSerializer.Deserialize<CaseFile>(File.ReadAllBytes(Path.Combine(root, file)), Options);
            }
            catch (JsonException exception)
            {
                errors.Add($"{file}: {exception.Message}");
                continue;
            }

            if (@case is null)
            {
                errors.Add($"{file}: the case is null.");
                continue;
            }

            var check = new Check(file, root, catalog, capturesFolder, known);
            check.Case(@case, int.Parse(path.Groups["year"].Value, CultureInfo.InvariantCulture), path.Groups["id"].Value);
            errors.AddRange(check.Errors);
        }

        return errors;
    }

    // An amount as the worksheets write it, in the Canadian format: 1 311,75 $.
    public static string Canadian(decimal amount)
    {
        var text = Math.Abs(amount).ToString("0.00", CultureInfo.InvariantCulture);
        var units = text[..^3];
        var grouped = new StringBuilder();
        for (var index = 0; index < units.Length; index++)
        {
            if (index > 0 && (units.Length - index) % 3 == 0)
                grouped.Append(' ');
            grouped.Append(units[index]);
        }

        return $"{(amount < 0 ? "-" : "")}{grouped},{text[^2..]} $";
    }

    private sealed class Check(string file, string root, ReferenceCatalog catalog, string capturesFolder, HashSet<string> lineIds)
    {
        public List<string> Errors { get; } = [];

        private void Error(string field, string message) => Errors.Add($"{file}: {field}: {message}");

        public void Case(CaseFile @case, int year, string id)
        {
            if (@case.Id != id)
                Error("id", $"'{@case.Id}' is not the name of the file, '{id}'.");
            if (@case.Year != year)
                Error("year", $"{@case.Year} is not the year of the folder, {year}.");
            if (!Sides.Contains(@case.Side))
                Error("side", $"'{@case.Side}' is none of {string.Join(", ", Sides)}.");

            Household(@case.Household);
            if (@case.Household.Dwelling is { } dwelling)
                Dwelling(dwelling, @case.Household.AnnualRent, @case.Side, year);
            var forms = Forms(@case.Forms);
            var worksheet = $"docs/reference-cases/{year}/{id}.md";
            if (@case.Worksheet != worksheet)
                Error("worksheet", $"'{@case.Worksheet}' is not '{worksheet}'.");

            Lines(@case.Lines, forms, year, @case.Household, @case.Side);
            Worksheet(worksheet, @case.Lines);
            Oracles(@case.Oracles, @case.Lines, $"data/reference-cases/{year}/{id}.json", @case.Household.Adults.Count);
            var status = Verification(@case.Verification);
            if (status is VerificationStatus.CounterChecked or VerificationStatus.Reviewed)
            {
                for (var index = 0; index < @case.Oracles.Count; index++)
                {
                    if (@case.Oracles[index].CounterCheck is null)
                        Error($"oracles[{index}].counterCheck", "missing: the second reading redoes every reading of an oracle of a case before counter-checking it (docs/sources/contre-verification.md).");
                }
            }
        }

        private void Household(HouseholdEntry household)
        {
            if (string.IsNullOrWhiteSpace(household.Description))
                Error("household.description", "empty.");
            if (household.Adults.Count is < 1 or > 2)
                Error("household.adults", $"{household.Adults.Count} adults: a household has one or two.");
            for (var index = 0; index < household.Adults.Count; index++)
            {
                var adult = household.Adults[index];
                if (!Ages.Contains(adult.Age))
                    Error($"household.adults[{index}].age", $"'{adult.Age}' is none of {string.Join(", ", Ages)}.");
                if (adult.EmploymentIncome < 0 || !IsInCents(adult.EmploymentIncome))
                    Error($"household.adults[{index}].employmentIncome", $"{adult.EmploymentIncome} is not an amount in dollars and cents, zero or more.");
                if (adult.Workplace is null)
                {
                    if (adult.EmploymentIncome != 0m)
                        Error($"household.adults[{index}].workplace", "missing: an adult with employment income has the workplace of its employer.");
                }
                else if (adult.EmploymentIncome == 0m)
                    Error($"household.adults[{index}].workplace", $"'{adult.Workplace}' for an adult without employment income: it has no workplace, the field is absent.");
                else if (!Workplaces.Contains(adult.Workplace))
                    Error($"household.adults[{index}].workplace", $"'{adult.Workplace}' is none of {string.Join(", ", Workplaces)}.");
                if (adult.Transit is { } transit)
                    Transit($"household.adults[{index}].transit", transit, adult.Workplace, household.Cars);
            }

            if (household.Cars is { } cars)
            {
                if (cars.Count > MostCars)
                    Error("household.cars", $"{cars.Count} cars: a household has 0, 1 or {MostCars}.");
                for (var index = 0; index < cars.Count; index++)
                {
                    var kilometres = cars[index].AnnualKilometres;
                    if (kilometres <= 0 || kilometres != decimal.Truncate(kilometres))
                        Error($"household.cars[{index}].annualKilometres", $"{kilometres} is not a whole number of kilometres, more than zero.");
                }
            }

            if (household.Adults.Count == 2 && household.LivesAlone)
                Error("household.livesAlone", "true for a household of two adults, who live together.");

            for (var index = 0; index < household.Children.Count; index++)
            {
                var child = household.Children[index];
                if (child.Age is < 0 or > 17)
                    Error($"household.children[{index}].age", $"{child.Age} is not an age from 0 to 17.");
                if (child.Childcare is { } childcare)
                    Childcare($"household.children[{index}]", child.Age, childcare);
            }

            if (!Housings.Contains(household.Housing))
                Error("household.housing", $"'{household.Housing}' is none of {string.Join(", ", Housings)}.");
            else if (household.Housing == Owner)
            {
                if (household.Home is null)
                    Error("household.home", "missing: an owner gives the price of its home.");
                if (household.AnnualRent is not null)
                    Error("household.annualRent", "given for an owner, who pays no rent: the field is absent.");
                if (household.Dwelling is not null)
                    Error("household.dwelling", "given for an owner: a dwelling is rented, an owner has its home, household.home.");
            }
            else if (household.Home is not null)
                Error("household.home", "given for a tenant: only an owner has a home, household.housing owner.");
            if (household.Home is { } home && (home.Price < LowestHomePrice || home.Price > HighestHomePrice || home.Price != decimal.Truncate(home.Price)))
                Error("household.home.price", $"{home.Price} is not a whole number of dollars from {LowestHomePrice:0} to {HighestHomePrice:0}.");
            if (household.AnnualRent is { } rent && (rent < 0 || !IsInCents(rent)))
                Error("household.annualRent", $"{rent} is not an amount in dollars and cents, zero or more.");
        }

        // A dwelling is in a neighbourhood of its side, or at the average of its city, that publishes a rent for its number of bedrooms
        // in data/<year>/<side>/rent.json; the annual rent of the household is 12 times that rent; the heating the household pays is the
        // one of its side, given when the rent does not include it, and only then.
        private void Dwelling(DwellingEntry dwelling, decimal? annualRent, string side, int year)
        {
            if (dwelling.Neighbourhood is { } code && !NeighbourhoodCode().IsMatch(code))
                Error("household.dwelling.neighbourhood", $"'{code}' is not a code of a neighbourhood, lowercase words joined by single hyphens, such as orleans-est.");
            if (!Bedrooms.TryGetValue(dwelling.Bedrooms, out var bedrooms))
                Error("household.dwelling.bedrooms", $"'{dwelling.Bedrooms}' is none of {string.Join(", ", Bedrooms.Keys)}.");
            if (dwelling.HeatingIncluded && dwelling.Heating is not null)
                Error("household.dwelling.heating", $"'{dwelling.Heating}' for a rent that includes the heating: the household pays none, the field is absent.");
            else if (!dwelling.HeatingIncluded && dwelling.Heating is null)
                Error("household.dwelling.heating", "missing: a household whose rent does not include the heating pays it, and the case names it.");
            else if (dwelling.Heating is { } heating && HeatingOfSide.TryGetValue(side, out var ofSide) && heating != ofSide)
                Error("household.dwelling.heating", $"'{heating}' is not the heating of the side {side}, '{ofSide}' (decision of the maintainer of 2026-11-26, task 3.3).");
            if (annualRent is null)
                Error("household.annualRent", "missing: a household with a dwelling pays its rent.");
            if (bedrooms is null || !Sides.Contains(side) || (dwelling.Neighbourhood is { } neighbourhood && !NeighbourhoodCode().IsMatch(neighbourhood)))
                return;

            var file = $"data/{year}/{side}/rent.json";
            var path = dwelling.Neighbourhood is { } key ? $"$.neighbourhoods.{CamelCase(key)}.{bedrooms}" : $"$.cityAverage.{bedrooms}";
            var rent = catalog.Documents.SingleOrDefault(document => document.File == file)?.FindValue(path);
            if (rent is null)
            {
                Error("household.dwelling", $"no rent at {path} of {file}: {(dwelling.Neighbourhood is null ? "the city" : $"the neighbourhood '{dwelling.Neighbourhood}'")} publishes none for {dwelling.Bedrooms}.");
                return;
            }

            if (annualRent is { } annual && annual != rent.Value * MonthsPerYear)
                Error("household.annualRent", $"{annual} is not 12 times the monthly rent of the dwelling, {path} of {file}, {rent.Value * MonthsPerYear}.");
        }

        // The key of a neighbourhood in data/: its code in camelCase, orleansEst for orleans-est.
        private static string CamelCase(string code) =>
            string.Concat(code.Split('-').Select((word, index) => index == 0 ? word : char.ToUpperInvariant(word[0]) + word[1..]));

        // An adult who takes transit to work has a workplace, the bank of its office, and works from home 0 to 5 days of the week of
        // five days; only a case of the transport (task 3.13), with household.cars, gives it.
        private void Transit(string field, TransitEntry transit, string? workplace, IReadOnlyList<CarEntry>? cars)
        {
            if (workplace is null)
                Error(field, "for an adult without a workplace: only an adult who goes to work takes transit to it.");
            else if (cars is null)
                Error(field, "in a case without household.cars: only a case of the transport (task 3.13) gives the transport of its adults.");
            if (transit.TeleworkDaysPerWeek is < 0 or > MostDaysPerWeek || transit.TeleworkDaysPerWeek != decimal.Truncate(transit.TeleworkDaysPerWeek))
                Error($"{field}.teleworkDaysPerWeek", $"{transit.TeleworkDaysPerWeek} is not a number of days from 0 to {MostDaysPerWeek}.");
        }

        // A place in childcare is taken one to five days a week by a child under 6; a place that is not subsidized has its daily rate,
        // and a subsidized place none, its fees being those of its program.
        private void Childcare(string field, int age, ChildcareEntry childcare)
        {
            if (age > OldestInChildcare)
                Error($"{field}.childcare", $"for a child of {age}: a child in childcare is from 0 to {OldestInChildcare}.");
            if (childcare.DaysPerWeek is < 1 or > MostDaysPerWeek)
                Error($"{field}.childcare.daysPerWeek", $"{childcare.DaysPerWeek} is not a number of days from 1 to {MostDaysPerWeek}.");
            if (childcare.Subsidized && childcare.DailyRate is not null)
                Error($"{field}.childcare.dailyRate", "given for a subsidized place, whose fees are those of its program: the field is absent.");
            else if (!childcare.Subsidized && childcare.DailyRate is not ({ } rate and > 0m))
                Error($"{field}.childcare.dailyRate", "missing or not more than zero: a place that is not subsidized has its daily rate.");
            else if (childcare.DailyRate is { } dailyRate && !IsInCents(dailyRate))
                Error($"{field}.childcare.dailyRate", $"{dailyRate} is not an amount in dollars and cents.");
        }

        private HashSet<string> Forms(IReadOnlyList<FormEntry> forms)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < forms.Count; index++)
            {
                var form = forms[index];
                if (!ids.Add(form.Id))
                    Error($"forms[{index}].id", $"'{form.Id}' is declared twice.");
                if (!catalog.Sources.Any(source => source.Id == form.Source))
                    Error($"forms[{index}].source", $"'{form.Source}' is not in data/sources.json.");
                Capture($"forms[{index}].capture", form.Capture);
            }

            return ids;
        }

        // A case of one adult has the identifiers of the table; a case of two adults has those of each adult, prefixed by adult-1. or
        // adult-2., the totals of the couple, total.* without prefix, each the sum of the same total of the two adults, the benefits,
        // the childcare, the dwelling, the sales taxes and the cars of the household, benefits.*, childcare.*, its dwelling, sales-tax.*
        // and car.* without prefix, once, and the transit of the household, transit.total, the sum of that of its adults.
        private void Lines(IReadOnlyList<LineEntry> lines, HashSet<string> forms, int year, HouseholdEntry household, string side)
        {
            var adults = household.Adults.Count;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < lines.Count; index++)
            {
                var line = lines[index];
                var field = $"lines[{index}]";
                var prefix = AdultPrefix().Match(line.Id);
                var tableId = prefix.Success ? line.Id[prefix.Length..] : line.Id;
                if (!lineIds.Contains(tableId))
                    Error($"{field}.id", $"'{tableId}' is not a line identifier of {Readme}: add it to its table first.");
                else if (adults == 2 && !prefix.Success && !tableId.StartsWith(TotalPrefix, StringComparison.Ordinal) && !IsOfHousehold(tableId) && tableId != TransitTotal)
                    Error($"{field}.id", $"'{line.Id}' has no adult: a line of a couple other than its totals ({TotalPrefix}*), its benefits ({BenefitsPrefix}*), its childcare ({ChildcarePrefix}*), its dwelling ({string.Join(", ", DwellingPrefixes.Select(dwellingPrefix => $"{dwellingPrefix}*"))}), its sales taxes ({SalesTaxPrefix}*), its cars ({CarPrefix}*), its home ({PropertyPrefix}*, {PurchasePrefix}*) and the transit of its adults ({TransitTotal}) starts with adult-1. or adult-2.");
                else if (prefix.Success && IsOfHousehold(tableId))
                    Error($"{field}.id", $"'{line.Id}' names an adult: the benefits ({BenefitsPrefix}*), the childcare ({ChildcarePrefix}*), the dwelling ({string.Join(", ", DwellingPrefixes.Select(dwellingPrefix => $"{dwellingPrefix}*"))}), the sales taxes ({SalesTaxPrefix}*), the cars ({CarPrefix}*) and the home ({PropertyPrefix}*, {PurchasePrefix}*) are those of the household, without prefix.");
                else if (adults == 2 && prefix.Success && int.Parse(prefix.Groups["adult"].Value, CultureInfo.InvariantCulture) is not (1 or 2))
                    Error($"{field}.id", $"'{line.Id}' names an adult the household does not have: a couple has adult-1. and adult-2.");
                else if (adults != 2 && prefix.Success)
                    Error($"{field}.id", $"'{line.Id}' names an adult: only a case of two adults prefixes its lines.");
                if (!ids.Add(line.Id))
                    Error($"{field}.id", $"'{line.Id}' is there twice.");
                if (!IsInCents(line.Amount))
                    Error($"{field}.amount", $"{line.Amount} has more than two decimals: an expected amount is to the cent.");
                if (line.Form is not null && !forms.Contains(line.Form))
                    Error($"{field}.form", $"'{line.Form}' is none of the forms of the case.");
                if ((line.Form is null) != string.IsNullOrWhiteSpace(line.FormLine))
                    Error($"{field}.formLine", "a line of a form is given with its form, and only then.");

                for (var reference = 0; reference < line.Data.Count; reference++)
                    Value($"{field}.data[{reference}]", line.Data[reference], year);
            }

            if (!ids.Contains(Total))
                Error("lines", $"no line '{Total}': every case gives its total of taxes and contributions.");
            var inChildcare = household.Children.Any(child => child.Childcare is not null);
            if (inChildcare && !ids.Contains(ChildcareTotal))
                Error("lines", $"no line '{ChildcareTotal}': a household with a child in childcare gives what its childcare costs.");
            else if (!inChildcare && ids.Any(id => id.StartsWith(ChildcarePrefix, StringComparison.Ordinal)))
                Error("lines", $"lines {ChildcarePrefix}* for a household without a child in childcare: they are computed on the childcare of its children.");
            if (household.AnnualRent is null && household.Home is null && ids.Any(id => id.StartsWith(RentPrefix, StringComparison.Ordinal)))
                Error("household.annualRent", $"missing: the lines {RentPrefix}* are computed on the rent of the household.");
            // An owner gives the energy of its house (electricity.*, natural-gas.*, housing.energy) without a dwelling: Home checks them.
            if (household.Home is { } home)
                Home(ids, home, side);
            else if (ids.Any(IsOfHome))
                Error("lines", $"lines of the home ({PropertyPrefix}*, {PurchasePrefix}*) for a household without one: they are computed on its home, household.home.");
            if (household.Home is null && household.Dwelling is null && ids.Any(IsOfDwelling))
                Error("lines", $"lines of the dwelling ({string.Join(", ", DwellingPrefixes.Select(dwellingPrefix => $"{dwellingPrefix}*"))}) for a household without one: they are computed on its dwelling, household.dwelling.");
            else if (household.Dwelling is { } dwelling)
            {
                foreach (var missing in DwellingTotals.Where(total => !ids.Contains(total)))
                    Error("lines", $"no line '{missing}': a household with a dwelling gives its rent and its electricity and heating.");
                if (dwelling.Heating != "natural-gas" && ids.Any(id => id.StartsWith(NaturalGasPrefix, StringComparison.Ordinal)))
                    Error("lines", $"lines {NaturalGasPrefix}* for a dwelling that natural gas does not heat: they are its gas bill.");
            }
            if (!ids.Contains(SalesTaxTotal))
                Error("lines", $"no line '{SalesTaxTotal}': every case gives the sales taxes of its household on its basket.");
            if (SalesTaxesOfSide.TryGetValue(side, out var own))
            {
                foreach (var (other, taxes) in SalesTaxesOfSide.Where(entry => entry.Key != side))
                    foreach (var tax in taxes.Where(ids.Contains))
                        Error("lines", $"line '{tax}' in a case of {side}: it is a sales tax of {other}, and a household pays those of the province where it lives.");
                foreach (var tax in own.Where(tax => !ids.Contains(tax)))
                    Error("lines", $"no line '{tax}': a case of {side} gives each sales tax of its side.");
            }
            Cars(ids, household.Cars, side);
            Transits(ids, household.Adults);
            if (adults == 2)
                CoupleTotals(lines);
        }

        // The lines of the cars, present when the household has a car, and only then, with their total; those of Gatineau never in Ottawa.
        private void Cars(HashSet<string> ids, IReadOnlyList<CarEntry>? cars, string side)
        {
            if (cars is not { Count: > 0 } && ids.Any(id => id.StartsWith(CarPrefix, StringComparison.Ordinal)))
                Error("lines", $"lines {CarPrefix}* for a household without a car: they are computed on its cars, household.cars.");
            else if (cars is { Count: > 0 } && !ids.Contains(CarTotal))
                Error("lines", $"no line '{CarTotal}': a household with a car gives what its cars cost.");
            if (side == "ottawa")
            {
                foreach (var line in GatineauOnlyCarLines.Where(ids.Contains))
                    Error("lines", $"line '{line}' in a case of ottawa: it is a line of the car in Gatineau.");
            }
        }

        // The lines of the transit of each adult, present when it takes transit to work, and only then, with its total, prefixed in a
        // couple; a couple whose adult takes transit gives the transit of the household, transit.total without prefix.
        private void Transits(HashSet<string> ids, IReadOnlyList<AdultEntry> adults)
        {
            for (var index = 0; index < adults.Count; index++)
            {
                var prefix = adults.Count == 2 ? $"adult-{index + 1}." : "";
                if (adults[index].Transit is null && ids.Any(id => id.StartsWith(prefix + TransitPrefix, StringComparison.Ordinal)))
                    Error("lines", $"lines {prefix}{TransitPrefix}* for an adult without transit: they are computed on household.adults[{index}].transit.");
                else if (adults[index].Transit is not null && !ids.Contains(prefix + TransitTotal))
                    Error("lines", $"no line '{prefix}{TransitTotal}': an adult who takes transit to work gives what it costs.");
            }

            if (adults.Count != 2)
                return;
            var inTransit = adults.Any(adult => adult.Transit is not null);
            if (inTransit && !ids.Contains(TransitTotal))
                Error("lines", $"no line '{TransitTotal}': a couple whose adult takes transit to work gives the transit of the household, the sum of that of its adults.");
            else if (!inTransit && ids.Contains(TransitTotal))
                Error("lines", $"line '{TransitTotal}' for a couple without transit: it is the sum of the transit of its adults.");
        }

        private static bool IsOfHousehold(string tableId) =>
            tableId.StartsWith(BenefitsPrefix, StringComparison.Ordinal) || tableId.StartsWith(ChildcarePrefix, StringComparison.Ordinal) || IsOfDwelling(tableId)
            || tableId.StartsWith(SalesTaxPrefix, StringComparison.Ordinal) || tableId.StartsWith(CarPrefix, StringComparison.Ordinal) || IsOfHome(tableId);

        private static bool IsOfHome(string tableId) =>
            tableId.StartsWith(PropertyPrefix, StringComparison.Ordinal) || tableId.StartsWith(PurchasePrefix, StringComparison.Ordinal);

        // The lines of the home of an owner (task 5.19): its property tax and municipal services with their total, the energy of its house
        // without a rent, natural gas in Ottawa only, and its purchase, with the lines of a first home when it buys its first, those of
        // Quebec in Gatineau only; the water of Ottawa and the special taxes of Gatineau on their side only.
        private void Home(HashSet<string> ids, HomeEntry home, string side)
        {
            if (!ids.Contains(PropertyTotal))
                Error("lines", $"no line '{PropertyTotal}': an owner gives its property tax and municipal services.");
            if (!ids.Contains(HousingEnergy))
                Error("lines", $"no line '{HousingEnergy}': an owner gives the electricity and the heating of its house.");
            if (ids.Contains(HousingRent))
                Error("lines", $"line '{HousingRent}' for an owner, who pays no rent.");
            if (side != "ottawa" && ids.Any(id => id.StartsWith(NaturalGasPrefix, StringComparison.Ordinal)))
                Error("lines", $"lines {NaturalGasPrefix}* for a house of {side}: natural gas heats the houses of Ottawa only (decision of the maintainer of 2026-11-30, task 5.17).");
            foreach (var (other, lines) in PropertyLinesOfSide.Where(entry => entry.Key != side))
                foreach (var line in lines.Where(ids.Contains))
                    Error("lines", $"line '{line}' in a case of {side}: it is a line of the property tax of {other}.");
            foreach (var missing in PurchaseLines.Where(line => !ids.Contains(line)))
                Error("lines", $"no line '{missing}': an owner gives what the purchase of its home costs.");
            string[] firstHome = side == "gatineau" ? [.. FirstHomeLines, QuebecFirstHomeLine] : FirstHomeLines;
            if (home.FirstHome)
            {
                foreach (var missing in firstHome.Where(line => !ids.Contains(line)))
                    Error("lines", $"no line '{missing}': a first home gives its refund and its credits.");
            }
            else
            {
                foreach (var line in firstHome.Where(ids.Contains))
                    Error("lines", $"line '{line}' for a home that is not a first home: only a first home has it.");
            }

            if (side != "gatineau" && ids.Contains(QuebecFirstHomeLine))
                Error("lines", $"line '{QuebecFirstHomeLine}' in a case of {side}: it is a credit of Quebec.");
        }

        private static bool IsOfDwelling(string tableId) =>
            DwellingPrefixes.Any(dwellingPrefix => tableId.StartsWith(dwellingPrefix, StringComparison.Ordinal));

        private void CoupleTotals(IReadOnlyList<LineEntry> lines)
        {
            var amounts = lines.GroupBy(line => line.Id, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First().Amount, StringComparer.Ordinal);
            foreach (var total in amounts.Keys.Where(id => id.StartsWith(TotalPrefix, StringComparison.Ordinal)).ToList())
            {
                if (!amounts.TryGetValue($"adult-1.{total}", out var first) || !amounts.TryGetValue($"adult-2.{total}", out var second))
                    Error("lines", $"'{total}' of the couple has no 'adult-1.{total}' and 'adult-2.{total}' to add up: each adult gives its own totals.");
                else if (amounts[total] != first + second)
                    Error("lines", $"'{total}' is {amounts[total]}, not the sum of 'adult-1.{total}' and 'adult-2.{total}', {first + second}.");
            }

            // The transit of the household, the sum of that of the adults who take it.
            if (amounts.TryGetValue(TransitTotal, out var transit))
            {
                var sum = amounts.GetValueOrDefault($"adult-1.{TransitTotal}") + amounts.GetValueOrDefault($"adult-2.{TransitTotal}");
                if (transit != sum)
                    Error("lines", $"'{TransitTotal}' is {transit}, not the sum of the '{TransitTotal}' of the adults, {sum}.");
            }
        }

        private void Value(string field, DataEntry data, int year)
        {
            var document = catalog.Documents.SingleOrDefault(document => document.File == data.File);
            if (document is null)
                Error($"{field}.file", $"'{data.File}' is not a reference file of data/.");
            else if (document.Year != year)
                Error($"{field}.file", $"'{data.File}' is a file of {document.Year}, not of the year of the case, {year}.");
            else if (document.FindValue(data.Path) is null)
                Error($"{field}.path", $"'{data.Path}' is not a cited value of {data.File}.");
        }

        // Each line of the case has one row of the worksheet, which starts with its identifier, cites its form and its data and ends
        // with its amount; each row of the worksheet is a line of the case.
        private void Worksheet(string worksheet, IReadOnlyList<LineEntry> lines)
        {
            var path = Path.Combine(root, worksheet);
            if (!File.Exists(path))
            {
                Error("worksheet", $"no worksheet '{worksheet}'.");
                return;
            }

            var rows = File.ReadAllLines(path)
                .Select(row => WorksheetRow().Match(row))
                .Where(row => row.Success)
                .ToList();
            foreach (var line in lines)
            {
                var matching = rows.Where(row => row.Groups["id"].Value == line.Id).ToList();
                if (matching.Count != 1)
                {
                    Error("worksheet", $"{matching.Count} rows of '{worksheet}' for line '{line.Id}': one row per line, which starts with | `{line.Id}` |.");
                    continue;
                }

                var cells = matching[0].Groups["cells"].Value.Split('|').Select(cell => cell.Trim()).ToList();
                if (cells.Count != 5 || cells.Any(cell => cell.Length == 0))
                    Error("worksheet", $"the row of line '{line.Id}' in '{worksheet}' does not have its five cells after the line: label, form, calculation, data, amount.");
                else if (cells[^1] != Canadian(line.Amount))
                    Error("worksheet", $"the row of line '{line.Id}' in '{worksheet}' ends with '{cells[^1]}', not with the amount of the case, '{Canadian(line.Amount)}'.");
            }

            foreach (var extra in rows.Select(row => row.Groups["id"].Value).Where(id => lines.All(line => line.Id != id)).Distinct())
                Error("worksheet", $"the row of line '{extra}' in '{worksheet}' is not a line of the case.");
        }

        // Each case has at least one reading of an oracle (docs/architecture.md, D5), taken by a flow of tools/capture/flows/ on that case.
        // Each amount of a reading is the sum of amounts of the amounts.json of its capture, as shown without their sign, and compares
        // with the lines of the case it adds and subtracts: its expected amount and its gap are those lines, and a gap of more than a
        // dollar has its explanation.
        private void Oracles(IReadOnlyList<OracleEntry> oracles, IReadOnlyList<LineEntry> lines, string caseFile, int adults)
        {
            if (oracles.Count == 0)
                Error("oracles", "no reading of an oracle: every case has at least one (task 1.11).");

            var amounts = lines.GroupBy(line => line.Id, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First().Amount, StringComparer.Ordinal);
            for (var index = 0; index < oracles.Count; index++)
            {
                var oracle = oracles[index];
                var field = $"oracles[{index}]";
                if (!catalog.Sources.Any(source => source.Id == oracle.Source))
                    Error($"{field}.source", $"'{oracle.Source}' is not in data/sources.json.");
                Capture($"{field}.capture", oracle.Capture);
                // The flows of the clone whose data/captures/ these are.
                if (!File.Exists(Path.Combine(capturesFolder, "..", "..", "tools", "capture", "flows", $"{oracle.Flow}.ts")))
                    Error($"{field}.flow", $"'{oracle.Flow}' is not a flow of tools/capture/flows/.");
                if (oracle.Adult is { } adult && (adults != 2 || adult is not (1 or 2)))
                    Error($"{field}.adult", $"{adult} is not an adult of the household: only a reading of one adult of a couple names it, 1 or 2.");
                var read = FlowCapture($"{field}.capture", oracle.Capture, oracle.Flow, caseFile, oracle.Adult);
                if (oracle.Lines.Count == 0)
                    Error($"{field}.lines", "no amount: a reading compares at least one amount of the oracle with the case.");

                for (var line = 0; line < oracle.Lines.Count; line++)
                    OracleLine($"{field}.lines[{line}]", oracle.Lines[line], amounts, read);
                if (oracle.CounterCheck is { } counterCheck)
                    CounterCheck($"{field}.counterCheck", counterCheck, oracle, caseFile);
            }
        }

        // The reading of an oracle redone by the maintainer to counter-check the case (docs/sources/contre-verification.md): a capture of
        // its own, taken by the same flow on the same case, never the capture of the agent, in which every amount the reading compares is
        // read; or, for a calculator the flow can no longer replay, a reading by hand, whose note says what was read.
        private void CounterCheck(string field, CounterCheckEntry counterCheck, OracleEntry oracle, string caseFile)
        {
            if (counterCheck.Note is { } note && string.IsNullOrWhiteSpace(note))
                Error($"{field}.note", "empty.");
            if (counterCheck.Capture is null)
            {
                if (string.IsNullOrWhiteSpace(counterCheck.Note))
                    Error($"{field}.note", "missing: a reading redone by hand, without a capture, says in its note what was read.");
                return;
            }

            if (counterCheck.Capture == oracle.Capture)
            {
                Error($"{field}.capture", $"'{counterCheck.Capture}' is the capture of the agent: the second reading redoes the reading under a capture of its own.");
                return;
            }

            Capture($"{field}.capture", counterCheck.Capture);
            var read = FlowCapture($"{field}.capture", counterCheck.Capture, oracle.Flow, caseFile, oracle.Adult);
            if (read is null)
                return;

            var missing = oracle.Lines.SelectMany(line => line.From).Distinct(StringComparer.Ordinal).Where(key => !read.ContainsKey(key)).ToList();
            if (missing.Count > 0)
                Error($"{field}.capture", $"'{string.Join("', '", missing)}' is not an amount of amounts.json of the capture '{counterCheck.Capture}'.");
        }

        private void OracleLine(string field, OracleLineEntry line, Dictionary<string, decimal> amounts, IReadOnlyDictionary<string, decimal?>? read)
        {
            if (string.IsNullOrWhiteSpace(line.Label))
                Error($"{field}.label", "empty.");
            if (!IsInCents(line.Amount))
                Error($"{field}.amount", $"{line.Amount} has more than two decimals.");
            if (line.From.Count == 0)
                Error($"{field}.from", "empty: an amount is read from amounts.json of its capture.");
            else if (read is not null)
            {
                var missing = line.From.Where(key => !read.ContainsKey(key)).ToList();
                if (missing.Count > 0)
                    Error($"{field}.from", $"'{string.Join("', '", missing)}' is not an amount of amounts.json of the capture.");
                else if (line.From.Sum(key => Math.Abs(read[key] ?? 0m)) != line.Amount)
                    Error($"{field}.amount", $"{line.Amount} is not the sum of {string.Join(", ", line.From)} in amounts.json of the capture, {line.From.Sum(key => Math.Abs(read[key] ?? 0m))}.");
            }

            if (line.Add.Count == 0)
                Error($"{field}.add", "empty: an amount of an oracle compares with at least one line of the case.");
            var unknown = line.Add.Concat(line.Subtract ?? []).Where(id => !amounts.ContainsKey(id)).ToList();
            if (unknown.Count > 0)
            {
                Error($"{field}.add", $"'{string.Join("', '", unknown)}' is not a line of the case.");
                return;
            }

            var expected = line.Add.Sum(id => amounts[id]) - (line.Subtract ?? []).Sum(id => amounts[id]);
            if (line.Expected != expected)
                Error($"{field}.expected", $"{line.Expected} is not the amount of the lines of the case it compares with, {expected}.");
            if (line.Gap != line.Amount - expected)
                Error($"{field}.gap", $"{line.Gap} is not the amount of the oracle less the expected amount, {line.Amount - expected}.");
            if (line.Explanation is { } explanation && string.IsNullOrWhiteSpace(explanation))
                Error($"{field}.explanation", "empty.");
            if (Math.Abs(line.Amount - expected) > 1m && string.IsNullOrWhiteSpace(line.Explanation))
                Error($"{field}.explanation", $"a gap of {line.Amount - expected} is more than a dollar, and every such gap has its explanation.");
        }

        // The amounts of the amounts.json of a capture taken by a flow, after checking that its meta.json names that flow, that case and,
        // for the reading of one adult of a couple, that adult.
        private IReadOnlyDictionary<string, decimal?>? FlowCapture(string field, string id, string flow, string caseFile, int? adult)
        {
            var folder = Path.Combine(capturesFolder, id);
            var metaFile = Path.Combine(folder, "meta.json");
            var amountsFile = Path.Combine(folder, "amounts.json");
            if (!File.Exists(metaFile))
                return null;
            if (!File.Exists(amountsFile))
            {
                Error(field, $"the capture '{id}' has no amounts.json: an oracle is read by a flow of tools/capture.");
                return null;
            }

            using (var meta = JsonDocument.Parse(File.ReadAllBytes(metaFile)))
            {
                if (!meta.RootElement.TryGetProperty("flow", out var run) || run.ValueKind != JsonValueKind.Object)
                {
                    Error(field, $"the meta.json of the capture '{id}' names no flow.");
                    return null;
                }

                if (run.GetProperty("name").GetString() != flow)
                    Error(field, $"the capture '{id}' was taken by the flow '{run.GetProperty("name").GetString()}', not '{flow}'.");
                if (run.GetProperty("case").GetString() != caseFile)
                    Error(field, $"the capture '{id}' was taken on the case '{run.GetProperty("case").GetString()}', not '{caseFile}'.");
                int? taken = run.TryGetProperty("adult", out var number) && number.ValueKind == JsonValueKind.Number ? number.GetInt32() : null;
                if (taken != adult)
                    Error(field, $"the capture '{id}' was taken on {(taken is null ? "the whole household" : $"adult {taken}")}, not on {(adult is null ? "the whole household" : $"adult {adult}")}.");
            }

            using var amounts = JsonDocument.Parse(File.ReadAllBytes(amountsFile));
            return amounts.RootElement.GetProperty("amounts").EnumerateArray().ToDictionary(
                amount => amount.GetProperty("key").GetString()!,
                amount => amount.GetProperty("amount").ValueKind == JsonValueKind.Null ? (decimal?)null : amount.GetProperty("amount").GetDecimal(),
                StringComparer.Ordinal);
        }

        private VerificationStatus? Verification(VerificationEntry verification)
        {
            var status = ReferenceDataReader.StatusOf(verification.Status);
            var by = Enum.GetValues<Verifier>().Where(verifier => ReferenceDataReader.NameOf(verifier) == verification.By).Cast<Verifier?>().SingleOrDefault();
            if (status is null)
                Error("verification.status", $"'{verification.Status}' is none of {string.Join(", ", ReferenceDataReader.StatusNames)}.");
            if (by is null)
                Error("verification.by", $"'{verification.By}' is none of agent, maintainer.");
            if (status is null || by is null)
                return null;

            try
            {
                _ = new Verification(status.Value, by.Value, verification.On, verification.Note);
                return status;
            }
            catch (DomainException exception)
            {
                Error("verification", exception.Message);
                return null;
            }
        }

        private void Capture(string field, string id)
        {
            var folder = Path.Combine(capturesFolder, id);
            if (!File.Exists(Path.Combine(folder, "text.txt")) || !File.Exists(Path.Combine(folder, "meta.json")))
                Error(field, $"no capture '{id}' in data/captures/ (text.txt and meta.json).");
        }

        private static bool IsInCents(decimal amount) => decimal.Round(amount, 2) == amount;
    }

    [GeneratedRegex(@"^data/reference-cases/(?<year>\d{4})/(?<id>[a-z0-9]+(?:-[a-z0-9]+)*)\.json$")]
    private static partial Regex CasePath();

    [GeneratedRegex(@"^## Identifiants de ligne\r?\n(?<table>.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex LineIdsSection();

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \|", RegexOptions.Multiline)]
    private static partial Regex LineIdRow();

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \|(?<cells>.*)\|\s*$")]
    private static partial Regex WorksheetRow();

    [GeneratedRegex(@"^adult-(?<adult>\d+)\.")]
    private static partial Regex AdultPrefix();

    [GeneratedRegex("^[a-z]+(?:-[a-z]+)*$")]
    private static partial Regex NeighbourhoodCode();

    private sealed record CaseFile(
        string Id,
        int Year,
        string Side,
        HouseholdEntry Household,
        string Worksheet,
        IReadOnlyList<FormEntry> Forms,
        IReadOnlyList<LineEntry> Lines,
        IReadOnlyList<OracleEntry> Oracles,
        VerificationEntry Verification);

    private sealed record HouseholdEntry(
        string Description,
        IReadOnlyList<AdultEntry> Adults,
        IReadOnlyList<ChildEntry> Children,
        bool LivesAlone,
        string Housing,
        decimal? AnnualRent = null,
        DwellingEntry? Dwelling = null,
        IReadOnlyList<CarEntry>? Cars = null,
        HomeEntry? Home = null);

    private sealed record HomeEntry(decimal Price, bool FirstHome);

    private sealed record CarEntry(decimal AnnualKilometres);

    private sealed record TransitEntry(decimal TeleworkDaysPerWeek);

    private sealed record DwellingEntry(string Bedrooms, bool HeatingIncluded, string? Neighbourhood = null, string? Heating = null);

    private sealed record AdultEntry(string Age, decimal EmploymentIncome, string? Workplace = null, TransitEntry? Transit = null);

    private sealed record ChildEntry(int Age, ChildcareEntry? Childcare = null);

    private sealed record ChildcareEntry(int DaysPerWeek, bool Subsidized, decimal? DailyRate = null);

    private sealed record FormEntry(string Id, string Source, string Capture);

    private sealed record LineEntry(string Id, decimal Amount, IReadOnlyList<DataEntry> Data, string? Form = null, string? FormLine = null);

    private sealed record DataEntry(string File, string Path);

    private sealed record OracleEntry(string Source, string Capture, string Flow, IReadOnlyList<OracleLineEntry> Lines, CounterCheckEntry? CounterCheck = null, int? Adult = null);

    private sealed record CounterCheckEntry(DateOnly On, string? Capture = null, string? Note = null);

    private sealed record OracleLineEntry(
        string Label,
        decimal Amount,
        IReadOnlyList<string> From,
        IReadOnlyList<string> Add,
        decimal Expected,
        decimal Gap,
        IReadOnlyList<string>? Subtract = null,
        string? Explanation = null);

    private sealed record VerificationEntry(string Status, string By, DateOnly On, string? Note = null);
}
