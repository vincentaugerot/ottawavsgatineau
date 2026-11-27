// The sources of the site, as written in web/: no em dash anywhere (spec, section 7), the pages built included
// (built-pages.test.ts).
import { readFileSync, readdirSync, statSync } from "node:fs";
import { join, relative } from "node:path";
import { fileURLToPath } from "node:url";
import { describe, expect, it } from "vitest";

// The em dash (U+2014), written by its code so that this file has none.
const emDash = String.fromCharCode(0x2014);

const web = fileURLToPath(new URL("../", import.meta.url));
const skipped = new Set(["node_modules", "dist", ".astro"]);

function filesOf(folder: string): string[] {
  return readdirSync(folder).flatMap((name) => {
    if (skipped.has(name)) {
      return [];
    }
    const path = join(folder, name);
    return statSync(path).isDirectory() ? filesOf(path) : [path];
  });
}

describe("the sources of web/", () => {
  it("have no em dash", () => {
    const files = filesOf(web).filter((file) => /\.(astro|ts|json|css|md|yaml|mjs)$/.test(file));
    expect(files.length).toBeGreaterThan(0);
    for (const file of files) {
      expect(readFileSync(file, "utf8").includes(emDash), relative(web, file)).toBe(false);
    }
  });
});
