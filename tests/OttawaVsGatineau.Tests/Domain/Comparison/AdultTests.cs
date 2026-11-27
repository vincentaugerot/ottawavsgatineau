using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class AdultTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new Adult(new Money(85000m), Workplace.Ottawa);

        value.EmploymentIncome.ShouldBe(new Money(85000m));
        value.Workplace.ShouldBe(Workplace.Ottawa);
        value.ShouldBe(new Adult(new Money(85000m), Workplace.Ottawa));
        value.ShouldNotBe(new Adult(new Money(85000m), Workplace.Gatineau));
    }

    [Fact]
    public void Has_no_workplace_when_none_is_known()
    {
        new Adult(new Money(85000m)).Workplace.ShouldBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1000000)]
    public void Accepts_an_income_from_zero_to_the_maximum(decimal income)
    {
        new Adult(new Money(income)).EmploymentIncome.ShouldBe(new Money(income));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000.01)]
    public void Refuses_an_income_outside_zero_to_the_maximum(decimal income)
    {
        Should.Throw<DomainException>(() => new Adult(new Money(income))).Message.ShouldContain("is not between");
    }

    [Fact]
    public void Refuses_a_missing_income()
    {
        Should.Throw<DomainException>(() => new Adult(null!)).Message.ShouldContain("employment income");
    }

    [Fact]
    public void Refuses_a_workplace_that_is_neither_ottawa_nor_gatineau()
    {
        Should.Throw<DomainException>(() => new Adult(new Money(85000m), (Workplace)3)).Message.ShouldContain("neither Ottawa nor Gatineau");
    }

    [Fact]
    public void Holds_its_public_transit_and_equals_only_an_adult_with_the_same()
    {
        var adult = new Adult(new Money(55000m), Workplace.Ottawa, new TransitCommute(2));

        adult.Transit.ShouldBe(new TransitCommute(2));
        adult.ShouldBe(new Adult(new Money(55000m), Workplace.Ottawa, new TransitCommute(2)));
        adult.ShouldNotBe(new Adult(new Money(55000m), Workplace.Ottawa, new TransitCommute(3)));
        adult.ShouldNotBe(new Adult(new Money(55000m), Workplace.Ottawa));
        new Adult(new Money(55000m), Workplace.Ottawa).Transit.ShouldBeNull();
    }

    [Fact]
    public void Refuses_public_transit_without_a_workplace()
    {
        Should.Throw<DomainException>(() => new Adult(new Money(55000m), null, new TransitCommute(2))).Message.ShouldContain("needs its workplace");
    }
}
