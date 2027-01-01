// The referencing of the site that pnpm build wrote in dist/ (task 4.12): run after it (web/README.md). One clean address per page,
// its title and its description, the site map, robots.txt, the canonical addresses and hreflang (checked page by page by
// built-pages.test.ts), the structured data, the page 404; the indexing open since the launch (D9, task 5.15).
import { existsSync, readFileSync } from "node:fs";
import { relative } from "node:path";
import { beforeAll, describe, expect, it } from "vitest";
import { kindOf, notFoundPath } from "../perf/kinds.ts";
import { locales, messagesOf, pathOf, type Locale } from "../src/i18n/index.ts";
import { published } from "../src/i18n/locales.ts";
import { audienceScript } from "../src/seo/audience.ts";
import { indexingOpen } from "../src/seo/indexing.ts";
import { robotsText } from "../src/seo/robots.ts";
import { attributesOf, dist, fileOf, filesOf, pageAt, textOf, unescapeHtml } from "./dist.ts";

const site = new URL(process.env.SITE_URL ?? "https://ottawavsgatineau.com");

/** Every page built, by its path: a folder serves its index.html. */
let pagePaths: string[] = [];

/** The pages of a published language, those that the site map lists. */
const publishedPaths = (): string[] =>
  pagePaths.filter((path) => path !== "/" && path !== notFoundPath && published[locales.find((locale) => path.startsWith(pathOf("home", locale))) as Locale]);

const titleOf = (html: string): string => unescapeHtml(/<title>([^<]*)<\/title>/.exec(html)?.[1] ?? "");
const descriptionOf = (html: string): string => unescapeHtml(attributesOf(html, "meta").find((meta) => meta.name === "description")?.content ?? "");
const structuredDataOf = (html: string): Record<string, unknown>[] =>
  [...html.matchAll(/<script type="application\/ld\+json">([\s\S]*?)<\/script>/g)].map((match) => JSON.parse(match[1] ?? "") as Record<string, unknown>);

beforeAll(() => {
  if (!existsSync(dist)) {
    throw new Error("dist/ does not exist: run pnpm build first, then pnpm test (web/README.md).");
  }
  pagePaths = filesOf(dist)
    .filter((file) => file.endsWith(".html"))
    .map((file) => `/${relative(dist, file).split("\\").join("/")}`.replace(/index\.html$/, ""))
    .sort();
});

describe("the addresses of the pages", () => {
  it("are clean: lowercase words and hyphens, each ending with a slash, but the page 404", () => {
    for (const path of pagePaths.filter((candidate) => candidate !== notFoundPath)) {
      expect(path).toMatch(/^\/([a-z0-9]+(-[a-z0-9]+)*\/)*$/);
    }
  });
});

describe("the title and the description of each page of a published language", () => {
  it("are there, each its own: no two pages share a title or a description", () => {
    const titles = publishedPaths().map((path) => titleOf(pageAt(path)));
    const descriptions = publishedPaths().map((path) => descriptionOf(pageAt(path)));
    expect(titles.every((title) => title.trim() !== "")).toBe(true);
    expect(descriptions.every((description) => description.trim() !== "")).toBe(true);
    expect(new Set(titles).size).toBe(titles.length);
    expect(new Set(descriptions).size).toBe(descriptions.length);
  });

  it("keep the description to 160 characters, what a search result shows of it", () => {
    for (const path of publishedPaths()) {
      const description = descriptionOf(pageAt(path));
      expect(description.length, `${path}: ${description}`).toBeLessThanOrEqual(160);
    }
  });
});

describe("the site map", () => {
  const xml = (): string => readFileSync(fileOf("/sitemap.xml"), "utf8");
  const urls = (): { loc: string; alternates: Record<string, string> }[] =>
    [...xml().matchAll(/<url>([\s\S]*?)<\/url>/g)].map((match) => ({
      loc: /<loc>([^<]+)<\/loc>/.exec(match[1] ?? "")?.[1] ?? "",
      alternates: Object.fromEntries([...(match[1] ?? "").matchAll(/<xhtml:link rel="alternate" hreflang="([^"]+)" href="([^"]+)"\/>/g)].map((link) => [link[1], link[2]])),
    }));

  it("lists every page of each published language, each once, no more", () => {
    expect(xml()).toMatch(/^<\?xml version="1\.0" encoding="UTF-8"\?>\n<urlset xmlns="http:\/\/www\.sitemaps\.org\/schemas\/sitemap\/0\.9"/);
    const listed = urls().map((url) => new URL(url.loc).pathname);
    expect(new Set(listed).size).toBe(listed.length);
    expect([...listed].sort()).toEqual(publishedPaths());
    expect(urls().every((url) => new URL(url.loc).origin === site.origin)).toBe(true);
  });

  it("gives each page the alternates of its head, in every language and x-default", () => {
    for (const { loc, alternates } of urls()) {
      const links = attributesOf(pageAt(new URL(loc).pathname), "link").filter((link) => link.rel === "alternate");
      expect(alternates, loc).toEqual(Object.fromEntries(links.map((link) => [link.hreflang, link.href])));
      expect(Object.keys(alternates).sort()).toEqual([...locales.map((locale) => messagesOf(locale).lang), "x-default"].sort());
    }
  });
});

describe("robots.txt", () => {
  it("lets every crawler in and names the site map, since the launch opened the indexing", () => {
    const text = readFileSync(fileOf("/robots.txt"), "utf8");
    expect(text).toBe(robotsText(indexingOpen, site));
    expect(indexingOpen, "the indexing is open since the launch (D9, task 5.15)").toBe(true);
    expect(text).toContain("Allow: /\n");
    expect(text).not.toContain("Disallow:");
    expect(text).toContain(`Sitemap: ${new URL("/sitemap.xml", site).href}\n`);
  });
});

describe("the structured data", () => {
  it("say what the site is on each home page of a published language (WebSite)", () => {
    for (const locale of locales.filter((candidate) => published[candidate])) {
      const html = pageAt(pathOf("home", locale));
      const t = messagesOf(locale);
      expect(structuredDataOf(html)).toEqual([
        { "@context": "https://schema.org", "@type": "WebSite", name: t.siteName, description: descriptionOf(html), url: new URL(pathOf("home", locale), site).href, inLanguage: t.lang },
      ]);
    }
  });

  it("give every other page of a published language its trail from the home page, each step a page built, the last one the page itself (BreadcrumbList)", () => {
    for (const path of publishedPaths().filter((candidate) => kindOf(candidate) !== "home")) {
      const html = pageAt(path);
      const [data, ...others] = structuredDataOf(html);
      expect(others, path).toEqual([]);
      expect(data?.["@type"], path).toBe("BreadcrumbList");
      const items = data?.itemListElement as { "@type": string; position: number; name: string; item: string }[];
      expect(items.length, path).toBeGreaterThanOrEqual(2);
      items.forEach((item, index) => {
        expect(item["@type"]).toBe("ListItem");
        expect(item.position).toBe(index + 1);
        expect(item.name.trim()).not.toBe("");
        expect(existsSync(fileOf(new URL(item.item).pathname)), `${path}: ${item.item}`).toBe(true);
      });
      expect(new URL(items[0]?.item ?? "").pathname).toBe(pathOf("home", "fr"));
      expect(new URL(items.at(-1)?.item ?? "").pathname, path).toBe(path);
      // Each step before the page is a link that the page shows, its navigation or its own trail.
      for (const item of items.slice(0, -1)) {
        expect(attributesOf(html, "a").some((link) => link.href === new URL(item.item).pathname), `${path}: ${item.item}`).toBe(true);
      }
    }
  });

  it("are not on the pages of a language not yet published, nor on the root and the page 404", () => {
    for (const path of pagePaths.filter((candidate) => !publishedPaths().includes(candidate))) {
      expect(structuredDataOf(pageAt(path)), path).toEqual([]);
    }
  });
});

describe("the page 404", () => {
  const html = (): string => pageAt(notFoundPath);
  const t = messagesOf("fr");

  it("has its title, its description, its heading, noindex and no address of its own", () => {
    expect(html()).toMatch(/<html lang="fr-CA"/);
    expect(titleOf(html())).toBe(t.notFound.title);
    expect(descriptionOf(html())).toBe(t.notFound.description);
    expect(html().match(/<h1\b/g)).toHaveLength(1);
    expect(textOf(html())).toContain(t.notFound.heading);
    expect(html()).toContain('<meta name="robots" content="noindex">');
    expect(attributesOf(html(), "link").filter((link) => link.rel === "canonical" || link.rel === "alternate")).toEqual([]);
    expect(attributesOf(html(), "script").map((script) => script.src)).toEqual([audienceScript]);
  });

  it("leads to each page of the navigation and to the policy, with absolute links, since it answers at any path", () => {
    for (const page of ["home", "archetypes", "neighbourhoods", "beyondMoney", "method", "privacy"] as const) {
      expect(attributesOf(html(), "a").some((link) => link.href === pathOf(page, "fr"))).toBe(true);
    }
    for (const link of [...attributesOf(html(), "a").map((a) => a.href), ...attributesOf(html(), "link").map((l) => l.href), ...attributesOf(html(), "script").map((s) => s.src)]) {
      if (link !== undefined && !link.startsWith("#") && !link.startsWith("https://")) {
        expect(link).toMatch(/^\//);
      }
    }
  });

  it("says a word in each other language, marked as such, with a link to its home page", () => {
    for (const locale of locales.filter((candidate) => candidate !== "fr")) {
      const m = messagesOf(locale);
      expect(html()).toContain(`<section class="nf-other" lang="${m.lang}"`);
      expect(textOf(html())).toContain(m.notFound.heading);
      expect(html()).toContain(`<a href="${pathOf("home", locale)}" hreflang="${m.lang}">`);
    }
  });
});
