using System.Text;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class ReferenceEditionTests
{
    private const string Fingerprint = "9bd985bdf0a436f0b759608de1a9e2030d5d48cde8c001f305db09a7bd8feb42";

    // Two files whose fingerprint was computed with the command of data/README.md, in a folder that held only them:
    // find data -name '*.json' | LC_ALL=C sort | xargs sha256sum | sha256sum
    private static readonly Dictionary<string, byte[]> Files = new()
    {
        ["data/sources.json"] = Encoding.UTF8.GetBytes("{\"sources\":[]}\n"),
        ["data/2026/federal/income-tax.json"] = Encoding.UTF8.GetBytes("é\n"),
    };

    [Fact]
    public void Holds_its_years_in_ascending_order_and_its_fingerprint()
    {
        var edition = new ReferenceEdition([2027, 2026], Fingerprint);

        edition.Years.ShouldBe([2026, 2027]);
        edition.Fingerprint.ShouldBe(Fingerprint);
    }

    [Fact]
    public void Equals_another_edition_of_the_same_years_and_fingerprint()
    {
        var edition = new ReferenceEdition([2026, 2027], Fingerprint);

        edition.ShouldBe(new ReferenceEdition([2027, 2026], Fingerprint));
        edition.GetHashCode().ShouldBe(new ReferenceEdition([2027, 2026], Fingerprint).GetHashCode());
        edition.ShouldNotBe(new ReferenceEdition([2026], Fingerprint));
        edition.ShouldNotBe(new ReferenceEdition([2026, 2027], new string('0', 64)));
    }

    [Fact]
    public void Accepts_an_edition_without_any_year()
    {
        new ReferenceEdition([], Fingerprint).Years.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    [InlineData(0)]
    public void Refuses_a_year_out_of_range(int year)
    {
        Should.Throw<DomainException>(() => new ReferenceEdition([2026, year], Fingerprint)).Message.ShouldContain(year.ToString());
    }

    [Fact]
    public void Refuses_a_year_twice()
    {
        Should.Throw<DomainException>(() => new ReferenceEdition([2026, 2026], Fingerprint)).Message.ShouldContain("2026 appears twice");
    }

    [Fact]
    public void Refuses_missing_years()
    {
        Should.Throw<DomainException>(() => new ReferenceEdition(null!, Fingerprint));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("9BD985BDF0A436F0B759608DE1A9E2030D5D48CDE8C001F305DB09A7BD8FEB42")]
    [InlineData("9bd985bdf0a436f0b759608de1a9e2030d5d48cde8c001f305db09a7bd8feb4")]
    [InlineData("9bd985bdf0a436f0b759608de1a9e2030d5d48cde8c001f305db09a7bd8feb4g")]
    public void Refuses_a_fingerprint_that_is_not_a_lowercase_SHA_256(string? fingerprint)
    {
        Should.Throw<DomainException>(() => new ReferenceEdition([2026], fingerprint!));
    }

    [Fact]
    public void Computes_the_fingerprint_that_sha256sum_gives_for_the_files()
    {
        ReferenceEdition.FingerprintOf(Files).ShouldBe(Fingerprint);
    }

    [Fact]
    public void Computes_the_same_fingerprint_whatever_the_order_of_the_files()
    {
        ReferenceEdition.FingerprintOf(Files.Reverse()).ShouldBe(Fingerprint);
    }

    [Fact]
    public void Computes_another_fingerprint_when_one_byte_or_one_path_changes()
    {
        var changedByte = new Dictionary<string, byte[]>(Files) { ["data/sources.json"] = Encoding.UTF8.GetBytes("{\"sources\":[]} \n") };
        var changedPath = new Dictionary<string, byte[]>
        {
            ["data/sources.json"] = Files["data/sources.json"],
            ["data/2026/ontario/income-tax.json"] = Files["data/2026/federal/income-tax.json"],
        };

        ReferenceEdition.FingerprintOf(changedByte).ShouldNotBe(Fingerprint);
        ReferenceEdition.FingerprintOf(changedPath).ShouldNotBe(Fingerprint);
    }

    [Fact]
    public void Refuses_to_fingerprint_no_file()
    {
        Should.Throw<DomainException>(() => ReferenceEdition.FingerprintOf([]));
        Should.Throw<DomainException>(() => ReferenceEdition.FingerprintOf(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("/data/sources.json")]
    [InlineData("data\\sources.json")]
    public void Refuses_to_fingerprint_a_file_whose_path_is_not_relative_with_forward_slashes(string path)
    {
        Should.Throw<DomainException>(() => ReferenceEdition.FingerprintOf([new(path, [1])]));
    }

    [Fact]
    public void Refuses_to_fingerprint_a_file_without_its_bytes_or_twice()
    {
        Should.Throw<DomainException>(() => ReferenceEdition.FingerprintOf([new("data/sources.json", null!)]));
        Should.Throw<DomainException>(() => ReferenceEdition.FingerprintOf([new("data/sources.json", [1]), new("data/sources.json", [2])]));
    }
}
