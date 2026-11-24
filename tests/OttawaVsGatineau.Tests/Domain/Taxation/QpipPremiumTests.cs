using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QpipPremiumTests
{
    [Fact]
    public void Holds_its_insurable_earnings_and_its_premium_and_equals_another_with_the_same()
    {
        var premium = new QpipPremium(Dollars(103000m), Dollars(442.90m));

        premium.InsurableEarnings.ShouldBe(Dollars(103000m));
        premium.Premium.ShouldBe(Dollars(442.90m));
        premium.ShouldBe(new QpipPremium(Dollars(103000m), Dollars(442.90m)));
        premium.ShouldNotBe(new QpipPremium(Dollars(103000m), Dollars(442.91m)));
    }

    [Fact]
    public void Traces_its_two_lines_on_line_31205_of_the_t1()
    {
        var trace = new QpipPremium(Dollars(103000m), Dollars(442.90m)).Trace;

        trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("qpip.insurable-earnings", "t1", "31205 (case 56 du T4)", Dollars(103000m)),
            ("qpip.premium", "t1", "31205 (case 55 du T4)", Dollars(442.90m)),
        ]);
    }

    [Fact]
    public void Refuses_missing_or_negative_amounts()
    {
        Should.Throw<DomainException>(() => new QpipPremium(null!, Dollars(1m)));
        Should.Throw<DomainException>(() => new QpipPremium(Dollars(-1m), Dollars(1m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new QpipPremium(Dollars(100m), null!));
        Should.Throw<DomainException>(() => new QpipPremium(Dollars(100m), Dollars(-1m))).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_a_premium_above_its_insurable_earnings()
    {
        Should.Throw<DomainException>(() => new QpipPremium(Dollars(100m), Dollars(100.01m))).Message.ShouldContain("above its insurable earnings");
    }
}
