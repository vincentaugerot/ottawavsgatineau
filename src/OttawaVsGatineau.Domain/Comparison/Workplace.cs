namespace OttawaVsGatineau.Domain.Comparison;

// The workplace of an adult: the city of the establishment of the employer where the employee reports for work, or to which a remote
// employee is attached (complement of D5, data/reference-cases/README.md). It decides the province of employment, so the payroll
// contributions and the withholdings, while the province of residence decides the income tax (docs/research/navetteur.md).
public enum Workplace
{
    // An employer in Ontario.
    Ottawa = 1,

    // An employer in Quebec.
    Gatineau = 2,
}
