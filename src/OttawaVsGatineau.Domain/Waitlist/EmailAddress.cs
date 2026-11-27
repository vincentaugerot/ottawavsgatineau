using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Waitlist;

// The address of a person on the waitlist, as the domain keeps it: trimmed and in lowercase, so that one address is one sign-up
// whatever its spelling (Jo@Example.ca and jo@example.ca). Its shape is that of an address that a mail server delivers: a local
// part and a domain of ASCII letters, digits and the usual signs, the domain of at least two labels, 254 characters at most
// (RFC 5321). An address with accents, which few servers deliver, is refused. A value object of module Waitlist: it has no
// identity, equals any other EmailAddress that holds the same value, and never changes once built.
public sealed partial record EmailAddress
{
    // The longest address that a mail server accepts (RFC 5321, 4.5.3.1): 64 characters before the @ and 254 in all.
    public const int MaximumLength = 254;

    public const int MaximumLocalPartLength = 64;

    // Also the constructor that the mapping calls on a stored row, already in this form.
    public EmailAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Value cannot be blank.");

        var normalized = Normalize(value);
        if (!IsWellFormed(value))
            throw new DomainException($"The email address {normalized} is not an address that a mail server delivers, such as name@example.ca.");

        Value = normalized;
    }

    public string Value { get; }

    // Whether a text, as a person typed it, is an address of this shape once trimmed and in lowercase: the validator of the slice
    // reads it, so that the 400 of the form and the rule of the domain never differ.
    public static bool IsWellFormed(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var normalized = Normalize(value);
        var at = normalized.IndexOf('@', StringComparison.Ordinal);
        return normalized.Length <= MaximumLength
            && at is > 0 and <= MaximumLocalPartLength
            && Shape().IsMatch(normalized);
    }

    public override string ToString() => Value;

    private static string Normalize(string value) => value.Trim().ToLowerInvariant();

    // A local part of dot-separated atoms, without a leading, trailing or doubled dot, then a domain of labels of 1 to 63 letters,
    // digits and inner hyphens, its last label of letters only.
    [GeneratedRegex(@"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,63}$", RegexOptions.CultureInvariant)]
    private static partial Regex Shape();
}
