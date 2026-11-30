using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// Every parameter of the house of an owner for a year (task 5.20; decision of the maintainer of 2026-11-30, task 5.17), which the
// parameters of the housing hold: in Ottawa, the property tax, the water bill, the energy of the average house of Ontario and the land
// transfer tax; in Gatineau, the municipal taxes, the school tax of Quebec, the energy of the average house of Quebec and the transfer
// duties; and the credits of a first home, the refundable credit of Quebec for the access to property and the non-refundable credits.
// The water rates and the school years cover every month of the year.
public sealed record HomeParameters
{
    public HomeParameters(
        int year,
        OttawaPropertyTax ottawaPropertyTax,
        OttawaWaterTariff ottawaWater,
        EnergyUse ottawaHouseEnergy,
        OntarioLandTransferTax ontarioLandTransferTax,
        GatineauPropertyTax gatineauPropertyTax,
        QuebecSchoolTax quebecSchoolTax,
        EnergyUse gatineauHouseEnergy,
        GatineauTransferDuties gatineauTransferDuties,
        PropertyAccessCredit propertyAccessCredit,
        HomeBuyersCredits homeBuyersCredits)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of a house is not between 2000 and 2099.");

        Year = year;
        OttawaPropertyTax = ottawaPropertyTax ?? throw Missing("the property tax of Ottawa");
        OttawaWater = ottawaWater ?? throw Missing("the water rates of Ottawa");
        OttawaHouseEnergy = ottawaHouseEnergy ?? throw Missing("the energy of the average house of Ontario");
        OntarioLandTransferTax = ontarioLandTransferTax ?? throw Missing("the land transfer tax of Ontario");
        GatineauPropertyTax = gatineauPropertyTax ?? throw Missing("the municipal taxes of Gatineau");
        QuebecSchoolTax = quebecSchoolTax ?? throw Missing("the school tax of Quebec");
        GatineauHouseEnergy = gatineauHouseEnergy ?? throw Missing("the energy of the average house of Quebec");
        GatineauTransferDuties = gatineauTransferDuties ?? throw Missing("the transfer duties of Gatineau");
        PropertyAccessCredit = propertyAccessCredit ?? throw Missing("the credit of Quebec for the access to property");
        HomeBuyersCredits = homeBuyersCredits ?? throw Missing("the credits of the purchase of a first home");
        if (!ottawaWater.Covers(year))
            throw new DomainException($"The periods of the water rates of Ottawa do not cover every month of {year}.");
        if (!quebecSchoolTax.Covers(year))
            throw new DomainException($"The school years of the school tax of Quebec do not cover every month of {year}.");

        DomainException Missing(string what) => new($"The parameters of a house of {year} need {what}.");
    }

    public int Year { get; }
    public OttawaPropertyTax OttawaPropertyTax { get; }
    public OttawaWaterTariff OttawaWater { get; }
    public EnergyUse OttawaHouseEnergy { get; }
    public OntarioLandTransferTax OntarioLandTransferTax { get; }
    public GatineauPropertyTax GatineauPropertyTax { get; }
    public QuebecSchoolTax QuebecSchoolTax { get; }
    public EnergyUse GatineauHouseEnergy { get; }
    public GatineauTransferDuties GatineauTransferDuties { get; }
    public PropertyAccessCredit PropertyAccessCredit { get; }
    public HomeBuyersCredits HomeBuyersCredits { get; }

    // What the purchase of the house costs once in Ottawa: the land transfer tax on its price, then, for a first home, the refund of
    // Ontario and the federal credit, at most the basic federal tax of the adults.
    public HomePurchase OttawaPurchase(Home home, Money basicFederalTax)
    {
        ArgumentNullException.ThrowIfNull(home);
        var tax = OntarioLandTransferTax.TaxOn(home.OttawaPrice);
        return home.FirstHome
            ? new HomePurchase(tax, OntarioLandTransferTax.FirstTimeBuyerRefundOf(tax), HomeBuyersCredits.FederalCreditOf(basicFederalTax), null)
            : new HomePurchase(tax, null, null, null);
    }

    // What the purchase of the house costs once in Gatineau: the transfer duties on the highest of its price and of its value on the roll
    // times the comparative factor, then, for a first home, the refundable credit of Quebec for the access to property, the federal
    // credit less what it takes off the Quebec abatement, at most the basic federal tax of the adults, and the Quebec credit, at most
    // their Quebec tax after their other credits.
    public HomePurchase GatineauPurchase(Home home, Money basicFederalTax, Money quebecTax)
    {
        ArgumentNullException.ThrowIfNull(home);
        var @base = GatineauPropertyTax.TransferBaseOf(home.GatineauPrice, GatineauPropertyTax.AssessedValueOf(home.GatineauPrice));
        var duties = GatineauTransferDuties.DutiesOn(@base);
        return home.FirstHome
            ? new HomePurchase(
                duties,
                PropertyAccessCredit.For(duties, @base),
                HomeBuyersCredits.FederalCreditInQuebecOf(basicFederalTax),
                HomeBuyersCredits.QuebecCreditOf(quebecTax))
            : new HomePurchase(duties, null, null, null);
    }
}
