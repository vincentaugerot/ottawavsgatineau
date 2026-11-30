// The kinds of page of the site (task 4.12): each kind has its budget (perf/budgets.ts), and every page built is of one kind. The
// pages of a language not yet published have the layout alone, whatever their section: one kind for them all.
import { locales, published, type Locale } from "../src/i18n/locales.ts";
import { pages, pairSegment, pathOf, sourcesPathOf } from "../src/i18n/pages.ts";

export const pageKinds = [
  "home",
  "archetypes",
  "archetype",
  "neighbourhoods",
  "city",
  "neighbourhood",
  "pair",
  "beyondMoney",
  "method",
  "sources",
  "privacy",
  "unpublished",
  "notFound",
  "root",
] as const;

export type PageKind = (typeof pageKinds)[number];

/** The page that answers every unknown path (src/pages/404.astro). */
export const notFoundPath = "/404.html";

/** The kind of the page at a path of the site; an error for a path of no kind, which a new page must give its kind. */
export function kindOf(path: string): PageKind {
  if (path === "/") {
    return "root";
  }
  if (path === notFoundPath) {
    return "notFound";
  }
  const locale = locales.find((candidate: Locale) => path.startsWith(pathOf("home", candidate)));
  if (locale === undefined) {
    throw new Error(`perf/kinds.ts: the page ${path} is in no language of the site.`);
  }
  if (!published[locale]) {
    return "unpublished";
  }
  for (const page of Object.keys(pages) as (keyof typeof pages)[]) {
    if (path === pathOf(page, locale)) {
      return page;
    }
  }
  if (path === sourcesPathOf(locale)) {
    return "sources";
  }
  const archetypes = pathOf("archetypes", locale);
  if (path.startsWith(archetypes) && !path.slice(archetypes.length, -1).includes("/")) {
    return "archetype";
  }
  const neighbourhoods = pathOf("neighbourhoods", locale);
  if (path.startsWith(neighbourhoods)) {
    const segments = path.slice(neighbourhoods.length, -1).split("/");
    if (segments.length === 2 && segments[0] === pairSegment[locale]) {
      return "pair";
    }
    if (segments.length === 1) {
      return "city";
    }
    if (segments.length === 2) {
      return "neighbourhood";
    }
  }
  throw new Error(`perf/kinds.ts: the page ${path} is of no kind: give it one, and its budget (perf/budgets.ts).`);
}
