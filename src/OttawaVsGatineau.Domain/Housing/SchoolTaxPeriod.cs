using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The rate of the school tax of Quebec of one school year, July to June (data/<year>/quebec/school-tax.json, $.periods[]; task 5.18), on
// the standardized value less the exemption.
public sealed record SchoolTaxPeriod
{
    public SchoolTaxPeriod(EffectivePeriod period, Rate rate)
    {
        Period = period ?? throw new DomainException("A rate of the school tax needs its period of effect.");
        Rate = rate ?? throw new DomainException("A period of the school tax needs its rate.");
    }

    public EffectivePeriod Period { get; }
    public Rate Rate { get; }
}
