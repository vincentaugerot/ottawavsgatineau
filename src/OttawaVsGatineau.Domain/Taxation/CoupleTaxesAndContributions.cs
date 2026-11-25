namespace OttawaVsGatineau.Domain.Taxation;

// What a couple pays for one year on one side of the river (task 2.8): the trace of the taxes and contributions of each of its adults,
// computed as a person alone of its situation would be (an employee of its own province, the commuter of Gatineau or the reverse case)
// with what the couple changes (the amounts for a spouse, the low-income tax credit on the family income, the transfer of the Quebec
// credits), then the totals of the couple, each the sum of the same total of both adults. Its trace puts the lines of each adult under
// its prefix, adult-1. or adult-2., then the totals of the couple without one (data/reference-cases/README.md, "Lignes d'un couple").
public sealed record CoupleTaxesAndContributions
{
    private static readonly string[] Totals =
    [
        OntarioTaxesAndContributions.ContributionsLine,
        OntarioTaxesAndContributions.IncomeTaxLine,
        OntarioTaxesAndContributions.TaxesAndContributionsLine,
    ];

    public CoupleTaxesAndContributions(ComputationTrace first, ComputationTrace second)
    {
        First = Checked(first, 1);
        Second = Checked(second, 2);
    }

    // The trace of the taxes and contributions of adult 1, without its prefix.
    public ComputationTrace First { get; }

    // The trace of the taxes and contributions of adult 2, without its prefix.
    public ComputationTrace Second { get; }

    // The contributions of the couple: those of both adults, once their overpayments settled.
    public Money Contributions => Sum(OntarioTaxesAndContributions.ContributionsLine);

    // The income tax of the couple: that of both adults.
    public Money IncomeTax => Sum(OntarioTaxesAndContributions.IncomeTaxLine);

    // The total "impôts et cotisations" of the couple.
    public Money Total => Sum(OntarioTaxesAndContributions.TaxesAndContributionsLine);

    public ComputationTrace Trace => First.OfAdult(1)
        .Then(Second.OfAdult(2))
        .Then(new ComputationTrace(
        [
            new(OntarioTaxesAndContributions.ContributionsLine, "Cotisations retenues sur le salaire", null, null, Contributions),
            new(OntarioTaxesAndContributions.IncomeTaxLine, "Impôts sur le revenu", null, null, IncomeTax),
            new(OntarioTaxesAndContributions.TaxesAndContributionsLine, "Impôts et cotisations", null, null, Total),
        ]));

    private Money Sum(string line) => First.Step(line).Amount + Second.Step(line).Amount;

    private static ComputationTrace Checked(ComputationTrace trace, int adult)
    {
        if (trace is null)
            throw new DomainException($"The taxes and contributions of a couple need the trace of its adult {adult}.");
        if (trace.Steps.FirstOrDefault(step => step.LineId.StartsWith("adult-", StringComparison.Ordinal)) is { } prefixed)
            throw new DomainException($"The trace of the adult {adult} of a couple already has the line of an adult, {prefixed.LineId}.");
        if (Totals.FirstOrDefault(line => trace.FindStep(line) is null) is { } missing)
            throw new DomainException($"The trace of the adult {adult} of a couple has no line {missing}.");

        return trace;
    }
}
