using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The benefits and refundable credits of one year on both sides of the river (task 2.15), from the three files of tasks 2.10 and 2.11:
// the federal benefits (data/<year>/federal/benefits.json), those of Ontario (data/<year>/ontario/benefits.json) and those of Quebec
// (data/<year>/quebec/benefits.json). It computes the benefits of a household of each side once its income taxes give the net income of
// each adult (D6: the payment period from July of the year to June of the next on the income of the year, assumed stable). The adults
// of a household are one adult alone, who lives alone or only with its children, or a couple; its children have their age at December
// 31 of the year, which holds for the whole period.
public sealed record BenefitsParameters
{
    public BenefitsParameters(
        int year,
        CanadaChildBenefit canadaChild,
        GroceriesAndEssentialsBenefit groceries,
        CanadaWorkersBenefit workers,
        OntarioChildBenefit ontarioChild,
        OntarioSalesTaxCredit ontarioSalesTax,
        OntarioEnergyAndPropertyTaxCredit ontarioEnergyProperty,
        SchoolSuppliesSupplement schoolSupplies,
        SolidarityCredit solidarity,
        WorkPremium workPremium)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of the benefits is not between 2000 and 2099.");

        Year = year;
        CanadaChild = canadaChild ?? throw new DomainException($"The parameters of the benefits of {year} need the Canada child benefit.");
        Groceries = groceries ?? throw new DomainException($"The parameters of the benefits of {year} need the groceries and essentials benefit.");
        Workers = workers ?? throw new DomainException($"The parameters of the benefits of {year} need the Canada workers benefit.");
        OntarioChild = ontarioChild ?? throw new DomainException($"The parameters of the benefits of {year} need the Ontario child benefit.");
        OntarioSalesTax = ontarioSalesTax ?? throw new DomainException($"The parameters of the benefits of {year} need the Ontario sales tax credit.");
        OntarioEnergyProperty = ontarioEnergyProperty
            ?? throw new DomainException($"The parameters of the benefits of {year} need the Ontario energy and property tax credit.");
        SchoolSupplies = schoolSupplies ?? throw new DomainException($"The parameters of the benefits of {year} need the supplement for school supplies.");
        Solidarity = solidarity ?? throw new DomainException($"The parameters of the benefits of {year} need the solidarity tax credit.");
        WorkPremium = workPremium ?? throw new DomainException($"The parameters of the benefits of {year} need the work premium.");
    }

    public int Year { get; }

    public CanadaChildBenefit CanadaChild { get; }

    public GroceriesAndEssentialsBenefit Groceries { get; }

    public CanadaWorkersBenefit Workers { get; }

    public OntarioChildBenefit OntarioChild { get; }

    public OntarioSalesTaxCredit OntarioSalesTax { get; }

    public OntarioEnergyAndPropertyTaxCredit OntarioEnergyProperty { get; }

    public SchoolSuppliesSupplement SchoolSupplies { get; }

    public SolidarityCredit Solidarity { get; }

    public WorkPremium WorkPremium { get; }

    // The benefits of a household of Ottawa: its adults, adult 1 first, each with its net income (line 23600, after the deduction for
    // child care expenses) and its working income (its employment income), the ages of its children, and its annual rent or, for an
    // owner, its property tax of the year (task 5.20), without which the Ontario energy and property tax credit is not computed.
    public OttawaBenefits InOttawa(IReadOnlyList<(Money NetIncome, Money WorkingIncome)> adults, IEnumerable<int> childAges, Money? annualRent, Money? propertyTax = null)
    {
        if (annualRent is not null && propertyTax is not null)
            throw new DomainException($"A household of Ottawa pays a rent, {annualRent}, or the property tax of its home, {propertyTax}, not both.");

        var ages = Ages(childAges);
        CheckAdults(adults);
        var couple = adults.Count == 2;
        var family = couple || ages.Length > 0;
        var income = adults.Aggregate(Money.Zero, (sum, adult) => sum + (adult.NetIncome ?? throw new DomainException("An adult of the benefits needs its net income."))).AtLeastZero();
        return new OttawaBenefits(
            income,
            ages.Length > 0 ? CanadaChild.For(ages, income) : null,
            Groceries.For(couple, ages.Length, income),
            Workers.For(adults, ages.Length > 0),
            ages.Length > 0 ? OntarioChild.For(ages.Length, income) : null,
            OntarioSalesTax.For(adults.Count + ages.Length, family, income),
            annualRent is { } rent ? OntarioEnergyProperty.For(rent, family, income)
            : propertyTax is { } tax ? OntarioEnergyProperty.ForPropertyTax(tax, family, income)
            : null);
    }

    // The benefits of a household of Gatineau: its adults, adult 1 first, each with its federal net income (line 23600 of the T1, after
    // the deduction for child care expenses), its Quebec net income (line 275 of the TP-1) and its work income (its employment income),
    // and the ages of its children. Every household is assumed tenant of an eligible dwelling for the housing component of the
    // solidarity tax credit.
    public GatineauBenefits InGatineau(IReadOnlyList<(Money FederalNetIncome, Money QuebecNetIncome, Money WorkIncome)> adults, IEnumerable<int> childAges)
    {
        var ages = Ages(childAges);
        CheckAdults(adults);
        if (adults.Any(adult => adult.FederalNetIncome is null || adult.QuebecNetIncome is null || adult.WorkIncome is null))
            throw new DomainException("An adult of the benefits needs its federal and Quebec net incomes and its work income.");

        var couple = adults.Count == 2;
        var income = adults.Aggregate(Money.Zero, (sum, adult) => sum + adult.FederalNetIncome).AtLeastZero();
        var familyIncome = adults.Aggregate(Money.Zero, (sum, adult) => sum + adult.QuebecNetIncome).AtLeastZero();
        var workIncome = adults.Aggregate(Money.Zero, (sum, adult) => sum + adult.WorkIncome);
        return new GatineauBenefits(
            income,
            ages.Length > 0 ? CanadaChild.For(ages, income) : null,
            Groceries.For(couple, ages.Length, income),
            familyIncome,
            Solidarity.For(couple, ages.Length, familyIncome),
            WorkPremium.For(couple, ages.Length > 0, workIncome, familyIncome),
            SchoolSupplies.For(ages));
    }

    private static int[] Ages(IEnumerable<int> childAges) =>
        childAges?.ToArray() ?? throw new DomainException("The benefits of a household need the ages of its children, even none.");

    private static void CheckAdults<T>([System.Diagnostics.CodeAnalysis.NotNull] IReadOnlyList<T>? adults)
    {
        if (adults is null || adults.Count is not (1 or 2))
            throw new DomainException($"The benefits of a household need its one or two adults, not {adults?.Count.ToString() ?? "none"}.");
    }
}
