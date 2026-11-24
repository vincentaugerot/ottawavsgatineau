using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class LowIncomeTaxCreditTests
{
    [Fact]
    public void Holds_its_values_and_equals_another_with_the_same()
    {
        var credit = LowIncomeTaxCredit();

        credit.Maximum.ShouldBe(Dollars(800m));
        credit.EmploymentIncomeRate.ShouldBe(new Rate(0.05m));
        credit.ReductionRate.ShouldBe(new Rate(0.05m));
        credit.IndividualThreshold.ShouldBe(Dollars(30000m));
        credit.FamilyThreshold.ShouldBe(Dollars(60000m));
        credit.ShouldBe(LowIncomeTaxCredit());
        credit.ShouldNotBe(new LowIncomeTaxCredit(Dollars(875m), new Rate(0.05m), new Rate(0.05m), Dollars(30000m), Dollars(60000m)));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_maximum_and_missing_rates()
    {
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(-1m), new Rate(0.05m), new Rate(0.05m), Dollars(30000m), Dollars(60000m)));
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(null!, new Rate(0.05m), new Rate(0.05m), Dollars(30000m), Dollars(60000m)));
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(800m), null!, new Rate(0.05m), Dollars(30000m), Dollars(60000m)));
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(800m), new Rate(0.05m), null!, Dollars(30000m), Dollars(60000m)));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_individual_threshold_and_a_family_threshold_below_it()
    {
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(800m), new Rate(0.05m), new Rate(0.05m), Dollars(-1m), Dollars(60000m)));
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(800m), new Rate(0.05m), new Rate(0.05m), null!, Dollars(60000m)));
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(800m), new Rate(0.05m), new Rate(0.05m), Dollars(30000m), Dollars(29999.99m)));
        Should.Throw<DomainException>(() => new LowIncomeTaxCredit(Dollars(800m), new Rate(0.05m), new Rate(0.05m), Dollars(30000m), null!));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10000, 500)]
    [InlineData(10000.10, 500.01)]
    [InlineData(16000, 800)]
    [InlineData(100000, 800)]
    public void Allows_the_lesser_of_its_maximum_and_its_rate_of_the_employment_income(decimal income, decimal expected)
    {
        LowIncomeTaxCredit().MaximumFor(Dollars(income)).ShouldBe(Dollars(expected));
    }

    [Theory]
    [InlineData(20000, 0)]
    [InlineData(30000, 0)]
    [InlineData(40000, 500)]
    [InlineData(30000.10, 0.01)]
    public void Reduces_by_its_rate_of_the_adjusted_net_income_above_the_individual_threshold(decimal income, decimal expected)
    {
        LowIncomeTaxCredit().ReductionFor(Dollars(income)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_employment_income_and_a_missing_adjusted_net_income()
    {
        Should.Throw<DomainException>(() => LowIncomeTaxCredit().MaximumFor(Dollars(-1m)));
        Should.Throw<DomainException>(() => LowIncomeTaxCredit().MaximumFor(null!));
        Should.Throw<DomainException>(() => LowIncomeTaxCredit().ReductionFor(null!));
    }
}
