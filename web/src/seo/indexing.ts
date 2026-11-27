// Whether search engines may index the site (task 4.12). Closed until the launch (D9, phase 5): every page says noindex and
// robots.txt asks every crawler to keep out, even once the site is deployed on its domain. The launch opens it here, in one
// commit: then robots.txt names the site map, and the pages of each published language may be indexed. The pages of a language not
// yet published (published of locales.ts, English today) stay noindex, and the root, which leads to /fr/, always.
import { published, type Locale } from "../i18n/locales.ts";

/** Opened by the launch of phase 5 (D9), never before. */
export const indexingOpen = false;

/** Whether the pages of a language may be indexed: indexing open, and the language published. */
export function indexable(locale: Locale): boolean {
  return indexingOpen && published[locale];
}
