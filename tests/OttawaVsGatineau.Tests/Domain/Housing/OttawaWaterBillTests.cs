using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OttawaWaterBillTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.FixedCharges.ShouldBe(ValidFixedCharges);
        value.ConsumptionCharges.ShouldBe(ValidConsumptionCharges);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Totals_its_charges_and_traces_them_under_the_lines_of_the_cases()
    {
        Valid().Total.ShouldBe(new Money(770.40m));
        Valid().Trace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
            [(OttawaWaterBill.FixedChargesLine, ValidFixedCharges), (OttawaWaterBill.ConsumptionChargesLine, ValidConsumptionCharges)]);
    }

    [Fact]
    public void Refuses_negative_or_missing_charges()
    {
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidConsumptionCharges));
        Should.Throw<DomainException>(() => Create(ValidFixedCharges, null!));
    }

    // A valid OttawaWaterBill, built anew at each call from the valid value of each field below.
    private static OttawaWaterBill Valid() => Create(ValidFixedCharges, ValidConsumptionCharges);

    private static OttawaWaterBill Create(Money fixedCharges, Money consumptionCharges) =>
        new(fixedCharges, consumptionCharges);

    private static Money ValidFixedCharges => new(658.80m);
    private static Money ValidConsumptionCharges => new(111.60m);
}
