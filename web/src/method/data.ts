// What the page Méthode et sources reads at build time (task 4.10), once per build: the edition of the site, the sources of the year
// of the site with their citations of that year and the confidence of each (GET /sources?year=, D3, D8, task 5.2: sources.ts), the
// comparisons of the archetypes, which name each line item and check the table of src/method/postes.ts, the points beyond money, which
// cite sources of the registry, and the reference cases of the year of the site, data files of data/reference-cases/ that the API does
// not serve (D5). The cases and the points of the other years only tell which sources belong to another year alone.
import { archetypeData } from "../archetypes/data.ts";
import { buildApi } from "../api/address.ts";
import type { Schemas } from "../api/client.ts";
import { siteEdition, type SiteEdition } from "../api/edition.ts";
import { beyondMoneyData, type BeyondMoneyPoint } from "../beyond-money/data.ts";
import { readReferenceCases, referenceCaseYears, type ReferenceCase } from "./cases.ts";
import { checkPostes, type Poste, cashFlow } from "./postes.ts";
import { sourcesOfYear, sourcesUsedBy } from "./sources.ts";

export interface MethodData {
  readonly edition: SiteEdition;
  readonly sources: readonly Schemas["SourceDto"][];
  readonly labels: ReadonlyMap<Exclude<Poste, typeof cashFlow>, string>;
  readonly archetypes: readonly Schemas["HouseholdArchetypeDto"][];
  readonly points: readonly BeyondMoneyPoint[];
  readonly cases: readonly ReferenceCase[];
}

// The points beyond money of the other years of the edition: a year without its points answers 400.
async function otherPoints(years: readonly number[], year: number): Promise<readonly BeyondMoneyPoint[]> {
  const others = await Promise.all(
    years.filter((other) => other !== year).map(async (other) => {
      const result = await buildApi().get("/sources/beyond-money", { year: other });
      if (!result.ok && result.status !== 400) {
        throw new Error(`GET /sources/beyond-money?year=${other}: rate limited.`);
      }
      return result.ok ? result.data : [];
    }),
  );
  return others.flat();
}

async function read(): Promise<MethodData> {
  const edition = await siteEdition(buildApi);
  const year = edition.year;
  const { archetypes } = await archetypeData();
  const { points } = await beyondMoneyData();
  const cases = readReferenceCases(year);
  const otherCases = referenceCaseYears()
    .filter((other) => other !== year)
    .flatMap((other) => readReferenceCases(other));
  const sources = sourcesOfYear({
    registry: await buildApi().require("/sources"),
    ofYear: await buildApi().require("/sources", { year }),
    usedInYear: sourcesUsedBy(cases, points),
    usedInOtherYears: sourcesUsedBy(otherCases, await otherPoints(edition.edition.years, year)),
  });
  return {
    edition,
    sources,
    labels: checkPostes(archetypes.map((item) => item.response)),
    archetypes: archetypes.map((item) => item.archetype),
    points,
    cases,
  };
}

let current: Promise<MethodData> | undefined;

/** The data of the page of this build, read once. */
export function methodData(): Promise<MethodData> {
  current ??= read();
  return current;
}
