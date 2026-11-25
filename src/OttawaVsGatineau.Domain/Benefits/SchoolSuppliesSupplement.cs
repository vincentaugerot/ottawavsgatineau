using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The supplement of Quebec for the purchase of school supplies of a school year (data/<year>/quebec/benefits.json,
// $.schoolSuppliesSupplement; task 2.11): its amount for each child of its ages on its day of the year, paid once in July, whatever the
// income. The age of a child at December 31 stands for its age on that day, as the reference cases assume.
public sealed record SchoolSuppliesSupplement
{
    // A leap year, for the days of a month that the supplement may name.
    private const int LeapYear = 2000;

    public SchoolSuppliesSupplement(Money amount, int minimumAge, int maximumAge, int ageMonth, int ageDay)
    {
        if (amount is null || amount <= Money.Zero)
            throw new DomainException($"The amount of the supplement for school supplies, {amount}, is missing or not positive.");
        if (minimumAge < 0 || maximumAge < minimumAge)
            throw new DomainException($"The ages of the supplement for school supplies, {minimumAge} to {maximumAge}, are not an interval of ages.");
        if (ageMonth is < 1 or > 12 || ageDay < 1 || ageDay > DateTime.DaysInMonth(LeapYear, ageMonth))
            throw new DomainException($"The day of the age of the supplement for school supplies, {ageDay} of month {ageMonth}, is not a day of the year.");

        Amount = amount;
        MinimumAge = minimumAge;
        MaximumAge = maximumAge;
        AgeMonth = ageMonth;
        AgeDay = ageDay;
    }

    public Money Amount { get; }

    public int MinimumAge { get; }

    public int MaximumAge { get; }

    // The month and the day of the year on which a child has the age of the supplement, such as September 30.
    public int AgeMonth { get; }

    public int AgeDay { get; }

    // The children of those ages that it is paid for.
    public int ChildrenOf(IEnumerable<int> childAges) =>
        (childAges ?? throw new DomainException("The supplement for school supplies needs the ages of the children.")).Count(age => age >= MinimumAge && age <= MaximumAge);

    // The supplement of the children of those ages; null when none has the age of it.
    public Money? For(IEnumerable<int> childAges) => ChildrenOf(childAges) is var children and > 0 ? new Money(Amount.Amount * children) : null;
}
