using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class QuebecReducedContributionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = QuebecContribution();

        value.DailyRate.ShouldBe(Dollars(10m));
        value.MaximumDaysPerYear.ShouldBe(261);
        value.ShouldBe(QuebecContribution());
    }

    [Fact]
    public void Refuses_a_daily_rate_that_is_not_positive_and_days_outside_a_year()
    {
        Should.Throw<DomainException>(() => new QuebecReducedContribution(Money.Zero, 261)).Message.ShouldContain("daily rate");
        Should.Throw<DomainException>(() => new QuebecReducedContribution(null!, 261)).Message.ShouldContain("daily rate");
        Should.Throw<DomainException>(() => new QuebecReducedContribution(Dollars(10m), 0)).Message.ShouldContain("between 1 and 366");
        Should.Throw<DomainException>(() => new QuebecReducedContribution(Dollars(10m), 367)).Message.ShouldContain("between 1 and 366");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(156, 1560)]
    [InlineData(261, 2610)]
    [InlineData(262, 2610)]
    public void Charges_the_daily_rate_for_each_day_up_to_the_days_of_a_year(int days, decimal expected)
    {
        QuebecContribution().FeesFor(days).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_negative_days()
    {
        Should.Throw<DomainException>(() => QuebecContribution().FeesFor(-1)).Message.ShouldContain("negative");
    }
}
