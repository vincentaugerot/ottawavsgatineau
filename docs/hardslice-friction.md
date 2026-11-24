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
