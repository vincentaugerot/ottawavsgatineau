// The text of the site map (task 4.12, src/pages/sitemap.xml.ts): every page of each published language, each with its alternates
// in every language and x-default, the same as the hreflang links of its head (Layout.astro). The pages of a language not yet
// published are not in it: they say noindex.
import { locales, messagesOf } from "../i18n/index.ts";
import { published as publishedLanguages, type Locale } from "../i18n/locales.ts";
import type { SitePage } from "./site-pages.ts";

const escapeXml = (text: string): string => text.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");

export function sitemapXml(pages: readonly SitePage[], site: URL, published: Readonly<Record<Locale, boolean>> = publishedLanguages): string {
  const urls = locales
    .filter((locale) => published[locale])
    .flatMap((locale) =>
      pages.map((page) =>
        [
          "  <url>",
          `    <loc>${escapeXml(new URL(page.paths[locale], site).href)}</loc>`,
          ...[...locales.map((other) => ({ hreflang: messagesOf(other).lang, path: page.paths[other] })), { hreflang: "x-default", path: page.paths.fr }].map(
            (alternate) => `    <xhtml:link rel="alternate" hreflang="${alternate.hreflang}" href="${escapeXml(new URL(alternate.path, site).href)}"/>`,
          ),
          "  </url>",
        ].join("\n"),
      ),
    );
  return [
    '<?xml version="1.0" encoding="UTF-8"?>',
    '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">',
    ...urls,
    "</urlset>",
    "",
  ].join("\n");
}
