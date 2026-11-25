using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class InstalmentScheduleTests
{
    [Fact]
    public void Holds_its_threshold_and_its_due_dates()
    {
        var instalments = Instalments();

        instalments.Threshold.ShouldBe(Dollars(1800m));
        instalments.DueDates.ShouldBe([new DateOnly(2026, 3, 15), new DateOnly(2026, 6, 15), new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 15)]);
        instalments.ShouldBe(Instalments());
        instalments.ShouldNotBe(Instalments(threshold: 3000m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_threshold()
    {
        Should.Throw<DomainException>(() => new InstalmentSchedule(null!, DueDates())).Message.ShouldContain("threshold");
        Should.Throw<DomainException>(() => Instalments(threshold: -1m)).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_missing_due_dates_none_and_dates_out_of_order_or_of_two_years()
    {
        Should.Throw<DomainException>(() => new InstalmentSchedule(Dollars(1800m), null!)).Message.ShouldContain("due dates");
        Should.Throw<DomainException>(() => new InstalmentSchedule(Dollars(1800m), [])).Message.ShouldContain("one due date");
        Should.Throw<DomainException>(() => new InstalmentSchedule(Dollars(1800m), [new DateOnly(2026, 6, 15), new DateOnly(2026, 3, 15)])).Message.ShouldContain("not after");
        Should.Throw<DomainException>(() => new InstalmentSchedule(Dollars(1800m), [new DateOnly(2026, 3, 15), new DateOnly(2026, 3, 15)])).Message.ShouldContain("not after");
        Should.Throw<DomainException>(() => new InstalmentSchedule(Dollars(1800m), [new DateOnly(2026, 12, 15), new DateOnly(2027, 3, 15)])).Message.ShouldContain("same year");
    }

    // TP-1026, line 52: line 51 divided by 4, rounded to the cent, when it is above the threshold.
    [Theory]
    [InlineData(3292.07, 823.02, 3292.08)]
    [InlineData(1800.01, 450.00, 1800.00)]
    [InlineData(1800, 0, 0)]
    [InlineData(-29.76, 0, 0)]
    public void Gives_each_instalment_its_quarter_of_a_net_tax_above_the_threshold_and_none_otherwise(decimal netTax, decimal each, decimal total)
    {
        var instalments = Instalments();

        instalments.AreRequiredFor(Dollars(netTax)).ShouldBe(each > 0);
        instalments.EachFor(Dollars(netTax)).ShouldBe(Dollars(each));
        instalments.TotalFor(Dollars(netTax)).ShouldBe(Dollars(total));
    }

    [Fact]
    public void Refuses_a_missing_net_tax()
    {
        Should.Throw<DomainException>(() => Instalments().EachFor(null!));
    }
}
