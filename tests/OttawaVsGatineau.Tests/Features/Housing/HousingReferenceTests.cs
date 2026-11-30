using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Housing;

// The translation of the nineteen files of the housing (tasks 3.6 and 5.20): on the real data of data/2026/ as the web project embeds
// them, every value of the fourteen files of the housing read once, the rate alone of each sales-tax file and the four values of the
// income tax files that the purchase of a first home reads, the values of each line apart, each rent with its grade and its neighbourhood
// with the name that the site shows; on changed files, the errors of every file at once, each with its file and path.
public sealed class HousingReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly HousingReference Reference = HousingReference.From(Catalog);

    private static readonly (Jurisdiction Jurisdiction, string Subject)[] Housing =
    [
        (Jurisdiction.Ottawa, HousingReference.RentSubject),
        (Jurisdiction.Gatineau, HousingReference.RentSubject),
        (Jurisdiction.Ottawa, HousingReference.EnergyUseSubject),
        (Jurisdiction.Gatineau, HousingReference.EnergyUseSubject),
        (Jurisdiction.Ottawa, HousingReference.ElectricitySubject),
        (Jurisdiction.Gatineau, HousingReference.ElectricitySubject),
        (Jurisdiction.Ottawa, HousingReference.NaturalGasSubject),
        (Jurisdiction.Ottawa, HousingReference.PropertyTaxSubject),
        (Jurisdiction.Ottawa, HousingReference.WaterSubject),
        (Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject),
        (Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject),
        (Jurisdiction.Quebec, HousingReference.SchoolTaxSubject),
        (Jurisdiction.Gatineau, HousingReference.TransferDutiesSubject),
        (Jurisdiction.Quebec, HousingReference.HomeBuyersSubject),
    ];

    [Fact]
    public void Translates_the_nineteen_files_of_2026_into_the_parameters_of_the_domain()
    {
        Reference.Years.ShouldBe([2026]);
        var parameters = Reference.Parameters(2026);

        parameters.Year.ShouldBe(2026);
        parameters.OttawaRents.CityAverage.Studio!.Amount.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.RentSubject, "$.cityAverage.studio"));
        parameters.OttawaRents.MonthlyRentOf("orleans-est", Bedrooms.OneBedroom)!.Amount
            .ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.RentSubject, "$.neighbourhoods.orleansEst.oneBedroom"));
        parameters.GatineauRents.MonthlyRentOf("le-plateau", Bedrooms.ThreeBedroomsOrMore)!.Amount
            .ShouldBe(Value(Jurisdiction.Gatineau, HousingReference.RentSubject, "$.neighbourhoods.lePlateau.threeBedroomsOrMore"));
        parameters.OttawaEnergyUse.SpaceHeating.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.EnergyUseSubject, HousingReference.SpaceHeating));
        parameters.GatineauEnergyUse.SpaceCooling.ShouldBe(Value(Jurisdiction.Gatineau, HousingReference.EnergyUseSubject, HousingReference.SpaceCooling));
        parameters.OttawaElectricity.Periods.Count.ShouldBe(Catalog.Document(2026, Jurisdiction.Ottawa, HousingReference.ElectricitySubject).Count(HousingReference.Periods));
        parameters.OttawaElectricity.Periods[1].TierTwoPrice.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.ElectricitySubject, "$.periods[1].tierTwoPrice"));
        parameters.OttawaElectricity.Delivery.NetworkServiceRate.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.ElectricitySubject, HousingReference.NetworkServiceRate));
        parameters.OttawaElectricity.TotalLossFactor.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.ElectricitySubject, HousingReference.TotalLossFactor));
        parameters.GatineauElectricity.FirstBlockDailyKwh.ShouldBe(Value(Jurisdiction.Gatineau, HousingReference.ElectricitySubject, HousingReference.FirstBlockDailyKwh));
        parameters.GatineauElectricity.Periods[^1].RemainingPrice.ShouldBe(Value(Jurisdiction.Gatineau, HousingReference.ElectricitySubject, "$.periods[1].remainingPrice"));
        parameters.OttawaNaturalGas.Periods[0].DeliveryBlocks[^1].UpTo.ShouldBeNull();
        parameters.OttawaNaturalGas.HeatingValueMegajoulesPerCubicMetre.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.NaturalGasSubject, HousingReference.HeatingValue));
        parameters.GstRate.ShouldBe(new Rate(Value(Jurisdiction.Federal, HousingReference.SalesTaxSubject, HousingReference.GstRate)));
        parameters.HstRate.ShouldBe(new Rate(Value(Jurisdiction.Ontario, HousingReference.SalesTaxSubject, HousingReference.HstRate)));
        parameters.QstRate.ShouldBe(new Rate(Value(Jurisdiction.Quebec, HousingReference.SalesTaxSubject, HousingReference.QstRate)));

        var home = parameters.HomeOwnership;
        home.Year.ShouldBe(2026);
        home.OttawaPropertyTax.ComparisonIndex.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.PropertyTaxSubject, HousingReference.ComparisonIndex));
        home.OttawaPropertyTax.MunicipalRate.ShouldBe(new Rate(Value(Jurisdiction.Ottawa, HousingReference.PropertyTaxSubject, HousingReference.MunicipalRate)));
        home.OttawaWater.Periods.Count.ShouldBe(Catalog.Document(2026, Jurisdiction.Ottawa, HousingReference.WaterSubject).Count(HousingReference.Periods));
        home.OttawaWater.Periods[1].WastewaterBlocks[2].Price.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.WaterSubject, "$.periods[1].wastewaterBlocks[2].price"));
        home.OttawaWater.Periods[0].WaterBlocks[^1].UpTo.ShouldBeNull();
        home.OttawaWater.DailyUsePerPerson.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.WaterSubject, HousingReference.ResidentialDailyUsePerPerson));
        home.OttawaHouseEnergy.SpaceHeating.ShouldBe(Value(Jurisdiction.Ottawa, HousingReference.EnergyUseSubject, HousingReference.HouseSpaceHeating));
        home.GatineauHouseEnergy.Appliances.ShouldBe(Value(Jurisdiction.Gatineau, HousingReference.EnergyUseSubject, HousingReference.HouseAppliances));
        home.OntarioLandTransferTax.Brackets[3].UpTo!.Amount.ShouldBe(Value(Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject, "$.brackets[3].upTo"));
        home.OntarioLandTransferTax.FirstTimeBuyerRefundMaximum.Amount
            .ShouldBe(Value(Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject, HousingReference.FirstTimeBuyerRefundMaximum));
        home.GatineauPropertyTax.ComparativeFactor.ShouldBe(Value(Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject, HousingReference.ComparativeFactor));
        home.GatineauPropertyTax.DebtRate.ShouldBe(new Rate(Value(Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject, HousingReference.DebtRate)));
        home.QuebecSchoolTax.Periods[1].Rate.ShouldBe(new Rate(Value(Jurisdiction.Quebec, HousingReference.SchoolTaxSubject, "$.periods[1].rate")));
        home.GatineauTransferDuties.Brackets[^1].Rate.ShouldBe(new Rate(Value(Jurisdiction.Gatineau, HousingReference.TransferDutiesSubject, "$.brackets[3].rate")));
        home.PropertyAccessCredit.ReductionRate.ShouldBe(new Rate(Value(Jurisdiction.Quebec, HousingReference.HomeBuyersSubject, HousingReference.ReductionRate)));
        home.HomeBuyersCredits.FederalAmount.Amount.ShouldBe(Value(Jurisdiction.Federal, HousingReference.IncomeTaxSubject, HousingReference.HomeBuyersAmount));
        home.HomeBuyersCredits.QuebecAbatementRate.ShouldBe(new Rate(Value(Jurisdiction.Federal, HousingReference.IncomeTaxSubject, HousingReference.QuebecAbatementRate)));
        home.HomeBuyersCredits.QuebecRate.ShouldBe(new Rate(Value(Jurisdiction.Quebec, HousingReference.IncomeTaxSubject, HousingReference.FirstBracketRate)));
    }

    [Fact]
    public void Reads_every_value_of_the_fourteen_files_of_the_housing_the_rate_of_each_sales_tax_and_the_values_of_a_first_home()
    {
        CitedValue[] read =
        [
            .. Reference.Rents(2026).Select(rent => rent.Value), .. Reference.OttawaElectricityValues(2026), .. Reference.OttawaNaturalGasValues(2026),
            .. Reference.GatineauElectricityValues(2026), .. Reference.GatineauHeatingValues(2026), .. Reference.OttawaPropertyValues(2026),
            .. Reference.GatineauPropertyValues(2026), .. Reference.OttawaHouseEnergyValues(2026), .. Reference.GatineauHouseEnergyValues(2026),
            .. Reference.OttawaPurchaseValues(2026), .. Reference.GatineauPurchaseValues(2026), .. Reference.OttawaFirstHomeValues(2026),
            .. Reference.GatineauFirstHomeValues(2026),
        ];

        Housing.SelectMany(file => Catalog.Document(2026, file.Jurisdiction, file.Subject).Values)
            .Where(value => !read.Contains(value.Value))
            .Select(value => value.Path)
            .ShouldBeEmpty();
        read.ShouldContain(Catalog.Value(2026, Jurisdiction.Federal, HousingReference.SalesTaxSubject, HousingReference.GstRate));
        read.ShouldContain(Catalog.Value(2026, Jurisdiction.Ontario, HousingReference.SalesTaxSubject, HousingReference.HstRate));
        read.ShouldContain(Catalog.Value(2026, Jurisdiction.Quebec, HousingReference.SalesTaxSubject, HousingReference.QstRate));
        foreach (var path in new[] { HousingReference.HomeBuyersAmount, HousingReference.NonRefundableCreditRate, HousingReference.QuebecAbatementRate })
            read.ShouldContain(Catalog.Value(2026, Jurisdiction.Federal, HousingReference.IncomeTaxSubject, path));
        read.ShouldContain(Catalog.Value(2026, Jurisdiction.Quebec, HousingReference.IncomeTaxSubject, HousingReference.FirstBracketRate));
    }

    [Fact]
    public void Keeps_the_cited_values_of_each_line_of_a_house_apart()
    {
        string[] house =
        [
            HousingReference.HouseSpaceHeating, HousingReference.HouseWaterHeating, HousingReference.HouseAppliances, HousingReference.HouseLighting,
            HousingReference.HouseSpaceCooling,
        ];
        string[] federalCredit = [HousingReference.HomeBuyersAmount, HousingReference.NonRefundableCreditRate];
        string[] gatineauFactor = [HousingReference.ComparativeFactor];
        var landTransfer = All(Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject);
        var refund = Of(Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject, [HousingReference.FirstTimeBuyerRefundMaximum]);

        Reference.OttawaPropertyValues(2026).ShouldBe(
            [.. All(Jurisdiction.Ottawa, HousingReference.PropertyTaxSubject), .. All(Jurisdiction.Ottawa, HousingReference.WaterSubject)], ignoreOrder: true);
        Reference.GatineauPropertyValues(2026).ShouldBe(
            [.. All(Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject), .. All(Jurisdiction.Quebec, HousingReference.SchoolTaxSubject)], ignoreOrder: true);
        Reference.OttawaHouseEnergyValues(2026).ShouldBe(
            [
                .. All(Jurisdiction.Ottawa, HousingReference.ElectricitySubject), .. All(Jurisdiction.Ottawa, HousingReference.NaturalGasSubject),
                .. Of(Jurisdiction.Ottawa, HousingReference.EnergyUseSubject, house), .. Of(Jurisdiction.Ontario, HousingReference.SalesTaxSubject, [HousingReference.HstRate]),
            ],
            ignoreOrder: true);
        Reference.GatineauHouseEnergyValues(2026).ShouldBe(
            [
                .. All(Jurisdiction.Gatineau, HousingReference.ElectricitySubject), .. Of(Jurisdiction.Gatineau, HousingReference.EnergyUseSubject, house),
                .. Of(Jurisdiction.Federal, HousingReference.SalesTaxSubject, [HousingReference.GstRate]), .. Of(Jurisdiction.Quebec, HousingReference.SalesTaxSubject, [HousingReference.QstRate]),
            ],
            ignoreOrder: true);
        Reference.OttawaPurchaseValues(2026).ShouldBe([.. landTransfer.Except(refund)], ignoreOrder: true);
        Reference.GatineauPurchaseValues(2026).ShouldBe(
            [.. All(Jurisdiction.Gatineau, HousingReference.TransferDutiesSubject), .. Of(Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject, gatineauFactor)], ignoreOrder: true);
        Reference.OttawaFirstHomeValues(2026).ShouldBe(
            [.. refund, .. Of(Jurisdiction.Federal, HousingReference.IncomeTaxSubject, federalCredit)], ignoreOrder: true);
        Reference.GatineauFirstHomeValues(2026).ShouldBe(
            [
                .. All(Jurisdiction.Quebec, HousingReference.HomeBuyersSubject),
                .. Of(Jurisdiction.Federal, HousingReference.IncomeTaxSubject, [.. federalCredit, HousingReference.QuebecAbatementRate]),
                .. Of(Jurisdiction.Quebec, HousingReference.IncomeTaxSubject, [HousingReference.FirstBracketRate]),
            ],
            ignoreOrder: true);
    }

    [Fact]
    public void Keeps_the_cited_values_of_each_line_apart()
    {
        string[] electricOnly = [HousingReference.Appliances, HousingReference.Lighting, HousingReference.SpaceCooling];
        string[] heating = [HousingReference.SpaceHeating, HousingReference.WaterHeating];

        Reference.OttawaElectricityValues(2026).ShouldBe(
            [
                .. All(Jurisdiction.Ottawa, HousingReference.ElectricitySubject), .. Of(Jurisdiction.Ottawa, HousingReference.EnergyUseSubject, electricOnly),
                .. Of(Jurisdiction.Ontario, HousingReference.SalesTaxSubject, [HousingReference.HstRate]),
            ],
            ignoreOrder: true);
        Reference.OttawaNaturalGasValues(2026).ShouldBe(
            [
                .. All(Jurisdiction.Ottawa, HousingReference.NaturalGasSubject), .. Of(Jurisdiction.Ottawa, HousingReference.EnergyUseSubject, heating),
                .. Of(Jurisdiction.Ontario, HousingReference.SalesTaxSubject, [HousingReference.HstRate]),
            ],
            ignoreOrder: true);
        Reference.GatineauElectricityValues(2026).ShouldBe(
            [
                .. All(Jurisdiction.Gatineau, HousingReference.ElectricitySubject), .. Of(Jurisdiction.Gatineau, HousingReference.EnergyUseSubject, electricOnly),
                .. Of(Jurisdiction.Federal, HousingReference.SalesTaxSubject, [HousingReference.GstRate]), .. Of(Jurisdiction.Quebec, HousingReference.SalesTaxSubject, [HousingReference.QstRate]),
            ],
            ignoreOrder: true);
        Reference.GatineauHeatingValues(2026).ShouldBe(Of(Jurisdiction.Gatineau, HousingReference.EnergyUseSubject, heating), ignoreOrder: true);
    }

    [Fact]
    public void Gives_each_rent_its_city_its_neighbourhood_its_bedrooms_and_the_grade_that_ends_its_quote()
    {
        var rents = Reference.Rents(2026);

        rents.Count.ShouldBe(Catalog.Document(2026, Jurisdiction.Ottawa, HousingReference.RentSubject).Values.Count
            + Catalog.Document(2026, Jurisdiction.Gatineau, HousingReference.RentSubject).Values.Count);
        rents.ShouldAllBe(rent => rent.Value.Citation.Quote.EndsWith(" " + rent.Grade, StringComparison.Ordinal));
        rents.Select(rent => rent.Grade).Distinct().Order().ShouldBe(["a", "b", "c", "d"]);
        var parameters = Reference.Parameters(2026);
        rents.ShouldAllBe(rent => parameters.RentsOf(rent.City).MonthlyRentOf(rent.Neighbourhood, rent.Bedrooms)!.Amount == rent.Value.Value);
        rents.Single(rent => rent.City == City.Ottawa && rent.Neighbourhood == null && rent.Bedrooms == Bedrooms.Studio).Value
            .ShouldBe(Catalog.Value(2026, Jurisdiction.Ottawa, HousingReference.RentSubject, HousingReference.RentPath(null, Bedrooms.Studio)));
        rents.Single(rent => rent.City == City.Gatineau && rent.Neighbourhood == "le-plateau" && rent.Bedrooms == Bedrooms.TwoBedrooms).Value
            .ShouldBe(Catalog.Value(2026, Jurisdiction.Gatineau, HousingReference.RentSubject, HousingReference.RentPath("lePlateau", Bedrooms.TwoBedrooms)));
    }

    [Fact]
    public void Names_each_neighbourhood_after_its_key_with_the_name_that_the_site_shows()
    {
        var parameters = Reference.Parameters(2026);
        var neighbourhoods = Enum.GetValues<City>().SelectMany(city => parameters.RentsOf(city).Neighbourhoods.Select(rents => rents.Neighbourhood)).ToArray();

        neighbourhoods.Select(neighbourhood => (neighbourhood.City, neighbourhood.Code)).ShouldBe(HousingNames.Named, ignoreOrder: true);
        neighbourhoods.ShouldAllBe(neighbourhood => neighbourhood.Name == HousingNames.DisplayNameOf(neighbourhood.City, neighbourhood.Code));
        parameters.OttawaRents.Find("orleans-est")!.Neighbourhood.Name.ShouldBe("Orléans Est/Ottawa (zones rurales Est)");
        parameters.GatineauRents.Find("le-plateau")!.Neighbourhood.Name.ShouldBe("Le Plateau");
    }

    [Fact]
    public void Has_no_parameters_for_a_year_without_its_nineteen_files()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.Parameters(2025)).Message.ShouldContain("data/2025/ottawa/rent.json");
        Should.Throw<KeyNotFoundException>(() => Reference.Rents(2025)).Message.ShouldContain("nineteen files");
        Should.Throw<KeyNotFoundException>(() => Reference.OttawaPropertyValues(2025)).Message.ShouldContain("nineteen files");

        HousingReference.From(HousingData.Without(HousingData.OttawaNaturalGas)).Years.ShouldBeEmpty();
        HousingReference.From(HousingData.Without(HousingData.QuebecSalesTax)).Years.ShouldBeEmpty();
        HousingReference.From(HousingData.Without(HousingData.OttawaWater)).Years.ShouldBeEmpty();
        HousingReference.From(HousingData.Without(HousingData.QuebecHomeBuyers)).Years.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(HousingData.OttawaEnergyUse, "apartmentAverage.lighting")]
    [InlineData(HousingData.GatineauEnergyUse, "apartmentAverage.waterHeating")]
    [InlineData(HousingData.OttawaElectricity, "periods[1].tierOnePrice")]
    [InlineData(HousingData.OttawaElectricity, "delivery.connectionServiceRate")]
    [InlineData(HousingData.OttawaElectricity, "regulatory.monthlyStandardSupplyServiceCharge")]
    [InlineData(HousingData.OttawaElectricity, "totalLossFactor")]
    [InlineData(HousingData.GatineauElectricity, "firstBlockDailyKwh")]
    [InlineData(HousingData.GatineauElectricity, "periods[0].dailyAccessFee")]
    [InlineData(HousingData.OttawaNaturalGas, "periods[2].deliveryBlocks[1].price")]
    [InlineData(HousingData.OttawaNaturalGas, "heatingValueMegajoulesPerCubicMetre")]
    [InlineData(HousingData.OttawaEnergyUse, "houseAverage.spaceHeating")]
    [InlineData(HousingData.GatineauEnergyUse, "houseAverage.lighting")]
    [InlineData(HousingData.OttawaPropertyTax, "assessmentIndex.comparison")]
    [InlineData(HousingData.OttawaPropertyTax, "solidWasteCharge")]
    [InlineData(HousingData.OttawaWater, "periods[0].annualFireCharge")]
    [InlineData(HousingData.OttawaWater, "periods[1].wastewaterBlocks[0].price")]
    [InlineData(HousingData.OttawaWater, "residentialDailyUsePerPerson")]
    [InlineData(HousingData.OntarioLandTransferTax, "brackets[2].rate")]
    [InlineData(HousingData.OntarioLandTransferTax, "firstTimeBuyerRefundMaximum")]
    [InlineData(HousingData.GatineauPropertyTax, "transitRate")]
    [InlineData(HousingData.QuebecSchoolTax, "exemption")]
    [InlineData(HousingData.GatineauTransferDuties, "brackets[0].rate")]
    [InlineData(HousingData.QuebecHomeBuyers, "propertyAccessCredit.reductionThreshold")]
    [InlineData(HousingData.QuebecHomeBuyers, "firstHomeAmount")]
    public void Names_the_file_and_the_path_of_a_missing_value(string file, string path)
    {
        var exception = Should.Throw<ReferenceDataException>(() => HousingReference.From(HousingData.Catalog((file, HousingData.Remove(path)))));

        exception.Errors.ShouldContain($"{file}: $.{path}: value missing.");
    }

    [Fact]
    public void Reports_the_errors_of_every_file_at_once_a_rule_at_the_path_of_its_group()
    {
        var exception = Should.Throw<ReferenceDataException>(() => HousingReference.From(HousingData.Catalog(
            (HousingData.GatineauRent, HousingData.Remove("cityAverage.studio")),
            (HousingData.OttawaElectricity, HousingData.Change("periods[1].tierOnePrice", -0.1m)),
            (HousingData.GatineauElectricity, HousingData.Change("periods[0].effectiveFrom.month", 13m)),
            (HousingData.OttawaNaturalGas, HousingData.Remove("periods[3]")))));

        exception.Errors.Count.ShouldBe(4);
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.GatineauRent}: $: ", StringComparison.Ordinal) && error.Contains("miss a number of bedrooms", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.OttawaElectricity}: $.periods[1]: ", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.GatineauElectricity}: $.periods[0]: ", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.OttawaNaturalGas}: $.periods: ", StringComparison.Ordinal) && error.Contains("cover every month of 2026", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_water_rates_and_school_years_that_do_not_cover_the_year_and_blocks_out_of_their_order()
    {
        var exception = Should.Throw<ReferenceDataException>(() => HousingReference.From(HousingData.Catalog(
            (HousingData.OttawaWater, HousingData.Remove("periods[1]")),
            (HousingData.QuebecSchoolTax, HousingData.Remove("periods[0]")),
            (HousingData.GatineauTransferDuties, HousingData.Change("brackets[1].upTo", 10_000m)))));

        exception.Errors.Count.ShouldBe(3);
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.OttawaWater}: $.periods: ", StringComparison.Ordinal) && error.Contains("cover every month of 2026", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.QuebecSchoolTax}: $.periods: ", StringComparison.Ordinal) && error.Contains("cover every month of 2026", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{HousingData.GatineauTransferDuties}: $.brackets: ", StringComparison.Ordinal) && error.Contains("not above the one before", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_a_neighbourhood_without_a_name_to_show_and_a_rent_without_its_grade()
    {
        var unnamed = Should.Throw<ReferenceDataException>(() => HousingReference.From(HousingData.Catalog(
            (HousingData.OttawaRent, json => json["neighbourhoods"]!["somewhereElse"] = json["neighbourhoods"]!["altaVista"]!.DeepClone()))));
        unnamed.Errors.ShouldContain(error => error.StartsWith($"{HousingData.OttawaRent}: $.neighbourhoods.somewhereElse: ", StringComparison.Ordinal)
            && error.Contains("somewhere-else", StringComparison.Ordinal));

        var ungraded = Should.Throw<ReferenceDataException>(() => HousingReference.From(HousingData.Catalog(
            (HousingData.GatineauRent, HousingData.Quote("neighbourhoods.lePlateau.oneBedroom", "Le Plateau 1 507")))));
        ungraded.Errors.ShouldBe([$"{HousingData.GatineauRent}: $.neighbourhoods.lePlateau.oneBedroom.citation.quote: 'Le Plateau 1 507' does not end with the reliability grade of the rent, a to d."]);
    }

    [Fact]
    public void Refuses_a_file_of_another_jurisdiction_subject_or_year()
    {
        HousingFiles Files(ReferenceDocument? ottawaRent = null, ReferenceDocument? federalSalesTax = null, ReferenceDocument? quebecIncomeTax = null) => new(
            ottawaRent ?? Document(Jurisdiction.Ottawa, HousingReference.RentSubject),
            Document(Jurisdiction.Gatineau, HousingReference.RentSubject),
            Document(Jurisdiction.Ottawa, HousingReference.EnergyUseSubject),
            Document(Jurisdiction.Gatineau, HousingReference.EnergyUseSubject),
            Document(Jurisdiction.Ottawa, HousingReference.ElectricitySubject),
            Document(Jurisdiction.Gatineau, HousingReference.ElectricitySubject),
            Document(Jurisdiction.Ottawa, HousingReference.NaturalGasSubject),
            federalSalesTax ?? Document(Jurisdiction.Federal, HousingReference.SalesTaxSubject),
            Document(Jurisdiction.Ontario, HousingReference.SalesTaxSubject),
            Document(Jurisdiction.Quebec, HousingReference.SalesTaxSubject),
            Document(Jurisdiction.Ottawa, HousingReference.PropertyTaxSubject),
            Document(Jurisdiction.Ottawa, HousingReference.WaterSubject),
            Document(Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject),
            Document(Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject),
            Document(Jurisdiction.Quebec, HousingReference.SchoolTaxSubject),
            Document(Jurisdiction.Gatineau, HousingReference.TransferDutiesSubject),
            Document(Jurisdiction.Quebec, HousingReference.HomeBuyersSubject),
            Document(Jurisdiction.Federal, HousingReference.IncomeTaxSubject),
            quebecIncomeTax ?? Document(Jurisdiction.Quebec, HousingReference.IncomeTaxSubject));

        HousingReference.Parameters(Files()).ShouldBe(Reference.Parameters(2026));
        Should.Throw<ArgumentException>(() => HousingReference.Parameters(Files(quebecIncomeTax: Document(Jurisdiction.Quebec, HousingReference.SchoolTaxSubject))))
            .Message.ShouldContain("data/<year>/quebec/income-tax.json");
        Should.Throw<ArgumentException>(() => HousingReference.Parameters(Files(ottawaRent: Document(Jurisdiction.Gatineau, HousingReference.RentSubject))))
            .Message.ShouldContain("data/<year>/ottawa/rent.json");
        Should.Throw<ArgumentException>(() => HousingReference.Parameters(Files(federalSalesTax: Document(Jurisdiction.Federal, "income-tax"))))
            .Message.ShouldContain("data/<year>/federal/sales-tax.json");
    }

    private static ReferenceDocument Document(Jurisdiction jurisdiction, string subject) => Catalog.Document(2026, jurisdiction, subject);

    private static decimal Value(Jurisdiction jurisdiction, string subject, string path) => Catalog.Value(2026, jurisdiction, subject, path).Value;

    private static CitedValue[] All(Jurisdiction jurisdiction, string subject) => [.. Document(jurisdiction, subject).Values.Select(value => value.Value)];

    private static CitedValue[] Of(Jurisdiction jurisdiction, string subject, string[] paths) =>
        [.. Document(jurisdiction, subject).Values.Where(value => paths.Contains(value.Path)).Select(value => value.Value)];
}
