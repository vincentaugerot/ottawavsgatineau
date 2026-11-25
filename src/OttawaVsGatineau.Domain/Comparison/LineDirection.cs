namespace OttawaVsGatineau.Domain.Comparison;

// Whether the household pays the amount of a line or receives it (task 2.15; decision of the maintainer): what is left in a year is
// the gross income less the lines paid, such as the taxes and the childcare, plus the lines received, such as the benefits. The gap of a
// line keeps its definition whatever its direction, Gatineau less Ottawa of the amount shown, and the site reads the direction to say
// which side gains.
public enum LineDirection
{
    Paid = 1,
    Received = 2,
}
