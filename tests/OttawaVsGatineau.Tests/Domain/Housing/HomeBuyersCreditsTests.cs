using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HomeBuyersCreditsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.FederalAmount.ShouldBe(ValidFederalAmount);
        value.FederalRate.ShouldBe(ValidFederalRate);
        value.QuebecAbatementRate.ShouldBe(ValidQuebecAbatementRate);
        value.QuebecAmount.ShouldBe(ValidQuebecAmount);
        value.QuebecRate.ShouldBe(ValidQuebecRate);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Gives_each_credit_its_amount_at_its_rate_at_most_the_tax_it_lowers_and_in_Quebec_less_the_abatement()
    {
        Valid().FederalCreditOf(new Money(4_000m)).ShouldBe(new Money(1_500m));
        Valid().FederalCreditOf(new Money(900m)).ShouldBe(new Money(900m));
        Valid().FederalCreditInQuebecOf(new Money(4_000m)).ShouldBe(new Money(1_252.50m));
        Valid().FederalCreditInQuebecOf(Money.Zero).ShouldBe(Money.Zero);
        Valid().QuebecCreditOf(new Money(4_000m)).ShouldBe(new Money(1_400m));
        Valid().QuebecCreditOf(new Money(100m)).ShouldBe(new Money(100m));
        new HomeBuyersCredits(new Money(10_000m), new Rate(0.14m), new Rate(0.165m), ValidQuebecAmount, ValidQuebecRate).FederalCreditInQuebecOf(new Money(4_599.14m))
            .ShouldBe(new Money(1_169m));
    }

    [Fact]
    public void Refuses_negative_amounts_and_missing_rates()
    {
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidFederalRate, ValidQuebecAbatementRate, ValidQuebecAmount, ValidQuebecRate));
        Should.Throw<DomainException>(() => Create(ValidFederalAmount, null!, ValidQuebecAbatementRate, ValidQuebecAmount, ValidQuebecRate));
        Should.Throw<DomainException>(() => Create(ValidFederalAmount, ValidFederalRate, ValidQuebecAbatementRate, ValidQuebecAmount, null!));
        Should.Throw<DomainException>(() => Valid().FederalCreditOf(new Money(-1m)));
        Should.Throw<DomainException>(() => Valid().QuebecCreditOf(null!));
    }

    // A valid HomeBuyersCredits, built anew at each call from the valid value of each field below.
    private static HomeBuyersCredits Valid() => Create(ValidFederalAmount, ValidFederalRate, ValidQuebecAbatementRate, ValidQuebecAmount, ValidQuebecRate);

    private static HomeBuyersCredits Create(Money federalAmount, Rate federalRate, Rate quebecAbatementRate, Money quebecAmount, Rate quebecRate) =>
        new(federalAmount, federalRate, quebecAbatementRate, quebecAmount, quebecRate);

    private static Money ValidFederalAmount => new(10_000m);
    private static Rate ValidFederalRate => new(0.15m);
    private static Rate ValidQuebecAbatementRate => new(0.165m);
    private static Money ValidQuebecAmount => new(10_000m);
    private static Rate ValidQuebecRate => new(0.14m);
}
