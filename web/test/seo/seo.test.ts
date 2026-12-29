import { describe, expect, it } from "vitest";
import { indexable, indexingOpen } from "../../src/seo/indexing.ts";
import { robotsText, sitemapPath } from "../../src/seo/robots.ts";
import { sitemapXml } from "../../src/seo/sitemap.ts";
import { breadcrumbData, jsonLdText, openGraphLocale, websiteData } from "../../src/seo/structured-data.ts";

const site = new URL("https://ottawavsgatineau.com");

describe("the indexing", () => {
  it("is open since the launch (D9, task 5.15): French may be indexed, English not until it is published", () => {
    expect(indexingOpen).toBe(true);
    expect(indexable("fr")).toBe(true);
    expect(indexable("en")).toBe(false);
  });
});

describe("robots.txt", () => {
  it("disallows the whole site while the indexing is closed, and names no site map", () => {
    expect(robotsText(false, site)).toBe("# Ottawa vs Gatineau is not open to indexing before its launch.\nUser-agent: *\nDisallow: /\n");
  });

  it("allows every path once it is open, and names the site map", () => {
    expect(robotsText(true, site)).toBe(`User-agent: *\nAllow: /\n\nSitemap: https://ottawavsgatineau.com${sitemapPath}\n`);
  });
});

describe("the site map", () => {
  const pages = [
    { page: "home" as const, paths: { fr: "/fr/", en: "/en/" } },
    { page: "neighbourhoods" as const, paths: { fr: "/fr/quartiers/ottawa/glebe/", en: "/en/neighbourhoods/ottawa/glebe/" } },
  ];

  it("lists the pages of each published language, each with its alternates in every language and x-default", () => {
    expect(sitemapXml(pages, site, { fr: true, en: false })).toBe(
      [
        '<?xml version="1.0" encoding="UTF-8"?>',
        '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" xmlns:xhtml="http://www.w3.org/1999/xhtml">',
        "  <url>",
        "    <loc>https://ottawavsgatineau.com/fr/</loc>",
        '    <xhtml:link rel="alternate" hreflang="fr-CA" href="https://ottawavsgatineau.com/fr/"/>',
        '    <xhtml:link rel="alternate" hreflang="en-CA" href="https://ottawavsgatineau.com/en/"/>',
        '    <xhtml:link rel="alternate" hreflang="x-default" href="https://ottawavsgatineau.com/fr/"/>',
        "  </url>",
        "  <url>",
        "    <loc>https://ottawavsgatineau.com/fr/quartiers/ottawa/glebe/</loc>",
        '    <xhtml:link rel="alternate" hreflang="fr-CA" href="https://ottawavsgatineau.com/fr/quartiers/ottawa/glebe/"/>',
        '    <xhtml:link rel="alternate" hreflang="en-CA" href="https://ottawavsgatineau.com/en/neighbourhoods/ottawa/glebe/"/>',
        '    <xhtml:link rel="alternate" hreflang="x-default" href="https://ottawavsgatineau.com/fr/quartiers/ottawa/glebe/"/>',
        "  </url>",
        "</urlset>",
        "",
      ].join("\n"),
    );
  });

  it("lists the English pages too once English is published", () => {
    const xml = sitemapXml(pages, site, { fr: true, en: true });
    expect(xml.match(/<loc>/g)).toHaveLength(4);
    expect(xml).toContain("<loc>https://ottawavsgatineau.com/en/neighbourhoods/ottawa/glebe/</loc>");
  });
});

describe("the structured data", () => {
  it("say what the site is, on its home page", () => {
    expect(websiteData(site, "/fr/", "Ottawa vs Gatineau", "Ce qu’il reste", "fr-CA")).toEqual({
      "@context": "https://schema.org",
      "@type": "WebSite",
      name: "Ottawa vs Gatineau",
      description: "Ce qu’il reste",
      url: "https://ottawavsgatineau.com/fr/",
      inLanguage: "fr-CA",
    });
  });

  it("give the trail of a page, each step at its position", () => {
    expect(breadcrumbData(site, [{ name: "Ottawa vs Gatineau", path: "/fr/" }, { name: "Quartiers", path: "/fr/quartiers/" }])).toEqual({
      "@context": "https://schema.org",
      "@type": "BreadcrumbList",
      itemListElement: [
        { "@type": "ListItem", position: 1, name: "Ottawa vs Gatineau", item: "https://ottawavsgatineau.com/fr/" },
        { "@type": "ListItem", position: 2, name: "Quartiers", item: "https://ottawavsgatineau.com/fr/quartiers/" },
      ],
    });
  });

  it("never close their script, whatever a name holds", () => {
    const text = jsonLdText({ name: "</script><!-- & -->" });
    expect(text).not.toMatch(/[<>&]/);
    expect(JSON.parse(text)).toEqual({ name: "</script><!-- & -->" });
  });

  it("write the locale of Open Graph with an underscore", () => {
    expect(openGraphLocale("fr-CA")).toBe("fr_CA");
  });
});
