// The year of the site and the edition of its reference data, read from the API at build time, once per build: the
// wordmark and the footer of every page show them, and the site never writes them (D7, D8).
import type { ApiClient, Schemas } from "./client.ts";

export interface SiteEdition {
  /** The latest year that a comparison covers: the one whose household archetypes the API serves. */
  readonly year: number;
  /** The edition of the reference data of every comparison: its years and its fingerprint. */
  readonly edition: Schemas["EditionDto"];
  /** The day, in Ottawa, on which the API computed the comparison and its confidence levels (ISO date). */
  readonly computedOn: string;
}

/**
 * Asks the API for the edition: the years of its cited values (`GET /sources`), the latest of them whose household
 * archetypes it serves (`GET /comparisons/archetypes`), then the comparison of its first archetype (`GET /comparisons`),
 * whose answer carries the edition. The API has no endpoint of the edition alone: every comparison carries the same one.
 */
export async function readSiteEdition(api: ApiClient): Promise<SiteEdition> {
  const sources = await api.require("/sources");
  const years = [...new Set(sources.flatMap((source) => source.citations.map((citation) => citation.year)))].sort((a, b) => b - a);
  for (const year of years) {
    const archetypes = await api.get("/comparisons/archetypes", { year });
    if (!archetypes.ok) {
      if (archetypes.status === 400) {
        continue;
      }
      throw new Error(`GET /comparisons/archetypes?year=${year}: rate limited.`);
    }
    const first = archetypes.data[0];
    if (first === undefined) {
      continue;
    }
    const comparison = await api.require("/comparisons", first.query);
    return { year: comparison.year, edition: comparison.edition, computedOn: comparison.confidenceOn };
  }
  throw new Error("The API serves no year with household archetypes: the site has no comparison to show.");
}

let current: Promise<SiteEdition> | undefined;

/** The edition of this build, read once and shared by every page. */
export function siteEdition(api: () => ApiClient): Promise<SiteEdition> {
  current ??= readSiteEdition(api());
  return current;
}

/** The short fingerprint that a page shows, its first eight characters, as the edition of the maintainer's mockup. */
export function shortFingerprint(fingerprint: string): string {
  return fingerprint.slice(0, 8);
}
