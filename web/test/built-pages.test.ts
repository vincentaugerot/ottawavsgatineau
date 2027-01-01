// The pages that pnpm build wrote in dist/: run after it (web/README.md). They are read as built, without the API.
import { existsSync, readFileSync } from "node:fs";
import { relative } from "node:path";
import { beforeAll, describe, expect, it } from "vitest";
import en from "../src/i18n/en.json";
import fr from "../src/i18n/fr.json";
import { assumptionPoints } from "../src/beyond-money/links.ts";
import { readReferenceCases } from "../src/method/cases.ts";
import { cashFlow, posteOf, postes } from "../src/method/postes.ts";
import { archetypePathOf, cityPathOf, locales, messagesOf, neighbourhoodPathOf, pages, pairPathOf, pathOf, sourcesPathOf, toConfirmAnchor, toConfirmHref, type Locale, type Page } from "../src/i18n/index.ts";
import { audienceScript } from "../src/seo/audience.ts";
import { indexable } from "../src/seo/indexing.ts";
import { notFoundPath } from "../perf/kinds.ts";
import { attributesOf, dist, fileOf, filesOf, pageAt, textOf } from "./dist.ts";

// The em dash (U+2014), written by its code so that this file has none.
const emDash = String.fromCharCode(0x2014);

/**
 * The codes of the household archetypes whose pages the build wrote: the rows of the French list, in their order. The end-to-end
 * tests check that they are those of GET /comparisons/archetypes, with the API at hand (e2e/archetypes.spec.ts).
 */
const archetypeCodes: readonly string[] = existsSync(fileOf(pathOf("archetypes", "fr")))
  ? [...readFileSync(fileOf(pathOf("archetypes", "fr")), "utf8").matchAll(/data-archetype-row="([^"]+)"/g)].map((match) => match[1] ?? "")
  : [];

const neighbourhoodsList = fileOf(pathOf("neighbourhoods", "fr"));
const neighbourhoodsHtml = existsSync(neighbourhoodsList) ? readFileSync(neighbourhoodsList, "utf8") : "";

/**
 * The cities, the neighbourhoods and the pairs whose pages the build wrote: the tables and the pairs of the French list, in their
 * order. The end-to-end tests check that they are those of GET /housing/cities and GET /housing/neighbourhoods, with the API at
 * hand (e2e/neighbourhoods.spec.ts).
 */
const cityCodes: readonly string[] = [...neighbourhoodsHtml.matchAll(/data-city-list="([^"]+)"/g)].map((match) => match[1] ?? "");
const neighbourhoodCodes: readonly { city: string; code: string }[] = [...neighbourhoodsHtml.matchAll(/data-city-list="([^"]+)"([\s\S]*?)<\/table>/g)].flatMap((table) =>
  [...(table[2] ?? "").matchAll(/data-neighbourhood-row="([^"]+)"/g)].map((row) => ({ city: table[1] ?? "", code: row[1] ?? "" })),
);
const pairCodes: readonly { ottawa: string; gatineau: string }[] = [...neighbourhoodsHtml.matchAll(/data-pair="([^"/]+)\/([^"]+)"/g)].map((match) => ({
  ottawa: match[1] ?? "",
  gatineau: match[2] ?? "",
}));

/** A page of the site: its path in this language, its section, its path in every language, and whether it is under its section. */
interface Entry {
  readonly path: string;
  readonly page: Page;
  readonly pathIn: (locale: Locale) => string;
  readonly nested: boolean;
}

/**
 * Every page of the site in a language: those of `pages`, the page of the sources under the method (task 5.14a), then one per
 * household archetype, per city, per neighbourhood and per pair.
 */
function pathsIn(locale: Locale): Entry[] {
  const entry = (page: Page, pathIn: (other: Locale) => string, nested = true): Entry => ({ path: pathIn(locale), page, pathIn, nested });
  return [
    ...(Object.keys(pages) as Page[]).map((page) => entry(page, (other) => pathOf(page, other), false)),
    entry("method", sourcesPathOf),
    ...archetypeCodes.map((code) => entry("archetypes", (other) => archetypePathOf(code, other))),
    ...cityCodes.map((city) => entry("neighbourhoods", (other) => cityPathOf(city, other))),
    ...neighbourhoodCodes.map(({ city, code }) => entry("neighbourhoods", (other) => neighbourhoodPathOf(city, code, other))),
    ...pairCodes.map(({ ottawa, gatineau }) => entry("neighbourhoods", (other) => pairPathOf(ottawa, gatineau, other))),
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
  it("has every page in every language, the root and the page 404, nothing else", () => {
    expect(archetypeCodes.length).toBeGreaterThan(0);
    expect(cityCodes).toEqual(["ottawa", "gatineau"]);
    expect(neighbourhoodCodes.length).toBeGreaterThan(0);
    expect(pairCodes.length).toBeGreaterThan(0);
    const expected = ["/", notFoundPath, ...locales.flatMap((locale) => pathsIn(locale).map((entry) => entry.path))].map(fileOf).sort();
    expect(htmlFiles.sort()).toEqual(expected);
  });

  it("has no em dash anywhere, in its pages, its styles and its scripts", () => {
    for (const file of files.filter((name) => /\.(html|css|js|json|xml|txt|svg)$/.test(name))) {
      const content = readFileSync(file, "utf8");
      expect(content.includes(emDash) || /&mdash;|&#8212;|&#x2014;/i.test(content), relative(dist, file)).toBe(false);
    }
  });

  it("requests nothing from a third party but the script that counts the visits: every other resource is a file of the site", () => {
    for (const file of htmlFiles) {
      const html = readFileSync(file, "utf8");
      const resources = [
        ...attributesOf(html, "script").map((attributes) => attributes.src),
        ...attributesOf(html, "img").map((attributes) => attributes.src),
        ...attributesOf(html, "link").filter((attributes) => !["canonical", "alternate"].includes(attributes.rel ?? "")).map((attributes) => attributes.href),
      ].filter((value): value is string => value !== undefined && value !== audienceScript);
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

  it("counts the visits once on every page, but on the root, which only leads to /fr/", () => {
    for (const file of htmlFiles) {
      const scripts = attributesOf(readFileSync(file, "utf8"), "script").filter((attributes) => attributes.src === audienceScript);
      expect(scripts.length, relative(dist, file)).toBe(file === fileOf("/") ? 0 : 1);
    }
  });

  it("serves its fonts, each one a file of the site", () => {
    const css = files.filter((name) => name.endsWith(".css")).map((file) => readFileSync(file, "utf8")).join("\n");
    for (const family of ["Saira Condensed", "Albert Sans", "JetBrains Mono"]) {
      expect(css).toContain(`font-family:${family}`);
    }
    const fonts = [...css.matchAll(/url\(([^)]+\.woff2)\)/g)].map((match) => match[1] ?? "");
    expect(fonts.length).toBeGreaterThan(0);
    for (const font of fonts) {
      expect(existsSync(fileOf(font)), font).toBe(true);
    }
  });

  it("links only to pages it built, and to the anchors they have", () => {
    for (const file of htmlFiles) {
      const html = readFileSync(file, "utf8");
      for (const { href } of attributesOf(html, "a")) {
        if (href === undefined || !(href.startsWith("/") || href.startsWith("#"))) {
          continue;
        }
        const [path, anchor] = href.split("#");
        const target = path === "" ? html : existsSync(fileOf(path ?? "")) ? readFileSync(fileOf(path ?? ""), "utf8") : undefined;
        expect(target !== undefined, `${relative(dist, file)}: ${href}`).toBe(true);
        if (anchor !== undefined && anchor !== "" && target !== undefined) {
          expect(target.includes(` id="${anchor}"`), `${relative(dist, file)}: ${href}`).toBe(true);
        }
      }
    }
  });
});

describe("the level « À confirmer » (task 5.13)", () => {
  /**
   * The sheets of the result of a comparison on a page (`renderSheet`: the simulator, the archetypes and the pairs of neighbourhoods),
   * whether one of its lines has the level « À confirmer », and the sentence under it.
   */
  function sheetsOf(html: string): { readonly toConfirm: boolean; readonly sentence: string | undefined }[] {
    return [...html.matchAll(/<div class="gap-sheet">([\s\S]*?)<p class="note">([\s\S]*?)<\/section>/g)].map((match) => ({
      toConfirm: (match[1] ?? "").includes('class="level level--to-confirm"'),
      sentence: /<p class="note note--level" data-to-confirm>([\s\S]*?)<\/p>/.exec(match[2] ?? "")?.[1],
    }));
  }

  it("is explained under every sheet of the site that shows it, with the link to the page of the method, and only there", () => {
    let shown = 0;
    for (const file of htmlFiles) {
      const html = readFileSync(file, "utf8");
      const locale = relative(dist, file).startsWith("en") ? "en" : "fr";
      const t = messagesOf(locale).simulator;
      for (const sheet of sheetsOf(html)) {
        expect(sheet.sentence !== undefined, relative(dist, file)).toBe(sheet.toConfirm);
        if (sheet.sentence !== undefined) {
          shown += 1;
          expect(textOf(sheet.sentence).trim(), relative(dist, file)).toBe(
            textOf(`${t.result.toConfirm.replace("{level}", t.levels["to-confirm"])} ${t.result.toConfirmLink}`).trim(),
          );
          expect(sheet.sentence, relative(dist, file)).toContain(`<a href="${toConfirmHref(locale)}">`);
        }
      }
      expect(html.match(/data-to-confirm>/g)?.length ?? 0, relative(dist, file)).toBe(
        sheetsOf(html).filter((sheet) => sheet.toConfirm).length + (file === fileOf(pathOf("method", "fr")) ? 1 : 0),
      );
    }
    // The levels of 2026 are those of the citations of the day: at least the default archetype of the simulator has one to confirm.
    expect(shown).toBeGreaterThan(0);
  });

  it("is explained under the result of the simulator that the build writes", () => {
    const sheet = sheetsOf(pageAt("/fr/"))[0];
    expect(sheet, "the sheet of the default archetype").toBeDefined();
    expect(sheet?.sentence !== undefined).toBe(sheet?.toConfirm);
  });

  it("is explained on the page of the method, under its anchor, which every sentence of a sheet links to", () => {
    const html = pageAt(pathOf("method", "fr"));
    const block = new RegExp(`<div class="mt-level mt-to-confirm" id="${toConfirmAnchor}" data-to-confirm>([\\s\\S]*?)</div>`).exec(html)?.[1] ?? "";
    const g = fr.method.grid.toConfirm;
    const level = fr.simulator.levels["to-confirm"];
    expect(textOf(block)).toContain(g.heading.replace("{level}", level));
    for (const text of [g.recorded.replace("{level}", level), g.meaning, g.progress.replace("{level}", level)]) {
      expect(textOf(block)).toContain(textOf(text));
    }
    expect(toConfirmHref("fr")).toBe(`${pathOf("method", "fr")}#${toConfirmAnchor}`);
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
  const entryOf = (path: string): Entry => entries.find((entry) => entry.path === path) ?? { path, page: "home", pathIn: () => path, nested: false };

  it.each(paths)("%s: its language, its notice, its navigation and its footer", (path) => {
    const html = pageAt(path);
    const text = textOf(html);
    const entry = entryOf(path);

    expect(html).toMatch(new RegExp(`<html lang="${t.lang}"`));
    expect(text).toContain(t.notice);
    expect(html).toMatch(new RegExp(`<nav aria-label="${t.nav.label}">`));
    // Each page of the navigation, the current one marked: the page itself, or the section of a page under it.
    const navigation: readonly [Page, string][] = [
      ["home", t.nav.home],
      ["archetypes", t.nav.archetypes],
      ["neighbourhoods", t.nav.neighbourhoods],
      ["beyondMoney", t.nav.beyondMoney],
      ["method", t.nav.method],
    ];
    for (const [page, label] of navigation) {
      const current = page !== entry.page ? "" : entry.nested ? ' aria-current="true"' : ' aria-current="page"';
      expect(html).toContain(`<a href="${pathOf(page, locale)}"${current}>${label}</a>`);
    }
    expect(text).toContain(t.footer.disclaimer);
    // The privacy policy, from the footer of every page (task 4.11).
    const current = entry.page === "privacy" ? ' aria-current="page"' : "";
    expect(html).toContain(`<a href="${pathOf("privacy", locale)}"${current} data-privacy-link>${t.footer.privacy}</a>`);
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
    const { pathIn } = entry;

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

  it.each(paths)("%s: open to indexing if its language is published, noindex otherwise (D9)", (path) => {
    expect(pageAt(path).includes('<meta name="robots" content="noindex">')).toBe(!indexable(locale));
  });

  it.each(paths)("%s: its title and its description for a link shared (Open Graph)", (path) => {
    const html = pageAt(path);
    const meta = Object.fromEntries(attributesOf(html, "meta").filter((attributes) => attributes.property?.startsWith("og:")).map((attributes) => [attributes.property, attributes.content]));
    expect(meta["og:title"]).toBe(/<title>([^<]*)<\/title>/.exec(html)?.[1]);
    expect(meta["og:description"]).toBe(attributesOf(html, "meta").find((attributes) => attributes.name === "description")?.content);
    expect(new URL(meta["og:url"] ?? "").pathname).toBe(path);
    expect(meta["og:locale"]).toBe(t.lang.replace("-", "_"));
    expect(meta["og:site_name"]).toBe(t.siteName);
    expect(meta["og:type"]).toBe("website");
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
    // The form of the simulator, then that of the waitlist (task 4.11).
    expect(html.match(/<form\b/g)).toHaveLength(2);
    expect(html.match(/<form class="full"/g)).toHaveLength(1);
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
    expect(html).toMatch(/<h2 id="feuille" class="verdict-title" data-verdict>/);
    expect(html).toContain('<div class="gap-sheet">');
    expect(html).toMatch(/data-result-edition>[^<]*<span class="num" title="[0-9a-f]{64}">[0-9a-f]{8}<\/span>/);
  });

  it("links to the English page in its footer", () => {
    expect(pageAt("/fr/")).toContain(`<a href="/en/" hreflang="${en.lang}" lang="${en.lang}">${en.languageName}</a>`);
  });
});

describe("the waitlist of the French home page", () => {
  const html = (): string => pageAt("/fr/");
  const form = (): string => /<form class="wait-form"[\s\S]*?<\/form>/.exec(html())?.[0] ?? "";

  it("has its section under its anchor, its heading and its lead", () => {
    expect(html()).toContain('<section class="wait" id="rapport" aria-labelledby="rapport-titre">');
    expect(textOf(html())).toContain(fr.waitlist.heading);
    expect(textOf(html())).toContain(fr.waitlist.lead);
  });

  it("asks for the address, the language of the announcement, French checked, and a consent never checked in advance", () => {
    const fields = attributesOf(form(), "input");
    expect(fields.find((field) => field.id === "waitlist-email")).toMatchObject({ type: "email", name: "email", autocomplete: "email" });
    const languages = fields.filter((field) => field.name === "language");
    expect(languages.map((field) => field.value)).toEqual(["fr", "en"]);
    expect(languages.map((field) => "checked" in field)).toEqual([true, false]);
    const consent = fields.find((field) => field.id === "waitlist-consent");
    expect(consent).toMatchObject({ type: "checkbox", name: "consentVersion" });
    expect(consent !== undefined && "checked" in consent).toBe(false);
    for (const id of ["waitlist-email", "waitlist-consent"]) {
      expect(form()).toContain(`<label for="${id}"`);
    }
    expect(form()).toContain(`<legend>${fr.waitlist.language}</legend>`);
  });

  it("shows the text of consent whose version the box sends, as the API served them", () => {
    const version = /name="consentVersion" value="([^"]+)"/.exec(form())?.[1];
    expect(version, "the version of the consent").toBeDefined();
    expect(form()).toContain(`data-consent-version="${version}"`);
    expect(textOf(form())).toContain(fr.waitlist.consentVersion.replace("{version}", version ?? ""));
    const text = /<label for="waitlist-consent" data-consent-text>([^<]+)<\/label>/.exec(form())?.[1] ?? "";
    expect(text.length).toBeGreaterThan(0);
    // The same text, of the same version, that the privacy policy quotes.
    const policy = pageAt(pathOf("privacy", "fr"));
    expect(policy).toContain(`<blockquote class="pv-consent" data-consent-version="${version}"><p>${text}</p></blockquote>`);
  });

  it("links to the privacy policy, and its island posts it from the browser", () => {
    expect(form()).toContain(`<a href="${pathOf("privacy", "fr")}">${fr.waitlist.privacyLink}</a>`);
    expect(form()).toContain(`<button class="btn btn--primary" type="submit">${fr.waitlist.submit}</button>`);
    expect(form()).toContain('data-locale="fr" data-state="prerendered"');
    expect(form()).toContain('<p class="status" role="status" data-waitlist-status></p>');
  });
});

describe("the English home page", () => {
  it("has no simulator until its content comes", () => {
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
    expect(html).toMatch(new RegExp(`<meta name="description" content="[^"]+ : il reste ${money} par an à Ottawa et ${money} à Gatineau, chaque poste`));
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
      expect(html).toContain(`<details class="gl-row" id="poste-${id}"`);
    }
    expect(html.match(/<details class="gl-row"[^>]* open>/g)).toHaveLength(1);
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

describe("the French pages of the neighbourhoods", () => {
  const money = "[0-9][0-9\\u00a0\\u202f]*\\u00a0\\$";
  const cents = "[0-9][0-9\\u00a0\\u202f]*,[0-9]{2}\\u00a0\\$";
  const n = fr.neighbourhoods;
  const places = [
    ...cityCodes.map((city) => ({ city, code: undefined, path: cityPathOf(city, "fr") })),
    ...neighbourhoodCodes.map(({ city, code }) => ({ city, code, path: neighbourhoodPathOf(city, code, "fr") })),
  ];
  const facing = new Set(pairCodes.flatMap(({ ottawa, gatineau }) => [`ottawa/${ottawa}`, `gatineau/${gatineau}`]));

  it("lists the pairs, then the average of each city and its neighbourhoods, each a link to its page", () => {
    expect(neighbourhoodsHtml).toContain(`<title>${n.title}</title>`);
    expect(textOf(neighbourhoodsHtml)).toContain(n.pairs.editorial);
    for (const { ottawa, gatineau } of pairCodes) {
      expect(neighbourhoodsHtml).toContain(`<a href="${pairPathOf(ottawa, gatineau, "fr")}">`);
    }
    for (const city of cityCodes) {
      expect(neighbourhoodsHtml).toContain(`<a class="poste" href="${cityPathOf(city, "fr")}">${n.cityAverage}</a>`);
    }
    for (const { city, code } of neighbourhoodCodes) {
      expect(neighbourhoodsHtml).toContain(`<a class="poste" href="${neighbourhoodPathOf(city, code, "fr")}">`);
    }
  });

  it.each(places)("$path: its rents, what the SCHL measures, the energy and the transit of its household, the simulator", ({ city, code, path }) => {
    const html = pageAt(path);
    expect(html.match(/<tr[^>]*data-rent="/g)).toHaveLength(4);
    expect(html).toMatch(new RegExp(`class="num rent-amount">${money}</td>`));
    expect(html.includes("rent-average")).toBe(code !== undefined);
    expect(html).toMatch(/<ul class="assumptions" data-rent-measures><li data-assumption="/);
    expect(html).toContain(`data-beyond-money="rent-increases"`);
    for (const variant of ["heating-included", "heating-excluded"]) {
      expect(html).toMatch(new RegExp(`data-side-line="electricity-and-heating" data-variant="${variant}">[\\s\\S]*?data-amount>${cents}</span>`));
    }
    expect(html).toMatch(new RegExp(`data-side-line="transit">[\\s\\S]*?data-amount>${cents}</span>`));
    const link = /<a class="btn btn--primary" href="([^"]+)" data-simulator-link>/.exec(html)?.[1] ?? "";
    const query = new URLSearchParams(link.replace(/&amp;/g, "&").split("?")[1] ?? "");
    expect(query.get("workplace")).toBe(city);
    expect(query.get(`${city}Neighbourhood`)).toBe(code ?? null);
    expect(query.get("heatingIncluded")).toBe("true");
    expect(html.includes("data-pair-link")).toBe(code !== undefined && facing.has(`${city}/${code}`));
    expect(html).toMatch(/data-result-edition>[^<]*<span class="num" title="[0-9a-f]{64}">[0-9a-f]{8}<\/span>/);
  });

  it.each(pairCodes)("the pair $ottawa / $gatineau: the editorial note, the rents and their gap, the sheet and the detail of every line", ({ ottawa, gatineau }) => {
    const html = pageAt(pairPathOf(ottawa, gatineau, "fr"));
    expect(textOf(html)).toContain(n.pairs.editorial);
    expect(html.match(/<tr[^>]*data-rent="/g)).toHaveLength(4);
    expect(html).toMatch(new RegExp(`data-rent-gap>[+−]?${money}</td>`));
    const rows = [...html.matchAll(/data-line-row="([^"]+)"/g)].map((match) => match[1]);
    expect([...html.matchAll(/data-line-detail="([^"]+)"/g)].map((match) => match[1])).toEqual(rows);
    expect(rows).toContain("rent");
    const link = /<a class="btn btn--primary" href="([^"]+)" data-simulator-link>/.exec(html)?.[1] ?? "";
    const query = new URLSearchParams(link.replace(/&amp;/g, "&").split("?")[1] ?? "");
    expect(query.get("ottawaNeighbourhood")).toBe(ottawa);
    expect(query.get("gatineauNeighbourhood")).toBe(gatineau);
    expect(html).toContain(`<a href="${neighbourhoodPathOf("ottawa", ottawa, "fr")}">`);
    expect(html).toContain(`<a href="${neighbourhoodPathOf("gatineau", gatineau, "fr")}">`);
  });
});

describe("the English pages of the neighbourhoods", () => {
  const paths = [
    pathOf("neighbourhoods", "en"),
    ...cityCodes.map((city) => cityPathOf(city, "en")),
    ...neighbourhoodCodes.map(({ city, code }) => neighbourhoodPathOf(city, code, "en")),
    ...pairCodes.map(({ ottawa, gatineau }) => pairPathOf(ottawa, gatineau, "en")),
  ];

  it.each(paths)("%s: the layout alone until the launch", (path) => {
    const html = pageAt(path);
    expect(textOf(html)).toContain(en.neighbourhoods.lead);
    expect(html).not.toContain("data-rent");
    expect(html).not.toContain("data-line-row");
    expect(html).not.toContain("data-city-list");
  });
});

describe("the French page beyond money", () => {
  const html = existsSync(fileOf(pathOf("beyondMoney", "fr"))) ? pageAt(pathOf("beyondMoney", "fr")) : "";
  const points = [...html.matchAll(/<article class="bm-point" id="([^"]+)" data-point="\1"[^>]*>([\s\S]*?)<\/article>/g)].map((match) => ({
    id: match[1] ?? "",
    body: match[2] ?? "",
  }));

  it("has its title, its description, its heading and the day of its levels", () => {
    expect(html).toContain(`<title>${fr.beyondMoney.title}</title>`);
    expect(html).toContain(`<meta name="description" content="${fr.beyondMoney.description}">`);
    expect(textOf(html)).toContain(fr.beyondMoney.lead);
    expect(textOf(html)).toMatch(/Le niveau de confiance de chaque citation est celui du \d{1,2}(er)? [a-zéû]+ \d{4}, calculé par l’API/);
  });

  it("indexes every point, in the order of its sections, each a link to its anchor", () => {
    // The thirteen points of 2026 (task 3.15): the end-to-end tests compare them to GET /sources/beyond-money.
    expect(points.length).toBeGreaterThanOrEqual(13);
    const index = /<nav class="bm-index"[\s\S]*?<\/nav>/.exec(html)?.[0] ?? "";
    expect([...index.matchAll(/<a href="#([^"]+)">/g)].map((match) => match[1])).toEqual(points.map((point) => point.id));
  });

  it("gives each point its date, the rule of each side or of both, its citations with a level each, and the newcomer", () => {
    for (const { id, body } of points) {
      expect(body, id).toMatch(/<p class="bm-date">Relevé le <time datetime="\d{4}-\d{2}-\d{2}">[^<]+<\/time>\.<\/p>/);
      const sides = [...body.matchAll(/<section class="bm-side" data-side="([^"]+)"/g)].map((match) => match[1]);
      expect([["ottawa", "gatineau"], ["bothSides"]], id).toContainEqual(sides);
      expect(body.match(/<p class="bm-rule" data-rule>[^<]+<\/p>/g), id).toHaveLength(sides.length);
      const citations = body.match(/<li data-citation>[\s\S]*?<\/li>/g) ?? [];
      expect(citations.length, id).toBeGreaterThanOrEqual(sides.length);
      for (const citation of citations) {
        expect(citation, id).toMatch(/<q>[^<]+<\/q>/);
        expect(citation, id).toMatch(/<abbr title="[^"]+" data-authority>[A-D]<\/abbr>/);
        expect(citation, id).toMatch(/<span class="level level--(official|estimate|to-confirm)">[^<]+<\/span>/);
      }
      expect(body, id).toMatch(/<p data-newcomer>[^<]+<\/p>/);
    }
  });

  it("is the point that each assumption of the table leads to", () => {
    for (const point of Object.values(assumptionPoints)) {
      expect(points.map((candidate) => candidate.id)).toContain(point);
    }
  });
});

describe("the links of the assumptions to the points beyond money", () => {
  const families = archetypeCodes.map((code) => pageAt(archetypePathOf(code, "fr")));

  it("lead from the pages of the archetypes to the point of each assumption of the table that they show", () => {
    const seen = new Set<string>();
    for (const html of families) {
      for (const match of html.matchAll(/<li data-assumption="([^"]+)">[^<]*(<a class="beyond-link" href="([^"]+)" data-beyond-money="([^"]+)">)?/g)) {
        const assumption = match[1] ?? "";
        const point = (assumptionPoints as Readonly<Record<string, string>>)[assumption];
        expect(match[4], assumption).toBe(point);
        if (point !== undefined) {
          expect(match[3]).toBe(`${pathOf("beyondMoney", "fr")}#${point}`);
          seen.add(assumption);
        }
      }
    }
    expect([...seen].sort()).toEqual(Object.keys(assumptionPoints).sort());
  });
});

describe("the English page beyond money", () => {
  it("has the layout alone until the launch", () => {
    const html = pageAt(pathOf("beyondMoney", "en"));
    expect(textOf(html)).toContain(en.beyondMoney.lead);
    expect(html).not.toContain("data-point");
  });
});

describe("the French page Méthode et sources", () => {
  const html = existsSync(fileOf(pathOf("method", "fr"))) ? pageAt(pathOf("method", "fr")) : "";
  const year = Number(/<span class="yr" data-year>(\d{4})<\/span>/.exec(html)?.[1]);
  const postesOnPage = [...html.matchAll(/<article class="mt-poste" id="poste-([^"]+)" data-poste="\1"[^>]*>([\s\S]*?)<\/article>/g)].map((match) => ({
    poste: match[1] ?? "",
    body: match[2] ?? "",
  }));

  it("has its title, its description, its heading and the index of its sections", () => {
    expect(html).toContain(`<title>${fr.method.title}</title>`);
    expect(html).toContain(`<meta name="description" content="${fr.method.description}">`);
    expect(textOf(html)).toContain(fr.method.lead);
    const index = /<nav class="bm-index mt-index"[\s\S]*?<\/nav>/.exec(html)?.[0] ?? "";
    const anchors = [...index.matchAll(/<a href="#([^"]+)">/g)].map((match) => match[1] ?? "");
    expect(anchors).toEqual(["grille", "postes", "methodes", "edition", "hors-champ", "sources"]);
    for (const anchor of anchors) {
      expect(html).toContain(`<section class="mt-section" id="${anchor}"`);
    }
  });

  it("explains the grid, and counts the citations of the day by level", () => {
    for (const letter of ["A", "B", "C", "D"]) {
      expect(html).toMatch(new RegExp(`<dt><abbr title="[^"]+" data-authority>${letter}</abbr>`));
    }
    expect(textOf(html)).toMatch(/Au \d{1,2}(er)? [a-zéû]+ \d{4}, l’API compte [\d ]+ valeurs citées dans les données du calcul : /);
  });

  it("links each reference case of the year to each line item whose lines it has, and only to them", () => {
    const cases = readReferenceCases(year);
    expect(postesOnPage.map((item) => item.poste)).toEqual(postes);
    for (const { poste, body } of postesOnPage) {
      const expected = cases.filter((item) => item.lines.some((line) => posteOf(line.id) === poste)).map((item) => item.id);
      expect(expected.length, poste).toBeGreaterThan(0);
      expect([...body.matchAll(/data-reference-case="([^"]+)"/g)].map((match) => match[1]), poste).toEqual(expected);
      for (const id of expected) {
        expect(body).toContain(`href="https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/reference-cases/${year}/${id}.md" rel="noreferrer" data-worksheet>`);
      }
    }
  });

  it("says that no oracle checks the lines of the cost of living and of the house (task 5.21), and names the oracles of the others", () => {
    const withoutOracle = ["rent", "property-tax", "electricity-and-heating", "sales-tax", "car", "transit", "purchase"];
    for (const { poste, body } of postesOnPage) {
      expect(body.includes("data-no-oracle"), poste).toBe(withoutOracle.includes(poste));
      expect(body.includes('class="mt-oracle"'), poste).toBe(!withoutOracle.includes(poste));
    }
    expect(postesOnPage.find((item) => item.poste === cashFlow)?.body).toContain('data-oracle="cra-cdrp"');
  });

  it("links the cases of each archetype to its page", () => {
    for (const code of archetypeCodes) {
      expect(html).toContain(`<a href="${archetypePathOf(code, "fr")}" data-archetype="${code}">`);
    }
  });

  it("gives the whole fingerprint of the edition, the one of the footer", () => {
    const fingerprint = /<span class="num" title="([0-9a-f]{64})" data-fingerprint>/.exec(html)?.[1] ?? "-";
    expect(html).toContain(`data-edition-fingerprint>${fingerprint}</code>`);
    expect(html).toContain(`<dd data-edition-year>${year}</dd>`);
  });

  it("says what the site does not cover, and that it is an estimate, not tax advice", () => {
    for (const item of Object.values(fr.method.notCovered.items)) {
      expect(textOf(html)).toContain(item);
    }
    expect(html).toContain(`<strong>${fr.method.notCovered.disclaimer}</strong>`);
  });

  it("leads to the page of the sources, and holds none of them (task 5.14a)", () => {
    expect(html).toContain(`<a class="btn" href="${sourcesPathOf("fr")}" data-sources-link>${fr.method.sources.open}</a>`);
    expect([...html.matchAll(/data-authority-link="([A-D])"><a href="([^"]+)">/g)].map((match) => match[2])).toEqual(
      ["A", "B", "C", "D"].map((authority) => `${sourcesPathOf("fr")}#autorite-${authority}`),
    );
    expect(html).not.toContain("data-source=");
    expect(html).not.toContain("data-citation");
  });

  it("links each source to the page of the sources, where its anchor is", () => {
    const sourcesPage = pageAt(sourcesPathOf("fr"));
    const links = [...html.matchAll(/href="([^"]*)#(source-[^"]+)"/g)];
    // The oracles of the line items and the values of each method of the estimates.
    expect(links.length).toBeGreaterThan(10);
    for (const [, path, anchor] of links) {
      expect(path, anchor).toBe(sourcesPathOf("fr"));
      expect(sourcesPage, anchor).toContain(` id="${anchor}"`);
    }
  });
});

describe("the French page of the sources", () => {
  const html = existsSync(fileOf(sourcesPathOf("fr"))) ? pageAt(sourcesPathOf("fr")) : "";

  it("has its title, its description, its heading, the way back to the method and the index of its authorities", () => {
    expect(html).toContain(`<title>${fr.method.sources.title}</title>`);
    expect(html).toContain(`<meta name="description" content="${fr.method.sources.description}">`);
    expect(html).toMatch(new RegExp(`<h1 id="titre">${fr.method.sources.heading}</h1>`));
    expect(html).toContain(`<a href="${pathOf("method", "fr")}" data-method-link>${fr.method.sources.back}</a>`);
    expect(textOf(html)).toMatch(/Les \d+ sources du registre, par autorité/);
    const index = /<nav class="bm-index mt-index"[\s\S]*?<\/nav>/.exec(html)?.[0] ?? "";
    const anchors = [...index.matchAll(/<a href="#([^"]+)">/g)].map((match) => match[1] ?? "");
    expect(anchors).toEqual(["autorite-A", "autorite-B", "autorite-C", "autorite-D"]);
    for (const anchor of anchors) {
      expect(html).toContain(`<section class="mt-section mt-authority" id="${anchor}"`);
    }
  });

  it("lists every source by authority, each with what cites it and a level for each citation", () => {
    const sources = [...html.matchAll(/<article class="mt-source" id="source-([^"]+)" data-source="\1"[^>]*>([\s\S]*?)<\/article>/g)];
    // The sources of the registry of 2026 (task 4.0): the end-to-end tests compare them to GET /sources?year= (task 5.2).
    expect(sources.length).toBeGreaterThanOrEqual(189);
    for (const [, id, body = ""] of sources) {
      expect(body, id).toMatch(/<h3 id="[^"]+"><abbr title="[^"]+" data-authority>[A-D]<\/abbr> <a href="https?:[^"]+" rel="noreferrer">/);
      expect(body, id).toMatch(/<p class="mt-uses" data-uses>[^<]+/);
      for (const citation of body.match(/<li data-citation>[\s\S]*?<\/li>/g) ?? []) {
        expect(citation, id).toMatch(/<q>[^<]+<\/q>/);
        expect(citation, id).toMatch(/<span class="level level--(official|estimate|to-confirm)">[^<]+<\/span>/);
      }
    }
  });

  it("marks the method as its section in the navigation, and goes in its trail after it", () => {
    expect(html).toContain(`<a href="${pathOf("method", "fr")}" aria-current="true">${fr.nav.method}</a>`);
    expect(html).toContain(`"name":"${fr.method.sources.heading}"`);
  });
});

describe("the English page Méthode et sources", () => {
  it("has the layout alone until the launch", () => {
    const html = pageAt(pathOf("method", "en"));
    expect(textOf(html)).toContain(en.method.lead);
    expect(html).not.toContain("data-poste");
  });
});

describe("the English page of the sources", () => {
  it("has the layout alone until the launch", () => {
    const html = pageAt(sourcesPathOf("en"));
    expect(html).toContain(`<title>${en.method.sources.title}</title>`);
    expect(textOf(html)).toContain(en.method.lead);
    expect(html).not.toContain("data-source=");
  });
});

describe("the French privacy policy", () => {
  const html = (): string => pageAt(pathOf("privacy", "fr"));

  it("has its title, its description, its heading and no script of its own", () => {
    expect(html()).toContain(`<title>${fr.privacy.title}</title>`);
    expect(html()).toContain(`<meta name="description" content="${fr.privacy.description}">`);
    expect(textOf(html())).toContain(fr.privacy.heading);
    // No script but data, its structured data (task 4.12), and the one of every page, which counts the visits.
    expect(html().replace(`src="${audienceScript}"`, 'type="application/json"')).not.toMatch(/<script\b(?![^>]*type="application\/(ld\+)?json")/);
    expect(html()).not.toContain("<form");
  });

  it("names the person in charge that the maintainer gave, and the address to write to, never a personal one", () => {
    expect(html()).toContain("<strong data-privacy-name>Vincent Augerot</strong>");
    const addresses = [...html().matchAll(/href="mailto:([^"]+)"/g)].map((match) => match[1]);
    expect(addresses.length).toBeGreaterThanOrEqual(3);
    expect(new Set(addresses)).toEqual(new Set(["vie-privee@ottawavsgatineau.com"]));
  });

  it("says, section by section, what the site collects and why, the consent, where and how long it keeps it, the rights and the incidents", () => {
    const sections = [...html().matchAll(/data-privacy-section="([^"]+)"/g)].map((match) => match[1]);
    expect(sections).toEqual(["responsible", "collected", "purpose", "consent", "storage", "retention", "rights", "incidents"]);
    const text = textOf(html());
    for (const paragraph of [
      fr.privacy.collected.history,
      fr.privacy.collected.waitlist,
      fr.privacy.collected.cookies,
      fr.privacy.collected.audience,
      fr.privacy.purpose.p1,
      fr.privacy.purpose.p3,
      fr.privacy.consent.p1,
      fr.privacy.storage.p2,
      fr.privacy.storage.p3,
      fr.privacy.retention.p1,
      fr.privacy.retention.p2,
      fr.privacy.rights.p2,
      fr.privacy.incidents.p1,
    ]) {
      expect(text).toContain(paragraph);
    }
    expect(text).toContain("Commission d’accès à l’information du Québec");
  });

  it("leads back to the form of the waitlist", () => {
    expect(html()).toContain(`<a class="btn" href="/fr/#rapport">${fr.privacy.join}</a>`);
  });
});

describe("the English privacy policy", () => {
  it("has the layout alone until the launch", () => {
    const html = pageAt(pathOf("privacy", "en"));
    expect(textOf(html)).toContain(en.privacy.lead);
    expect(html).not.toContain("data-privacy-section");
  });
});

describe("the French page Méthode et sources and the privacy policy", () => {
  it("links to the policy from what the site does not cover", () => {
    expect(pageAt(pathOf("method", "fr"))).toContain(`<a href="${pathOf("privacy", "fr")}" data-privacy-link>${fr.method.notCovered.privacy}</a>`);
  });
});
