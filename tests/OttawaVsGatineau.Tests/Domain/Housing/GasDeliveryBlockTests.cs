using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class GasDeliveryBlockTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new GasDeliveryBlock(30m, 0.10m);

        value.UpTo.ShouldBe(30m);
        value.Price.ShouldBe(0.10m);
        value.ShouldBe(new GasDeliveryBlock(30m, 0.10m));
        new GasDeliveryBlock(null, 0.05m).UpTo.ShouldBeNull();
    }

    [Fact]
    public void Refuses_a_ceiling_not_above_zero_and_a_negative_price()
    {
        Should.Throw<DomainException>(() => new GasDeliveryBlock(0m, 0.10m)).Message.ShouldContain("ceiling");
        Should.Throw<DomainException>(() => new GasDeliveryBlock(30m, -0.10m)).Message.ShouldContain("negative");
    }
}
