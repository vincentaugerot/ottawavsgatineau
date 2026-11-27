// The structured data of the pages (task 4.12), in JSON-LD (schema.org), where they apply: the site itself on the home page
// (WebSite), and the trail of every other page from the home page (BreadcrumbList), the one its links show. No figure: the names
// are those that the page shows, its texts or the names that the API serves.

/** One step of the trail of a page: its name, as the page shows it, and its path. */
export interface Crumb {
  readonly name: string;
  readonly path: string;
}

/** The site, on its home page. */
export function websiteData(site: URL, home: string, name: string, description: string, language: string): Record<string, unknown> {
  return { "@context": "https://schema.org", "@type": "WebSite", name, description, url: new URL(home, site).href, inLanguage: language };
}

/** The trail of a page, from the home page to the page itself. */
export function breadcrumbData(site: URL, crumbs: readonly Crumb[]): Record<string, unknown> {
  return {
    "@context": "https://schema.org",
    "@type": "BreadcrumbList",
    itemListElement: crumbs.map((crumb, index) => ({ "@type": "ListItem", position: index + 1, name: crumb.name, item: new URL(crumb.path, site).href })),
  };
}

/** The text of a script of JSON-LD: never a « </script> » nor a « <!-- » inside, whatever a name holds. */
export function jsonLdText(data: Record<string, unknown>): string {
  return JSON.stringify(data).replace(/</g, "\\u003c").replace(/>/g, "\\u003e").replace(/&/g, "\\u0026");
}

/** The locale of Open Graph of a language tag: fr-CA gives fr_CA. */
export function openGraphLocale(language: string): string {
  return language.replace("-", "_");
}

