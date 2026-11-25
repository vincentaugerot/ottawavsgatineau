using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Benefits;

// The translation of the three benefits files (task 2.15): on the real data of data/2026/ as the web project embeds them, every value
// read once but the groups that wait for a decision, the values of each situation apart; on the files of the tests, the errors of every
// file at once, each with its file and path.
public sealed class BenefitsReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly BenefitsReference Reference = BenefitsReference.From(Catalog);

    [Fact]
    public void Translates_the_three_files_of_2026_into_the_parameters_of_the_domain()
    {
        Reference.Years.ShouldBe([2026]);
        var parameters = Reference.Parameters(2026);

        parameters.Year.ShouldBe(2026);
        parameters.CanadaChild.MaximumPerChildUnder6.Amount.ShouldBe(Value(Jurisdiction.Federal, BenefitsReference.CanadaChildMaximumUnder6));
        parameters.CanadaChild.FourOrMoreChildren.SecondBaseAmount.Amount.ShouldBe(Value(Jurisdiction.Federal, BenefitsReference.CanadaChildSecondBaseAmount(3)));
        parameters.CanadaChild.TwoChildren.FirstRate.Fraction.ShouldBe(Value(Jurisdiction.Federal, BenefitsReference.CanadaChildFirstRate(1)));
        parameters.Groceries.SingleSupplementPhaseInRate.Fraction.ShouldBe(Value(Jurisdiction.Federal, BenefitsReference.GroceriesSingleSupplementPhaseInRate));
        parameters.Workers.Family.Maximum.Amount.ShouldBe(Value(Jurisdiction.Federal, $"{BenefitsReference.WorkersFamily}.maximum"));
        parameters.Workers.SecondEarnerExemption.Amount.ShouldBe(Value(Jurisdiction.Federal, BenefitsReference.WorkersSecondEarnerExemption));
        parameters.OntarioChild.MaximumPerChild.Amount.ShouldBe(Value(Jurisdiction.Ontario, BenefitsReference.OntarioChildMaximum));
        parameters.OntarioSalesTax.FamilyReductionThreshold.Amount.ShouldBe(Value(Jurisdiction.Ontario, BenefitsReference.SalesTaxFamilyThreshold));
        parameters.OntarioEnergyProperty.PropertyTaxOccupancyCostMaximum.Amount.ShouldBe(Value(Jurisdiction.Ontario, BenefitsReference.EnergyPropertyTaxMaximum));
        parameters.SchoolSupplies.ShouldBe(new SchoolSuppliesSupplement(new Money(Value(Jurisdiction.Quebec, BenefitsReference.SchoolSuppliesAmount)), 4, 16, 9, 30));
        parameters.Solidarity.HousingAmountPerChild.Amount.ShouldBe(Value(Jurisdiction.Quebec, BenefitsReference.SolidarityHousingAmountPerChild));
        parameters.WorkPremium.Couple.MaximumWithChild.Amount.ShouldBe(Value(Jurisdiction.Quebec, $"{BenefitsReference.WorkPremiumCouple}.maximumWithChild"));
    }

    [Fact]
    public void Reads_every_value_of_the_three_files_but_the_supplement_of_2027_and_the_family_allowance()
    {
        CitedValue[] read =
        [
            .. Reference.OttawaValues(2026), .. Reference.OttawaChildrenValues(2026), .. Reference.OttawaRentValues(2026),
            .. Reference.GatineauValues(2026), .. Reference.GatineauChildrenValues(2026),
        ];
        var notRead = new[] { Jurisdiction.Federal, Jurisdiction.Ontario, Jurisdiction.Quebec }
            .SelectMany(jurisdiction => Catalog.Document(2026, jurisdiction, BenefitsReference.Subject).Values)
            .Where(value => !read.Contains(value.Value))
            .Select(value => value.Path)
            .ToArray();

        notRead.ShouldNotBeEmpty();
        notRead.ShouldAllBe(path =>
            path.StartsWith(BenefitsReference.GroceriesOneTimeSupplement2027 + ".", StringComparison.Ordinal)
            || path.StartsWith(BenefitsReference.FamilyAllowance + ".", StringComparison.Ordinal));
    }

    [Fact]
    public void Keeps_the_cited_values_of_each_situation_apart()
    {
        Reference.OttawaValues(2026).ShouldBe(
            [.. Under(Jurisdiction.Federal, BenefitsReference.Groceries, BenefitsReference.Workers), .. Under(Jurisdiction.Ontario, BenefitsReference.SalesTax)], ignoreOrder: true);
        Reference.OttawaChildrenValues(2026).ShouldBe(
            [.. Under(Jurisdiction.Federal, BenefitsReference.CanadaChild), .. Under(Jurisdiction.Ontario, BenefitsReference.OntarioChild)], ignoreOrder: true);
        Reference.OttawaRentValues(2026).ShouldBe(Under(Jurisdiction.Ontario, BenefitsReference.EnergyProperty), ignoreOrder: true);
        Reference.GatineauValues(2026).ShouldBe(
            [.. Under(Jurisdiction.Federal, BenefitsReference.Groceries), .. Under(Jurisdiction.Quebec, BenefitsReference.Solidarity, BenefitsReference.WorkPremium)],
            ignoreOrder: true);
        Reference.GatineauChildrenValues(2026).ShouldBe(
            [.. Under(Jurisdiction.Federal, BenefitsReference.CanadaChild), .. Under(Jurisdiction.Quebec, BenefitsReference.SchoolSupplies)], ignoreOrder: true);
    }

    [Fact]
    public void Has_no_parameters_for_a_year_without_its_three_files()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.Parameters(2025)).Message.ShouldContain("data/2025/federal/benefits.json");
        Should.Throw<KeyNotFoundException>(() => Reference.GatineauValues(2025)).Message.ShouldContain("benefits");

        BenefitsReference.From(TaxationFiles.Catalog(
            (BenefitsFiles.FederalFile, BenefitsFiles.Federal()), (BenefitsFiles.OntarioFile, BenefitsFiles.Ontario()))).Years.ShouldBeEmpty();
        BenefitsReference.From(BenefitsFiles.AllFiles()).Years.ShouldBe([2026]);
        BenefitsReference.From(BenefitsFiles.AllFiles()).Parameters(2026).ShouldBe(Reference.Parameters(2026));
    }

    [Theory]
    [InlineData(BenefitsFiles.FederalFile, "canadaChildBenefit.maximumPerChildUnder6")]
    [InlineData(BenefitsFiles.FederalFile, "canadaChildBenefit.reductions[2].secondRate")]
    [InlineData(BenefitsFiles.FederalFile, "groceriesAndEssentialsBenefit.singleSupplement.phaseInRate")]
    [InlineData(BenefitsFiles.FederalFile, "canadaWorkersBenefit.family.reductionThreshold")]
    [InlineData(BenefitsFiles.OntarioFile, "ontarioChildBenefit.reductionRate")]
    [InlineData(BenefitsFiles.OntarioFile, "salesTaxCredit.amountPerPerson")]
    [InlineData(BenefitsFiles.OntarioFile, "energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount")]
    [InlineData(BenefitsFiles.QuebecFile, "schoolSuppliesSupplement.ageDate.day")]
    [InlineData(BenefitsFiles.QuebecFile, "solidarityCredit.housingComponent.amountPerChild")]
    [InlineData(BenefitsFiles.QuebecFile, "workPremium.couple.maximumWithChild")]
    public void Names_the_file_and_the_path_of_a_missing_value(string file, string path)
    {
        var exception = Should.Throw<ReferenceDataException>(() => BenefitsReference.From(BenefitsFiles.AllFiles((file, Without(file, path)))));

        exception.Errors.ShouldContain($"{file}: $.{path}: value missing.");
    }

    [Fact]
    public void Reports_the_errors_of_every_file_at_once_a_rule_at_the_path_of_its_group()
    {
        var exception = Should.Throw<ReferenceDataException>(() => BenefitsReference.From(BenefitsFiles.AllFiles(
            (BenefitsFiles.FederalFile, BenefitsFiles.Federal(changed: ("canadaChildBenefit.secondReductionThreshold", 30000m))),
            (BenefitsFiles.OntarioFile, BenefitsFiles.Ontario(changed: ("salesTaxCredit.amountPerPerson", 0m))),
            (BenefitsFiles.QuebecFile, BenefitsFiles.Quebec(changed: ("schoolSuppliesSupplement.minimumAge", 4.5m))))));

        exception.Errors.Count.ShouldBe(3);
        exception.Errors.ShouldContain(error => error.StartsWith($"{BenefitsFiles.FederalFile}: {BenefitsReference.CanadaChild}: ", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{BenefitsFiles.OntarioFile}: {BenefitsReference.SalesTax}: ", StringComparison.Ordinal));
        exception.Errors.ShouldContain(error => error.StartsWith($"{BenefitsFiles.QuebecFile}: {BenefitsReference.SchoolSupplies}: ", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_a_number_of_reductions_of_the_Canada_child_benefit_other_than_four()
    {
        var file = TaxationFiles.File("benefits", BenefitsFiles.FederalValues.Where(value => !value.Key.StartsWith("canadaChildBenefit.reductions[3].", StringComparison.Ordinal))
            .ToDictionary(StringComparer.Ordinal));

        var exception = Should.Throw<ReferenceDataException>(() => BenefitsReference.From(BenefitsFiles.AllFiles((BenefitsFiles.FederalFile, file))));

        exception.Errors.ShouldContain(error => error.StartsWith($"{BenefitsFiles.FederalFile}: {BenefitsReference.CanadaChild}: ", StringComparison.Ordinal)
            && error.Contains("not 4", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_a_file_of_another_subject_or_year()
    {
        var federal = Catalog.Document(2026, Jurisdiction.Federal, BenefitsReference.Subject);
        var ontario = Catalog.Document(2026, Jurisdiction.Ontario, BenefitsReference.Subject);
        var quebec = Catalog.Document(2026, Jurisdiction.Quebec, BenefitsReference.Subject);

        Should.Throw<ArgumentException>(() => BenefitsReference.Parameters(ontario, ontario, quebec)).Message.ShouldContain("federal benefits file");
        Should.Throw<ArgumentException>(() => BenefitsReference.Parameters(federal, ontario, Catalog.Document(2026, Jurisdiction.Quebec, "income-tax")))
            .Message.ShouldContain("quebec benefits file");
    }

    private static decimal Value(Jurisdiction jurisdiction, string path) => Catalog.Value(2026, jurisdiction, BenefitsReference.Subject, path).Value;

    // The cited values of the file under those groups, but those of the supplement of 2027, which is never read.
    private static CitedValue[] Under(Jurisdiction jurisdiction, params string[] groups) =>
        [
            .. Catalog.Document(2026, jurisdiction, BenefitsReference.Subject).Values
                .Where(value => groups.Any(group => value.Path.StartsWith(group + ".", StringComparison.Ordinal) || value.Path.StartsWith(group + "[", StringComparison.Ordinal)))
                .Where(value => !value.Path.StartsWith(BenefitsReference.GroceriesOneTimeSupplement2027 + ".", StringComparison.Ordinal))
                .Select(value => value.Value),
        ];

    private static string Without(string file, string path) => file switch
    {
        BenefitsFiles.FederalFile => BenefitsFiles.Federal(without: path),
        BenefitsFiles.OntarioFile => BenefitsFiles.Ontario(without: path),
        _ => BenefitsFiles.Quebec(without: path),
    };
}
