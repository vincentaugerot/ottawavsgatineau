using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedTaxationTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Parameters.ShouldBe(ValidParameters);
        value.OntarioResidentValues.ShouldBe(ValidOntarioResidentValues);
        value.QuebecResidentValues.ShouldBe(ValidQuebecResidentValues);
        value.QuebecCommuterValues.ShouldBe(ValidQuebecCommuterValues);
        value.OntarioCommuterValues.ShouldBe(ValidOntarioCommuterValues);
        value.QuebecCommuterCashFlowValues.ShouldBe(ValidQuebecCommuterCashFlowValues);
        value.OntarioCommuterCashFlowValues.ShouldBe(ValidOntarioCommuterCashFlowValues);
        value.OntarioCoupleValues.ShouldBe(ValidOntarioCoupleValues);
        value.QuebecCoupleValues.ShouldBe(ValidQuebecCoupleValues);
        value.OntarioSingleParentValues.ShouldBe(ValidOntarioSingleParentValues);
        value.QuebecSingleParentValues.ShouldBe(ValidQuebecSingleParentValues);
        value.OntarioChildrenValues.ShouldBe(ValidOntarioChildrenValues);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_OntarioResidentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, null!, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OntarioResidentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [default!], ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_QuebecResidentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, null!, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_QuebecResidentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, [default!], ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_QuebecCommuterValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, null!, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_QuebecCommuterValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, [default!], ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OntarioCommuterValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, null!, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OntarioCommuterValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, [default!], ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_QuebecCommuterCashFlowValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, null!, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_QuebecCommuterCashFlowValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, [default!], ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OntarioCommuterCashFlowValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, null!, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OntarioCommuterCashFlowValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, [default!], ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OntarioCoupleValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, null!, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OntarioCoupleValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, [default!], ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_QuebecCoupleValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, null!, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_QuebecCoupleValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, [default!], ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OntarioSingleParentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, null!, ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OntarioSingleParentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, [default!], ValidQuebecSingleParentValues, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_QuebecSingleParentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, null!, ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_value_in_QuebecSingleParentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, [default!], ValidOntarioChildrenValues));
    }

    [Fact]
    public void Refuses_a_missing_OntarioChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OntarioChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, [default!]));
    }

    [Fact]
    public void Refuses_missing_parameters()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("the parameters of the taxes and contributions");
    }

    [Fact]
    public void Refuses_an_empty_OntarioResidentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, [], ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_QuebecResidentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, [], ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_QuebecCommuterValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, [], ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OntarioCommuterValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, [], ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_QuebecCommuterCashFlowValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, [], ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OntarioCommuterCashFlowValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, [], ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OntarioCoupleValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, [], ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_QuebecCoupleValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, [], ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OntarioSingleParentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, [], ValidQuebecSingleParentValues, ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_QuebecSingleParentValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, [], ValidOntarioChildrenValues)).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Refuses_an_empty_OntarioChildrenValues()
    {
        Should.Throw<DomainException>(() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, [])).Message.ShouldContain("at least one cited value");
    }

    [Fact]
    public void Holds_the_cited_values_of_the_sales_taxes_it_is_built_with()
    {
        var value = Valid();

        value.SalesTaxBasketValues.ShouldBe(ValidSalesTaxBasketValues);
        value.OttawaSalesTaxValues.ShouldBe(ValidOttawaSalesTaxValues);
        value.GatineauSalesTaxValues.ShouldBe(ValidGatineauSalesTaxValues);
        value.ShouldNotBe(Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues, ottawaSalesTaxValues: [SourcesSamples.CitedValue(0.15m)]));
    }

    [Fact]
    public void Refuses_missing_or_empty_lists_of_the_sales_taxes()
    {
        foreach (var create in new Func<CitedTaxation>[]
                 {
                     () => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues, salesTaxBasketValues: []),
                     () => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues, salesTaxBasketValues: [default!]),
                     () => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues, ottawaSalesTaxValues: []),
                     () => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues, gatineauSalesTaxValues: []),
                 })
        {
            Should.Throw<DomainException>(create);
        }
    }

    [Fact]
    public void Gives_the_cited_values_of_the_basket_that_a_basket_reads()
    {
        // Halfway between the quintiles 2 and 3, without children: those of every basket and of the quintile 3.
        Valid().BasketValuesOf(SalesTaxSamples.HalfwayBasket()).ShouldBe([SourcesSamples.CitedValue(157.1m), SourcesSamples.CitedValue(36000m)]);
    }

    // A valid CitedTaxation, built anew at each call from the valid value of each field below.
    private static CitedTaxation Valid() => Create(ValidParameters, ValidOntarioResidentValues, ValidQuebecResidentValues, ValidQuebecCommuterValues, ValidOntarioCommuterValues, ValidQuebecCommuterCashFlowValues, ValidOntarioCommuterCashFlowValues, ValidOntarioCoupleValues, ValidQuebecCoupleValues, ValidOntarioSingleParentValues, ValidQuebecSingleParentValues, ValidOntarioChildrenValues);

    private static CitedTaxation Create(TaxationParameters parameters, IEnumerable<CitedValue> ontarioResidentValues, IEnumerable<CitedValue> quebecResidentValues, IEnumerable<CitedValue> quebecCommuterValues, IEnumerable<CitedValue> ontarioCommuterValues, IEnumerable<CitedValue> quebecCommuterCashFlowValues, IEnumerable<CitedValue> ontarioCommuterCashFlowValues, IEnumerable<CitedValue> ontarioCoupleValues, IEnumerable<CitedValue> quebecCoupleValues, IEnumerable<CitedValue> ontarioSingleParentValues, IEnumerable<CitedValue> quebecSingleParentValues, IEnumerable<CitedValue> ontarioChildrenValues, IEnumerable<CitedBasketValue>? salesTaxBasketValues = null, IEnumerable<CitedValue>? ottawaSalesTaxValues = null, IEnumerable<CitedValue>? gatineauSalesTaxValues = null) =>
        new(parameters, ontarioResidentValues, quebecResidentValues, quebecCommuterValues, ontarioCommuterValues, quebecCommuterCashFlowValues, ontarioCommuterCashFlowValues, ontarioCoupleValues, quebecCoupleValues, ontarioSingleParentValues, quebecSingleParentValues, ontarioChildrenValues, salesTaxBasketValues ?? ValidSalesTaxBasketValues, ottawaSalesTaxValues ?? ValidOttawaSalesTaxValues, gatineauSalesTaxValues ?? ValidGatineauSalesTaxValues);

    private static TaxationParameters ValidParameters => TaxationSamples.Parameters();
    private static CitedValue[] ValidOntarioResidentValues => [SourcesSamples.CitedValue(0.01m)];
    private static CitedValue[] ValidQuebecResidentValues => [SourcesSamples.CitedValue(0.02m)];
    private static CitedValue[] ValidQuebecCommuterValues => [SourcesSamples.CitedValue(0.03m)];
    private static CitedValue[] ValidOntarioCommuterValues => [SourcesSamples.CitedValue(0.04m)];
    private static CitedValue[] ValidQuebecCommuterCashFlowValues => [SourcesSamples.CitedValue(0.05m)];
    private static CitedValue[] ValidOntarioCommuterCashFlowValues => [SourcesSamples.CitedValue(0.06m)];
    private static CitedValue[] ValidOntarioCoupleValues => [SourcesSamples.CitedValue(0.07m)];
    private static CitedValue[] ValidQuebecCoupleValues => [SourcesSamples.CitedValue(0.08m)];
    private static CitedValue[] ValidOntarioSingleParentValues => [SourcesSamples.CitedValue(0.09m)];
    private static CitedValue[] ValidQuebecSingleParentValues => [SourcesSamples.CitedValue(0.10m)];
    private static CitedValue[] ValidOntarioChildrenValues => [SourcesSamples.CitedValue(0.11m)];
    private static CitedBasketValue[] ValidSalesTaxBasketValues =>
    [
        new(null, null, null, SourcesSamples.CitedValue(157.1m)),
        new(3, null, null, SourcesSamples.CitedValue(36000m)),
        new(4, null, null, SourcesSamples.CitedValue(48000m)),
        new(null, BasketHousehold.CoupleWithChildren, BasketCategory.Toys, SourcesSamples.CitedValue(300m)),
    ];
    private static CitedValue[] ValidOttawaSalesTaxValues => [SourcesSamples.CitedValue(0.13m)];
    private static CitedValue[] ValidGatineauSalesTaxValues => [SourcesSamples.CitedValue(0.09975m)];
}
