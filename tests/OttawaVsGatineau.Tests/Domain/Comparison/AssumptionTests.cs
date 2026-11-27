using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class AssumptionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Id.ShouldBe(ValidId);
        value.Text.ShouldBe(ValidText);
        value.ShouldBe(Valid());
        value.ShouldNotBe(Create(ValidId, "Une autre phrase."));
    }

    [Fact]
    public void Says_without_a_workplace_that_each_side_assumes_an_employer_of_its_province()
    {
        Assumption.EmployerOnEachSide.Id.ShouldBe("workplace.employer-on-each-side");
        Assumption.EmployerOnEachSide.Text.ShouldContain("chaque côté suppose un employeur de sa province");
        Assumption.EmployerOnEachSide.Text.ShouldContain("nouvel arrivant qui n'a pas encore d'emploi");
    }

    [Fact]
    public void Says_what_the_housing_assumes_each_assumption_with_its_own_id()
    {
        var source = Assumption.RentSource(2026, "le quartier Kanata", "b", "la moyenne de la ville", "a");
        source.Id.ShouldBe("housing.rent-source");
        source.Text.ShouldContain("12 fois le loyer mensuel moyen d'octobre 2025 de l'Enquête sur les logements locatifs de la SCHL");
        source.Text.ShouldContain("en dessous du loyer qu'un nouvel arrivant trouve affiché");
        source.Text.ShouldContain("À Ottawa, le quartier Kanata, cote de fiabilité « b » ; à Gatineau, la moyenne de la ville, cote « a ».");
        source.Text.ShouldNotContain("passable");
        Assumption.RentSource(2026, "le quartier Kanata", "d", "le quartier Le Plateau", "d").Text
            .ShouldEndWith("La cote « d » (le quartier Kanata et le quartier Le Plateau) dit une fiabilité passable : ce loyer est à prendre avec prudence.");

        Assumption.RentNotEstimated.Id.ShouldBe("housing.rent-not-estimated");
        Assumption.RentNotEstimated.Text.ShouldContain("n'estime jamais un loyer");
        Assumption.Heating(true).Id.ShouldBe("housing.heating");
        Assumption.Heating(true).Text.ShouldContain("est compris dans le loyer");
        Assumption.Heating(false).Id.ShouldBe("housing.heating");
        Assumption.Heating(false).Text.ShouldContain("gaz naturel d'Enbridge Gas à Ottawa et à l'électricité d'Hydro-Québec à Gatineau");
        Assumption.EnergyUse.Id.ShouldBe("housing.energy-use");
        Assumption.EnergyUse.Text.ShouldContain("la même pour tout nombre de chambres");
        Assumption.OntarioTieredPlan.Id.ShouldBe("housing.ontario-tiered-plan");
        Assumption.OntarioTieredPlan.Text.ShouldContain("le plan par défaut est selon l'heure de consommation");
    }

    [Fact]
    public void Says_what_the_cash_flow_assumes_each_note_with_its_own_id()
    {
        Assumption.EqualPays(10).Id.ShouldBe("cash-flow.pay-periods");
        Assumption.EqualPays(10).Text.ShouldContain("10 paies égales");
        Assumption.NoAdditionalWithholding.Text.ShouldContain("TD1");
        Assumption.NoAdditionalWithholding.Text.ShouldContain("TP-1015.3");
        Assumption.EstablishedSituation.Text.ShouldContain("acomptes provisionnels sont exigés");
        Assumption.FirstYear.Text.ShouldContain("La première année");
        Assumption.QuebecTaxTransfer(0.45m).Text.ShouldContain("jusqu'à 45 % (ligne 43800)");
        Assumption.QuebecTaxTransfer(0.125m).Text.ShouldContain("jusqu'à 12,5 %");
        Assumption.InterprovincialIndicator.Text.ShouldContain("Phénix");
        new[] { Assumption.EqualPays(10), Assumption.NoAdditionalWithholding, Assumption.EstablishedSituation, Assumption.FirstYear, Assumption.QuebecTaxTransfer(0.45m), Assumption.InterprovincialIndicator }
            .Select(note => note.Id).Distinct().Count().ShouldBe(6);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Workplace")]
    [InlineData("workplace..none")]
    [InlineData("workplace--none")]
    [InlineData("workplace.none.")]
    public void Refuses_an_id_that_is_not_words_of_lowercase_letters_and_digits_joined_by_dots_or_single_hyphens(string? id)
    {
        Should.Throw<DomainException>(() => Create(id!, ValidText)).Message.ShouldContain("is not words of lowercase letters");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Refuses_a_blank_text(string? text)
    {
        Should.Throw<DomainException>(() => Create(ValidId, text!)).Message.ShouldContain("needs its text");
    }

    [Fact]
    public void Refuses_a_text_that_starts_or_ends_with_a_space()
    {
        Should.Throw<DomainException>(() => Create(ValidId, " Une phrase.")).Message.ShouldContain("starts or ends with a space");
        Should.Throw<DomainException>(() => Create(ValidId, "Une phrase. ")).Message.ShouldContain("starts or ends with a space");
    }

    [Fact]
    public void Names_the_lines_it_concerns_in_its_order_and_equals_only_another_that_names_the_same()
    {
        var assumption = new Assumption(ValidId, ValidText, LineItem.Childcare, LineItem.TaxesAndContributions);

        assumption.Lines.ShouldBe([LineItem.Childcare, LineItem.TaxesAndContributions]);
        assumption.ShouldBe(new Assumption(ValidId, ValidText, LineItem.Childcare, LineItem.TaxesAndContributions));
        assumption.GetHashCode().ShouldBe(new Assumption(ValidId, ValidText, LineItem.Childcare, LineItem.TaxesAndContributions).GetHashCode());
        assumption.ShouldNotBe(new Assumption(ValidId, ValidText, LineItem.TaxesAndContributions, LineItem.Childcare));
        assumption.ShouldNotBe(Valid());
        Valid().Lines.ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_missing_lines_a_line_that_is_not_an_identifier_and_the_same_line_twice()
    {
        Should.Throw<DomainException>(() => new Assumption(ValidId, ValidText, null!)).Message.ShouldContain("needs the list of the lines");
        Should.Throw<DomainException>(() => new Assumption(ValidId, ValidText, "Loyer")).Message.ShouldContain("concerns a line whose identifier");
        Should.Throw<DomainException>(() => new Assumption(ValidId, ValidText, [null!])).Message.ShouldContain("concerns a line whose identifier");
        Should.Throw<DomainException>(() => new Assumption(ValidId, ValidText, LineItem.Rent, LineItem.Rent)).Message.ShouldContain("names the same line twice");
    }

    [Fact]
    public void Each_assumption_about_the_household_names_the_lines_it_concerns_and_each_note_of_the_cash_flow_none()
    {
        Assumption.EmployerOnEachSide.Lines.ShouldBe([LineItem.TaxesAndContributions]);
        Assumption.EmployerOnEachSideOf(2).Lines.ShouldBe([LineItem.TaxesAndContributions]);
        Assumption.CoupleClaims.Lines.ShouldBe([LineItem.TaxesAndContributions]);
        Assumption.SingleParentClaims.Lines.ShouldBe([LineItem.TaxesAndContributions]);
        Assumption.CoupleChildrenClaims.Lines.ShouldBe([LineItem.TaxesAndContributions]);
        Assumption.ChildcareDays(2026, 5).Lines.ShouldBe([LineItem.Childcare, LineItem.TaxesAndContributions]);
        Assumption.OttawaCappedFee(new OttawaVsGatineau.Domain.Taxation.Money(10m)).Lines.ShouldBe([LineItem.Childcare]);
        Assumption.GatineauDailyRate.Lines.ShouldBe([LineItem.Childcare]);
        Assumption[] benefits =
        [
            Assumption.BenefitsPaymentPeriod(2026), Assumption.OntarioEnergyPropertyWithoutRent, Assumption.SolidarityHousing(2026),
            Assumption.NoQuebecWorkersBenefit(2026), Assumption.GroceriesSupplementNotAdopted, Assumption.ChildAges(2026, 6, 30),
            Assumption.FamilyAllowanceNotYet,
        ];
        benefits.ShouldAllBe(assumption => assumption.Lines.SequenceEqual(new[] { LineItem.Benefits }));
        Assumption.RentSource(2026, "a", "a", "b", "b").Lines.ShouldBe([LineItem.Rent]);
        Assumption.RentNotEstimated.Lines.ShouldBe([LineItem.Rent]);
        new[] { Assumption.Heating(true), Assumption.Heating(false), Assumption.EnergyUse, Assumption.OntarioTieredPlan }
            .ShouldAllBe(assumption => assumption.Lines.SequenceEqual(new[] { LineItem.Energy }));
        new[] { Assumption.SalesTaxBasket(2023, 2025), Assumption.SalesTaxExclusions, Assumption.SalesTaxWhereBought(0.13m, 0.08m, null), Assumption.SalesTaxChildren }
            .ShouldAllBe(assumption => assumption.Lines.SequenceEqual(new[] { LineItem.SalesTax }));
        new[] { Assumption.CarInsuranceEstimate, Assumption.TypicalCar, Assumption.CarRegistrationAndLicence, Assumption.CarExclusions }
            .ShouldAllBe(assumption => assumption.Lines.SequenceEqual(new[] { LineItem.Car }));
        new[] { Assumption.TransitRule, Assumption.TransitTelework }.ShouldAllBe(assumption => assumption.Lines.SequenceEqual(new[] { LineItem.Transit }));
        new[] { Assumption.EqualPays(10), Assumption.NoAdditionalWithholding, Assumption.EstablishedSituation, Assumption.FirstYear, Assumption.QuebecTaxTransfer(0.45m), Assumption.InterprovincialIndicator }
            .ShouldAllBe(assumption => assumption.Lines.Count == 0);
    }

    // A valid Assumption, built anew at each call from the valid value of each field below.
    private static Assumption Valid() => Create(ValidId, ValidText);

    private static Assumption Create(string id, string text) =>
        new(id, text);

    private static string ValidId => "household.lives-alone";
    private static string ValidText => "L'adulte vit seul.";
}
