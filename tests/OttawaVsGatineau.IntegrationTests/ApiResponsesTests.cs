using System.Text;

namespace OttawaVsGatineau.IntegrationTests;

// The comparison of ApiResponses (task 5.2): the two masked values, a byte changed found at its JSON path, a head changed.
public sealed class ApiResponsesTests
{
    private const string Head = "GET /comparisons?year=2026&income=55000\n200 application/json; charset=utf-8\n\n";

    private const string Fingerprint = "c7801aa28858479f64b77e8a5765ef75c3313692bb71f71f0063b76996103b59";

    [Fact]
    public void Masks_the_fingerprint_of_the_edition_and_the_trace_id_only()
    {
        var body = $$"""{"fingerprint":"{{Fingerprint}}","edition":{"years":[2026,2027],"fingerprint":"{{Fingerprint}}"},"traceId":"00-ab-cd-00"}""";

        Encoding.UTF8.GetString(ApiResponses.Mask(Encoding.UTF8.GetBytes(body))).ShouldBe(
            $$"""{"fingerprint":"{{Fingerprint}}","edition":{"years":[2026,2027],"fingerprint":"masked"},"traceId":"masked"}""");
    }

    [Fact]
    public void Keeps_every_byte_of_a_body_without_them()
    {
        var body = Encoding.UTF8.GetBytes("{\"amount\":1 234}");

        ApiResponses.Mask(body).ShouldBeSameAs(body);
    }

    [Fact]
    public void Finds_no_difference_between_the_same_bytes() =>
        ApiResponses.Difference(File("""{"a":[1,2]}"""), File("""{"a":[1,2]}""")).ShouldBeNull();

    [Fact]
    public void Finds_a_byte_changed_at_its_json_path() =>
        ApiResponses.Difference(File("""{"lines":[{"ottawa":100.00}]}"""), File("""{"lines":[{"ottawa":100.01}]}"""))
            .ShouldBe($"byte {Head.Length + 25} differs, at $.lines[0].ottawa: 100.00 became 100.01.");

    [Fact]
    public void Finds_a_property_added_removed_or_moved()
    {
        ApiResponses.Difference(File("""{"a":1}"""), File("""{"a":1,"b":2}""")).ShouldEndWith("at $.b: added.");
        ApiResponses.Difference(File("""{"a":1,"b":2}"""), File("""{"a":1}""")).ShouldEndWith("at $.b: removed.");
        ApiResponses.Difference(File("""{"a":1,"b":2}"""), File("""{"b":2,"a":1}""")).ShouldEndWith("at $: its properties moved.");
        ApiResponses.Difference(File("""{"a":[1]}"""), File("""{"a":[1,2]}""")).ShouldEndWith("at $.a: 1 items became 2.");
    }

    [Fact]
    public void Finds_every_path_that_changed_up_to_its_maximum()
    {
        ApiResponses.Difference(File("""{"edition":{"years":[2026]},"a":1,"b":2}"""), File("""{"edition":{"years":[2026,2027]},"a":1,"b":3}"""))
            .ShouldEndWith("at $.edition.years: 1 items became 2; $.b: 2 became 3.");
        var many = string.Join(',', Enumerable.Range(0, 10).Select(index => $"\"p{index}\":{index}"));
        var changed = string.Join(',', Enumerable.Range(0, 10).Select(index => $"\"p{index}\":{index + 1}"));
        var difference = ApiResponses.Difference(File($"{{{many}}}"), File($"{{{changed}}}"))!;
        difference.ShouldEndWith("$.p4: 4 became 5; and more.");
        difference.ShouldNotContain("$.p5");
    }

    [Fact]
    public void Finds_the_same_json_written_otherwise() =>
        ApiResponses.Difference(File("""{"a":1}"""), File("""{ "a":1}""")).ShouldEndWith("the same JSON written otherwise.");

    [Fact]
    public void Finds_a_status_changed_in_the_head() =>
        ApiResponses.Difference(File("{}"), Encoding.UTF8.GetBytes(Head.Replace("200 ", "400 ", StringComparison.Ordinal) + "{}"))
            .ShouldStartWith("the head changed");

    private static byte[] File(string body) => Encoding.UTF8.GetBytes(Head + body);
}
