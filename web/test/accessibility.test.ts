// The accessibility of every page that pnpm build wrote in dist/ (task 4.12, WCAG 2.1 AA), what can be read in its HTML: run after
// the build (web/README.md). axe checks the pages in Chromium (e2e/accessibility.spec.ts and the spec of each page), and the hand
// checklist of web/README.md what neither sees.
import { existsSync } from "node:fs";
import { relative } from "node:path";
import { beforeAll, describe, expect, it } from "vitest";
import { notFoundPath } from "../perf/kinds.ts";
import { attributesOf, dist, filesOf, pageAt } from "./dist.ts";

let paths: string[] = [];

beforeAll(() => {
  if (!existsSync(dist)) {
    throw new Error("dist/ does not exist: run pnpm build first, then pnpm test (web/README.md).");
  }
  paths = filesOf(dist)
    .filter((file) => file.endsWith(".html"))
    .map((file) => `/${relative(dist, file).split("\\").join("/")}`.replace(/index\.html$/, ""))
    .filter((path) => path !== "/")
    .sort();
});

/** The HTML of a page without its scripts, whose data are no element. */
const bodyOf = (path: string): string => pageAt(path).replace(/<script[\s\S]*?<\/script>/g, "");

describe("every page", () => {
  it("has a language, and its landmarks: the bar, its navigation, the main content and the footer, the skip link first", () => {
    for (const path of paths) {
      const html = bodyOf(path);
      expect(html, path).toMatch(/<html lang="(fr|en)-CA"/);
      expect(html, path).toMatch(/<body>\s*<a class="skip" href="#contenu">/);
      for (const landmark of ['<header class="bar">', "<nav ", '<main id="contenu" tabindex="-1">', '<footer class="foot">']) {
        expect(html.includes(landmark), `${path}: ${landmark}`).toBe(true);
      }
    }
  });

  it("names each table, its caption or its label, and gives each header cell its scope, for a screen reader", () => {
    let tables = 0;
    for (const path of paths) {
      for (const table of bodyOf(path).match(/<table\b[\s\S]*?<\/table>/g) ?? []) {
        tables += 1;
        const head = /<table\b[^>]*>/.exec(table)?.[0] ?? "";
        expect(/<caption\b/.test(table) || /\baria-label(ledby)?="/.test(head), `${path}: ${head}`).toBe(true);
        for (const cell of table.match(/<th\b[^>]*>/g) ?? []) {
          expect(cell, path).toMatch(/\bscope="(col|row|colgroup|rowgroup)"/);
        }
      }
    }
    expect(tables).toBeGreaterThan(0);
  });

  it("labels each field of a form", () => {
    for (const path of paths) {
      const html = bodyOf(path);
      for (const field of attributesOf(html, "(?:input|select|textarea)").filter((attributes) => attributes.type !== "hidden")) {
        const labelled = (field.id !== undefined && html.includes(`for="${field.id}"`)) || field["aria-label"] !== undefined || field["aria-labelledby"] !== undefined;
        expect(labelled, `${path}: ${JSON.stringify(field)}`).toBe(true);
      }
    }
  });

  it("gives each image a text, or none when it says nothing", () => {
    for (const path of paths) {
      for (const image of attributesOf(bodyOf(path), "img")) {
        expect(image.alt, `${path}: ${image.src}`).toBeDefined();
      }
    }
  });

  it("never gives two elements the same identifier, which its labels and its links would confuse", () => {
    for (const path of paths) {
      const ids = [...bodyOf(path).matchAll(/\sid="([^"]+)"/g)].map((match) => match[1]);
      const repeated = ids.filter((id, index) => ids.indexOf(id) !== index);
      expect(repeated, path).toEqual([]);
    }
  });

  it("points each reference of its labels and descriptions to an element it has, but in a block hidden until an island fills it", () => {
    for (const path of paths) {
      const html = bodyOf(path);
      for (const tag of html.match(/<[a-z][^>]*\s(?:aria-labelledby|aria-describedby|aria-controls|for)="[^"]+"[^>]*>/g) ?? []) {
        // The summary of the errors of the simulator: its heading comes with the errors (src/simulator/render.ts).
        if (/\shidden(?=[\s>])/.test(tag)) {
          continue;
        }
        for (const match of tag.matchAll(/\s(?:aria-labelledby|aria-describedby|aria-controls|for)="([^"]+)"/g)) {
          for (const id of (match[1] ?? "").split(/\s+/)) {
            expect(html.includes(` id="${id}"`), `${path}: ${tag}`).toBe(true);
          }
        }
      }
    }
  });

  it("starts with its one heading of level 1, and never skips a level going down", () => {
    for (const path of paths) {
      const levels = [...bodyOf(path).matchAll(/<h([1-6])\b/g)].map((match) => Number(match[1]));
      // The notice and the bar have no heading: the first one is the title of the page.
      expect(levels[0], path).toBe(1);
      levels.forEach((level, index) => {
        if (index > 0) {
          expect(level - (levels[index - 1] ?? 1), `${path}: h${levels[index - 1]} then h${level}`).toBeLessThanOrEqual(1);
        }
      });
    }
  });

  it("marks the text of another language with its language: the page 404 in English", () => {
    expect(bodyOf(notFoundPath)).toMatch(/<section class="nf-other" lang="en-CA"/);
  });
});
