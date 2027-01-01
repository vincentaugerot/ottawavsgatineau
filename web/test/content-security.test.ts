// The pages that pnpm build wrote in dist/, as the content security policy of the server reads them (web/deploy/Caddyfile, task 5.14):
// it runs the scripts that are files of the site and the one that counts the visits (src/seo/audience.ts), and no other. An inline script, an inline handler or a script of another origin
// would fail in the browser alone, silently, once the site is deployed: these tests fail on it at the build. Run after pnpm build.
import { readFileSync } from "node:fs";
import { relative } from "node:path";
import { describe, expect, it } from "vitest";
import { audienceScript } from "../src/seo/audience.ts";
import { dist, filesOf } from "./dist.ts";

/** The types of a script element that a browser never runs: the data of a page. */
const dataTypes = new Set(["application/json", "application/ld+json"]);

const pages = filesOf(dist).filter((file) => file.endsWith(".html"));

describe("the pages and the content security policy of the server", () => {
  it("has pages to read", () => {
    expect(pages.length).toBeGreaterThan(0);
  });

  it.each(pages.map((file) => [relative(dist, file), file]))("runs no inline script: %s", (_, file) => {
    const html = readFileSync(file, "utf8");
    const inline = [...html.matchAll(/<script\b([^>]*)>([\s\S]*?)<\/script>/g)].filter((match) => {
      const attributes = match[1] ?? "";
      const type = attributes.match(/\btype="([^"]*)"/)?.[1];
      return !/\bsrc="/.test(attributes) && (type === undefined || !dataTypes.has(type));
    });
    expect(inline.map((match) => match[0].slice(0, 120))).toEqual([]);
  });

  it.each(pages.map((file) => [relative(dist, file), file]))("loads its scripts from the site alone, but the one that counts the visits, without inline handlers: %s", (_, file) => {
    const html = readFileSync(file, "utf8");
    const sources = [...html.matchAll(/<script\b[^>]*\bsrc="([^"]+)"/g)].map((match) => match[1] ?? "");
    expect(sources.filter((source) => !source.startsWith("/_astro/") && source !== audienceScript)).toEqual([]);
    expect([...html.matchAll(/<[^>]+\son[a-z]+="/g)].map((match) => match[0])).toEqual([]);
  });
});
