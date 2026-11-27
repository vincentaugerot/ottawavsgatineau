import { describe, expect, it } from "vitest";
import type { ApiClient, ApiResult, GetPath } from "../../src/api/client.ts";
import { readSiteEdition, shortFingerprint } from "../../src/api/edition.ts";

const fingerprint = "bef07c6e2fe840eb250ee9e346377d04d30c57ea222449e5ae7dbb277bff9950";

// A fake API: the years of its citations, the years whose archetypes it serves, and the queries it was asked.
function fakeApi(citationYears: number[], archetypeYears: number[]): { api: ApiClient; asked: string[] } {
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

describe("readSiteEdition", () => {
  it("takes the latest year whose archetypes the API serves, and the edition of the comparison of its first archetype", async () => {
    const { api, asked } = fakeApi([2026, 2027, 2026, 2025], [2025, 2026]);

    const edition = await readSiteEdition(api);

    expect(edition).toEqual({ year: 2026, edition: { years: [2026, 2027], fingerprint }, computedOn: "2026-11-27" });
    expect(asked).toEqual([
      "/sources {}",
      '/comparisons/archetypes {"year":2027}',
      '/comparisons/archetypes {"year":2026}',
      "/comparisons year=2026&income=55000",
    ]);
  });

  it("fails when the API serves no year with archetypes", async () => {
    await expect(readSiteEdition(fakeApi([2026], []).api)).rejects.toThrow(/no year with household archetypes/);
  });
});

describe("shortFingerprint", () => {
  it("keeps the first eight characters", () => {
    expect(shortFingerprint(fingerprint)).toBe("bef07c6e");
  });
});
