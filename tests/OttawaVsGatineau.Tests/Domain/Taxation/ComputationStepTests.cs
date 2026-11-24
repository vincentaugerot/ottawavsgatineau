using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class ComputationStepTests
{
    [Fact]
    public void Holds_its_line_its_label_its_form_its_line_of_the_form_and_its_amount()
    {
        var step = new ComputationStep("cpp.base", "Cotisation de base au RPC", "t1-schedule-8", "partie 3, ligne 11", new Money(1311.75m));

        step.LineId.ShouldBe("cpp.base");
        step.Label.ShouldBe("Cotisation de base au RPC");
        step.Form.ShouldBe("t1-schedule-8");
        step.FormLine.ShouldBe("partie 3, ligne 11");
        step.Amount.ShouldBe(new Money(1311.75m));
        step.ShouldBe(new ComputationStep("cpp.base", "Cotisation de base au RPC", "t1-schedule-8", "partie 3, ligne 11", new Money(1311.75m)));
        step.ShouldNotBe(new ComputationStep("cpp.base", "Cotisation de base au RPC", "t1-schedule-8", "partie 3, ligne 11", new Money(1311.76m)));
    }

    [Theory]
    [InlineData("ontario.lift.credit")]
    [InlineData("total.taxes-and-contributions")]
    [InlineData("cpp.second-contributory-earnings")]
    public void Accepts_the_line_identifiers_of_the_reference_cases(string lineId)
    {
        new ComputationStep(lineId, "Libellé", null, null, Money.Zero).LineId.ShouldBe(lineId);
    }

    [Fact]
    public void Follows_no_form_or_a_form_without_its_line()
    {
        new ComputationStep("total.income-tax", "Impôt", null, null, Money.Zero).Form.ShouldBeNull();
        new ComputationStep("ei.premium", "Cotisation", "t1", null, Money.Zero).FormLine.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("cpp")]
    [InlineData("Cpp.base")]
    [InlineData("cpp..base")]
    [InlineData("cpp.base-")]
    [InlineData("cpp.second--enhancement")]
    [InlineData("cpp base")]
    public void Refuses_a_line_identifier_that_is_not_the_format_of_the_cases(string? lineId)
    {
        Should.Throw<DomainException>(() => new ComputationStep(lineId!, "Libellé", null, null, Money.Zero)).Message.ShouldContain("line identifier");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_a_missing_label(string? label)
    {
        Should.Throw<DomainException>(() => new ComputationStep("cpp.base", label!, null, null, Money.Zero)).Message.ShouldContain("label");
    }

    [Theory]
    [InlineData("")]
    [InlineData("T1")]
    [InlineData("t1 schedule 8")]
    [InlineData("t1.schedule")]
    public void Refuses_a_form_that_is_not_an_identifier_of_the_forms_of_a_case(string form)
    {
        Should.Throw<DomainException>(() => new ComputationStep("cpp.base", "Libellé", form, null, Money.Zero)).Message.ShouldContain("form");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Refuses_an_empty_line_of_the_form(string formLine)
    {
        Should.Throw<DomainException>(() => new ComputationStep("cpp.base", "Libellé", "t1", formLine, Money.Zero)).Message.ShouldContain("empty");
    }

    [Fact]
    public void Refuses_a_line_of_a_form_without_its_form()
    {
        Should.Throw<DomainException>(() => new ComputationStep("cpp.base", "Libellé", null, "ligne 11", Money.Zero)).Message.ShouldContain("without its form");
    }

    [Fact]
    public void Refuses_a_missing_amount()
    {
        Should.Throw<DomainException>(() => new ComputationStep("cpp.base", "Libellé", null, null, null!)).Message.ShouldContain("amount");
    }
}
