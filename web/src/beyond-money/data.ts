// What the page « Au-delà de l'argent » and the links from the result read from the API at build time (task 4.9): the points beyond
// money of the year of the site (GET /sources/beyond-money), each rule with its citations and the confidence of each, computed by
// the domain (D3), once per build. The site never reads data/beyond-money/ itself: it would show a level written elsewhere.
import { buildApi } from "../api/address.ts";
import type { Schemas } from "../api/client.ts";
import { siteEdition } from "../api/edition.ts";
import type { Locale } from "../i18n/index.ts";
import { beyondMoneyLinks, type BeyondMoneyLink } from "./links.ts";

export type BeyondMoneyPoint = Schemas["BeyondMoneyPointDto"];

export interface BeyondMoneyData {
  readonly year: number;
  readonly points: readonly BeyondMoneyPoint[];
}

async function read(): Promise<BeyondMoneyData> {
  const { year } = await siteEdition(buildApi);
  return { year, points: await buildApi().require("/sources/beyond-money", { year }) };
}

let current: Promise<BeyondMoneyData> | undefined;

/** The points beyond money of this build, read once. */
export function beyondMoneyData(): Promise<BeyondMoneyData> {
  current ??= read();
  return current;
}

/** The links of the assumptions to their points in a language, for the pages that show the assumptions of a comparison. */
export async function beyondMoneyLinksIn(locale: Locale): Promise<Readonly<Record<string, BeyondMoneyLink>>> {
  return beyondMoneyLinks((await beyondMoneyData()).points, locale);
}
