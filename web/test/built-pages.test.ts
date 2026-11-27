// The pages that pnpm build wrote in dist/: run after it (web/README.md). They are read as built, without the API.
import { existsSync, readFileSync, readdirSync, statSync } from "node:fs";
import { join, relative } from "node:path";
import { fileURLToPath } from "node:url";
import { beforeAll, describe, expect, it } from "vitest";
import en from "../src/i18n/en.json";
import fr from "../src/i18n/fr.json";
import { archetypePathOf, locales, messagesOf, pages, pathOf, type Locale, type Page } from "../src/i18n/index.ts";
import { published } from "../src/i18n/locales.ts";

// The em dash (U+2014), written by its code so that this file has none.
const emDash = String.fromCharCode(0x2014);

const dist = fileURLToPath(new URL("../dist/", import.meta.url));

function filesOf(folder: string): string[] {
  return readdirSync(folder).flatMap((name) => {
    const path = join(folder, name);
    return statSync(path).isDirectory() ? filesOf(path) : [path];
  });
}

/** The file that serves a path of the site: a folder serves its index.html. */
function fileOf(path: string): string {
  const clean = decodeURIComponent(path.split(/[?#]/)[0] ?? "");
  return join(dist, clean.endsWith("/") ? `${clean}index.html` : clean);
}

function pageAt(path: string): string {
  return readFileSync(fileOf(path), "utf8");
}

/** The text of a page, without its tags, its entities of spaces read as spaces. */
function textOf(html: string): string {
  return html
    .replace(/<script[\s\S]*?<\/script>/g, " ")
    .replace(/<[^>]+>/g, " ")
    .replace(/&nbsp;|&#160;| /g, " ")
    .replace(/\s+/g, " ");
}

function attributesOf(html: string, tag: string): Record<string, string>[] {
  return [...html.matchAll(new RegExp(`<${tag}\\b([^>]*)>`, "g"))].map((match) =>
    Object.fromEntries([...(match[1] ?? "").matchAll(/([\w:-]+)(?:="([^"]*)")?/g)].map((attribute) => [attribute[1] ?? "", attribute[2] ?? ""])),
  );
}

/**
 * The codes of the household archetypes whose pages the build wrote: the rows of the French list, in their order. The end-to-end
 * tests check that they are those of GET /comparisons/archetypes, with the API at hand (e2e/archetypes.spec.ts).
 */
const archetypeCodes: readonly string[] = existsSync(fileOf(pathOf("archetypes", "fr")))
  ? [...readFileSync(fileOf(pathOf("archetypes", "fr")), "utf8").matchAll(/data-archetype-row="([^"]+)"/g)].map((match) => match[1] ?? "")
  : [];

/** Every page of the site in a language: those of `pages`, then one per household archetype. */
function pathsIn(locale: Locale): { path: string; page: Page; code?: string }[] {
  return [
    ...(Object.keys(pages) as Page[]).map((page) => ({ path: pathOf(page, locale), page })),
    ...archetypeCodes.map((code) => ({ path: archetypePathOf(code, locale), page: "archetypes" as const, code })),
  ];
}

let files: string[] = [];
let htmlFiles: string[] = [];

beforeAll(() => {
  if (!existsSync(dist)) {
    throw new Error("dist/ does not exist: run pnpm build first, then pnpm test (web/README.md).");
  }
  files = filesOf(dist);
  htmlFiles = files.filter((file) => file.endsWith(".html"));
});

describe("the built site", () => {
  it("has every page in every language, and the root, nothing else", () => {
    expect(archetypeCodes.length).toBeGreaterThan(0);
    const expected = ["/", ...locales.flatMap((locale) => pathsIn(locale).map((entry) => entry.path))].map(fileOf).sort();
    expect(htmlFiles.sort()).toEqual(expected);
  });

  it("has no em dash anywhere, in its pages, its styles and its scripts", () => {
    for (const file of files.filter((name) => /\.(html|css|js|json|xml|txt|svg)$/.test(name))) {
      const content = readFileSync(file, "utf8");
      expect(content.includes(emDash) || /&mdash;|&#8212;|&#x2014;/i.test(content), relative(dist, file)).toBe(false);
    }
  });

  it("requests nothing from a third party: every resource is a file of the site", () => {
    for (const file of htmlFiles) {
      const html = readFileSync(file, "utf8");
      const resources = [
        ...attributesOf(html, "script").map((attributes) => attributes.src),
        ...attributesOf(html, "img").map((attributes) => attributes.src),
        ...attributesOf(html, "link").filter((attributes) => !["canonical", "alternate"].includes(attributes.rel ?? "")).map((attributes) => attributes.href),
      ].filter((value): value is string => value !== undefined);
      for (const resource of resources) {
        expect(resource, relative(dist, file)).toMatch(/^\/(?!\/)/);
        expect(existsSync(fileOf(resource)), `${relative(dist, file)}: ${resource}`).toBe(true);
      }
    }
    for (const file of files.filter((name) => name.endsWith(".css"))) {
      const css = readFileSync(file, "utf8");
      expect(css, relative(dist, file)).not.toMatch(/url\(\s*["']?(https?:)?\/\//);
      expect(css, relative(dist, file)).not.toMatch(/@import/);
    }
  });

  it("serves its fonts, each one a file of the site", () => {
    const css = files.filter((name) => name.endsWith(".css")).map((file) => readFileSync(file, "utf8")).join("\n");
    for (const family of ["Hanken Grotesk", "Newsreader Variable", "IBM Plex Mono"]) {
      expect(css).toContain(`font-family:${family}`);
    }
    const fonts = [...css.matchAll(/url\(([^)]+\.woff2)\)/g)].map((match) => match[1] ?? "");
    expect(fonts.length).toBeGreaterThan(0);
    for (const font of fonts) {
      expect(existsSync(fileOf(font)), font).toBe(true);
    }
  });

  it("links only to pages it built", () => {
    for (const file of htmlFiles) {
      for (const { href } of attributesOf(readFileSync(file, "utf8"), "a")) {
        if (href !== undefined && href.startsWith("/")) {
          expect(existsSync(fileOf(href)), `${relative(dist, file)}: ${href}`).toBe(true);
        }
      }
    }
  });
});

describe("the root", () => {
  it("leads to the French home page", () => {
    const html = pageAt("/");
    expect(html).toContain('<meta http-equiv="refresh" content="0; url=/fr/">');
    expect(html).toContain('<a href="/fr/">');
    expect(html).toContain('<meta name="robots" content="noindex">');
  });
});

describe.each(locales)("the layout of every page in %s", (locale) => {
  const t = messagesOf(locale);
  const entries = pathsIn(locale);
  const paths = entries.map((entry) => entry.path);
  const entryOf = (path: string): { path: string; page: Page; code?: string } => entries.find((entry) => entry.path === path) ?? { path, page: "home" };

  it.each(paths)("%s: its language, its notice, its navigation and its footer", (path) => {
    const html = pageAt(path);
    const text = textOf(html);
    const entry = entryOf(path);

    expect(html).toMatch(new RegExp(`<html lang="${t.lang}"`));
    expect(text).toContain(t.notice);
    expect(html).toMatch(new RegExp(`<nav aria-label="${t.nav.label}">`));
    // Each page of the navigation, the current one marked: the page itself, or the section of an archetype.
    const navigation: readonly [Page, string][] = [["home", t.nav.home], ["archetypes", t.nav.archetypes]];
    for (const [page, label] of navigation) {
      const current = page !== entry.page ? "" : entry.code === undefined ? ' aria-current="page"' : ' aria-current="true"';
      expect(html).toContain(`<a href="${pathOf(page, locale)}"${current}>${label}</a>`);
    }
    expect(text).toContain(t.footer.disclaimer);
    expect(html.match(/<h1\b/g)).toHaveLength(1);
    expect(html).toContain('<a class="skip" href="#contenu">');
  });

  it.each(paths)("%s: its edition and its year, read from the API", (path) => {
    const html = pageAt(path);
    const fingerprint = /<span class="num" title="([0-9a-f]{64})" data-fingerprint>([0-9a-f]{8})<\/span>/.exec(html);
    expect(fingerprint, "the fingerprint of the edition").not.toBeNull();
    expect(fingerprint?.[1]?.startsWith(fingerprint[2] ?? "-")).toBe(true);

    const years = /<span data-years>([^<]+)<\/span>/.exec(html)?.[1] ?? "";
    const year = /<span class="yr" data-year>(\d{4})<\/span>/.exec(html)?.[1];
    expect(year, "the year of the wordmark").toBeDefined();
    expect(years.split(t.footer.yearsSeparator)).toContain(year);

    expect(html).toMatch(/<time datetime="\d{4}-\d{2}-\d{2}">[^<]+<\/time>/);
  });

  it.each(paths)("%s: its canonical address, and its alternates in every language", (path) => {
    const html = pageAt(path);
    const links = attributesOf(html, "link");
    const entry = entryOf(path);
    const pathIn = (other: Locale): string => (entry.code === undefined ? pathOf(entry.page, other) : archetypePathOf(entry.code, other));

    const canonical = links.find((link) => link.rel === "canonical")?.href ?? "";
    expect(new URL(canonical).pathname).toBe(path);
    for (const other of locales) {
      const alternate = links.find((link) => link.rel === "alternate" && link.hreflang === messagesOf(other).lang);
      expect(alternate, `hreflang ${messagesOf(other).lang}`).toBeDefined();
      expect(new URL(alternate?.href ?? "").pathname).toBe(pathIn(other));
    }
    const xDefault = links.find((link) => link.rel === "alternate" && link.hreflang === "x-default");
    expect(new URL(xDefault?.href ?? "").pathname).toBe(pathIn("fr"));
  });

  it.each(paths)("%s: indexed only once its language is published", (path) => {
    expect(pageAt(path).includes('<meta name="robots" content="noindex">')).toBe(!published[locale]);
  });
});

describe("the French home page", () => {
  it("has its title, its description and its heading", () => {
    const html = pageAt("/fr/");
    expect(html).toContain(`<title>${fr.home.title}</title>`);
    expect(html).toContain(`<meta name="description" content="${fr.home.description}">`);
    expect(textOf(html)).toContain(fr.home.heading);
  });

  it("has the simulator, its form and the default archetype pressed, with the data of its island", () => {
    const html = pageAt("/fr/");
    expect(html.match(/<form\b/g)).toHaveLength(1);
    expect(html).toContain('<button class="btn btn--primary" type="submit">' + fr.simulator.submit + "</button>");
    expect(html.match(/aria-pressed="true"/g)?.length).toBeGreaterThanOrEqual(1);
    const data = /<script type="application\/json" data-simulator-data>([\s\S]*?)<\/script>/.exec(html)?.[1];
    expect(data, "the data of the island").toBeDefined();
    const parsed = JSON.parse(data ?? "{}") as { locale: string; defaultQuery: string; archetypes: { query: string }[]; neighbourhoods: unknown[] };
    expect(parsed.locale).toBe("fr");
    expect(parsed.archetypes[0]?.query).toBe(parsed.defaultQuery);
    expect(parsed.neighbourhoods.length).toBeGreaterThan(0);
    expect(html).toContain(`value="https://`);
    expect(html).toMatch(/<script type="module" src="\/_astro\/[^"]+\.js"><\/script>/);
  });

  it("shows the result of the default archetype, as the API computed it at build time", () => {
    const html = pageAt("/fr/");
    for (const side of ["ottawa", "gatineau"]) {
      expect(html).toMatch(new RegExp(`data-remaining="${side}">\u2212?[0-9][0-9\u00a0]*\u00a0\\$</span>`));
      expect(html).toMatch(new RegExp(`data-monthly="${side}">\u2212?[0-9][0-9\u00a0]*,[0-9]{2}\u00a0\\$</span>`));
    }
    expect(html.match(/data-line-row="/g)?.length).toBeGreaterThanOrEqual(3);
    expect(html).toContain('<h2 id="detail-titre" tabindex="-1">');
    expect(html).toMatch(/data-result-edition>[^<]*<span class="num" title="[0-9a-f]{64}">[0-9a-f]{8}<\/span>/);
  });

  it("links to the English page in its footer", () => {
    expect(pageAt("/fr/")).toContain(`<a href="/en/" hreflang="${en.lang}" lang="${en.lang}">${en.languageName}</a>`);
  });
});

describe("the English home page", () => {
  it("has no simulator until its content comes, after the launch", () => {
    const html = pageAt("/en/");
    expect(html).not.toContain("<form");
    expect(html).not.toContain("data-simulator");
    expect(textOf(html)).toContain(en.home.lead);
  });
});

describe("the French pages of the household archetypes", () => {
  const money = "−?[0-9][0-9 ]* \\$";

  it("lists every archetype, each with its page and what is left to it on each side", () => {
    const html = pageAt(pathOf("archetypes", "fr"));
    expect(html).toContain(`<title>${fr.archetypes.title}</title>`);
    expect(html).toContain(`<meta name="description" content="${fr.archetypes.description}">`);
    for (const code of archetypeCodes) {
      expect(html).toContain(`<a class="poste" href="${archetypePathOf(code, "fr")}">`);
    }
    for (const side of ["ottawa", "gatineau", "gap"]) {
      expect(html.match(new RegExp(`data-list-remaining="${side}">[+]?${money}</td>`, "g"))).toHaveLength(archetypeCodes.length);
    }
  });

  it.each(archetypeCodes)("%s: its title and its description, with what is left on each side", (code) => {
    const html = pageAt(archetypePathOf(code, "fr"));
    expect(html).toMatch(new RegExp(`<title>[^<]+ : ce qu’il reste à Ottawa et à Gatineau</title>`));
    expect(html).toMatch(new RegExp(`<meta name="description" content="[^"]+ : il reste ${money} par an à Ottawa et ${money} à Gatineau\\.`));
  });

  it.each(archetypeCodes)("%s: its sheet, the detail of every line, the simulator, its cases, the assumptions and the others", (code) => {
    const html = pageAt(archetypePathOf(code, "fr"));
    for (const side of ["ottawa", "gatineau"]) {
      expect(html).toMatch(new RegExp(`data-remaining="${side}">${money}</span>`));
    }
    const rows = [...html.matchAll(/data-line-row="([^"]+)"/g)].map((match) => match[1]);
    const details = [...html.matchAll(/data-line-detail="([^"]+)"/g)].map((match) => match[1]);
    expect(rows.length).toBeGreaterThanOrEqual(3);
    expect(details).toEqual(rows);
    for (const id of rows) {
      expect(html).toContain(`<a class="poste" href="#poste-${id}">`);
    }
    expect(html.match(/<details class="line-detail"[^>]* open>/g)).toHaveLength(1);
    expect(html).not.toContain("<form");
    expect(html).not.toContain("data-simulator-data");
    expect(html).toMatch(/<a class="btn btn--primary" href="\/fr\/\?year=\d{4}&amp;income=[^"]+" data-simulator-link>/);
    expect(html.match(/<li data-case="(ottawa|gatineau)">/g)).toHaveLength(2);
    expect(html).toMatch(/href="https:\/\/github\.com\/vincentaugerot\/ottawavsgatineau\/blob\/main\/docs\/reference-cases\/\d{4}\/ottawa-[a-z0-9-]+\.md"/);
    expect(html).toMatch(/href="https:\/\/github\.com\/vincentaugerot\/ottawavsgatineau\/blob\/main\/docs\/reference-cases\/\d{4}\/gatineau-[a-z0-9-]+\.md"/);
    expect(html).toMatch(/data-result-edition>[^<]*<span class="num" title="[0-9a-f]{64}">[0-9a-f]{8}<\/span>/);
    for (const other of archetypeCodes.filter((candidate) => candidate !== code)) {
      expect(html).toContain(`<a href="${archetypePathOf(other, "fr")}">`);
    }
  });
});

describe("the English pages of the household archetypes", () => {
  it.each([pathOf("archetypes", "en"), ...archetypeCodes.map((code) => archetypePathOf(code, "en"))])("%s: the layout alone until the launch", (path) => {
    const html = pageAt(path);
    expect(textOf(html)).toContain(en.archetypes.lead);
    expect(html).not.toContain("data-line-row");
    expect(html).not.toContain("data-archetype-row");
  });
});
