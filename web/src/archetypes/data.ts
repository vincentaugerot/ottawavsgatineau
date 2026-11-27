// What the pages of the household archetypes read from the API at build time (task 4.7): the archetypes of the year of the site
// (GET /comparisons/archetypes), then the comparison of each by its query (GET /comparisons), once per build and shared by the
// list, the page of each archetype and the paths that Astro writes. The API decides which archetypes exist: one page each.
import { buildApi } from "../api/address.ts";
import type { Schemas } from "../api/client.ts";
import { siteEdition } from "../api/edition.ts";

export interface ArchetypeData {
  readonly year: number;
  readonly archetypes: readonly { readonly archetype: Schemas["HouseholdArchetypeDto"]; readonly response: Schemas["ComparisonDto"] }[];
  readonly neighbourhoods: readonly Schemas["NeighbourhoodDto"][];
}

async function read(): Promise<ArchetypeData> {
  const { year } = await siteEdition(buildApi);
  const api = buildApi();
  const archetypes = await api.require("/comparisons/archetypes", { year });
  const neighbourhoods = await api.require("/housing/neighbourhoods", { year });
  const compared = [];
  for (const archetype of archetypes) {
    compared.push({ archetype, response: await api.require("/comparisons", archetype.query) });
  }
  return { year, archetypes: compared, neighbourhoods };
}

let current: Promise<ArchetypeData> | undefined;

/** The archetypes of this build and their comparisons, read once. */
export function archetypeData(): Promise<ArchetypeData> {
  current ??= read();
  return current;
}
