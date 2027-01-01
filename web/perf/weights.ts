// The weight of the pages of a built site (task 4.12), read from its files as a visitor receives them: each text file compressed
// with gzip, as the server of phase 5 sends it (D9), a font as it is. A page weighs its HTML, the scripts it loads with every module
// they import, its style sheets, and the fonts its text needs: those of each @font-face of its style sheets whose unicode-range
// holds a character of the page, as a browser downloads them. Read by the tests of the budgets (test/budgets.test.ts) and by the
// Lighthouse measure (scripts/lighthouse.ts), which takes the heaviest page of each kind.
import { readFileSync, readdirSync, statSync } from "node:fs";
import { join, relative, sep } from "node:path";
import { gzipSync } from "node:zlib";
import { kindOf, type PageKind } from "./kinds.ts";
import { audienceScript } from "../src/seo/audience.ts";

/** What one page of the site weighs, in bytes. */
export interface PageWeight {
  readonly path: string;
  readonly kind: PageKind;
  /** The HTML, compressed. */
  readonly html: number;
  /** The scripts it loads and every module they import, compressed. */
  readonly js: number;
  /** Its style sheets, compressed. */
  readonly css: number;
  /** The font files its text needs, as they are (WOFF2 is compressed already). */
  readonly fonts: number;
  /** The sum of the four. */
  readonly total: number;
  /** The elements of its HTML. */
  readonly elements: number;
}

/** Every page of the built site in `dist`, with its kind and its weight, in the order of their paths. */
export function pageWeights(dist: string): PageWeight[] {
  const sizes = new Map<string, number>();
  const sizeOf = (path: string): number => {
    const known = sizes.get(path);
    if (known !== undefined) {
      return known;
    }
    const content = readFileSync(fileIn(dist, path));
    const size = /\.(woff2?|png|jpe?g|webp|avif)$/.test(path) ? content.length : gzipSync(content, { level: 9 }).length;
    sizes.set(path, size);
    return size;
  };

  return htmlFiles(dist)
    .map((file) => {
      const path = pathOfFile(dist, file);
      const html = readFileSync(file, "utf8");
      const scripts = scriptsOf(dist, html);
      const sheets = attributeValues(html, /<link\b[^>]*\brel="stylesheet"[^>]*>/g, "href");
      const fonts = fontsOf(dist, sheets, textOf(html));
      const weight = {
        html: gzipSync(html, { level: 9 }).length,
        js: scripts.reduce((sum, script) => sum + sizeOf(script), 0),
        css: sheets.reduce((sum, sheet) => sum + sizeOf(sheet), 0),
        fonts: fonts.reduce((sum, font) => sum + sizeOf(font), 0),
      };
      return {
        path,
        kind: kindOf(path),
        ...weight,
        total: weight.html + weight.js + weight.css + weight.fonts,
        elements: (html.match(/<[a-zA-Z][\w-]*[\s/>]/g) ?? []).length,
      };
    })
    .sort((a, b) => a.path.localeCompare(b.path));
}

function htmlFiles(folder: string): string[] {
  return readdirSync(folder).flatMap((name) => {
    const path = join(folder, name);
    return statSync(path).isDirectory() ? htmlFiles(path) : path.endsWith(".html") ? [path] : [];
  });
}

/** The path of the site that serves a file: a folder serves its index.html, and the page 404.html answers every unknown path. */
function pathOfFile(dist: string, file: string): string {
  const path = `/${relative(dist, file).split(sep).join("/")}`;
  return path.endsWith("/index.html") ? path.slice(0, -"index.html".length) : path;
}

function fileIn(dist: string, path: string): string {
  return join(dist, path.split(/[?#]/)[0] ?? "");
}

function attributeValues(html: string, tag: RegExp, attribute: string): string[] {
  return [...html.matchAll(tag)].map((match) => new RegExp(`\\b${attribute}="([^"]+)"`).exec(match[0])?.[1]).filter((value): value is string => value !== undefined);
}

/**
 * The scripts of the site that a page loads, each module with every module it imports, statically or not, each once. The script of
 * the measure of the audience, of another origin, is no file of dist/: about 5 KiB compressed, which Lighthouse counts.
 */
function scriptsOf(dist: string, html: string): string[] {
  const seen = new Set<string>();
  const visit = (path: string): void => {
    if (seen.has(path)) {
      return;
    }
    seen.add(path);
    const code = readFileSync(fileIn(dist, path), "utf8");
    for (const match of code.matchAll(/(?:\bfrom|\bimport)\s*\(?\s*["'](\.{1,2}\/[^"']+\.js)["']/g)) {
      visit(new URL(match[1] ?? "", `http://site${path}`).pathname);
    }
  };
  attributeValues(html, /<script\b[^>]*\bsrc="[^"]+"[^>]*>/g, "src").filter((path) => path !== audienceScript).forEach(visit);
  return [...seen];
}

/** The text of a page, its tags and its scripts left out, its entities read. */
function textOf(html: string): string {
  return html
    .replace(/<script[\s\S]*?<\/script>/g, " ")
    .replace(/<[^>]+>/g, " ")
    .replace(/&#x([0-9a-f]+);/gi, (_, hex: string) => String.fromCodePoint(Number.parseInt(hex, 16)))
    .replace(/&#(\d+);/g, (_, decimal: string) => String.fromCodePoint(Number.parseInt(decimal, 10)))
    .replace(/&nbsp;/g, " ")
    .replace(/&amp;/g, "&")
    .replace(/&lt;/g, "<")
    .replace(/&gt;/g, ">")
    .replace(/&quot;/g, '"');
}

/**
 * The WOFF2 files that the text needs, each once: for each character, the face of each family, weight and style whose range holds
 * it, the last one declared when two ranges overlap, as a browser chooses it (« œ » is in the ranges of latin and of latin-ext,
 * and the latin face, declared last, serves it).
 */
function fontsOf(dist: string, sheets: readonly string[], text: string): string[] {
  const faces = sheets.flatMap((sheet) =>
    (readFileSync(fileIn(dist, sheet), "utf8").match(/@font-face\s*\{[^}]*\}/g) ?? []).flatMap((face) => {
      const woff2 = /url\(\s*["']?([^"')]+\.woff2)["']?\s*\)/.exec(face)?.[1];
      const range = /unicode-range:\s*([^;}]+)/.exec(face)?.[1];
      const descriptor = (name: string): string => new RegExp(`${name}:\\s*([^;}]+)`).exec(face)?.[1]?.trim() ?? "";
      return woff2 === undefined
        ? []
        : [{ woff2, key: `${descriptor("font-family")}|${descriptor("font-weight")}|${descriptor("font-style")}`, ranges: range === undefined ? [[0, 0x10ffff] as const] : unicodeRanges(range) }];
    }),
  );
  const fonts = new Set<string>();
  for (const code of new Set([...text].map((character) => character.codePointAt(0) ?? 0))) {
    for (const key of new Set(faces.map((face) => face.key))) {
      const face = faces.filter((candidate) => candidate.key === key && candidate.ranges.some(([from, to]) => code >= from && code <= to)).at(-1);
      if (face !== undefined) {
        fonts.add(face.woff2);
      }
    }
  }
  return [...fonts];
}

/** The ranges of a unicode-range: U+41, U+100-2BA, or U+?? (a wildcard of hexadecimal digits). */
export function unicodeRanges(value: string): (readonly [number, number])[] {
  return value.split(",").map((part) => {
    const token = part.trim().replace(/^U\+/i, "");
    if (token.includes("?")) {
      return [Number.parseInt(token.replace(/\?/g, "0"), 16), Number.parseInt(token.replace(/\?/g, "F"), 16)] as const;
    }
    const [from, to] = token.split("-");
    const start = Number.parseInt(from ?? "", 16);
    return [start, to === undefined ? start : Number.parseInt(to, 16)] as const;
  });
}
