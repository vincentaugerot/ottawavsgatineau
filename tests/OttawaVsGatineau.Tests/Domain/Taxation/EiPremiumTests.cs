using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class EiPremiumTests
{
    [Fact]
    public void Holds_its_insurable_earnings_and_its_premium_and_equals_another_with_the_same()
    {
        var premium = new EiPremium(Dollars(68900m), Dollars(1123.07m));

        premium.InsurableEarnings.ShouldBe(Dollars(68900m));
        premium.Premium.ShouldBe(Dollars(1123.07m));
        premium.ShouldBe(new EiPremium(Dollars(68900m), Dollars(1123.07m)));
    }

    [Fact]
    public void Traces_its_two_lines_on_line_31200_of_the_t1()
    {
        var trace = new EiPremium(Dollars(68900m), Dollars(1123.07m)).Trace;

        trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("ei.insurable-earnings", "t1", "31200 (case 24 du T4)", Dollars(68900m)),
            ("ei.premium", "t1", "31200 (case 18 du T4)", Dollars(1123.07m)),
        ]);
    }

    [Fact]
    public void Refuses_missing_or_negative_amounts()
    {
        Should.Throw<DomainException>(() => new EiPremium(null!, Dollars(1m)));
        Should.Throw<DomainException>(() => new EiPremium(Dollars(-1m), Dollars(1m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new EiPremium(Dollars(100m), null!));
        Should.Throw<DomainException>(() => new EiPremium(Dollars(100m), Dollars(-1m))).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_a_premium_above_its_insurable_earnings()
    {
        Should.Throw<DomainException>(() => new EiPremium(Dollars(100m), Dollars(100.01m))).Message.ShouldContain("above its insurable earnings");
    }
}
