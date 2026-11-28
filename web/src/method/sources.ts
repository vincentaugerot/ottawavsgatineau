// The sources that the page Méthode et sources shows (task 5.2): those of the year of the site, so that the page keeps its weight when
// the data of a year more arrive. Pure functions, without the API: data.ts gives them what it read at build time.
import type { Schemas } from "../api/client.ts";
import type { BeyondMoneyPoint } from "../beyond-money/data.ts";
import { rulesOf } from "../beyond-money/render.ts";
import type { ReferenceCase } from "./cases.ts";

type Source = Schemas["SourceDto"];

/** The sources that cite the reference cases (their forms and their oracles) and the points beyond money. */
export function sourcesUsedBy(cases: readonly ReferenceCase[], points: readonly BeyondMoneyPoint[]): ReadonlySet<string> {
  const used = new Set<string>();
  for (const item of cases) {
    for (const form of item.forms) {
      used.add(form.source);
    }
    for (const oracle of item.oracles) {
      used.add(oracle.source);
    }
  }
  for (const point of points) {
    for (const { rule } of rulesOf(point)) {
      for (const citation of rule.citations) {
        used.add(citation.source.id);
      }
    }
  }
  return used;
}

export interface SourcesOfYear {
  /** Every source of the registry, with its citations of every year (`GET /sources`), in its order. */
  readonly registry: readonly Source[];
  /** The sources that cite a value of the year, with the citations of the year alone (`GET /sources?year=`). */
  readonly ofYear: readonly Source[];
  /** The sources that the cases and the points of the year use. */
  readonly usedInYear: ReadonlySet<string>;
  /** The sources that the cases and the points of the other years use. */
  readonly usedInOtherYears: ReadonlySet<string>;
}

/**
 * The sources of the page of a year, in the order of the registry: each source that cites a value of the year, with the citations
 * of that year alone; each source that a case or a point of the year uses, without the citations of another year; and each source
 * that nothing of any year cites nor uses, as the page shows it today (« Citée par rien encore »). A source of another year alone,
 * such as the form of a case of the year after, is left out.
 */
export function sourcesOfYear({ registry, ofYear, usedInYear, usedInOtherYears }: SourcesOfYear): readonly Source[] {
  const cited = new Map(ofYear.map((source) => [source.id, source]));
  const unknown = ofYear.filter((source) => !registry.some((item) => item.id === source.id));
  if (unknown.length > 0) {
    throw new Error(`GET /sources?year=: ${unknown.map((source) => source.id).join(", ")} not in GET /sources (src/method/sources.ts).`);
  }
  return registry.flatMap((source) => {
    const ofTheYear = cited.get(source.id);
    if (ofTheYear !== undefined) {
      return [ofTheYear];
    }
    if (usedInYear.has(source.id)) {
      return [{ ...source, citations: [] }];
    }
    return source.citations.length === 0 && !usedInOtherYears.has(source.id) ? [source] : [];
  });
}
