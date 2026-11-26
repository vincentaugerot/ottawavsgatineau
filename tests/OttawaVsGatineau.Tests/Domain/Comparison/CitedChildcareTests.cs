using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Childcare;
using OttawaVsGatineau.Tests.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedChildcareTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Parameters.ShouldBe(ValidParameters);
        value.FederalValues.ShouldBe(ValidFederalValues);
        value.OttawaValues.ShouldBe(ValidOttawaValues);
        value.GatineauValues.ShouldBe(ValidGatineauValues);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_FederalValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, null!, ValidOttawaValues, ValidGatineauValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_FederalValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [default!], ValidOttawaValues, ValidGatineauValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidFederalValues, null!, ValidGatineauValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidFederalValues, [default!], ValidGatineauValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidFederalValues, ValidOttawaValues, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidFederalValues, ValidOttawaValues, [default!]));
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidFederalValues, ValidOttawaValues, ValidGatineauValues)).Message.ShouldContain("the parameters of the childcare");
    }

    [Fact]
    public void Refuses_an_empty_FederalValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [], ValidOttawaValues, ValidGatineauValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OttawaValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidFederalValues, [], ValidGatineauValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_GatineauValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidFederalValues, ValidOttawaValues, [])).Message.ShouldContain("at least one cited value");
    }

    // A valid CitedChildcare, built anew at each call from the valid value of each field below.
    private static CitedChildcare Valid() => Create(ValidParameters, ValidFederalValues, ValidOttawaValues, ValidGatineauValues);

    private static CitedChildcare Create(ChildcareParameters parameters, IEnumerable<CitedValue> federalValues, IEnumerable<CitedValue> ottawaValues, IEnumerable<CitedValue> gatineauValues) =>
        new(parameters, federalValues, ottawaValues, gatineauValues);

    private static ChildcareParameters ValidParameters => ChildcareSamples.Parameters();
    private static CitedValue[] ValidFederalValues => [SourcesSamples.CitedValue(0.01m)];
    private static CitedValue[] ValidOttawaValues => [SourcesSamples.CitedValue(0.02m)];
    private static CitedValue[] ValidGatineauValues => [SourcesSamples.CitedValue(0.03m)];
}
