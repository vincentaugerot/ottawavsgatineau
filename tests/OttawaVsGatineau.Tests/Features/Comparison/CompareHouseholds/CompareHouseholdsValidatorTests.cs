using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.Tests.Features.Comparison.CompareHouseholds;

// One test per rule of the validator, on the years of the real reference data: 2026 alone.
public sealed class CompareHouseholdsValidatorTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly HousingReference Housing = HousingReference.From(Catalog);

    private readonly CompareHouseholdsValidator _validator = new(
        ComparisonReference.From(TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), Housing, TransportationReference.From(Catalog), Catalog.Edition),
        Housing);

    [Theory]
    [InlineData(0)]
    [InlineData(85000)]
    [InlineData(85000.25)]
    [InlineData(1000000)]
    public void Accepts_a_year_of_the_reference_data_and_an_income_in_dollars_and_cents_up_to_one_million(decimal income)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, income)).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Names_every_missing_filter()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(null, null));

        result.ShouldHaveValidationErrorFor(query => query.Year);
        result.ShouldHaveValidationErrorFor(query => query.Income);
        result.Errors.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData(2025)]
    [InlineData(2027)]
    [InlineData(1999)]
    public void Refuses_a_year_that_the_reference_data_do_not_cover_and_names_those_they_do(int year)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(year, 85000m))
            .ShouldHaveValidationErrorFor(query => query.Year)
            .WithErrorMessage("L'année doit être une année des données de référence : 2026.");
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000.01)]
    public void Refuses_an_income_below_zero_or_above_one_million_dollars(decimal income)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, income)).ShouldHaveValidationErrorFor(query => query.Income);
    }

    [Fact]
    public void Refuses_an_income_with_more_than_two_decimals()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000.005m))
            .ShouldHaveValidationErrorFor(query => query.Income)
            .WithErrorMessage("Le revenu d'emploi brut s'écrit en dollars et en cents, deux décimales au plus.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ottawa")]
    [InlineData("gatineau")]
    public void Accepts_no_workplace_or_the_city_of_the_employer(string? workplace)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, workplace)).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("remote")]
    [InlineData("Ottawa")]
    [InlineData("GATINEAU")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("montreal")]
    public void Refuses_a_workplace_other_than_the_city_of_the_employer_and_names_both(string workplace)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, workplace));

        result.ShouldHaveValidationErrorFor(query => query.Workplace).WithErrorMessage("Le lieu de travail doit être la ville de l'employeur, l'un de ces codes : ottawa, gatineau.");
        result.Errors.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(55000, null)]
    [InlineData(55000.25, "ottawa")]
    [InlineData(1000000, "gatineau")]
    public void Accepts_a_second_adult_with_its_income_and_its_workplace_when_given(decimal secondIncome, string? secondWorkplace)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "ottawa", secondIncome, secondWorkplace)).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000.01)]
    public void Refuses_a_second_income_below_zero_or_above_one_million_dollars(decimal secondIncome)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, secondIncome));

        result.ShouldHaveValidationErrorFor(query => query.SecondIncome);
        result.Errors.Count.ShouldBe(1);
    }

    [Fact]
    public void Refuses_a_second_income_with_more_than_two_decimals()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, 55000.005m))
            .ShouldHaveValidationErrorFor(query => query.SecondIncome)
            .WithErrorMessage("Le revenu d'emploi brut s'écrit en dollars et en cents, deux décimales au plus.");
    }

    // The fields of the second adult are linked: its workplace without its income is refused, and the error names the workplace.
    [Theory]
    [InlineData("gatineau")]
    [InlineData("remote")]
    public void Refuses_a_second_workplace_without_a_second_income_and_names_it(string secondWorkplace)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, null, secondWorkplace));

        result.ShouldHaveValidationErrorFor(query => query.SecondWorkplace)
            .WithErrorMessage("Le lieu de travail du deuxième adulte vient avec son revenu : donnez d'abord son revenu d'emploi brut.");
        result.Errors.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("remote")]
    [InlineData("Ottawa")]
    [InlineData("")]
    public void Refuses_a_second_workplace_other_than_the_city_of_the_employer(string secondWorkplace)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, null, 55000m, secondWorkplace));

        result.ShouldHaveValidationErrorFor(query => query.SecondWorkplace)
            .WithErrorMessage("Le lieu de travail doit être la ville de l'employeur, l'un de ces codes : ottawa, gatineau.");
        result.Errors.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("8")]
    [InlineData("0,5")]
    [InlineData("5,1")]
    [InlineData("3,5,54")]
    [InlineData("1,3,64.5")]
    [InlineData("17")]
    public void Accepts_a_child_of_its_age_with_its_days_of_care_and_the_daily_rate_of_a_place_that_is_not_subsidized(string child)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Child: [child, "10"])).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("18", "L'âge d'un enfant au 31 décembre va de 0 à 17 ans.")]
    [InlineData("-1", "Un enfant s'écrit par son âge, puis, s'il est en garde, ses jours par semaine, puis, pour une place non subventionnée, son tarif journalier, séparés par des virgules, comme 3,5,54.")]
    [InlineData("", "Un enfant s'écrit par son âge, puis, s'il est en garde, ses jours par semaine, puis, pour une place non subventionnée, son tarif journalier, séparés par des virgules, comme 3,5,54.")]
    [InlineData("3,5,54,1", "Un enfant s'écrit par son âge, puis, s'il est en garde, ses jours par semaine, puis, pour une place non subventionnée, son tarif journalier, séparés par des virgules, comme 3,5,54.")]
    [InlineData("6,5", "Seul un enfant de 0 à 5 ans a des jours de garde : à 6 ans, il va à l'école.")]
    [InlineData("12,3,40", "Seul un enfant de 0 à 5 ans a des jours de garde : à 12 ans, il va à l'école.")]
    [InlineData("3,0", "Les jours de garde d'un enfant vont de 1 à 5 par semaine, en nombre entier.")]
    [InlineData("3,6", "Les jours de garde d'un enfant vont de 1 à 5 par semaine, en nombre entier.")]
    [InlineData("3,5,0", "Le tarif journalier d'une place s'écrit en dollars et en cents, plus de 0 $ et au plus 1\u00a0000 $.")]
    [InlineData("3,5,54.255", "Le tarif journalier d'une place s'écrit en dollars et en cents, plus de 0 $ et au plus 1\u00a0000 $.")]
    [InlineData("3,5,1000.01", "Le tarif journalier d'une place s'écrit en dollars et en cents, plus de 0 $ et au plus 1\u00a0000 $.")]
    public void Refuses_a_child_at_fault_and_names_it_by_its_index(string child, string message)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Child: ["3,5", child]));

        result.ShouldHaveValidationErrorFor("Child[1]").WithErrorMessage(message);
        result.Errors.Count.ShouldBe(1);
    }

    [Fact]
    public void Refuses_more_than_ten_children()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Child: [.. Enumerable.Repeat("8", 11)]));

        result.ShouldHaveValidationErrorFor(query => query.Child).WithErrorMessage("Le foyer compte au plus 10 enfants.");
        result.Errors.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("studio", null, null, null)]
    [InlineData("one-bedroom", "orleans-est", "le-plateau", true)]
    [InlineData("three-bedrooms-or-more", "barrhaven", null, false)]
    public void Accepts_a_dwelling_whose_neighbourhoods_publish_a_rent_for_its_bedrooms(string bedrooms, string? ottawa, string? gatineau, bool? heatingIncluded)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: bedrooms, OttawaNeighbourhood: ottawa, GatineauNeighbourhood: gatineau, HeatingIncluded: heatingIncluded))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("four-bedrooms")]
    [InlineData("Studio")]
    [InlineData("")]
    public void Refuses_a_number_of_bedrooms_that_is_not_one_of_its_codes_and_names_them(string bedrooms)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: bedrooms))
            .ShouldHaveValidationErrorFor(query => query.Bedrooms)
            .WithErrorMessage("Le nombre de chambres du logement doit être l'un de ces codes : studio, one-bedroom, two-bedrooms, three-bedrooms-or-more.");
    }

    [Fact]
    public void Refuses_a_neighbourhood_or_the_heating_without_bedrooms()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, OttawaNeighbourhood: "kanata", GatineauNeighbourhood: "le-plateau", HeatingIncluded: true));

        result.ShouldHaveValidationErrorFor(query => query.OttawaNeighbourhood).WithErrorMessage("Le quartier vient avec le logement : donnez d'abord son nombre de chambres.");
        result.ShouldHaveValidationErrorFor(query => query.GatineauNeighbourhood).WithErrorMessage("Le quartier vient avec le logement : donnez d'abord son nombre de chambres.");
        result.ShouldHaveValidationErrorFor(query => query.HeatingIncluded).WithErrorMessage("Le chauffage vient avec le logement : donnez d'abord son nombre de chambres.");
    }

    [Fact]
    public void Refuses_a_neighbourhood_that_its_city_does_not_have_and_names_those_it_has()
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: "one-bedroom", OttawaNeighbourhood: "le-plateau", GatineauNeighbourhood: "hull"));

        result.Errors.Single(error => error.PropertyName == nameof(CompareHouseholdsQuery.OttawaNeighbourhood)).ErrorMessage
            .ShouldStartWith("Ce quartier n'est pas un quartier d'Ottawa en 2026 (GET /housing/neighbourhoods), l'un de ces codes : alta-vista, ");
        result.Errors.Single(error => error.PropertyName == nameof(CompareHouseholdsQuery.GatineauNeighbourhood)).ErrorMessage
            .ShouldContain("de Gatineau en 2026 (GET /housing/neighbourhoods), l'un de ces codes : centre-ville, ");
    }

    [Fact]
    public void Refuses_a_neighbourhood_that_publishes_no_rent_for_the_bedrooms_and_names_those_it_publishes()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: "studio", OttawaNeighbourhood: "barrhaven"))
            .ShouldHaveValidationErrorFor(query => query.OttawaNeighbourhood)
            .WithErrorMessage("La SCHL ne publie aucun loyer de studio pour Barrhaven/Nepean (zones rurales), seulement de trois chambres ou plus : choisissez un autre quartier, ou la moyenne de la ville.");
    }

    [Fact]
    public void Checks_only_the_need_of_bedrooms_for_a_year_or_bedrooms_that_the_other_rules_refuse()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2025, 85000m, Bedrooms: "studio", OttawaNeighbourhood: "nowhere"))
            .ShouldNotHaveValidationErrorFor(query => query.OttawaNeighbourhood);
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Bedrooms: "four", OttawaNeighbourhood: "nowhere"))
            .ShouldNotHaveValidationErrorFor(query => query.OttawaNeighbourhood);
    }

    [Theory]
    [InlineData(50_000, 10_000_000, null)]
    [InlineData(750_000, 475_000, false)]
    [InlineData(400_000, 500_000, true)]
    public void Accepts_a_house_with_its_price_on_each_side_within_its_bounds(int ottawa, int gatineau, bool? firstHome)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["15000"], OttawaHomePrice: ottawa, GatineauHomePrice: gatineau, FirstHome: firstHome))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(49_999)]
    [InlineData(10_000_001)]
    [InlineData(0)]
    public void Refuses_a_price_of_the_house_out_of_its_bounds_under_its_field(int price)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, OttawaHomePrice: price, GatineauHomePrice: price));

        result.ShouldHaveValidationErrorFor(query => query.OttawaHomePrice).WithErrorMessage("Le prix de la maison va de 50\u00a0000 $ à 10\u00a0000\u00a0000 $, en dollars entiers.");
        result.ShouldHaveValidationErrorFor(query => query.GatineauHomePrice).WithErrorMessage("Le prix de la maison va de 50\u00a0000 $ à 10\u00a0000\u00a0000 $, en dollars entiers.");
    }

    [Fact]
    public void Refuses_the_price_of_one_side_without_the_other_under_the_field_that_is_missing()
    {
        var withoutGatineau = _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, OttawaHomePrice: 500_000));
        withoutGatineau.ShouldNotHaveValidationErrorFor(query => query.OttawaHomePrice);
        withoutGatineau.ShouldHaveValidationErrorFor(query => query.GatineauHomePrice)
            .WithErrorMessage("Le prix de la maison à Gatineau vient avec celui d'Ottawa : donnez le prix de chaque côté.");

        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, GatineauHomePrice: 500_000))
            .ShouldHaveValidationErrorFor(query => query.OttawaHomePrice)
            .WithErrorMessage("Le prix de la maison à Ottawa vient avec celui de Gatineau : donnez le prix de chaque côté.");
    }

    [Theory]
    [InlineData("one-bedroom", null, null, null)]
    [InlineData(null, "kanata", null, null)]
    [InlineData(null, null, "le-plateau", null)]
    [InlineData(null, null, null, false)]
    public void Refuses_a_house_with_a_rented_dwelling_under_the_fields_of_its_prices(string? bedrooms, string? ottawa, string? gatineau, bool? heatingIncluded)
    {
        var result = _validator.TestValidate(new CompareHouseholdsQuery(
            2026, 85000m, Bedrooms: bedrooms, OttawaNeighbourhood: ottawa, GatineauNeighbourhood: gatineau, HeatingIncluded: heatingIncluded,
            OttawaHomePrice: 500_000, GatineauHomePrice: 500_000));

        const string message = "Un propriétaire ne paie pas de loyer : donnez le prix de la maison, ou le logement loué (son nombre de chambres, ses quartiers et le chauffage), pas les deux.";
        result.ShouldHaveValidationErrorFor(query => query.OttawaHomePrice).WithErrorMessage(message);
        result.ShouldHaveValidationErrorFor(query => query.GatineauHomePrice).WithErrorMessage(message);
    }

    [Fact]
    public void Refuses_a_first_home_without_the_prices_of_the_house()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, FirstHome: true))
            .ShouldHaveValidationErrorFor(query => query.FirstHome)
            .WithErrorMessage("Le premier achat vient avec la maison : donnez d'abord son prix de chaque côté.");
    }

    [Fact]
    public void Accepts_one_or_two_cars_and_public_transit_for_each_adult_with_its_workplace()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(
                2026, 85000m, "ottawa", SecondIncome: 55000m, SecondWorkplace: "gatineau",
                Car: ["15000", "1"], TransitTeleworkDays: 0, SecondTransitTeleworkDays: 5))
            .ShouldNotHaveAnyValidationErrors();
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["100000"])).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Refuses_more_than_two_cars()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["15000", "8000", "5000"]))
            .ShouldHaveValidationErrorFor(query => query.Car)
            .WithErrorMessage("Le foyer compte au plus 2 autos.");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("100001")]
    [InlineData("-5")]
    [InlineData("15000.5")]
    [InlineData("15 000")]
    [InlineData("")]
    public void Refuses_a_mileage_outside_the_bounds_naming_the_car_at_fault(string kilometres)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, Car: ["15000", kilometres]))
            .ShouldHaveValidationErrorFor("Car[1]")
            .WithErrorMessage("Le kilométrage annuel d'une auto est un nombre entier de kilomètres, de 1 à 100\u00a0000 km.");
    }

    [Fact]
    public void Refuses_public_transit_without_the_workplace_of_its_adult()
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, TransitTeleworkDays: 2))
            .ShouldHaveValidationErrorFor(query => query.TransitTeleworkDays)
            .WithErrorMessage("Le transport en commun mène au bureau de l'employeur : donnez d'abord le lieu de travail.");
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "ottawa", SecondIncome: 55000m, SecondTransitTeleworkDays: 2))
            .ShouldHaveValidationErrorFor(query => query.SecondTransitTeleworkDays)
            .WithErrorMessage("Le transport en commun du deuxième adulte mène au bureau de son employeur : donnez d'abord son revenu et son lieu de travail.");
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "ottawa", SecondTransitTeleworkDays: 2))
            .ShouldHaveValidationErrorFor(query => query.SecondTransitTeleworkDays);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Refuses_telework_days_outside_0_to_5(int days)
    {
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "gatineau", TransitTeleworkDays: days))
            .ShouldHaveValidationErrorFor(query => query.TransitTeleworkDays)
            .WithErrorMessage("Les jours de télétravail vont de 0 à 5 par semaine.");
        _validator.TestValidate(new CompareHouseholdsQuery(2026, 85000m, "gatineau", SecondIncome: 55000m, SecondWorkplace: "ottawa", SecondTransitTeleworkDays: days))
            .ShouldHaveValidationErrorFor(query => query.SecondTransitTeleworkDays)
            .WithErrorMessage("Les jours de télétravail vont de 0 à 5 par semaine.");
    }
}
