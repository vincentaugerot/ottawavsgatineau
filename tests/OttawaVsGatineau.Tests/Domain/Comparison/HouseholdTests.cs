using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class HouseholdTests
{
    [Fact]
    public void Holds_its_year_and_the_employment_income_of_its_adult_and_equals_another_built_with_the_same()
    {
        var household = new Household(2026, new Money(85000m));

        household.Year.ShouldBe(2026);
        household.EmploymentIncome.ShouldBe(new Money(85000m));
        household.ShouldBe(new Household(2026, new Money(85000m)));
        household.ShouldNotBe(new Household(2027, new Money(85000m)));
        household.ShouldNotBe(new Household(2026, new Money(85000.01m)));
        household.Adults.ShouldBe([new Adult(new Money(85000m))]);
        household.IsCouple.ShouldBeFalse();
    }

    [Theory]
    [InlineData(Workplace.Ottawa)]
    [InlineData(Workplace.Gatineau)]
    public void Holds_the_workplace_of_its_adult_and_equals_only_a_household_with_the_same(Workplace workplace)
    {
        var household = new Household(2026, new Money(85000m), workplace);

        household.Adults.ShouldHaveSingleItem().Workplace.ShouldBe(workplace);
        household.ShouldBe(new Household(2026, new Money(85000m), workplace));
        household.ShouldNotBe(new Household(2026, new Money(85000m)));
    }

    [Fact]
    public void Refuses_a_workplace_that_is_neither_ottawa_nor_gatineau()
    {
        Should.Throw<DomainException>(() => new Household(2026, new Money(85000m), (Workplace)3))
            .Message.ShouldContain("neither Ottawa nor Gatineau");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.01)]
    [InlineData(1000000)]
    public void Accepts_an_income_from_zero_to_one_million_dollars(decimal income)
    {
        new Household(2026, new Money(income)).EmploymentIncome.ShouldBe(new Money(income));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000.01)]
    public void Refuses_an_income_below_zero_or_above_one_million_dollars(decimal income)
    {
        Should.Throw<DomainException>(() => new Household(2026, new Money(income)))
            .Message.ShouldContain("is not between 0,00 $ and 1 000 000,00 $");
    }

    [Fact]
    public void Refuses_a_missing_income()
    {
        Should.Throw<DomainException>(() => new Household(2026, null!));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_reference_data(int year)
    {
        Should.Throw<DomainException>(() => new Household(year, new Money(85000m)));
    }

    [Fact]
    public void A_couple_holds_its_two_adults_in_order_and_the_income_of_both()
    {
        var first = new Adult(new Money(85000m), Workplace.Ottawa);
        var second = new Adult(new Money(55000m), Workplace.Gatineau);

        var household = new Household(2026, [first, second]);

        household.Adults.ShouldBe([first, second]);
        household.IsCouple.ShouldBeTrue();
        household.EmploymentIncome.ShouldBe(new Money(140000m));
        household.ShouldBe(new Household(2026, [first, second]));
        household.ShouldNotBe(new Household(2026, [second, first]));
        household.GetHashCode().ShouldBe(new Household(2026, [first, second]).GetHashCode());
    }

    [Fact]
    public void Refuses_no_adult_more_than_two_or_a_missing_one()
    {
        var adult = new Adult(new Money(85000m));

        Should.Throw<DomainException>(() => new Household(2026, [])).Message.ShouldContain("one or two adults, not 0");
        Should.Throw<DomainException>(() => new Household(2026, [adult, adult, adult])).Message.ShouldContain("one or two adults, not 3");
        Should.Throw<DomainException>(() => new Household(2026, [adult, null!])).Message.ShouldContain("missing");
        Should.Throw<DomainException>(() => new Household(2026, (IEnumerable<Adult>)null!)).Message.ShouldContain("needs its adults");
    }

    [Fact]
    public void Holds_its_children_in_order_and_their_childcare()
    {
        var adult = new Adult(new Money(55000m));
        Child[] children = [new(3, new ChildcareNeed(5, true, null)), new(8, null), new(1, new ChildcareNeed(3, false, new Money(54m)))];

        var household = new Household(2026, [adult], children);

        household.Children.ShouldBe(children);
        household.HasChildren.ShouldBeTrue();
        household.Childcare.ShouldBe([children[0].Childcare!, children[2].Childcare!]);
        household.ChildrenUnder(7).ShouldBe(2);
        household.ChildrenUnder(19).ShouldBe(3);
        household.ShouldBe(new Household(2026, [adult], children));
        household.ShouldNotBe(new Household(2026, [adult], [children[1], children[0], children[2]]));
        household.ShouldNotBe(new Household(2026, [adult]));
        household.GetHashCode().ShouldBe(new Household(2026, [adult], children).GetHashCode());
        new Household(2026, [adult]).HasChildren.ShouldBeFalse();
        new Household(2026, [adult]).Childcare.ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_more_than_ten_children_or_a_missing_one()
    {
        var adult = new Adult(new Money(55000m));

        Should.Throw<DomainException>(() => new Household(2026, [adult], Enumerable.Repeat(new Child(3, null), 11))).Message.ShouldContain("at most 10 children");
        Should.Throw<DomainException>(() => new Household(2026, [adult], [null!])).Message.ShouldContain("missing");
        Should.Throw<DomainException>(() => new Household(2026, [adult], null!)).Message.ShouldContain("even none");
    }

    [Fact]
    public void Holds_its_annual_rent_when_it_is_known_and_equals_only_a_household_with_the_same()
    {
        var adult = new Adult(new Money(30000m));

        var household = new Household(2026, [adult], [], new Money(18000m));

        household.AnnualRent.ShouldBe(new Money(18000m));
        new Household(2026, [adult]).AnnualRent.ShouldBeNull();
        household.ShouldBe(new Household(2026, [adult], [], new Money(18000m)));
        household.GetHashCode().ShouldBe(new Household(2026, [adult], [], new Money(18000m)).GetHashCode());
        household.ShouldNotBe(new Household(2026, [adult]));
        household.ShouldNotBe(new Household(2026, [adult], [], new Money(18000.01m)));
        new Household(2026, [adult], [], Money.Zero).AnnualRent.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_a_negative_annual_rent()
    {
        Should.Throw<DomainException>(() => new Household(2026, [new Adult(new Money(30000m))], [], new Money(-0.01m))).Message.ShouldContain("rent");
    }

    [Fact]
    public void Holds_its_dwelling_and_equals_only_a_household_with_the_same()
    {
        var adult = new Adult(new Money(30000m));
        var dwelling = new Dwelling(Bedrooms.OneBedroom, "orleans-est", null, false);

        var household = new Household(2026, [adult], [], null, dwelling);

        household.Dwelling.ShouldBe(dwelling);
        household.AnnualRent.ShouldBeNull();
        new Household(2026, [adult]).Dwelling.ShouldBeNull();
        household.ShouldBe(new Household(2026, [adult], [], null, new Dwelling(Bedrooms.OneBedroom, "orleans-est", null, false)));
        household.GetHashCode().ShouldBe(new Household(2026, [adult], [], null, new Dwelling(Bedrooms.OneBedroom, "orleans-est", null, false)).GetHashCode());
        household.ShouldNotBe(new Household(2026, [adult]));
        household.ShouldNotBe(new Household(2026, [adult], [], null, new Dwelling(Bedrooms.OneBedroom, "orleans-est", null, true)));
    }

    [Fact]
    public void Refuses_an_annual_rent_of_its_own_with_a_dwelling()
    {
        Should.Throw<DomainException>(() => new Household(2026, [new Adult(new Money(30000m))], [], new Money(18000m), new Dwelling(Bedrooms.Studio, null, null, false)))
            .Message.ShouldContain("rent of its neighbourhood");
    }

    [Fact]
    public void Holds_its_house_its_persons_and_equals_only_a_household_with_the_same()
    {
        var home = new Home(new Money(750_000m), new Money(475_000m), firstHome: false);
        var household = new Household(2026, [new Adult(new Money(120_000m)), new Adult(Money.Zero)], [new Child(7, null)], home: home);

        household.Home.ShouldBe(home);
        household.Persons.ShouldBe(3);
        household.ShouldBe(new Household(2026, [new Adult(new Money(120_000m)), new Adult(Money.Zero)], [new Child(7, null)], home: new Home(new Money(750_000m), new Money(475_000m), false)));
        household.ShouldNotBe(new Household(2026, [new Adult(new Money(120_000m)), new Adult(Money.Zero)], [new Child(7, null)], home: new Home(new Money(750_000m), new Money(475_000m), true)));
        household.ShouldNotBe(new Household(2026, [new Adult(new Money(120_000m)), new Adult(Money.Zero)], [new Child(7, null)]));
        new Household(2026, new Money(55_000m)).Home.ShouldBeNull();
    }

    [Fact]
    public void Refuses_a_house_with_a_rent_or_a_rented_dwelling()
    {
        var home = new Home(new Money(500_000m), new Money(500_000m), firstHome: true);

        Should.Throw<DomainException>(() => new Household(2026, [new Adult(new Money(55_000m))], [], new Money(18_000m), home: home)).Message.ShouldContain("pays no rent");
        Should.Throw<DomainException>(() => new Household(2026, [new Adult(new Money(55_000m))], [], dwelling: new Dwelling(Bedrooms.Studio, null, null, false), home: home))
            .Message.ShouldContain("pays no rent");
    }

    [Fact]
    public void Holds_its_cars_in_order_and_equals_only_a_household_with_the_same()
    {
        var adult = new Adult(new Money(85000m));
        Car[] cars = [new(15000), new(8000)];

        var household = new Household(2026, [adult], [], null, null, cars);

        household.Cars.ShouldBe(cars);
        household.ShouldBe(new Household(2026, [adult], [], null, null, [new Car(15000), new Car(8000)]));
        household.GetHashCode().ShouldBe(new Household(2026, [adult], [], null, null, [new Car(15000), new Car(8000)]).GetHashCode());
        household.ShouldNotBe(new Household(2026, [adult], [], null, null, [cars[1], cars[0]]));
        household.ShouldNotBe(new Household(2026, [adult]));
        new Household(2026, [adult]).Cars.ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_more_than_two_cars_or_a_missing_one()
    {
        var adult = new Adult(new Money(85000m));

        Should.Throw<DomainException>(() => new Household(2026, [adult], [], null, null, [new Car(1), new Car(2), new Car(3)])).Message.ShouldContain("at most 2 cars, not 3");
        Should.Throw<DomainException>(() => new Household(2026, [adult], [], null, null, [null!])).Message.ShouldContain("missing");
    }

    [Fact]
    public void Uses_public_transit_when_one_of_its_adults_does()
    {
        var walker = new Adult(new Money(85000m), Workplace.Ottawa);
        var rider = new Adult(new Money(55000m), Workplace.Gatineau, new TransitCommute(0));

        new Household(2026, [walker, rider]).UsesTransit.ShouldBeTrue();
        new Household(2026, [walker]).UsesTransit.ShouldBeFalse();
    }
}
