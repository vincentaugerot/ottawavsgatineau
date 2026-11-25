using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class ComputationTraceTests
{
    [Fact]
    public void Holds_its_steps_in_order_and_equals_another_with_the_same_steps_in_the_same_order()
    {
        var trace = new ComputationTrace([Step("cpp.base", 1311.75m), Step("ei.premium", 489m)]);

        trace.Steps.Select(step => step.LineId).ShouldBe(["cpp.base", "ei.premium"]);
        trace.ShouldBe(new ComputationTrace([Step("cpp.base", 1311.75m), Step("ei.premium", 489m)]));
        trace.GetHashCode().ShouldBe(new ComputationTrace([Step("cpp.base", 1311.75m), Step("ei.premium", 489m)]).GetHashCode());
        trace.ShouldNotBe(new ComputationTrace([Step("ei.premium", 489m), Step("cpp.base", 1311.75m)]));
        trace.ShouldNotBe(new ComputationTrace([Step("cpp.base", 1311.75m)]));
    }

    [Fact]
    public void Finds_a_step_by_its_line()
    {
        var trace = new ComputationTrace([Step("cpp.base", 1311.75m), Step("ei.premium", 489m)]);

        trace.Step("ei.premium").Amount.ShouldBe(new Money(489m));
        trace.FindStep("cpp.second-enhancement").ShouldBeNull();
        Should.Throw<KeyNotFoundException>(() => trace.Step("cpp.second-enhancement")).Message.ShouldContain("cpp.second-enhancement");
    }

    [Fact]
    public void Is_followed_by_the_steps_of_another_trace()
    {
        var cpp = new ComputationTrace([Step("cpp.base", 1311.75m)]);
        var ei = new ComputationTrace([Step("ei.insurable-earnings", 30000m), Step("ei.premium", 489m)]);

        cpp.Then(ei).Steps.Select(step => step.LineId).ShouldBe(["cpp.base", "ei.insurable-earnings", "ei.premium"]);
        ComputationTrace.Empty.Then(cpp).ShouldBe(cpp);
    }

    [Fact]
    public void Refuses_missing_steps()
    {
        Should.Throw<DomainException>(() => new ComputationTrace(null!));
        Should.Throw<DomainException>(() => new ComputationTrace([Step("cpp.base", 1m), null!])).Message.ShouldContain("missing");
    }

    [Fact]
    public void Refuses_a_line_twice()
    {
        Should.Throw<DomainException>(() => new ComputationTrace([Step("cpp.base", 1m), Step("cpp.base", 2m)])).Message.ShouldContain("cpp.base appears twice");
    }

    [Fact]
    public void Refuses_to_be_followed_by_a_line_it_already_has()
    {
        var trace = new ComputationTrace([Step("cpp.base", 1m)]);

        Should.Throw<DomainException>(() => trace.Then(trace));
    }

    [Fact]
    public void Puts_each_step_of_an_adult_of_a_couple_under_its_prefix()
    {
        var trace = new ComputationTrace([Step("cpp.base", 1311.75m), Step("ei.premium", 489m)]);

        var adult = trace.OfAdult(2);

        adult.Steps.Select(step => step.LineId).ShouldBe(["adult-2.cpp.base", "adult-2.ei.premium"]);
        adult.Step("adult-2.cpp.base").ShouldBe(new ComputationStep("adult-2.cpp.base", "Libellé de cpp.base", "t1", "ligne 1", Dollars(1311.75m)));
        ComputationTrace.AdultPrefix(1).ShouldBe("adult-1.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Refuses_an_adult_other_than_1_or_2(int adult)
    {
        Should.Throw<DomainException>(() => new ComputationTrace([Step("cpp.base", 1m)]).OfAdult(adult)).Message.ShouldContain("neither 1 nor 2");
    }
}
