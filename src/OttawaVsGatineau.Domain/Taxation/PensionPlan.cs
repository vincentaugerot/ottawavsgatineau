namespace OttawaVsGatineau.Domain.Taxation;

// The public pension plan an employee contributes to, which the province of the establishment of the employer decides (T4001, page
// 6): the Canada Pension Plan outside Quebec, the Quebec Pension Plan in Quebec. The income taxes credit and deduct both the same way,
// under the line identifiers of each plan (data/reference-cases/README.md).
public enum PensionPlan
{
    Cpp = 1,
    Qpp = 2,
}
