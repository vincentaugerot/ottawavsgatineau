using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The reduction of the Canada child benefit for one number of children (data/<year>/federal/benefits.json,
// $.canadaChildBenefit.reductions): its rate on the adjusted family net income between the two thresholds, then, above the second, the
// fixed amount that the first rate takes on the whole first band, plus the second rate on the income above it.
public sealed record CanadaChildBenefitReduction
{
    public CanadaChildBenefitReduction(Rate firstRate, Money secondBaseAmount, Rate secondRate)
    {
        if (secondBaseAmount is null || secondBaseAmount < Money.Zero)
            throw new DomainException($"The fixed amount of the second reduction of the Canada child benefit, {secondBaseAmount}, is missing or negative.");

        FirstRate = firstRate ?? throw new DomainException("A reduction of the Canada child benefit needs its first rate.");
        SecondBaseAmount = secondBaseAmount;
        SecondRate = secondRate ?? throw new DomainException("A reduction of the Canada child benefit needs its second rate.");
    }

    public Rate FirstRate { get; }

    public Money SecondBaseAmount { get; }

    public Rate SecondRate { get; }
}
