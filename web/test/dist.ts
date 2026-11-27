// Reading the site that pnpm build wrote in dist/, for the tests of the built pages (built-pages.test.ts, seo.test.ts,
// accessibility.test.ts, budgets.test.ts): run them after the build (web/README.md).
import { readFileSync, readdirSync, statSync } from "node:fs";
import { join } from "node:path";
import { fileURLToPath } from "node:url";

export const dist = fileURLToPath(new URL("../dist/", import.meta.url));

export function filesOf(folder: string): string[] {
  return readdirSync(folder).flatMap((name) => {
    const path = join(folder, name);
    return statSync(path).isDirectory() ? filesOf(path) : [path];
  });
}

/** The file that serves a path of the site: a folder serves its index.html. */
export function fileOf(path: string): string {
  const clean = decodeURIComponent(path.split(/[?#]/)[0] ?? "");
  return join(dist, clean.endsWith("/") ? `${clean}index.html` : clean);
}

export function pageAt(path: string): string {
  return readFileSync(fileOf(path), "utf8");
}

/** The text of a page, without its tags, its entities of spaces read as spaces. */
export function textOf(html: string): string {
  return html
    .replace(/<script[\s\S]*?<\/script>/g, " ")
    .replace(/<[^>]+>/g, " ")
    .replace(/&nbsp;|&#160;| /g, " ")
    .replace(/\s+/g, " ");
}

export function attributesOf(html: string, tag: string): Record<string, string>[] {
  return [...html.matchAll(new RegExp(`<${tag}\\b([^>]*)>`, "g"))].map((match) =>
    Object.fromEntries([...(match[1] ?? "").matchAll(/([\w:-]+)(?:="([^"]*)")?/g)].map((attribute) => [attribute[1] ?? "", attribute[2] ?? ""])),
  );
}

/** The entities that a text of the site may hold, read. */
export function unescapeHtml(text: string): string {
  return text
    .replace(/&#x([0-9a-f]+);/gi, (_, hex: string) => String.fromCodePoint(Number.parseInt(hex, 16)))
    .replace(/&#(\d+);/g, (_, decimal: string) => String.fromCodePoint(Number.parseInt(decimal, 10)))
    .replace(/&quot;/g, '"')
    .replace(/&lt;/g, "<")
    .replace(/&gt;/g, ">")
    .replace(/&nbsp;/g, " ")
    .replace(/&amp;/g, "&");
}
