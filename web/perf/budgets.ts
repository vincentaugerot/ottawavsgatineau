// The budget of each kind of page of the site (task 4.12), on a phone first (spec, section 7: mobile first and fast, very little
// JavaScript outside the simulator). Two parts:
//
// - its weight, read from the built files as a visitor receives them (perf/weights.ts): the HTML, the JavaScript (the simulator and
//   the waitlist of the home page, its only islands, and the script of a page of a household archetype or of a pair, which opens the
//   detail that the address names), the style sheets and the fonts, compressed but the fonts, in
//   KiB, and the elements of its HTML. Checked on every page of each kind by pnpm test (test/budgets.test.ts);
// - its Lighthouse measure in mobile mode (a mid-range phone on a slow 4G network, simulated), on the heaviest page of each kind
//   (scripts/lighthouse.ts, pnpm lighthouse): its performance score, and the thresholds of the Core Web Vitals that Google calls
//   good: a largest contentful paint of 2.5 s at most, a total blocking time of 200 ms at most, a cumulative layout shift of 0.1 at
//   most. Accessibility, best practices and SEO must score 100, but for the audit that a page kept out of the indexing fails.
//
// Each weight is the one measured on 2026-11-27 (roadmap, task 4.12, « Résultat ») with about a fifth more, rounded: a page that
// grows past it fails, and the task that makes it grow decides, raises the budget with its reason, or makes the page lighter (as the
// sources of the method, on a page of their own since task 5.14a). The fonts are the same files on every page, cached after the first
// page: 185 KiB until task 5.31, 58 KiB since (the four files of the theme Sport, their latin subset), with a budget of 70 KiB.
import { indexingOpen } from "../src/seo/indexing.ts";
import type { PageKind } from "./kinds.ts";

/** The weight of a page, in KiB (1 024 bytes), compressed but the fonts, and its elements. */
export interface WeightBudget {
  readonly htmlKiB: number;
  readonly jsKiB: number;
  readonly cssKiB: number;
  readonly fontsKiB: number;
  readonly elements: number;
}

/** The Lighthouse measure of a page in mobile mode. */
export interface LighthouseBudget {
  /** The performance score, out of 100, at least. */
  readonly performance: number;
  readonly largestContentfulPaintMs: number;
  readonly totalBlockingTimeMs: number;
  readonly cumulativeLayoutShift: number;
}

export interface Budget {
  readonly weight: WeightBudget;
  /** Undefined for a page that no visitor reads: the root, which leads to /fr/ (and that the server of phase 5 redirects). */
  readonly lighthouse: LighthouseBudget | undefined;
}

/** The Core Web Vitals that Google calls good, and a performance score of 90. */
const mobile: LighthouseBudget = { performance: 90, largestContentfulPaintMs: 2500, totalBlockingTimeMs: 200, cumulativeLayoutShift: 0.1 };

const fontsKiB = 70;

export const budgets: Readonly<Record<PageKind, Budget>> = {
  // The simulator and its result, and the waitlist: the only JavaScript of the site (29 KiB measured). Raised to 40 KiB by task 5.26
  // (36.8 KiB measured): the result refounded, its verdict, its bars, its tabs, its panel of the form and its bar in the margin. Its
  // style sheets raised from 8 to 9 KiB by task 5.27 (8.1 KiB measured): the form opened as a modal over the result.
  home: { weight: { htmlKiB: 14, jsKiB: 40, cssKiB: 9, fontsKiB, elements: 600 }, lighthouse: mobile },
  archetypes: { weight: { htmlKiB: 4, jsKiB: 0, cssKiB: 10, fontsKiB, elements: 200 }, lighthouse: mobile },
  // The detail of every line written at build time, the values read in majority (42 KiB for famille-garderie, task 4.7). Its script
  // opens the detail that the address names (0.2 KiB measured): inlined into the page until task 5.14, which counted it nowhere, and
  // a file of _astro/ since, which the content security policy of the server runs (web/deploy/Caddyfile).
  archetype: { weight: { htmlKiB: 52, jsKiB: 0.5, cssKiB: 10, fontsKiB, elements: 6000 }, lighthouse: mobile },
  neighbourhoods: { weight: { htmlKiB: 6, jsKiB: 0, cssKiB: 11, fontsKiB, elements: 800 }, lighthouse: mobile },
  city: { weight: { htmlKiB: 18, jsKiB: 0, cssKiB: 11, fontsKiB, elements: 2200 }, lighthouse: mobile },
  neighbourhood: { weight: { htmlKiB: 18, jsKiB: 0, cssKiB: 11, fontsKiB, elements: 2000 }, lighthouse: mobile },
  // The script of the details, as on the page of a household archetype.
  pair: { weight: { htmlKiB: 36, jsKiB: 0.5, cssKiB: 11, fontsKiB, elements: 3800 }, lighthouse: mobile },
  beyondMoney: { weight: { htmlKiB: 19, jsKiB: 0, cssKiB: 10, fontsKiB, elements: 1300 }, lighthouse: mobile },
  // The grid, the line items and their reference cases, the methods, the edition and the way to the sources (29.9 KiB, 4 099
  // elements measured, task 5.14a). Until task 5.14a it held the sources too (118 KiB, 13 505 elements, task 4.10), and its total
  // blocking time went past its budget once task 5.2 put the sources of the year there.
  method: { weight: { htmlKiB: 36, jsKiB: 0, cssKiB: 11, fontsKiB, elements: 5000 }, lighthouse: mobile },
  // The heaviest page of the site since task 5.14a (90.7 KiB, 9 508 elements measured): every source of the year and every citation,
  // folded. Past its total blocking time, it is cut by authority, one page each with the same anchors, never given a higher threshold.
  sources: { weight: { htmlKiB: 110, jsKiB: 0, cssKiB: 11, fontsKiB, elements: 11500 }, lighthouse: mobile },
  // Its HTML raised from 5 to 6 KiB on 2027-01-01 (5.1 KiB measured): what the measure of the audience records, where and how long.
  privacy: { weight: { htmlKiB: 6, jsKiB: 0, cssKiB: 6, fontsKiB, elements: 200 }, lighthouse: mobile },
  // The pages of a language not yet published: the layout alone, and the script of the details on those of a household archetype or
  // of a pair, which their component writes.
  unpublished: { weight: { htmlKiB: 3, jsKiB: 0.5, cssKiB: 11, fontsKiB, elements: 120 }, lighthouse: mobile },
  notFound: { weight: { htmlKiB: 3, jsKiB: 0, cssKiB: 6, fontsKiB, elements: 120 }, lighthouse: mobile },
  root: { weight: { htmlKiB: 1, jsKiB: 0, cssKiB: 0, fontsKiB: 0, elements: 20 }, lighthouse: undefined },
};

/** The kinds of page that say noindex by design even once the indexing is open: those of a language not yet published, and the 404. */
const neverIndexed: readonly PageKind[] = ["unpublished", "notFound"];

/** The audits of Lighthouse that a page of this kind fails by design, because it says noindex (src/seo/indexing.ts, D9). */
export function closedIndexingAudits(kind: PageKind): readonly string[] {
  return indexingOpen && !neverIndexed.includes(kind) ? [] : ["is-crawlable"];
}
