// The texts of the site, one translation file per language, and the path of each page in each language.
// A translation file has every key of the French one (TypeScript refuses a missing key), and no figure: every figure of a page
// comes from the API (D7, D8).
import en from "./en.json";
import fr from "./fr.json";
import { defaultLocale, locales, type Locale } from "./locales.ts";

export type Messages = typeof fr;

const messages: Readonly<Record<Locale, Messages>> = { fr, en };

export function messagesOf(locale: Locale): Messages {
  return messages[locale];
}

/**
 * The pages of the site and their path in each language. A page that a later task builds adds its entry here, with its path in
 * each language, then its link to the navigation (Layout.astro): the navigation never links to a page not built.
 */
export const pages = {
  home: { fr: "/fr/", en: "/en/" },
} as const satisfies Record<string, Readonly<Record<Locale, string>>>;

export type Page = keyof typeof pages;

export function pathOf(page: Page, locale: Locale): string {
  return pages[page][locale];
}

export { defaultLocale, locales, type Locale };
