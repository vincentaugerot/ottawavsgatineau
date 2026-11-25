using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

// Valid values of the module Comparison, which each test changes one field at a time.
internal static class ComparisonSamples
{
    public static readonly ReferenceEdition Edition = new([2026], new string('a', 64));

    public static Household Household(decimal income = 85000m) => new(2026, new Money(income));

    public static LineConfidence Confidence(VerificationStatus status = VerificationStatus.CounterChecked) =>
        new([SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: status))], SourcesSamples.Today);

    public static ComputationTrace Trace(decimal amount) =>
        new([TaxationSamples.Step("total.taxes-and-contributions", amount)]);

    public static LineItem Line(
        decimal ottawa = 20000m, decimal gatineau = 25000m, string id = LineItem.TaxesAndContributions, LineDirection direction = LineDirection.Paid) =>
        new(id, "Impôts et cotisations", direction, new Money(ottawa), new Money(gatineau), Confidence(), Trace(ottawa), Trace(gatineau));
}
