# HardSlice frictions

What got in the way while building Ottawa vs Gatineau on the HardSlice preview (`0.3.0-preview.1`), and what could make HardSlice better. Ottawa vs Gatineau is the second project built on HardSlice, after Ghostline, and the public showcase of it: Ghostline tried the path of an application heavy with stored data, this one tries the path of an application that computes, whose reference data live in versioned files and whose database holds almost nothing (`docs/architecture.md`, D1, D2 and D6). Log every friction and every suggestion, even a small one, at the moment it happens (see `AGENTS.md`, section HardSlice preview, and the common rules of `docs/product/roadmap.md`). Never fix HardSlice from this repository: each entry is triaged in the `hardslice` repository.

The last bullet of each entry gives its status: open, or fixed by the HardSlice ticket that closes it, with the workaround to remove.

Template for an entry:

```text
## <date>: <rule, template or skill> <one-line summary>

- Task: what was being built.
- What happened: the diagnostic as printed, or what was missing.
- Workaround tried, if any.
- Verdict: false positive, misleading diagnostic, missing template or skill, documentation gap, improvement suggestion, rule working as intended.
- Status: open, or fixed by the HardSlice ticket that closes it, with the workaround to remove.
```

## 2026-11-24: hardslice-api, PostgreSQL required by an application whose reads never touch a database

- Task: architecture of Ottawa vs Gatineau, before any code (`docs/architecture.md`, D1 and D2).
- What happened: the calculation reads reference data that change one to four times a year and are reviewed in git, so they live in JSON files embedded in the API; the only writes are a waitlist. HardSlice offers PostgreSQL and EF Core only, so the solution keeps `AppDbContext`, its migrations and Testcontainers for one table, and the integration tests need Docker even for the slices that never touch the database.
- Workaround tried: none. PostgreSQL is kept for the writes, as HardSlice requires; the API must start and answer without a reachable database.
- Verdict: improvement suggestion. An option of `hardslice-api` for an application without a database, or whose database is added with its first aggregate, would fit computation-centred APIs.
- Status: open.

## 2026-11-24: hardslice-query, no form for a query that computes without a stored aggregate

- Task: architecture, slices `GetSources`, `CompareHouseholds` and `GetHouseholdArchetypes` (`docs/architecture.md`, D6; roadmap 1.5 and 1.17).
- What happened: `--aggregate` is required, and every result of the template reads `Set<Aggregate>()` through EF Core. A query that computes from the domain and from reference data loaded at startup has no template: generating it against a stored aggregate would mean inventing one.
- Workaround tried: decided before the first task, with the maintainer: such a query is written by hand on the exact form that `hardslice-query` generates (one `<Slice>.cs` with the query, its DTO, its validator, an `internal` handler and a `TypedResults` endpoint, tests at the same path), and HS004, HS006, HS015, HS016 and HS018 apply to it as to any slice.
- Verdict: missing template option. Suggestion: `hardslice-query --result computed`, without `--aggregate`, whose handler receives a service of the module's public contract instead of `AppDbContext`, with its validator and the tests of its 400.
- Status: open. The tasks will use such a template as soon as it exists.

## 2026-11-24: no place for reference data that several modules read

- Task: architecture, the catalog of the reference data (`docs/architecture.md`, D1 and D6; roadmap 1.4).
- What happened: the reference data are embedded files, read and validated once at startup, then read by the modules `Taxation`, `Benefits`, `Childcare`, `Housing`, `Transportation` and `Comparison`. `AGENTS.md` and the sheet of HS017 put in `Shared/Persistence` "the stores outside the database that several modules use, such as a file or object store", but the catalog also builds value objects of the domain and has slices of its own (`GET /sources`). Nothing says whether it belongs to `Shared/Persistence` or to the public contract of a module.
- Workaround tried: planned as the public contract of module `Sources` (`Features/Sources/ReferenceCatalog`). Roadmap 1.4 records the place chosen and why.
- Verdict: documentation gap.
- Status: open.

## 2026-11-24: hardslice-value-object, no shared kernel for value objects every module uses

- Task: architecture, `Money`, `Rate` and the trace of a calculation, used by every module that computes (`docs/architecture.md`, D6).
- What happened: `hardslice-value-object` requires `--module` and writes in `src/<App>.Domain/<Module>/`. The domain belongs to no module (HS012), so any module may use them, but a value object common to all of them has no place of its own and is born in the first module that needs it (`Taxation`).
- Workaround tried: none needed: `Money` and `Rate` live in `Domain/Taxation/`, and the other modules use them from the domain.
- Verdict: improvement suggestion. A documented shared kernel folder of the domain, which `hardslice-value-object` accepts without a module.
- Status: open.

## 2026-11-24: no mechanism for the confirmation e-mail of a waitlist

- Task: architecture, the waitlist of the detailed report (`docs/architecture.md`, D6 and D11).
- What happened: a waitlist would send a confirmation e-mail after its sign-up is saved. HardSlice handles domain events inside the transaction of the command, without outbox (README, "Known limitations"), and `AGENTS.md` says to tell the user instead of writing such an effect.
- Workaround tried: none. The v1 records the sign-up and its consent and sends no e-mail.
- Verdict: known limitation, confirmed by a second project.
- Status: open.

## 2026-11-24: hardslice-api, the generated `.gitignore` leaves `.claude/settings.local.json` to be committed

- Task: roadmap 1.1, generating the solution at the root of the repository.
- What happened: the generated `.gitignore` ignores the build output and the IDE files, not `.claude/settings.local.json`, the personal settings that Claude Code writes in each clone (its allowed commands, here a symlink to a file outside the repository). Git ignored it only through the global ignore file of this machine (`~/.config/git/ignore`): on another clone it shows as untracked, in `.claude/`, a folder that HardSlice protects, so committing it by mistake would also fail the generated CI without the label `hardslice-approved`.
- Workaround tried: `.claude/settings.local.json` added to `.gitignore`, which the application owns.
- Verdict: improvement suggestion. `hardslice-api` could generate `.gitignore` with `.claude/settings.local.json`, the local file of the one agent whose kit it writes in `.claude/`.
- Status: open. Remove the line of `.gitignore` once the template writes it.

## 2026-11-24: hardslice-api, generating into an existing repository is not documented, and `.claude/` is protected as a whole

- Task: roadmap 1.1, `dotnet new hardslice-api --name OttawaVsGatineau --no-sample --output .` in a repository that already held `docs/` and, from SideHub (the tool that runs the agents of this repository), `AGENTS.md`, `GEMINI.md`, `.claude/commands/sidehub.md` and `.sidehub/`.
- What happened: once SideHub's `AGENTS.md` and `GEMINI.md` were deleted, the generation succeeded next to `docs/` and `.claude/commands/`, changed none of their files, and the first check passed (61 unit, 91 architecture and 13 integration tests). Tried separately in a temporary folder: with an `AGENTS.md` already there, `dotnet new` refuses (`Overwrite AGENTS.md`, exit code 73) and writes nothing, as it should. Two gaps remain. `docs/getting-started.md` only describes a new folder, and says nothing of `--output .`, of the files that collide (`AGENTS.md`, `GEMINI.md`, `.gitignore` and the others) nor of what to do with instructions another tool generated. And `AGENTS.md` protects "everything in `.claude/`", while other tools put their own files there (SideHub its command `.claude/commands/sidehub.md`, Claude Code its `settings.local.json`): the hooks would refuse an agent's edit of a project command in `.claude/commands/`, and `dotnet hardslice upgrade`, by its documentation, lists the files of `.claude/` that the new generation does not have, these ones included.
- Workaround tried: SideHub's instructions now go to `AGENTS.override.md`, ignored by git through `.git/info/exclude`, as in Ghostline; `.claude/commands/sidehub.md` stays ignored there too.
- Verdict: documentation gap, and improvement suggestion: a section "Generate into an existing repository" in `docs/getting-started.md`, and protecting the files HardSlice writes in `.claude/` (`CLAUDE.md`, `settings.json`, `skills/`) rather than the whole folder.
- Status: open.

## 2026-11-24: check and hooks, a tool outside .NET is neither verified nor spared

- Task: roadmap 1.2, the capture tool of the sources, a pnpm package in TypeScript in `tools/capture/` (Node 24, Playwright, `node --test`).
- What happened: nothing in HardSlice got in the way of the tool itself. `tools/` and `data/` are not protected, the hooks refused nothing, and the edit hook stays silent after the edit of a `.ts` file, as it should. Two gaps remain. First, `dotnet hardslice check` knows only the .NET solution: the tests of the tool (`pnpm --dir tools/capture test`) run only if the agent remembers to, and the only CI, `.github/workflows/hardslice.yml`, is protected, so the tool needs a workflow of its own to be verified on a pull request. `AGENTS.md` now says to run them, but nothing enforces it. Second, the reverse: the hook at the end of a turn runs the full check (43 seconds here, Docker and the integration tests included) even when the turn changed only TypeScript, JSON data or a capture, which the check does not read.
- Workaround tried: none needed. The tool has its own command, written in `AGENTS.md` (section "Capturing a source") and in `tools/capture/README.md`; `bash scripts/check.sh` and `pnpm --dir tools/capture test` both run before the commit.
- Verdict: improvement suggestion. A setting of `hardslice.json` listing extra verification commands (`"extraChecks": [{ "name": "capture", "run": "pnpm --dir tools/capture test", "paths": ["tools/capture/"] }]`), which `dotnet hardslice check` runs and the generated CI inherits, would put a tool outside .NET under the same rule "you are not done until the check passes". The hook at the end of a turn could also skip the .NET part when no file it builds or tests changed since the last check that passed.
- Status: open.

## 2026-11-24: hardslice-value-object, one `decimal Value` for value objects of several fields

- Task: roadmap 1.3, the value objects of the confidence grid in module `Sources`: `Source` (seven fields), `Citation` (eight, one of them optional), `Verification` (three), `Interpretation` (two), `CitedValue` (two) and `LineConfidence` (built from a list of cited values and a day).
- What happened: each generation writes a `sealed record` holding one `decimal Value` with the rule "cannot be negative", and two tests on it. None of the six value objects holds a lone `decimal`: every file and every test file was rewritten whole, so the template only saved the names and the paths. Worse, the generated tests break the build as soon as the constructor gets its real parameters, and since the six types reference each other, each edit of one file brought back from the edit hook the errors of the generated tests of all six (about thirty lines, repeated after every edit), until the tests were rewritten too. `LineConfidence` also exposes a list, for which the record equality is by reference: `Equals` and `GetHashCode` had to be written by hand, which neither the template nor the skill mention.
- Workaround tried: none needed. The value objects were generated one by one, then completed, and their test files written in one go before building.
- Verdict: improvement suggestion. An option `--fields <Name>:<Type>[,...]`, on the model of `--parameters` of `hardslice-command` (`--fields Level:InterpretationLevel,Justification:string`), that writes one constructor parameter and one property per field, a refusal and its test per required field (null or blank for a string, undefined for an enum), and a test of equality. The skill could also say how to keep value equality for a collection held by a value object.
- Status: open.

## 2026-11-24: no template nor guidance for the enumerations of the domain

- Task: roadmap 1.3, `SourceAuthority` (A to D), `InterpretationLevel` (1 to 3), `VerificationStatus`, `Verifier` and `ConfidenceLevel`, each in its own file of `src/OttawaVsGatineau.Domain/Sources/`.
- What happened: no template generates an enumeration, and neither `AGENTS.md` nor the skills say where one goes, whether it counts as a role for HS901, nor how a value object should check a value cast from a number that the enum does not define (`(SourceAuthority)7`). The rule "build each element with its template" leaves an enumeration in a gap: written by hand, as the task allowed. The analyzers accepted them without a diagnostic.
- Workaround tried: written by hand with explicit values (`A = 1`, so that the default `0` is never valid), each value object refusing an undefined value with `Enum.IsDefined` and a test of that refusal.
- Verdict: missing template, and documentation gap. A `hardslice-enum --module <Module> --name <Name> --values A,B,C` that writes the enum with explicit values starting at 1, or a line in the skill `add-aggregate` that says enumerations of the domain are written by hand next to the value objects and checked with `Enum.IsDefined`.
- Status: open.

## 2026-11-24: hardslice-module, a module made only of value objects works, its folders created by the first value object

- Task: roadmap 1.3, module `Sources` with no aggregate and no slice yet, only value objects and enumerations of its domain.
- What happened: nothing blocked. `hardslice-module --name Sources` wrote the contract alone, its registration took the three printed lines, and the first `hardslice-value-object` created `src/OttawaVsGatineau.Domain/Sources/` and `tests/OttawaVsGatineau.Tests/Domain/Sources/`. The generated `MapSourcesModule` declares a `group` that no slice uses yet, without a warning. The only gap is in the docs: `AGENTS.md` and the skill `add-module` go from a module straight to `add-aggregate`, and the `add-module` step "continue with add-aggregate for its first aggregate" does not say that a module may start with value objects alone.
- Workaround tried: none needed.
- Verdict: rule working as intended, and a small documentation suggestion: name the case of a module without aggregate in the last step of `add-module`.
- Status: open.

## 2026-11-24: a store loaded at startup that several modules read, placed in the public contract of a module

- Task: roadmap 1.4, `ReferenceCatalog`, which reads the embedded files of `data/`, validates them and serves them to every module (`docs/architecture.md`, D1 and D6). Follows the entry "no place for reference data that several modules read".
- What happened: two places were open. `Shared/Persistence` hosts "the stores outside the database that several modules use, such as a file or object store", and nothing in HardSlice would have refused the catalog there (HS017 only forbids a dependency on `Features`). The public contract of module `Sources` (`Features/Sources/ReferenceCatalog.cs`, the namespace `OttawaVsGatineau.Features.Sources`) was chosen, as D6 planned: the catalog is not a mere store of bytes, it builds the value objects of `Domain/Sources` (`Source`, `Citation`, `CitedValue`), applies the rules of the confidence grid (every citation names a source of the registry), serves the edition that `GetSources` (1.5) and `CompareHouseholds` (1.17) return, and the other modules reach it through a public contract, as HS012 wants. `Shared/Persistence` keeps the writes. No diagnostic either way: HardSlice says nothing of what a public contract may hold besides the module registration and the types its slices share. Second gap: how to make the application refuse to start on invalid data. A hosted service that validates at start would never run in the integration tests, whose `AppFactory` removes the hosted services of the application, and `AGENTS.md` steers away from `ValidateOnStart` for the settings of a job. The catalog is therefore loaded inside `AddSourcesModule` (`services.AddSingleton(ReferenceCatalog.LoadEmbedded())`): invalid data throw while `Program.cs` registers the services, in production and in every test that starts the application.
- Workaround tried: none needed.
- Verdict: documentation gap. The sheet of HS017 or `AGENTS.md` could say that a store which builds the types of one module's domain belongs to that module's public contract, and `Shared/Persistence` only to a store of bytes; and name the documented way to validate at startup a store loaded from files, which also holds under `AppFactory`.
- Status: open.

## 2026-11-24: embedded resources from a folder outside the web project, which works but which the edit hook does not watch

- Task: roadmap 1.4, embedding `data/**/*.json` (captures and reference cases left out) in the web project, under their path in the repository.
- What happened: nothing blocked. One `EmbeddedResource` of `src/OttawaVsGatineau/OttawaVsGatineau.csproj`, which the application owns, with `Include="../../data/**/*.json"`, `Exclude` for `data/captures/**` and `data/reference-cases/**` and `LogicalName="data/%(RecursiveDir)%(Filename)%(Extension)"`, needed no protected file. MSBuild writes `%(RecursiveDir)` with the separator of the machine, so the catalog turns a backslash into a slash. A new data file is embedded with no change to the project. One gap: the edit hook builds after the edit of a `.cs` file only, so the edit of a data file, which can stop the application from starting, is checked only by the full check at the end of the turn (the unit tests of the catalog and of the citations).
- Workaround tried: none needed.
- Verdict: improvement suggestion. The edit hook could also run the build, or a configured fast test, after the edit of a file that a project embeds (`EmbeddedResource`), or `hardslice.json` could list such paths.
- Status: open.

## 2026-11-24: no template for a service of a module's public contract

- Task: roadmap 1.4, `ReferenceCatalog`, `ReferenceDocument`, `ReferenceValue`, `ReferenceDataException` and the internal reader `ReferenceDataReader`, in `Features/Sources/`.
- What happened: the rule of this repository is to build each element with its template, but no template generates a service of a public contract, one that several slices or modules use, and that `AGENTS.md` places in `Features/<Module>/` (the skill `add-slice` speaks of one for "one use case run by two slices"). The catalog and its tests were written by hand, the task asking for it; only `ReferenceEdition` came from a template (`hardslice-value-object`, rewritten whole once more: a list of years and a fingerprint, with `Equals` written by hand for the list, as logged in 1.3). The enumeration `Jurisdiction` was written by hand too, next to the value objects of `Domain/Sources`, as the entry on enumerations says.
- Workaround tried: none needed. The unit tests live at the path of the code, in `tests/OttawaVsGatineau.Tests/Features/Sources/`, which HS018 accepts as the test folder of the module.
- Verdict: improvement suggestion. A `hardslice-contract-service --module <Module> --name <Name>` that writes the service in the module namespace, its registration line for `Add<Module>Module` and its unit test file, would close the last gap of "never by hand".
- Status: open.

## 2026-11-24: hardslice-query, a query without stored aggregate written by hand: what the rules saw, and optional filters

- Task: roadmap 1.5, slice `GetSources` (`GET /sources?year=&status=`), which reads `ReferenceCatalog` and `TimeProvider`, never `AppDbContext`.
- What happened: as D6 decided, the slice was written by hand, after generating `hardslice-query --result filtered --parameters Year:int,Status:string` against a throwaway aggregate in a scratch copy of the solution to copy its exact form (one `GetSources.cs` with the query, its DTO, its validator, an `internal` handler and a `TypedResults` endpoint; validator tests and integration tests at the same path). HS004, HS015, HS016 and HS018 held it as any slice: the edit hook reported HS015 (`'GetSourcesEndpoint.Map', which 'SourcesModule' never calls`) right after the slice file was written and before its registration, the only order in which a hand-written slice can be written, then nothing. HS006 has nothing to examine in a handler that reads no `DbSet`: it neither reports nor proves anything there, which is right, but leaves a hand-written query without the guarantee the template gives. Two gaps of the template for this need: a filter is always required (`NotNull`, `NotEmpty`, and a generated test of the 400 of a request without the filters), with no form for an optional one such as `?year=`; and a filter of an enum of the domain is a `string` whose validator checks the codes by hand, as the skill says.
- Workaround tried: nullable filters validated only when present (`InclusiveBetween(2000, 2099)` on `int?`, `Must(...).When(status is not null)` against the codes of the reference files), and the generated 400 test turned into a theory of invalid filters.
- Verdict: missing template option. Suggestions: `hardslice-query --result computed` (already logged), an optional filter in `--parameters` (`Year:int?`) with a rule applied only when present and a test of the request without it, and an enum type for a filter, bound from its code.
- Status: open.

## 2026-11-24: hardslice-query, the DTO of a list is named in the plural for each of its elements

- Task: roadmap 1.5, slice `GetSources`.
- What happened: the skill names the DTO "after the slice without its verb" (`GetScheduledTrips` returns `ScheduledTripsDto`), and `--result filtered` keeps that name for each element of the list it returns: `GetProbes` returns `IReadOnlyList<ProbesDto>`, each one a single probe. For `GetSources`, that is one `SourcesDto` per source, which reads as a list in the OpenAPI document and the TypeScript types the site will generate from it. Nothing says how to name the DTOs nested in it either (here the citations of a source, their interpretation and verification).
- Workaround tried: `SourceDto`, one source with its `CitationDto` list, `InterpretationDto` and `VerificationDto`, all in `GetSources.cs`. No rule checks the name.
- Verdict: improvement suggestion: name the element of a list in the singular (`GetSources` returns `IReadOnlyList<SourceDto>`), and say in the skill where nested DTOs go and how they are named.
- Status: open.

## 2026-11-24: HS018, a test of data that follows no slice placed in the module folder that reads the data

- Task: roadmap 1.9, the reference cases of 2026 for a single person in Ottawa (`data/reference-cases/`, `docs/reference-cases/`) and `ReferenceCasesTests`, which checks their shape without any calculation.
- What happened: nothing blocked. The test belongs to no slice and to no code of `src/` yet: the cases are the expected values of the future module `Taxation` and of the slice `Comparison/CompareHouseholds`, which do not exist. HS018 accepts a test folder only for a module or a slice that exists (`Features/<Module>/` or `Features/<Module>/<Slice>/`), so the test went to `tests/OttawaVsGatineau.Tests/Features/Sources/`, next to `ReferenceDataTests`, because it resolves the data paths and the sources of each case through `ReferenceCatalog`, the public contract of `Sources`. A folder `tests/OttawaVsGatineau.Tests/Features/Taxation/` created before its module would fail HS018 ("test folder ... has no slice"), and a folder at the root of the test project (`ReferenceCases/`) is outside what HS018 and `AGENTS.md` describe ("at the same path as the code they test"), without a rule that says whether it is allowed.
- Workaround tried: none needed; the place is recorded in the result of roadmap 1.9. When `Taxation` exists, its tests read the cases themselves; the shape check can stay in `Sources`.
- Verdict: documentation gap. The sheet of HS018 and `AGENTS.md` could say where a test of repository data or documents goes (fixtures, reference files, a check of the documentation) when it mirrors no code, for example a `tests/<Project>.Tests/Data/` folder that HS018 ignores on purpose.
- Status: open.

## 2026-11-24: hardslice-value-object, ten value objects of a calculation rewritten whole, the common ones born in a module

- Task: roadmap 1.12, module `Taxation`: `Money`, `Rate`, `ComputationStep` and `ComputationTrace`, meant for every module that computes (D6), then `CppParameters`, `EiParameters`, `FederalPayrollParameters`, `CppContributions`, `EiPremium` and `PayrollContributions`.
- What happened: each of the ten was generated by `hardslice-value-object --module Taxation` and rewritten whole, as in 1.3 and 1.4: the template writes one `decimal Value` with a rule `value < 0`, while these hold an amount with its rounding rule, a fraction, a line of a trace with five fields, a list with `Equals` written by hand, or a result computed by a method of another value object. Each generated test file then breaks the build until it is rewritten (`'Money' does not contain a definition for 'Value'`), and the edit hook prints the errors of every generated test that is not rewritten yet after every edit, more than forty lines by the tenth value object. Second point: `Money`, `Rate` and the trace are common to the modules that follow (`Comparison`, `Benefits`, `Housing`), but no template or rule knows of a shared kernel of the domain, so they live in `OttawaVsGatineau.Domain.Taxation`, as D6 decided. No diagnostic either way: HS012 checks the modules of `Features`, not the namespaces of the domain, so another module may use them from the domain freely.
- Workaround tried: none needed. The generated tests were rewritten after the value objects, then the build passed.
- Verdict: improvement suggestion (already logged for 1.3): a `--fields Name:Type,...` option of `hardslice-value-object` that writes the constructor, the properties and one test per field, and `--kind result` for a value that a method computes and returns, without rule of its own. Documentation gap: say in `AGENTS.md` or the skill `add-aggregate` where value objects common to several modules go (a module that owns them, or a folder of the domain outside any module that HardSlice recognizes).
- Status: open.

## 2026-11-24: a module whose registration translates the store that another module loads at startup

- Task: roadmap 1.12, `AddTaxationModule`, which translates `data/<year>/federal/payroll.json` into the parameters of the domain while the services are registered, so that data the domain refuses stop the application, as the result of 1.4 asked.
- What happened: the store, `ReferenceCatalog`, is registered as an instance by `AddSourcesModule`. To translate it during registration, `AddTaxationModule` reads that instance back from the `IServiceCollection` (the last descriptor of `ReferenceCatalog`), and fails with `call AddSourcesModule first` when it is absent: the order of the two lines of `Program.cs`, which `hardslice-module` prints without any order between modules, becomes a rule. A factory (`AddSingleton(provider => ...)`) would have kept the order free, but would only fail at the first request that needs the parameters, not at startup. The translation itself, `PayrollReference` and `TaxationReference` in the public contract, was written by hand: no template writes a service of a public contract (logged in 1.4). Neither HS012 nor any other rule said anything about a contract that uses the contract of another module, which is what HS012 allows.
- Workaround tried: none needed; a unit test proves both the registration and the refusal without `AddSourcesModule`.
- Verdict: documentation gap and improvement suggestion. `AGENTS.md` could name the way for a module to build its own values from the store of another at startup (an ordered registration, or a validation step that runs when the host starts, also under `AppFactory`), and `hardslice-module` could print where its `Add<Module>Module` line goes when it depends on another module.
- Status: open.

## 2026-11-24: hardslice-value-object, a domain service that composes several value objects has no form of its own

- Task: roadmap 1.13, the federal income tax of a resident of Ontario: `TaxBracket`, `BracketSchedule`, `BasicPersonalAmount`, `CppTaxTreatment`, `FederalIncomeTaxParameters` and the result `FederalIncomeTax`, and the calculation that composes them with the payroll contributions of 1.12.
- What happened: D6 plans "value objects and pure domain services", and the task asked to note whether the rules or the skills push towards another form. They do: `AGENTS.md` (golden rule 4) and the skill `add-aggregate` put "a rule computed from values" in "a property or a method of a value object", and `hardslice-value-object` is the only template of the domain without aggregate. No template, skill or rule names a domain service, a stateless type that composes several value objects; a static class written by hand would have been the only element of the task outside every template, which the common rules of the roadmap forbid. So the calculation became a method of the value object of the parameters, `FederalIncomeTaxParameters.TaxOn(employmentIncome, contributions)`, that composes `BracketSchedule.TaxOn`, `BasicPersonalAmount.For`, `Rate.Of` and the contributions of 1.12; the tax treatment of the CPP rides on `CppContributions`, so that the method needs no third parameter. The form works and reads well for one jurisdiction, but 1.14 (Ontario, which needs the federal net income) and 1.17 (`HouseholdBudget`, which D6 calls a service) will compose results of several parameter objects, where a method of one of them is an arbitrary owner. No rule says anything either way: HS007 and HS901 never look at a type of the domain that is neither an entity nor an event. Second point, again: the six value objects were generated then rewritten whole (one `decimal Value`, logged in 1.12), and the generated instructions say that a broken rule is "answered with 400" and that "a slice builds it from the fields of its request", while these are built from reference data at startup, where a `DomainException` stops the application.
- Workaround tried: none needed. The calculation is a method of `FederalIncomeTaxParameters`; the result is a value object with its trace; the domain stays pure and tested without the reference data (`TaxationSamples`).
- Verdict: missing template option and documentation gap. Suggestions: a `hardslice-domain-service --module <Module> --name <Name>` template (a stateless `static class` or `sealed class` of the domain, with its unit tests) and a section of `add-aggregate` that says when a rule that composes several value objects goes in a service rather than in one of them; and printed instructions of `hardslice-value-object` that do not assume a request, for a value object built from configuration or reference data.
- Status: open.

## 2026-11-24: hardslice-value-object, generated tests that do not compile block the tests of the reference cases written first

- Task: roadmap 1.14, the Ontario income tax of a resident of Ontario: `SurtaxTier`, `OntarioSurtax`, `HealthPremiumTier`, `OntarioHealthPremium`, `OntarioTaxReduction`, `LowIncomeTaxCredit`, `OntarioIncomeTaxParameters`, the result `OntarioIncomeTax`, and `OntarioTaxesAndContributions`, the total of the payroll contributions, the federal and the Ontario income tax.
- What happened: D5 and the roadmap ask for the tests of the reference cases before the code. The nine value objects were generated by `hardslice-value-object --module Taxation`, then their real shape written: from that moment, the nine generated test files, which build `new <Name>(12.5m)` and read `.Value`, no longer compile, and the tests of the cases written first cannot run until all nine are rewritten (the edit hook printed about forty build errors of generated tests after each edit of the domain). The order "tests of the cases, then the code, then the unit tests" turns into "everything at once". Second point, as in 1.13: the Ontario calculation composes the federal result (`OntarioIncomeTaxParameters.TaxOn(federal)`) and the total composes three results (`OntarioTaxesAndContributions`, a value object whose constructor checks that the three were computed on the same income), forms that a domain service would carry better; no rule or skill pointed to another form, and nothing broke a rule. Third point: the multiplier of the Ontario tax reduction (`$.taxReduction.multiplier`, 2) is neither an amount nor a rate; the value object holds a `decimal`, which no rule checks either way.
- Workaround tried: none needed. The nine generated tests were rewritten after the code, then the case tests ran and passed at the first run.
- Verdict: improvement suggestion (extends the entry of 1.12): generated tests that compile whatever the shape given to the value object (for example a single test with the marker and no call to the constructor), or a `--fields` option, so that a test-first flow keeps running; and, again, a template or a section of `add-aggregate` for a domain service that composes several results.
- Status: open.

## 2026-11-24: hardslice-value-object, a second plan computed like the first is duplicated whole, with no form to share the computation

- Task: roadmap 1.15, the payroll contributions of an employee in Quebec: `QppParameters`, `QppContributions`, `QpipParameters`, `QpipPremium`, `QuebecPayrollParameters` and the result `QuebecPayrollContributions`, beside `CppParameters`, `CppContributions`, `EiParameters` and `EiPremium` of 1.12.
- What happened: the Quebec Pension Plan computes exactly like the Canada Pension Plan (earnings up to the maximum less the exemption, two rates, earnings between both maximums at a third rate), with other rates, other line identifiers (`qpp.*`, part 2 of the Quebec schedule 8) and another tax treatment (federal and Quebec, read in 1.16). The QPIP computes like EI (earnings up to a maximum, one rate). `hardslice-value-object` generates one `sealed record` at a time, and nothing in `AGENTS.md`, the skill `add-aggregate` or the rule sheets says how two value objects of one module share a computation: a `sealed record` cannot be derived, an abstract base record is a type with no template and no role that HS901 names, and a static helper is the domain service that has no form (logged in 1.13). So `QppParameters.ContributionsOn` and `QpipParameters.PremiumOn` repeat those of the CPP and EI, about forty lines, each tested on its own. EI itself was reused as is: `EiParameters` at the rate in Quebec, built from `$.ei.quebecEmployeeRate`, gives the same `EiPremium` and the same lines as the cases want. Second point, as before: the six generated files were rewritten whole (one `decimal Value`), and the printed instructions again say "answered with 400" and "a slice builds it from the fields of its request" for parameters built from reference data at startup. This time the six were generated first, then the test of the cases, the code and the unit tests written in one pass through the shell, so the generated tests never broke a build that the hooks watched.
- Workaround tried: none needed. The duplication is small, each plan has its own messages (QPP, QPIP), and the cases were exact to the cent at the first run.
- Verdict: improvement suggestion and documentation gap: a paragraph of `add-aggregate` on two value objects of one module that share a computation (a shared value object that both hold, such as a `ContributionSchedule` of maximums and rates, or a domain service), which would also give the lines of each plan a place.
- Status: open.

## 2026-11-24: hardslice-value-object, the federal tax of a resident of Quebec duplicates that of Ontario, and a treatment shared by two plans needs one overload per plan

- Task: roadmap 1.16, the Quebec income tax and the federal income tax of a resident of Quebec: `QppQuebecTaxTreatment`, `WorkerDeduction`, `LivingAloneAmount`, `QuebecIncomeTaxParameters`, the results `QuebecIncomeTax` and `QuebecResidentFederalIncomeTax`, and `QuebecTaxesAndContributions`, the total of a resident of Quebec; the tax treatments of the QPP and of the QPIP added to `QppParameters`, `QppContributions`, `QpipParameters` and `QpipPremium`, and the Quebec abatement to `FederalIncomeTaxParameters`.
- What happened: the federal income tax of a resident of Quebec is that of a resident of Ontario with three differences (the QPP in place of the CPP, the QPIP premium among the credits, the abatement), and its trace differs by three lines and one form line (line 77 of part A of the 5005-R, not 76). As in 1.15, nothing says how two value objects share a computation: `FederalIncomeTax`, a `sealed record`, cannot be derived, and an abstract base record or a domain service has no template. So `FederalIncomeTaxParameters.TaxOnQuebecResident` and the result `QuebecResidentFederalIncomeTax` repeat `TaxOn` and `FederalIncomeTax`, about 150 lines, each tested on its own. Second point: the federal tax treatment of the QPP has the shape and the rule of that of the CPP, so `CppTaxTreatment` serves both, but it reads the contributory earnings and the second enhancement of two unrelated records, `CppContributions` and `QppContributions`: `BaseAmountOf` and `EnhancedDeductionOf` gained one overload per plan, since an interface shared by two value objects is a type that no template writes and no role of `hardslice.json` names. Third point, as in 1.14: the seven generated test files stopped compiling as soon as their value objects took their shape, so the tests of the cases written first could only run after the seven generated tests were moved out of the project for one run (the cases were then exact to the cent at the first run), and the edit hook printed their build errors after each edit until they were rewritten.
- Workaround tried: the duplication and the overloads, kept small and tested; the generated tests moved aside for one test run, then rewritten.
- Verdict: improvement suggestion, extends the entries of 1.13 to 1.15: a form for a computation that two value objects share (a domain service template, or a section of `add-aggregate` on a shared value object such as the earnings of a pension plan that both contributions hold), and generated tests that compile whatever the shape given to the value object.
- Status: open.
