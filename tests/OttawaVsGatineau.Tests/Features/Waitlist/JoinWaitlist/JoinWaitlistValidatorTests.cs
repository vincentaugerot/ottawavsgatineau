using FluentValidation.TestHelper;
using OttawaVsGatineau.Features.Waitlist;
using OttawaVsGatineau.Features.Waitlist.JoinWaitlist;

namespace OttawaVsGatineau.Tests.Features.Waitlist.JoinWaitlist;

// One test per rule of the validator: change them with the fields of the command.
public sealed class JoinWaitlistValidatorTests
{
    private readonly JoinWaitlistValidator _validator = new();

    [Theory]
    [InlineData("jo@example.ca", "fr")]
    [InlineData("  Jo.Tremblay+Rapport@Example.QC.CA ", "en")]
    public void Accepts_a_complete_command(string email, string language)
    {
        _validator.TestValidate(new JoinWaitlistCommand(email, language, WaitlistConsent.CurrentVersion))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Names_every_missing_field()
    {
        var result = _validator.TestValidate(new JoinWaitlistCommand(null, null, null));

        result.ShouldHaveValidationErrorFor(command => command.Email).WithErrorMessage("Le courriel manque : écrivez votre adresse, comme nom@exemple.ca.");
        result.ShouldHaveValidationErrorFor(command => command.Language).WithErrorMessage("La langue manque : l'un de ces codes, fr, en.");
        result.ShouldHaveValidationErrorFor(command => command.ConsentVersion)
            .WithErrorMessage("Cochez la case du consentement : sans lui, la liste d'attente ne garde pas votre courriel.");
    }

    // The rule of the domain (EmailAddress.IsWellFormed), so that the 400 of the form and the aggregate never differ: one message.
    [Theory]
    [InlineData(" ")]
    [InlineData("jo")]
    [InlineData("jo@example")]
    [InlineData("jo tremblay@example.ca")]
    [InlineData("josée@example.ca")]
    public void Refuses_an_address_that_no_mail_server_delivers(string email)
    {
        var errors = _validator.TestValidate(new JoinWaitlistCommand(email, "fr", WaitlistConsent.CurrentVersion))
            .ShouldHaveValidationErrorFor(command => command.Email);

        errors.Count().ShouldBe(1);
    }

    [Theory]
    [InlineData("es")]
    [InlineData("FR")]
    [InlineData("french")]
    [InlineData("1")]
    public void Refuses_a_language_other_than_the_codes_of_the_waitlist(string language)
    {
        _validator.TestValidate(new JoinWaitlistCommand("jo@example.ca", language, WaitlistConsent.CurrentVersion))
            .ShouldHaveValidationErrorFor(command => command.Language)
            .WithErrorMessage("La langue doit être l'un de ces codes : fr, en.");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("2")]
    [InlineData("v1")]
    public void Refuses_a_version_of_the_consent_that_the_contract_does_not_know(string version)
    {
        _validator.TestValidate(new JoinWaitlistCommand("jo@example.ca", "fr", version))
            .ShouldHaveValidationErrorFor(command => command.ConsentVersion)
            .WithErrorMessage("Ce consentement n'est pas une version de son texte : 1. Rechargez la page pour lire le texte d'aujourd'hui.");
    }
}
