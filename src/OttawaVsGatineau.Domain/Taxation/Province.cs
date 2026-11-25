namespace OttawaVsGatineau.Domain.Taxation;

// The province of residence of a taxpayer on December 31, which decides the provincial income tax and the federal return
// (docs/research/navetteur.md, section 1): the T1 of a resident of Ontario (5006-R) or that of a resident of Quebec (5005-R).
public enum Province
{
    Ontario = 1,
    Quebec = 2,
}
