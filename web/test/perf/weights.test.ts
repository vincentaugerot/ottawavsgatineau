import { mkdtempSync, mkdirSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { gzipSync } from "node:zlib";
import { describe, expect, it } from "vitest";
import { kindOf, notFoundPath } from "../../perf/kinds.ts";
import { pageWeights, unicodeRanges } from "../../perf/weights.ts";

describe("the kind of a page", () => {
  it.each([
    ["/", "root"],
    [notFoundPath, "notFound"],
    ["/fr/", "home"],
    ["/fr/foyers-types/", "archetypes"],
    ["/fr/foyers-types/navetteur/", "archetype"],
    ["/fr/quartiers/", "neighbourhoods"],
    ["/fr/quartiers/ottawa/", "city"],
    ["/fr/quartiers/ottawa/glebe/", "neighbourhood"],
    ["/fr/quartiers/face-a-face/ottawa-centre-ville-gatineau-centre-ville/", "pair"],
    ["/fr/au-dela-de-l-argent/", "beyondMoney"],
    ["/fr/methode/", "method"],
    ["/fr/methode/sources/", "sources"],
    ["/fr/confidentialite/", "privacy"],
    ["/en/", "unpublished"],
    ["/en/method/sources/", "unpublished"],
    ["/en/neighbourhoods/face-to-face/ottawa-centre-ville-gatineau-centre-ville/", "unpublished"],
  ])("%s is of the kind %s", (path, kind) => {
    expect(kindOf(path)).toBe(kind);
  });

  it("refuses a page of no kind, which must be given one", () => {
    expect(() => kindOf("/fr/foyers-types/navetteur/detail/")).toThrow(/of no kind/);
    expect(() => kindOf("/de/")).toThrow(/in no language/);
  });
});

describe("the ranges of a unicode-range", () => {
  it("read a code point, a range and a wildcard", () => {
    expect(unicodeRanges("U+0131, U+100-2BA,U+??")).toEqual([
      [0x131, 0x131],
      [0x100, 0x2ba],
      [0x00, 0xff],
    ]);
  });
});

describe("the weight of a page", () => {
  it("counts its HTML, its scripts and their imports, its style sheets and the fonts of the ranges its text holds", () => {
    const dist = mkdtempSync(join(tmpdir(), "weights-"));
    mkdirSync(join(dist, "_astro"));
    mkdirSync(join(dist, "fr"));
    const sheet = [
      "@font-face{font-family:Body;font-weight:400;src:url(/_astro/ext.woff2)format(\"woff2\");unicode-range:U+100-2BA}",
      "@font-face{font-family:Body;font-weight:400;src:url(/_astro/latin.woff2)format(\"woff2\");unicode-range:U+??,U+152-153}",
      "@font-face{font-family:Mono;font-weight:400;src:url(/_astro/mono.woff2)format(\"woff2\")}",
      "body{color:red}",
    ].join("");
    writeFileSync(join(dist, "_astro", "site.css"), sheet);
    writeFileSync(join(dist, "_astro", "island.js"), 'import{a}from"./shared.js";a();');
    writeFileSync(join(dist, "_astro", "shared.js"), "export function a(){}");
    writeFileSync(join(dist, "_astro", "ext.woff2"), Buffer.alloc(300));
    writeFileSync(join(dist, "_astro", "latin.woff2"), Buffer.alloc(200));
    writeFileSync(join(dist, "_astro", "mono.woff2"), Buffer.alloc(100));
    const html = '<!doctype html><html><head><link rel="stylesheet" href="/_astro/site.css"><script type="module" src="/_astro/island.js"></script></head><body><p>Mise en œuvre</p></body></html>';
    writeFileSync(join(dist, "fr", "index.html"), html);

    const [page] = pageWeights(dist);
    expect(page?.path).toBe("/fr/");
    expect(page?.kind).toBe("home");
    expect(page?.html).toBe(gzipSync(html, { level: 9 }).length);
    expect(page?.js).toBe(gzipSync('import{a}from"./shared.js";a();', { level: 9 }).length + gzipSync("export function a(){}", { level: 9 }).length);
    expect(page?.css).toBe(gzipSync(sheet, { level: 9 }).length);
    // « œ » is in both ranges of Body: the face declared last serves it, so latin-ext is never downloaded; Mono has no range.
    expect(page?.fonts).toBe(200 + 100);
    expect(page?.elements).toBe(6);
  });
});
