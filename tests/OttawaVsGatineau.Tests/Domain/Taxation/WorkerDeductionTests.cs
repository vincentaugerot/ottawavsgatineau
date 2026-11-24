using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class WorkerDeductionTests
{
    [Fact]
    public void Holds_its_rate_and_its_maximum()
    {
        var deduction = WorkerDeduction();

        deduction.Rate.ShouldBe(new Rate(0.05m));
        deduction.Maximum.ShouldBe(Dollars(1000m));
        deduction.ShouldBe(WorkerDeduction());
        deduction.ShouldNotBe(new WorkerDeduction(new Rate(0.05m), Dollars(1001m)));
    }

    [Fact]
    public void Refuses_a_missing_rate_and_a_missing_or_negative_maximum()
    {
        Should.Throw<DomainException>(() => new WorkerDeduction(null!, Dollars(1000m))).Message.ShouldContain("rate");
        Should.Throw<DomainException>(() => new WorkerDeduction(new Rate(0.05m), null!)).Message.ShouldContain("maximum");
        Should.Throw<DomainException>(() => new WorkerDeduction(new Rate(0.05m), Dollars(-1m))).Message.ShouldContain("negative");
    }

    [Theory]
    [InlineData(10000, 500)]
    [InlineData(20000, 1000)]
    [InlineData(30000, 1000)]
    [InlineData(0, 0)]
    [InlineData(100.10, 5.01)]
    public void Gives_its_rate_of_the_work_income_up_to_its_maximum_its_cent_half_up(decimal income, decimal deduction)
    {
        WorkerDeduction().For(Dollars(income)).ShouldBe(Dollars(deduction));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_work_income()
    {
        Should.Throw<DomainException>(() => WorkerDeduction().For(null!));
        Should.Throw<DomainException>(() => WorkerDeduction().For(Dollars(-1m))).Message.ShouldContain("negative");
    }
}
