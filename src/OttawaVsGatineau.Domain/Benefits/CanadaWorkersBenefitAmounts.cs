using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The maximum of the basic Canada workers benefit of one situation, a person alone without children or a family (a couple or a parent
// alone), and the threshold of the adjusted net income above which it is reduced (data/<year>/federal/benefits.json,
// $.canadaWorkersBenefit.single and .family).
public sealed record CanadaWorkersBenefitAmounts
{
    public CanadaWorkersBenefitAmounts(Money maximum, Money reductionThreshold)
    {
        if (maximum is null || maximum <= Money.Zero)
            throw new DomainException($"The maximum of the Canada workers benefit, {maximum}, is missing or not positive.");
        if (reductionThreshold is null || reductionThreshold <= Money.Zero)
            throw new DomainException($"The reduction threshold of the Canada workers benefit, {reductionThreshold}, is missing or not positive.");

        Maximum = maximum;
        ReductionThreshold = reductionThreshold;
    }

    public Money Maximum { get; }

    public Money ReductionThreshold { get; }
}
