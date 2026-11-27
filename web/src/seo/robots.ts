// The text of robots.txt (task 4.12, src/pages/robots.txt.ts): while the indexing is closed (src/seo/indexing.ts, until the launch
// of phase 5, D9), every crawler is asked to keep out of the whole site, and every page says noindex; once it is open, every path
// is allowed and the file names the site map.

/** The path of the site map (src/pages/sitemap.xml.ts). */
export const sitemapPath = "/sitemap.xml";

export function robotsText(open: boolean, site: URL): string {
  return open
    ? `User-agent: *\nAllow: /\n\nSitemap: ${new URL(sitemapPath, site).href}\n`
    : "# Ottawa vs Gatineau is not open to indexing before its launch.\nUser-agent: *\nDisallow: /\n";
}
