using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedHomeTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.OttawaPropertyValues.ShouldBe(ValidOttawaPropertyValues);
        value.GatineauPropertyValues.ShouldBe(ValidGatineauPropertyValues);
        value.OttawaEnergyValues.ShouldBe(ValidOttawaEnergyValues);
        value.GatineauEnergyValues.ShouldBe(ValidGatineauEnergyValues);
        value.OttawaPurchaseValues.ShouldBe(ValidOttawaPurchaseValues);
        value.GatineauPurchaseValues.ShouldBe(ValidGatineauPurchaseValues);
        value.OttawaFirstHomeValues.ShouldBe(ValidOttawaFirstHomeValues);
        value.GatineauFirstHomeValues.ShouldBe(ValidGatineauFirstHomeValues);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_OttawaPropertyValues()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaPropertyValues()
    {
        Should.Throw<DomainException>(() => Create([default!], ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauPropertyValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, null!, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauPropertyValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, [default!], ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaEnergyValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, null!, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaEnergyValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, [default!], ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauEnergyValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, null!, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauEnergyValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, [default!], ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaPurchaseValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, null!, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaPurchaseValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, [default!], ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauPurchaseValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, null!, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauPurchaseValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, [default!], ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaFirstHomeValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, null!, ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaFirstHomeValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, [default!], ValidGatineauFirstHomeValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauFirstHomeValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauFirstHomeValues()
    {
        Should.Throw<DomainException>(() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, [default!]));
    }

    // A valid CitedHome, built anew at each call from the valid value of each field below.
    private static CitedHome Valid() => Create(ValidOttawaPropertyValues, ValidGatineauPropertyValues, ValidOttawaEnergyValues, ValidGatineauEnergyValues, ValidOttawaPurchaseValues, ValidGatineauPurchaseValues, ValidOttawaFirstHomeValues, ValidGatineauFirstHomeValues);

    private static CitedHome Create(IEnumerable<CitedValue> ottawaPropertyValues, IEnumerable<CitedValue> gatineauPropertyValues, IEnumerable<CitedValue> ottawaEnergyValues, IEnumerable<CitedValue> gatineauEnergyValues, IEnumerable<CitedValue> ottawaPurchaseValues, IEnumerable<CitedValue> gatineauPurchaseValues, IEnumerable<CitedValue> ottawaFirstHomeValues, IEnumerable<CitedValue> gatineauFirstHomeValues) =>
        new(ottawaPropertyValues, gatineauPropertyValues, ottawaEnergyValues, gatineauEnergyValues, ottawaPurchaseValues, gatineauPurchaseValues, ottawaFirstHomeValues, gatineauFirstHomeValues);

    private static CitedValue[] ValidOttawaPropertyValues => [SourcesSamples.CitedValue(0.01m)];
    private static CitedValue[] ValidGatineauPropertyValues => [SourcesSamples.CitedValue(0.02m)];
    private static CitedValue[] ValidOttawaEnergyValues => [SourcesSamples.CitedValue(0.03m)];
    private static CitedValue[] ValidGatineauEnergyValues => [SourcesSamples.CitedValue(0.04m)];
    private static CitedValue[] ValidOttawaPurchaseValues => [SourcesSamples.CitedValue(0.05m)];
    private static CitedValue[] ValidGatineauPurchaseValues => [SourcesSamples.CitedValue(0.06m)];
    private static CitedValue[] ValidOttawaFirstHomeValues => [SourcesSamples.CitedValue(0.07m)];
    private static CitedValue[] ValidGatineauFirstHomeValues => [SourcesSamples.CitedValue(0.08m)];
}
