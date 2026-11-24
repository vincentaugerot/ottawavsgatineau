using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Sources.GetSources;

namespace OttawaVsGatineau.Tests.Features.Sources.GetSources;

// One test per rule of the validator: both filters are optional, and each one, when present, has the shape of the reference files.
public sealed class GetSourcesValidatorTests
{
    private readonly GetSourcesValidator _validator = new();

    [Fact]
    public void Accepts_a_query_without_filters()
    {
        _validator.TestValidate(new GetSourcesQuery(null, null))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("captured")]
    [InlineData("counter-checked")]
    [InlineData("reviewed")]
    [InlineData("disputed")]
    public void Accepts_each_status_of_the_reference_files(string status)
    {
        _validator.TestValidate(new GetSourcesQuery(2026, status))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("verified")]
    [InlineData("Captured")]
    [InlineData("counter_checked")]
    [InlineData("")]
    public void Refuses_a_status_the_reference_files_cannot_write(string status)
    {
        _validator.TestValidate(new GetSourcesQuery(null, status))
            .ShouldHaveValidationErrorFor(query => query.Status)
            .WithErrorMessage("'status' must be one of captured, counter-checked, reviewed, disputed.");
    }

    [Theory]
    [InlineData(2000)]
    [InlineData(2026)]
    [InlineData(2099)]
    public void Accepts_a_year_of_the_format_of_the_reference_files(int year)
    {
        _validator.TestValidate(new GetSourcesQuery(year, null))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    [InlineData(26)]
    public void Refuses_a_year_outside_the_format_of_the_reference_files(int year)
    {
        _validator.TestValidate(new GetSourcesQuery(year, null))
            .ShouldHaveValidationErrorFor(query => query.Year);
    }
}
