using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

// Valid values of the module Sources, which each test changes one field at a time.
internal static class SourcesSamples
{
    public static readonly DateOnly Today = DateOnly.FromDateTime(TestInstants.Start.UtcDateTime);

    public static readonly DateOnly RecordedOn = Today.AddDays(-30);

    public static readonly Uri Url = new("https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/taux-imposition-tranches-revenu/annee-en-cours.html");

    public static Source Source(SourceAuthority authority = SourceAuthority.A, string id = "cra-taux-federaux") =>
        new(id, "Agence du revenu du Canada", "Taux d'imposition et tranches de revenu", Url, authority, "The CRA sets the federal rates.", "fr");

    public static Interpretation Interpretation(InterpretationLevel level = InterpretationLevel.ReadAsIs) =>
        new(level, "Read as it stands in the table.");

    public static Verification Verification(VerificationStatus status = VerificationStatus.CounterChecked) =>
        new(
            status,
            status == VerificationStatus.Captured ? Verifier.Agent : Verifier.Maintainer,
            Today.AddDays(-1),
            status == VerificationStatus.Disputed ? "The rate is not in the table of the source." : null);

    public static Citation Citation(
        SourceAuthority authority = SourceAuthority.A,
        InterpretationLevel level = InterpretationLevel.ReadAsIs,
        VerificationStatus status = VerificationStatus.CounterChecked,
        DateOnly? recordedOn = null,
        DateOnly? validUntil = null,
        string sourceId = "cra-taux-federaux") =>
        new(
            Source(authority, sourceId),
            "15 %",
            "Table of the federal rates, first row",
            "2026-11-24-cra-taux-federaux",
            recordedOn ?? RecordedOn,
            Interpretation(level),
            Verification(status),
            validUntil);

    public static CitedValue CitedValue(decimal value = 0.15m, Citation? citation = null) =>
        new(value, citation ?? Citation());
}
