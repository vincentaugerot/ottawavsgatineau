// The year of the site and the edition of its reference data, read from the API at build time, once per build: the
// wordmark and the footer of every page show them, and the site never writes them (D7, D8).
import { hasReferenceCases } from "../method/cases.ts";
import type { ApiClient, Schemas } from "./client.ts";

export interface SiteEdition {
  /** The year of the site: the latest one whose archetypes, reference cases and points beyond money all exist. */
  readonly year: number;
  /** The edition of the reference data of every comparison: its years and its fingerprint. */
  readonly edition: Schemas["EditionDto"];
  /** The day, in Ottawa, on which the API computed the comparison and its confidence levels (ISO date). */
  readonly computedOn: string;
}

/** Whether data/reference-cases/<year>/ holds the reference cases of that year, which the page Méthode et sources shows (D5). */
export type ReferenceCasesOf = (year: number) => boolean;

/**
 * Asks the API for the edition: the years of its cited values (`GET /sources`), then, from the latest, the first year that the site
 * can show whole (task 5.2): the API serves its household archetypes (`GET /comparisons/archetypes`), data/reference-cases/<year>/
 * holds its cases, and the API serves its points beyond money (`GET /sources/beyond-money`); otherwise the year before. A year
 * whose last file of data/ exists answers its comparisons before its cases and its points exist (5.3 to 5.10): the site stays on the
 * year before until they do (5.12). Then the comparison of the first archetype of that year (`GET /comparisons`), whose answer
 * carries the edition. The API has no endpoint of the edition alone: every comparison carries the same one.
 */
export async function readSiteEdition(api: ApiClient, casesOf: ReferenceCasesOf = hasReferenceCases): Promise<SiteEdition> {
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
    if (first === undefined || !casesOf(year)) {
      continue;
    }
    const points = await api.get("/sources/beyond-money", { year });
    if (!points.ok) {
      if (points.status === 400) {
        continue;
      }
      throw new Error(`GET /sources/beyond-money?year=${year}: rate limited.`);
    }
    const comparison = await api.require("/comparisons", first.query);
    return { year: comparison.year, edition: comparison.edition, computedOn: comparison.confidenceOn };
  }
  throw new Error(
    "The API serves no year that the site can show whole: its household archetypes, its reference cases in data/reference-cases/<year>/ and its points beyond money.",
  );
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
