using OttawaVsGatineau.Domain.Waitlist;
using OttawaVsGatineau.Features.Waitlist;

namespace OttawaVsGatineau.Tests.Features.Waitlist;

public sealed class WaitlistNamesTests
{
    [Fact]
    public void Gives_each_language_of_the_domain_a_code_that_reads_back_to_it()
    {
        foreach (var language in Enum.GetValues<WaitlistLanguage>())
            WaitlistNames.LanguageOf(WaitlistNames.CodeOf(language)).ShouldBe(language);

        WaitlistNames.AllLanguages.ShouldBe(["fr", "en"]);
        WaitlistNames.CodeOf(WaitlistLanguage.French).ShouldBe("fr");
        WaitlistNames.CodeOf(WaitlistLanguage.English).ShouldBe("en");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("FR")]
    [InlineData("es")]
    public void Knows_no_other_code(string? code)
    {
        WaitlistNames.IsLanguage(code).ShouldBeFalse();
        if (code is not null)
            Should.Throw<ArgumentException>(() => WaitlistNames.LanguageOf(code));
    }

    [Fact]
    public void Writes_no_code_for_a_language_that_the_domain_does_not_define()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => WaitlistNames.CodeOf((WaitlistLanguage)7));
    }
}
