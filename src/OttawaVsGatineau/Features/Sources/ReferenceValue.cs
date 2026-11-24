using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// A cited value of a reference file and its JSON path, such as $.brackets[2].rate.
public sealed record ReferenceValue(string Path, CitedValue Value);
