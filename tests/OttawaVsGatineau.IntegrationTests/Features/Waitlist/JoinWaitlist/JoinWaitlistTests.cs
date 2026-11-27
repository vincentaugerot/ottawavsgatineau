using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Domain.Waitlist;
using OttawaVsGatineau.Features.Waitlist;
using OttawaVsGatineau.Features.Waitlist.JoinWaitlist;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.IntegrationTests.Features.Waitlist.JoinWaitlist;

// The sign-up to the waitlist by HTTP, on the PostgreSQL of Testcontainers migrated by the migrations of the solution: the row
// stored with its consent and its instant, the 400 of each field in French, and an address already on the list answered as a new
// one, without a 409 that would tell a third party that it is registered. Each test signs up addresses of its own.
public sealed class JoinWaitlistTests(PostgresDatabase database)
{
    private const string Route = WaitlistModule.Route;

    private static readonly DateTimeOffset Now = new(2026, 11, 27, 23, 42, 0, TimeSpan.Zero);

    [Fact]
    public async Task Records_the_sign_up_with_its_language_its_consent_and_the_instant_it_was_received()
    {
        await using var app = new AppFactory(database);
        using var instance = At(app, Now);
        var address = NewAddress();
        var command = new JoinWaitlistCommand($"  {address.ToUpperInvariant()} ", "fr", WaitlistConsent.CurrentVersion);

        var response = await instance.CreateClient().PostAsJsonAsync(Route, command, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var receipt = await response.Content.ReadFromJsonAsync<WaitlistReceiptDto>(TestContext.Current.CancellationToken);
        receipt.ShouldBe(new WaitlistReceiptDto(address, "fr", WaitlistConsent.CurrentVersion));
        var stored = await StoredAsync(address);
        stored.Count.ShouldBe(1);
        stored[0].Email.Value.ShouldBe(address);
        stored[0].Language.ShouldBe(WaitlistLanguage.French);
        stored[0].ConsentVersion.ShouldBe(WaitlistConsent.CurrentVersion);
        stored[0].ReceivedAt.ShouldBe(Now);
    }

    [Fact]
    public async Task Records_the_language_that_the_person_chose()
    {
        await using var app = new AppFactory(database);
        var address = NewAddress();

        var response = await app.CreateClient().PostAsJsonAsync(Route, new JoinWaitlistCommand(address, "en", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await StoredAsync(address)).Single().Language.ShouldBe(WaitlistLanguage.English);
    }

    // The same answer, status and body, for an address already on the list, in any spelling: it never tells a third party that the
    // address is registered, and a third party never changes the language nor the consent of the first sign-up.
    [Fact]
    public async Task Answers_an_address_already_on_the_list_as_a_new_one_and_keeps_its_first_sign_up()
    {
        await using var app = new AppFactory(database);
        using var first = At(app, Now);
        using var later = At(app, Now.AddDays(1));
        var address = NewAddress();

        var signedUp = await first.CreateClient().PostAsJsonAsync(Route, new JoinWaitlistCommand(address, "fr", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);
        var again = await later.CreateClient().PostAsJsonAsync(Route, new JoinWaitlistCommand(address.ToUpperInvariant(), "en", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);
        var newOne = await later.CreateClient().PostAsJsonAsync(Route, new JoinWaitlistCommand(NewAddress(), "en", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);

        signedUp.StatusCode.ShouldBe(HttpStatusCode.OK);
        again.StatusCode.ShouldBe(newOne.StatusCode);
        again.Content.Headers.ContentType.ShouldBe(newOne.Content.Headers.ContentType);
        (await again.Content.ReadFromJsonAsync<WaitlistReceiptDto>(TestContext.Current.CancellationToken))
            .ShouldBe(new WaitlistReceiptDto(address, "en", WaitlistConsent.CurrentVersion));
        var stored = (await StoredAsync(address)).Single();
        stored.Language.ShouldBe(WaitlistLanguage.French);
        stored.ReceivedAt.ShouldBe(Now);
    }

    // Two sign-ups of the same address at the same time: the second waits on the lock of the first, then finds its row, instead of
    // breaking the unique index with a 409. The first is held after its handler, before its commit, while the second waits.
    [Fact]
    public async Task Answers_two_sign_ups_of_the_same_address_at_the_same_time_alike_and_stores_one()
    {
        await using var app = new AppFactory(database);
        using var hold = app.HoldBeforeCommit<JoinWaitlistCommand>();
        var client = app.CreateClient();
        var address = NewAddress();

        var first = client.PostAsJsonAsync(Route, new JoinWaitlistCommand(address, "fr", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);
        await hold.WaitUntilHeldAsync(TestContext.Current.CancellationToken);
        var second = client.PostAsJsonAsync(Route, new JoinWaitlistCommand(address, "fr", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);
        await WaitUntilASignUpWaitsForTheLockAsync();
        hold.Release();

        var responses = await Task.WhenAll(first, second);
        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.OK, HttpStatusCode.OK]);
        (await responses[0].Content.ReadAsStringAsync(TestContext.Current.CancellationToken))
            .ShouldBe(await responses[1].Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        (await StoredAsync(address)).Count.ShouldBe(1);
    }

    [Fact]
    public async Task Rejects_an_invalid_command_with_a_validation_problem_before_its_handler()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().PostAsJsonAsync(Route, new JoinWaitlistCommand(null, null, null), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe(["email", "language", "consentVersion"]);
        problem.Errors["email"].ShouldBe(["Le courriel manque : écrivez votre adresse, comme nom@exemple.ca."]);
        problem.Errors["language"].ShouldBe(["La langue manque : l'un de ces codes, fr, en."]);
        problem.Errors["consentVersion"].ShouldBe(["Cochez la case du consentement : sans lui, la liste d'attente ne garde pas votre courriel."]);
    }

    // Each field at fault, under its name, with the message that the form of the site shows under it; nothing is stored.
    [Theory]
    [InlineData("jo@example", "fr", "1", "email", "Ce courriel n'est pas une adresse qu'un serveur de courriel livre : écrivez-la comme nom@exemple.ca, sans espace ni accent.")]
    [InlineData("jo@québec.ca", "fr", "1", "email", "Ce courriel n'est pas une adresse qu'un serveur de courriel livre : écrivez-la comme nom@exemple.ca, sans espace ni accent.")]
    [InlineData("jo@example.ca", "es", "1", "language", "La langue doit être l'un de ces codes : fr, en.")]
    [InlineData("jo@example.ca", "FR", "1", "language", "La langue doit être l'un de ces codes : fr, en.")]
    [InlineData("jo@example.ca", "fr", "0", "consentVersion", "Ce consentement n'est pas une version de son texte : 1. Rechargez la page pour lire le texte d'aujourd'hui.")]
    [InlineData("jo@example.ca", "fr", "", "consentVersion", "Cochez la case du consentement : sans lui, la liste d'attente ne garde pas votre courriel.")]
    public async Task Names_the_field_at_fault_and_stores_nothing(string email, string language, string consentVersion, string field, string message)
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().PostAsJsonAsync(Route, new JoinWaitlistCommand(email, language, consentVersion), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe([field]);
        problem.Errors[field].ShouldBe([message]);
        (await StoredAsync(email)).ShouldBeEmpty();
    }

    // The rest of the API computes without a reachable database (D2): only the sign-up needs it, and fails without it.
    [Fact]
    public async Task Fails_the_sign_up_without_a_reachable_database_while_the_rest_of_the_API_answers()
    {
        await using var app = new AppFactory(database);
        using var unreachable = app.WithWebHostBuilder(builder => builder.UseSetting(
            $"ConnectionStrings:{PersistenceServiceCollectionExtensions.ConnectionStringName}",
            "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=1"));
        var client = unreachable.CreateClient();

        var consent = await client.GetAsync(Route + "/consent", TestContext.Current.CancellationToken);
        var invalid = await client.PostAsJsonAsync(Route, new JoinWaitlistCommand("jo", "fr", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);
        var signUp = await client.PostAsJsonAsync(Route, new JoinWaitlistCommand(NewAddress(), "fr", WaitlistConsent.CurrentVersion), TestContext.Current.CancellationToken);

        consent.StatusCode.ShouldBe(HttpStatusCode.OK);
        invalid.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        signUp.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
    }

    private static string NewAddress() => $"jo.{Guid.NewGuid():N}@example.ca";

    private static WebApplicationFactory<Program> At(AppFactory app, DateTimeOffset now) =>
        app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(new FakeTimeProvider(now))));

    private async Task<List<WaitlistSignup>> StoredAsync(string address)
    {
        await using var db = database.CreateDbContext();
        if (!EmailAddress.IsWellFormed(address))
            return [];

        var email = new EmailAddress(address);
        return await db.Set<WaitlistSignup>().AsNoTracking().Where(signup => signup.Email == email).ToListAsync(TestContext.Current.CancellationToken);
    }

    // A transaction that waits for an advisory lock: the second sign-up, behind the first, held before its commit.
    private async Task WaitUntilASignUpWaitsForTheLockAsync()
    {
        await using var db = database.CreateDbContext();
        var deadline = DateTimeOffset.UtcNow.AddSeconds(30);
        while (DateTimeOffset.UtcNow < deadline)
        {
            var waiting = await db.Database
                .SqlQuery<int>($"SELECT count(*)::int AS \"Value\" FROM pg_locks WHERE locktype = 'advisory' AND NOT granted")
                .SingleAsync(TestContext.Current.CancellationToken);
            if (waiting > 0)
                return;
            await Task.Delay(TimeSpan.FromMilliseconds(50), TestContext.Current.CancellationToken);
        }

        throw new TimeoutException("The second sign-up never waited for the lock of the first.");
    }
}
