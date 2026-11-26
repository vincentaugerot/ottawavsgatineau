using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// A rent that the line "Loyer" reads (task 3.6): its city, the code of its neighbourhood (null for the average of the city), its number
// of bedrooms, the reliability grade that the SCHL gives it (a, excellent, to d, fair: decision of the maintainer of 2026-11-26, task
// 3.1, a rent of grade d is written and said), and its cited value, whose citation gives the confidence of the line.
public sealed record CitedRent
{
    public CitedRent(City city, string? neighbourhood, Bedrooms bedrooms, string grade, CitedValue value)
    {
        if (string.IsNullOrWhiteSpace(grade))
            throw new DomainException("Grade cannot be blank.");
        if (!Enum.IsDefined(city))
            throw new DomainException($"The city {(int)city} of a rent is neither Ottawa nor Gatineau.");
        if (!Enum.IsDefined(bedrooms))
            throw new DomainException($"The number of bedrooms {(int)bedrooms} of a rent is not one of the columns of the rents.");
        if (neighbourhood is not null && !Housing.Neighbourhood.IsCode(neighbourhood))
            throw new DomainException($"The code '{neighbourhood}' of the neighbourhood of a rent is not words of lowercase letters and digits joined by single hyphens.");
        if (grade is not ("a" or "b" or "c" or "d"))
            throw new DomainException($"The reliability grade '{grade}' of a rent is not a, b, c or d.");
        if (value is null)
            throw new DomainException("A rent needs its cited value.");

        City = city;
        Neighbourhood = neighbourhood;
        Bedrooms = bedrooms;
        Grade = grade;
        Value = value;
    }

    public City City { get; }
    public string? Neighbourhood { get; }
    public Bedrooms Bedrooms { get; }
    public string Grade { get; }
    public CitedValue Value { get; }

    // The grade of the SCHL that says the rent is to use with caution, d, fair (data/README.md, "Loyers et quartiers").
    public const string FairGrade = "d";
}
