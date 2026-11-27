using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What public transit costs an adult in a year (data/reference-cases/README.md, transit.*; rule of task 3.12): twelve monthly passes of
// the network of its side, valid on both networks, and its fares at the adult fare, all to its network when its office is on its side,
// half to each network when it is across the river; it pays the cheaper of the two.
public sealed record AdultTransitCost
{
    public const string PassesLine = "transit.passes";
    public const string FaresLine = "transit.fares";
    public const string TotalLine = "transit.total";

    // The labels of the lines, those of the table of data/reference-cases/README.md before their explanation.
    public const string PassesLabel = "Douze laissez-passer mensuels du réseau de la rive de l'adulte";
    public const string FaresLabel = "Passages de l'année au tarif adulte, un aller-retour par jour au bureau";
    public const string TotalLabel = "Transport en commun : le moins cher des laissez-passer et des passages";

    public AdultTransitCost(Money passes, Money fares)
    {
        if (passes is null || passes < Money.Zero)
            throw new DomainException($"The passes of a year, {passes}, are missing or negative.");
        if (fares is null || fares < Money.Zero)
            throw new DomainException($"The fares of a year, {fares}, are missing or negative.");

        Passes = passes;
        Fares = fares;
    }

    public Money Passes { get; }
    public Money Fares { get; }

    // The cheaper of the passes and the fares.
    public Money Total => Money.Min(Passes, Fares);

    public ComputationTrace Trace => new(
    [
        new ComputationStep(PassesLine, PassesLabel, null, null, Passes),
        new ComputationStep(FaresLine, FaresLabel, null, null, Fares),
        new ComputationStep(TotalLine, TotalLabel, null, null, Total),
    ]);
}
