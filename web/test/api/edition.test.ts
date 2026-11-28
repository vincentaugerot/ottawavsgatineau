import { describe, expect, it } from "vitest";
import type { ApiClient, ApiResult, GetPath } from "../../src/api/client.ts";
import { readSiteEdition, shortFingerprint } from "../../src/api/edition.ts";

const fingerprint = "bef07c6e2fe840eb250ee9e346377d04d30c57ea222449e5ae7dbb277bff9950";

// A fake API: the years of its citations, the years whose archetypes it serves, those whose points beyond money it serves (by
// default the same), and the queries it was asked.
function fakeApi(citationYears: number[], archetypeYears: number[], pointYears: number[] = archetypeYears): { api: ApiClient; asked: string[] } {
  const asked: string[] = [];
  const answer = (path: GetPath, query: unknown): ApiResult<unknown> => {
    const written = typeof query === "string" ? query : JSON.stringify(query ?? {});
    asked.push(`${path} ${written}`);
    switch (path) {
      case "/sources":
        return { ok: true, data: [{ citations: citationYears.map((year) => ({ year })) }] };
      case "/comparisons/archetypes": {
        const year = (query as { year: number }).year;
        return archetypeYears.includes(year)
          ? { ok: true, data: [{ code: "personne-seule", query: `year=${year}&income=55000` }, { code: "navetteur", query: "other" }] }
          : { ok: false, status: 400, errors: { year: ["not covered"] } };
      }
      case "/sources/beyond-money": {
        const year = (query as { year: number }).year;
        return pointYears.includes(year) ? { ok: true, data: [{ id: "assurance-maladie" }] } : { ok: false, status: 400, errors: { year: ["no points"] } };
      }
      case "/comparisons":
        return { ok: true, data: { year: Number(String(query).slice(5, 9)), edition: { years: [2026, 2027], fingerprint }, confidenceOn: "2026-11-27" } };
      default:
        throw new Error(`unexpected ${path}`);
    }
  };
  const api = {
    get: async (path: GetPath, query?: unknown) => answer(path, query),
    require: async (path: GetPath, query?: unknown) => {
      const result = answer(path, query);
      if (!result.ok) {
        throw new Error("not ok");
      }
      return result.data;
    },
  } as unknown as ApiClient;
  return { api, asked };
}

// The years whose folder data/reference-cases/<year>/ holds cases.
const casesIn =
  (...years: number[]) =>
  (year: number): boolean =>
    years.includes(year);

describe("readSiteEdition", () => {
  it("takes the latest year whose archetypes, cases and points exist, and the edition of the comparison of its first archetype", async () => {
    const { api, asked } = fakeApi([2026, 2027, 2026, 2025], [2025, 2026]);

    const edition = await readSiteEdition(api, casesIn(2025, 2026));

    expect(edition).toEqual({ year: 2026, edition: { years: [2026, 2027], fingerprint }, computedOn: "2026-11-27" });
    expect(asked).toEqual([
      "/sources {}",
      '/comparisons/archetypes {"year":2027}',
      '/comparisons/archetypes {"year":2026}',
      '/sources/beyond-money {"year":2026}',
      "/comparisons year=2026&income=55000",
    ]);
  });

  it("stays on the year before while the latest year has its archetypes but not its reference cases", async () => {
    const { api, asked } = fakeApi([2026, 2027], [2026, 2027]);

    const edition = await readSiteEdition(api, casesIn(2026));

    expect(edition.year).toBe(2026);
    expect(asked).toEqual([
      "/sources {}",
      '/comparisons/archetypes {"year":2027}',
      '/comparisons/archetypes {"year":2026}',
      '/sources/beyond-money {"year":2026}',
      "/comparisons year=2026&income=55000",
    ]);
  });

  it("stays on the year before while the latest year has its archetypes and its cases but not its points beyond money", async () => {
    const { api, asked } = fakeApi([2026, 2027], [2026, 2027], [2026]);

    const edition = await readSiteEdition(api, casesIn(2026, 2027));

    expect(edition.year).toBe(2026);
    expect(asked).toContain('/sources/beyond-money {"year":2027}');
    expect(asked.at(-1)).toBe("/comparisons year=2026&income=55000");
  });

  it("takes the latest year once it has its archetypes, its cases and its points", async () => {
    const edition = await readSiteEdition(fakeApi([2026, 2027], [2026, 2027]).api, casesIn(2026, 2027));

    expect(edition.year).toBe(2027);
  });

  it("fails when the API serves no year with archetypes", async () => {
    await expect(readSiteEdition(fakeApi([2026], []).api, casesIn(2026))).rejects.toThrow(/no year that the site can show whole/);
  });

  it("fails when no year with archetypes has its reference cases", async () => {
    await expect(readSiteEdition(fakeApi([2026], [2026]).api, casesIn())).rejects.toThrow(/data\/reference-cases/);
  });

  it("reads the cases of the repository by default", async () => {
    const edition = await readSiteEdition(fakeApi([2026, 2099], [2026, 2099]).api);

    expect(edition.year).toBe(2026);
  });
});

describe("shortFingerprint", () => {
  it("keeps the first eight characters", () => {
    expect(shortFingerprint(fingerprint)).toBe("bef07c6e");
  });
});
