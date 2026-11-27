using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Sources;

// What changes from one side of the river to the other without being an amount (docs/product/spec.md, section 5; task 3.15), such as
// the language of the school: its id, words in lowercase letters and digits separated by a hyphen, which the site makes the anchor of
// the point, its title, the day it was recorded, the rule of each side, Ottawa and Gatineau, or one rule alike on both sides alone, and
// what it changes for a household that arrives. It never serves the calculation.
public sealed partial record BeyondMoneyPoint
{
    public BeyondMoneyPoint(string id, string title, DateOnly recordedOn, BeyondMoneyRule? ottawa, BeyondMoneyRule? gatineau, BeyondMoneyRule? bothSides, string newcomer)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new DomainException("Id cannot be blank.");
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title cannot be blank.");
        if (string.IsNullOrWhiteSpace(newcomer))
            throw new DomainException("Newcomer cannot be blank.");
        if (!IdFormat().IsMatch(id))
            throw new DomainException($"The id '{id}' of a point beyond money is not words in lowercase letters and digits separated by a hyphen.");
        if (bothSides is null ? ottawa is null || gatineau is null : ottawa is not null || gatineau is not null)
            throw new DomainException($"The point beyond money '{id}' has the rule of each side, Ottawa and Gatineau, or one rule alike on both sides alone.");

        Id = id;
        Title = title;
        RecordedOn = recordedOn;
        Ottawa = ottawa;
        Gatineau = gatineau;
        BothSides = bothSides;
        Newcomer = newcomer;
    }

    public string Id { get; }
    public string Title { get; }
    public DateOnly RecordedOn { get; }
    public BeyondMoneyRule? Ottawa { get; }
    public BeyondMoneyRule? Gatineau { get; }
    public BeyondMoneyRule? BothSides { get; }
    public string Newcomer { get; }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex IdFormat();
}
