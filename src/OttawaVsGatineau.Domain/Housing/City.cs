namespace OttawaVsGatineau.Domain.Housing;

// The city of a dwelling, on its side of the river (docs/product/spec.md, section 3): Ottawa, in Ontario, or Gatineau, in Quebec. The
// rents of a neighbourhood and the tariffs of electricity and heating are those of its city (data/<year>/ottawa/, data/<year>/gatineau/).
public enum City
{
    Ottawa = 1,
    Gatineau = 2,
}
