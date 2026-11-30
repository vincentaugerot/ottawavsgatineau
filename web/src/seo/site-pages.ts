// Every page of the site that has an address of its own, with its path in each language (task 4.12): the pages of `pages`, the page
// of the sources under the method (task 5.14a), then one per household archetype, per city, per neighbourhood and per pair across the river that the API serves, the same lists that
// the pages of Astro read (getStaticPaths). The site map (src/pages/sitemap.xml.ts) lists them; the test of the built site checks
// that they are every page built, no more, no less.
import { archetypeData } from "../archetypes/data.ts";
import { archetypePathOf, cityPathOf, locales, neighbourhoodPathOf, pages, pairPathOf, pathOf, sourcesPathOf, type Locale, type Page } from "../i18n/index.ts";
import { neighbourhoodData } from "../neighbourhoods/data.ts";

/** A page of the site: its section, and its path in each language. */
export interface SitePage {
  readonly page: Page;
  readonly paths: Readonly<Record<Locale, string>>;
}

function pathsOf(pathIn: (locale: Locale) => string): Readonly<Record<Locale, string>> {
  return Object.fromEntries(locales.map((locale) => [locale, pathIn(locale)])) as Record<Locale, string>;
}

/** Every page of the site, in the order of the sections, then of the lists of the API. */
export async function sitePages(): Promise<SitePage[]> {
  const { archetypes } = await archetypeData();
  const { cities, neighbourhoods, pairs } = await neighbourhoodData();
  return [
    ...(Object.keys(pages) as Page[]).map((page) => ({ page, paths: pathsOf((locale) => pathOf(page, locale)) })),
    { page: "method", paths: pathsOf(sourcesPathOf) },
    ...archetypes.map(({ archetype }) => ({ page: "archetypes" as const, paths: pathsOf((locale) => archetypePathOf(archetype.code, locale)) })),
    ...cities.map(({ city }) => ({ page: "neighbourhoods" as const, paths: pathsOf((locale) => cityPathOf(city, locale)) })),
    ...neighbourhoods.map(({ city, code }) => ({ page: "neighbourhoods" as const, paths: pathsOf((locale) => neighbourhoodPathOf(city, code, locale)) })),
    ...pairs.map(({ ottawa, gatineau }) => ({ page: "neighbourhoods" as const, paths: pathsOf((locale) => pairPathOf(ottawa.code, gatineau.code, locale)) })),
  ];
}
