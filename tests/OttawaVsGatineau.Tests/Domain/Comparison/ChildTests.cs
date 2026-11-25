using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class ChildTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new Child(3, new ChildcareNeed(5, true, null));

        value.Age.ShouldBe(3);
        value.Childcare.ShouldBe(new ChildcareNeed(5, true, null));
        value.ShouldBe(new Child(3, new ChildcareNeed(5, true, null)));
        new Child(17, null).Childcare.ShouldBeNull();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(18)]
    public void Refuses_an_age_outside_0_to_17(int age)
    {
        Should.Throw<DomainException>(() => new Child(age, null)).Message.ShouldContain("between 0 and 17");
    }

    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    public void Refuses_days_of_care_for_a_child_of_6_or_older(int age)
    {
        Should.Throw<DomainException>(() => new Child(age, new ChildcareNeed(5, true, null))).Message.ShouldContain("goes to school");
    }

    [Fact]
    public void Gives_days_of_care_to_a_child_of_0_to_5()
    {
        new Child(0, new ChildcareNeed(5, true, null)).Childcare.ShouldNotBeNull();
        new Child(5, new ChildcareNeed(2, true, null)).Childcare!.DaysPerWeek.ShouldBe(2);
    }
}
