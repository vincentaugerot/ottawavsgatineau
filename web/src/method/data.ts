// What the page Méthode et sources reads at build time (task 4.10), once per build: the edition of the site, every source of the
// registry with its citations and the confidence of each (GET /sources, D3, D8), the comparisons of the archetypes, which name each
// line item and check the table of src/method/postes.ts, the points beyond money, which cite sources of the registry, and the
// reference cases of the year of the site, data files of data/reference-cases/ that the API does not serve (D5).
import { archetypeData } from "../archetypes/data.ts";
import { buildApi } from "../api/address.ts";
import type { Schemas } from "../api/client.ts";
import { siteEdition, type SiteEdition } from "../api/edition.ts";
import { beyondMoneyData, type BeyondMoneyPoint } from "../beyond-money/data.ts";
import { readReferenceCases, type ReferenceCase } from "./cases.ts";
import { checkPostes, type Poste, cashFlow } from "./postes.ts";

export interface MethodData {
  readonly edition: SiteEdition;
  readonly sources: readonly Schemas["SourceDto"][];
  readonly labels: ReadonlyMap<Exclude<Poste, typeof cashFlow>, string>;
  readonly archetypes: readonly Schemas["HouseholdArchetypeDto"][];
  readonly points: readonly BeyondMoneyPoint[];
  readonly cases: readonly ReferenceCase[];
}

async function read(): Promise<MethodData> {
  const edition = await siteEdition(buildApi);
  const sources = await buildApi().require("/sources");
  const { archetypes } = await archetypeData();
  const { points } = await beyondMoneyData();
  return {
    edition,
    sources,
    labels: checkPostes(archetypes.map((item) => item.response)),
    archetypes: archetypes.map((item) => item.archetype),
    points,
    cases: readReferenceCases(edition.year),
  };
}

let current: Promise<MethodData> | undefined;

/** The data of the page of this build, read once. */
export function methodData(): Promise<MethodData> {
  current ??= read();
  return current;
}
