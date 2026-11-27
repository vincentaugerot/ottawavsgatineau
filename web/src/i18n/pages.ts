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
