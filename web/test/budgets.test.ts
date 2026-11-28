// The weight budget of every page that pnpm build wrote in dist/ (task 4.12, perf/budgets.ts): run after it (web/README.md).
// The Lighthouse measure of each kind is pnpm lighthouse (scripts/lighthouse.ts).
import { existsSync } from "node:fs";
import { fileURLToPath } from "node:url";
import { describe, expect, it } from "vitest";
import { budgets } from "../perf/budgets.ts";
import { pageKinds } from "../perf/kinds.ts";
import { pageWeights, type PageWeight } from "../perf/weights.ts";

const dist = fileURLToPath(new URL("../dist/", import.meta.url));
const weights: PageWeight[] = existsSync(dist) ? pageWeights(dist) : [];
const kiB = (bytes: number): number => Math.round((bytes / 1024) * 10) / 10;

describe("the budgets of the built site", () => {
  it("weigh pages built: run pnpm build first", () => {
    expect(existsSync(dist), "dist/ does not exist: run pnpm build first, then pnpm test (web/README.md).").toBe(true);
    expect(weights.length).toBeGreaterThan(0);
  });

  it("give every page a kind, and every kind a page", () => {
    expect(new Set(weights.map((weight) => weight.kind))).toEqual(new Set(pageKinds));
  });

  it.each(weights.map((weight) => [weight.path, weight] as const))("%s holds the budget of its kind", (_path, weight) => {
    const budget = budgets[weight.kind].weight;
    expect(kiB(weight.html), `${weight.kind}: the HTML, compressed, in KiB`).toBeLessThanOrEqual(budget.htmlKiB);
    expect(kiB(weight.js), `${weight.kind}: the JavaScript, compressed, in KiB`).toBeLessThanOrEqual(budget.jsKiB);
    expect(kiB(weight.css), `${weight.kind}: the style sheets, compressed, in KiB`).toBeLessThanOrEqual(budget.cssKiB);
    expect(kiB(weight.fonts), `${weight.kind}: the fonts, in KiB`).toBeLessThanOrEqual(budget.fontsKiB);
    expect(weight.elements, `${weight.kind}: the elements of the HTML`).toBeLessThanOrEqual(budget.elements);
  });

  // The islands of the home page, and the script that opens the detail that the address names on a page of a household archetype or
  // of a pair, nothing else (task 5.14, perf/budgets.ts).
  it("load no JavaScript but the islands of the home page and the script of the details", () => {
    expect([...new Set(weights.filter((weight) => weight.js > 0).map((weight) => weight.kind))].sort()).toEqual(["archetype", "home", "pair", "unpublished"]);
  });
});
