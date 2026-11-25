using OttawaVsGatineau.Domain.Childcare;

namespace OttawaVsGatineau.Domain.Comparison;

// A child of a household (docs/product/spec.md, section 2; task 2.14): its age at December 31 of the year, 0 to 17, without income of
// its own, and the childcare it needs for the whole year, which only a child of 0 to 5 years has, the age of a place in a childcare
// service before school; none for a child who is not in care.
public sealed record Child
{
    public const int OldestAge = 17;

    public Child(int age, ChildcareNeed? childcare)
    {
        if (age is < 0 or > OldestAge)
            throw new DomainException($"The age of a child, {age}, is not between 0 and {OldestAge}.");
        if (childcare is not null && age > ChildcareNeed.OldestChild)
            throw new DomainException($"A child of {age} years goes to school: only a child of 0 to {ChildcareNeed.OldestChild} years has days of childcare.");

        Age = age;
        Childcare = childcare;
    }

    public int Age { get; }

    // Its childcare for the whole year; null for a child who is not in care.
    public ChildcareNeed? Childcare { get; }
}
