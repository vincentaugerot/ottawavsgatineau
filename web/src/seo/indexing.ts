// Whether search engines may index the site (task 4.12). Open since the launch (D9, task 5.15, 2026-12-29): robots.txt names the
// site map, and the pages of each published language may be indexed. The pages of a language not yet published (published of
// locales.ts, English today) stay noindex, and the page 404 and the root, which leads to /fr/, always. Closed, every page says
// noindex and robots.txt asks every crawler to keep out.
import { published, type Locale } from "../i18n/locales.ts";

/** Opened by the launch (D9, task 5.15). */
export const indexingOpen = true;

/** Whether the pages of a language may be indexed: indexing open, and the language published. */
export function indexable(locale: Locale): boolean {
  return indexingOpen && published[locale];
}
