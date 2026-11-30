using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The non-refundable tax credits of the purchase of a first home (task 5.18): the federal home buyers' amount (data/<year>/federal/
// income-tax.json, $.homeBuyersAmount, line 31270) at the lowest federal rate, which lowers the basic federal tax and so, in Quebec, the
// Quebec abatement of 16.5 % of it; and the Quebec amount for the purchase of a first home (data/<year>/quebec/home-buyers.json,
// $.firstHomeAmount) at the rate of the first bracket of the Quebec tax table. Each credit lowers a tax that it never makes negative: the
// household claims it up to the tax of its adults.
public sealed record HomeBuyersCredits
{
    public HomeBuyersCredits(Money federalAmount, Rate federalRate, Rate quebecAbatementRate, Money quebecAmount, Rate quebecRate)
    {
        if (federalAmount is null || federalAmount < Money.Zero || quebecAmount is null || quebecAmount < Money.Zero)
            throw new DomainException($"The amounts of the purchase of a first home, {federalAmount} and {quebecAmount}, are missing or negative.");

        FederalAmount = federalAmount;
        FederalRate = federalRate ?? throw new DomainException("The federal credit of the purchase of a first home needs its rate.");
        QuebecAbatementRate = quebecAbatementRate ?? throw new DomainException("The federal credit of the purchase of a first home needs the rate of the Quebec abatement.");
        QuebecAmount = quebecAmount;
        QuebecRate = quebecRate ?? throw new DomainException("The Quebec credit of the purchase of a first home needs its rate.");
    }

    public Money FederalAmount { get; }
    public Rate FederalRate { get; }
    public Rate QuebecAbatementRate { get; }
    public Money QuebecAmount { get; }
    public Rate QuebecRate { get; }

    // The federal credit of a resident of Ontario whose adults pay that basic federal tax before it: the amount at the rate, at most that
    // tax.
    public Money FederalCreditOf(Money basicFederalTax)
    {
        if (basicFederalTax is null || basicFederalTax < Money.Zero)
            throw new DomainException($"The basic federal tax of the credit of the purchase of a first home, {basicFederalTax}, is missing or negative.");
        return Money.Min(FederalRate.Of(FederalAmount), basicFederalTax);
    }

    // The federal credit of a resident of Quebec whose adults pay that basic federal tax before it: the same credit, less what it takes
    // off the Quebec abatement.
    public Money FederalCreditInQuebecOf(Money basicFederalTax)
    {
        var credit = FederalCreditOf(basicFederalTax);
        return credit - QuebecAbatementRate.Of(credit);
    }

    // The Quebec credit of a household whose adults pay that Quebec tax after their other non-refundable credits: the amount at the rate,
    // at most that tax.
    public Money QuebecCreditOf(Money quebecTax)
    {
        if (quebecTax is null || quebecTax < Money.Zero)
            throw new DomainException($"The Quebec tax of the credit of the purchase of a first home, {quebecTax}, is missing or negative.");
        return Money.Min(QuebecRate.Of(QuebecAmount), quebecTax);
    }
}
