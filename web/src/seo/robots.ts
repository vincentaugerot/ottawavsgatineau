// The text of robots.txt (task 4.12, src/pages/robots.txt.ts): once the indexing is open (src/seo/indexing.ts, since the
// launch, D9), every path is allowed and the file names the site map; while it is closed, every crawler is asked to keep out of the
// whole site, and every page says noindex.

/** The path of the site map (src/pages/sitemap.xml.ts). */
export const sitemapPath = "/sitemap.xml";

export function robotsText(open: boolean, site: URL): string {
  return open
    ? `User-agent: *\nAllow: /\n\nSitemap: ${new URL(sitemapPath, site).href}\n`
    : "# Ottawa vs Gatineau is not open to indexing before its launch.\nUser-agent: *\nDisallow: /\n";
}
