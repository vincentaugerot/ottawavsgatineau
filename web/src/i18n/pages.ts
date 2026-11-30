// The path of each page in each language, apart from the texts: the end-to-end tests read it without the translation files,
// which Node imports only with an import attribute.
import type { Locale } from "./locales.ts";

/**
 * The pages of the site and their path in each language. A page that a later task builds adds its entry here, with its path in
 * each language, then its link to the navigation (Layout.astro): the navigation never links to a page not built.
 */
export const pages = {
  home: { fr: "/fr/", en: "/en/" },
  archetypes: { fr: "/fr/foyers-types/", en: "/en/household-types/" },
  neighbourhoods: { fr: "/fr/quartiers/", en: "/en/neighbourhoods/" },
  beyondMoney: { fr: "/fr/au-dela-de-l-argent/", en: "/en/beyond-money/" },
  method: { fr: "/fr/methode/", en: "/en/method/" },
  privacy: { fr: "/fr/confidentialite/", en: "/en/privacy/" },
} as const satisfies Record<string, Readonly<Record<Locale, string>>>;

export type Page = keyof typeof pages;

export function pathOf(page: Page, locale: Locale): string {
  return pages[page][locale];
}

/**
 * The page of one household archetype in a language, under the page that lists them (task 4.7): its code, as the API serves
 * it in GET /comparisons/archetypes, is its last segment. The API decides which pages exist, the build writes one per code.
 */
export function archetypePathOf(code: string, locale: Locale): string {
  return `${pathOf("archetypes", locale)}${code}/`;
}

/**
 * The page of the average of a city in a language, under the page that lists the neighbourhoods (task 4.8): the code of the city,
 * as the API serves it (ottawa, gatineau), is its last segment.
 */
export function cityPathOf(city: string, locale: Locale): string {
  return `${pathOf("neighbourhoods", locale)}${city}/`;
}

/** The page of one neighbourhood in a language, under the page of its city: its code, as GET /housing/neighbourhoods serves it. */
export function neighbourhoodPathOf(city: string, code: string, locale: Locale): string {
  return `${cityPathOf(city, locale)}${code}/`;
}

/** The segment of the pages of the neighbourhoods that face each other, in each language. */
export const pairSegment: Readonly<Record<Locale, string>> = { fr: "face-a-face", en: "face-to-face" };

/** The page of a pair of neighbourhoods across the river in a language: the code of each, its city before it. */
export function pairPathOf(ottawa: string, gatineau: string, locale: Locale): string {
  return `${pathOf("neighbourhoods", locale)}${pairSegment[locale]}/${pairSlug(ottawa, gatineau)}/`;
}

/** The last segment of the page of a pair: ottawa-<code>-gatineau-<code>, readable and never two pairs alike. */
export function pairSlug(ottawa: string, gatineau: string): string {
  return `ottawa-${ottawa}-gatineau-${gatineau}`;
}

/**
 * A point beyond money on its page (task 4.9): the identifier of the point, as GET /sources/beyond-money serves it, is the anchor
 * of its section. The API decides which points exist, the page writes one section per point.
 */
export function beyondMoneyPointHref(pointId: string, locale: Locale): string {
  return `${pathOf("beyondMoney", locale)}#${pointId}`;
}

/**
 * The page of the sources (task 5.14a), under the page of the method: every source of the year of the site by authority, which the
 * page of the method no longer holds, its Lighthouse budget in mind. Its last segment is the same in every language.
 */
export function sourcesPathOf(locale: Locale): string {
  return `${pathOf("method", locale)}sources/`;
}

/** The anchor of a source on the page of the sources: its identifier in the registry. */
export function sourceAnchor(sourceId: string): string {
  return `source-${sourceId}`;
}

/** A source on the page of the sources, from any page: the only address of a source on the site. */
export function sourceHref(sourceId: string, locale: Locale): string {
  return `${sourcesPathOf(locale)}#${sourceAnchor(sourceId)}`;
}

/**
 * What the level « À confirmer » means, on the page of the method (task 5.13): every result of the site that shows a level leads
 * there, under the grid of confidence.
 */
export function toConfirmHref(locale: Locale): string {
  return `${pathOf("method", locale)}#${toConfirmAnchor}`;
}

/** The anchor of what the level « À confirmer » means, on the page of the method. */
export const toConfirmAnchor = "a-confirmer";

/** The form of the waitlist on the home page of a language (task 4.11): its section, whose anchor the privacy policy links to. */
export function waitlistHref(locale: Locale): string {
  return `${pathOf("home", locale)}#${waitlistAnchor}`;
}

/** The anchor of the section of the waitlist on the home page. */
export const waitlistAnchor = "rapport";
