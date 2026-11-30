using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class QuebecSchoolTaxTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Exemption.ShouldBe(ValidExemption);
        value.Periods.ShouldBe(ValidPeriods);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Periods()
    {
        Should.Throw<DomainException>(() => Create(ValidExemption, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Periods()
    {
        Should.Throw<DomainException>(() => Create(ValidExemption, [default!]));
    }

    [Fact]
    public void Taxes_the_standardized_value_above_the_exemption_at_the_rate_of_each_school_year_for_its_months()
    {
        HomeSamples.SchoolTax().TaxOn(2026, new Money(400_000m)).ShouldBe(new Money(562.50m));
        HomeSamples.SchoolTax().TaxOn(2026, new Money(20_000m)).ShouldBe(Money.Zero);
        new QuebecSchoolTax(new Money(25_000m), [new SchoolTaxPeriod(new EffectivePeriod(2025, 7, 2026, 6), new Rate(0.0008423m)), new SchoolTaxPeriod(new EffectivePeriod(2026, 7, 2027, 6), new Rate(0.0007899m))])
            .TaxOn(2026, new Money(500_000m)).ShouldBe(new Money(387.65m));
    }

    [Fact]
    public void Refuses_a_year_it_does_not_cover_a_negative_exemption_and_school_years_out_of_their_order()
    {
        Should.Throw<DomainException>(() => HomeSamples.SchoolTax().TaxOn(2027, new Money(400_000m))).Message.ShouldContain("every month of 2027");
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidPeriods));
        Should.Throw<DomainException>(() => Create(ValidExemption, [.. ValidPeriods.Reverse()]));
        HomeSamples.SchoolTax().Covers(2026).ShouldBeTrue();
        HomeSamples.SchoolTax().Covers(2027).ShouldBeFalse();
    }

    // A valid QuebecSchoolTax, built anew at each call from the valid value of each field below.
    private static QuebecSchoolTax Valid() => Create(ValidExemption, ValidPeriods);

    private static QuebecSchoolTax Create(Money exemption, IEnumerable<SchoolTaxPeriod> periods) =>
        new(exemption, periods);

    private static Money ValidExemption => new(25_000m);
    private static SchoolTaxPeriod[] ValidPeriods => [.. HomeSamples.SchoolTax().Periods];
}
