using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Benefits;
using OttawaVsGatineau.Tests.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedBenefitsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Parameters.ShouldBe(ValidParameters);
        value.OttawaValues.ShouldBe(ValidOttawaValues);
        value.OttawaChildrenValues.ShouldBe(ValidOttawaChildrenValues);
        value.OttawaRentValues.ShouldBe(ValidOttawaRentValues);
        value.GatineauValues.ShouldBe(ValidGatineauValues);
        value.GatineauChildrenValues.ShouldBe(ValidGatineauChildrenValues);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_OttawaValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, null!, ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [default!], ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, null!, ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, [default!], ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OttawaRentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, null!, ValidGatineauValues, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OttawaRentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, [default!], ValidGatineauValues, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, null!, ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, [default!], ValidGatineauChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_GatineauChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_GatineauChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, [default!]));
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues)).Message.ShouldContain("the parameters of the benefits");
    }

    [Fact]
    public void Refuses_an_empty_OttawaValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [], ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OttawaChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, [], ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OttawaRentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, [], ValidGatineauValues, ValidGatineauChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_GatineauValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, [], ValidGatineauChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_GatineauChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, [])).Message.ShouldContain("at least one cited value");
    }

    // A valid CitedBenefits, built anew at each call from the valid value of each field below.
    private static CitedBenefits Valid() => Create(ValidParameters, ValidOttawaValues, ValidOttawaChildrenValues, ValidOttawaRentValues, ValidGatineauValues, ValidGatineauChildrenValues);

    private static CitedBenefits Create(BenefitsParameters parameters, IEnumerable<CitedValue> ottawaValues, IEnumerable<CitedValue> ottawaChildrenValues, IEnumerable<CitedValue> ottawaRentValues, IEnumerable<CitedValue> gatineauValues, IEnumerable<CitedValue> gatineauChildrenValues) =>
        new(parameters, ottawaValues, ottawaChildrenValues, ottawaRentValues, gatineauValues, gatineauChildrenValues);

    private static BenefitsParameters ValidParameters => BenefitsSamples.Parameters();
    private static CitedValue[] ValidOttawaValues => [SourcesSamples.CitedValue(0.01m)];
    private static CitedValue[] ValidOttawaChildrenValues => [SourcesSamples.CitedValue(0.02m)];
    private static CitedValue[] ValidOttawaRentValues => [SourcesSamples.CitedValue(0.03m)];
    private static CitedValue[] ValidGatineauValues => [SourcesSamples.CitedValue(0.04m)];
    private static CitedValue[] ValidGatineauChildrenValues => [SourcesSamples.CitedValue(0.05m)];
}
