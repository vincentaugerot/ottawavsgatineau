using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Waitlist;

namespace OttawaVsGatineau.Tests.Domain.Waitlist;

public sealed class EmailAddressTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Value.ShouldBe(ValidValue);
        value.ShouldBe(Valid());
        value.ToString().ShouldBe(ValidValue);
    }

    [Fact]
    public void Refuses_a_blank_Value()
    {
        Should.Throw<DomainException>(() => Create(" "));
        EmailAddress.IsWellFormed(" ").ShouldBeFalse();
        EmailAddress.IsWellFormed(null).ShouldBeFalse();
    }

    // One address is one sign-up, whatever its spelling.
    [Fact]
    public void Keeps_an_address_trimmed_and_in_lowercase()
    {
        Create("  Jo.Tremblay@Example.CA ").ShouldBe(Create("jo.tremblay@example.ca"));
        Create("  Jo.Tremblay@Example.CA ").Value.ShouldBe("jo.tremblay@example.ca");
    }

    [Theory]
    [InlineData("jo@example.ca")]
    [InlineData("jo.tremblay+rapport@courriel.example.qc.ca")]
    [InlineData("o'brien@example.com")]
    [InlineData("j_o-1@sous-domaine.example.org")]
    public void Accepts_an_address_that_a_mail_server_delivers(string address)
    {
        EmailAddress.IsWellFormed(address).ShouldBeTrue();
        Create(address).Value.ShouldBe(address);
    }

    [Theory]
    [InlineData("jo")]
    [InlineData("jo@")]
    [InlineData("@example.ca")]
    [InlineData("jo@example")]
    [InlineData("jo@@example.ca")]
    [InlineData("jo@exa mple.ca")]
    [InlineData("jo tremblay@example.ca")]
    [InlineData(".jo@example.ca")]
    [InlineData("jo.@example.ca")]
    [InlineData("jo..tremblay@example.ca")]
    [InlineData("jo@-example.ca")]
    [InlineData("jo@example-.ca")]
    [InlineData("jo@example..ca")]
    [InlineData("jo@example.c")]
    [InlineData("jo@example.ca.")]
    [InlineData("jo@example.123")]
    [InlineData("josée@example.ca")]
    [InlineData("jo@québec.ca")]
    [InlineData("jo,tremblay@example.ca")]
    [InlineData("<jo@example.ca>")]
    public void Refuses_an_address_that_no_mail_server_delivers(string address)
    {
        EmailAddress.IsWellFormed(address).ShouldBeFalse();
        Should.Throw<DomainException>(() => Create(address));
    }

    [Fact]
    public void Refuses_a_local_part_longer_than_64_characters()
    {
        var longest = new string('a', EmailAddress.MaximumLocalPartLength) + "@example.ca";

        Create(longest).Value.ShouldBe(longest);
        Should.Throw<DomainException>(() => Create("a" + longest));
    }

    [Fact]
    public void Refuses_an_address_longer_than_254_characters()
    {
        // 64 characters, the @, then labels of 62, 61 and 61 letters and .ca: 254 characters in all.
        var local = new string('a', EmailAddress.MaximumLocalPartLength);
        var domain = $"{new string('b', 62)}.{new string('b', 61)}.{new string('b', 61)}.ca";
        var longest = $"{local}@{domain}";
        longest.Length.ShouldBe(EmailAddress.MaximumLength);

        Create(longest).Value.ShouldBe(longest);
        // Its first label of 63 letters, the longest that a domain allows: one character too many in all.
        Should.Throw<DomainException>(() => Create($"{local}@b{domain}"));
    }

    // A valid EmailAddress, built anew at each call from the valid value of each field below.
    private static EmailAddress Valid() => Create(ValidValue);

    private static EmailAddress Create(string value) =>
        new(value);

    private static string ValidValue => "jo@example.ca";
}
