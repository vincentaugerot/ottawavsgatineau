using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedTransportationTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Parameters.ShouldBe(ValidParameters);
        value.OttawaCarValues.ShouldBe(ValidOttawaCarValues);
        value.GatineauCarValues.ShouldBe(ValidGatineauCarValues);
        value.OttawaTransitValues.ShouldBe(ValidOttawaTransitValues);
        value.GatineauTransitValues.ShouldBe(ValidGatineauTransitValues);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_OttawaCarValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, null!, ValidGatineauCarValues, ValidOttawaTransitValues, ValidGatineauTransitValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaCarValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [default!], ValidGatineauCarValues, ValidOttawaTransitValues, ValidGatineauTransitValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauCarValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, null!, ValidOttawaTransitValues, ValidGatineauTransitValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauCarValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, [default!], ValidOttawaTransitValues, ValidGatineauTransitValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaTransitValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, null!, ValidGatineauTransitValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaTransitValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, [default!], ValidGatineauTransitValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauTransitValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, ValidOttawaTransitValues, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauTransitValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, ValidOttawaTransitValues, [default!]));
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidOttawaCarValues, ValidGatineauCarValues, ValidOttawaTransitValues, ValidGatineauTransitValues))
            .Message.ShouldContain("parameters of the transportation");
    }

    [Fact]
    public void Refuses_an_empty_list_of_cited_values_naming_its_line_and_side()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [], ValidGatineauCarValues, ValidOttawaTransitValues, ValidGatineauTransitValues))
            .Message.ShouldContain("the cars in Ottawa");
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, [], ValidOttawaTransitValues, ValidGatineauTransitValues))
            .Message.ShouldContain("the cars in Gatineau");
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, [], ValidGatineauTransitValues))
            .Message.ShouldContain("OC Transpo");
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, ValidOttawaTransitValues, []))
            .Message.ShouldContain("the STO");
    }

    // A valid CitedTransportation, built anew at each call from the valid value of each field below.
    private static CitedTransportation Valid() => Create(ValidParameters, ValidOttawaCarValues, ValidGatineauCarValues, ValidOttawaTransitValues, ValidGatineauTransitValues);

    private static CitedTransportation Create(TransportationParameters parameters, IEnumerable<CitedValue> ottawaCarValues, IEnumerable<CitedValue> gatineauCarValues, IEnumerable<CitedValue> ottawaTransitValues, IEnumerable<CitedValue> gatineauTransitValues) =>
        new(parameters, ottawaCarValues, gatineauCarValues, ottawaTransitValues, gatineauTransitValues);

    private static TransportationParameters ValidParameters => TransportationSamples.Parameters();
    private static CitedValue[] ValidOttawaCarValues => [ComparisonSamples.OttawaCarValue];
    private static CitedValue[] ValidGatineauCarValues => [ComparisonSamples.GatineauCarValue];
    private static CitedValue[] ValidOttawaTransitValues => [ComparisonSamples.OttawaTransitValue];
    private static CitedValue[] ValidGatineauTransitValues => [ComparisonSamples.GatineauTransitValue];
}
