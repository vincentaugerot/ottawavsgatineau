namespace OttawaVsGatineau.Domain.Sources;

// The government whose rules a reference file holds, the second folder of data/<year>/<jurisdiction>/<subject>.json
// (docs/architecture.md, D1). Written in lowercase in the files: federal, ontario, quebec, ottawa, gatineau.
public enum Jurisdiction
{
    Federal = 1,
    Ontario = 2,
    Quebec = 3,
    Ottawa = 4,
    Gatineau = 5,
}
