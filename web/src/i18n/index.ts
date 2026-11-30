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

export { archetypePathOf, beyondMoneyPointHref, cityPathOf, neighbourhoodPathOf, pages, pairPathOf, pairSlug, pathOf, sourceAnchor, sourceHref, sourcesPathOf, toConfirmAnchor, toConfirmHref, waitlistAnchor, waitlistHref, type Page } from "./pages.ts";
export { defaultLocale, locales, type Locale };
