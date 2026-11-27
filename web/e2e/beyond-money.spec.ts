// The page « Au-delà de l'argent » and the links of the assumptions from end to end (task 4.9): the site served as built, the API
// of the same commit, a browser. Every point of GET /sources/beyond-money in its section, in its order, with the rule of each side,
// its date, what it changes for a newcomer and each citation with its source and its level as the API serves them; every point and
// every assumption of the table of src/beyond-money/links.ts served by the API; and the links from a result to their point.
import { readFileSync } from "node:fs";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { assumptionPoints } from "../src/beyond-money/links.ts";
import { formatDate } from "../src/format/canadian.ts";
import { archetypePathOf, beyondMoneyPointHref, pathOf } from "../src/i18n/pages.ts";

type Point = Schemas["BeyondMoneyPointDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];
type Comparison = Schemas["ComparisonDto"];

interface Texts {
  readonly simulator: {
    readonly levels: Record<string, string>;
    readonly cities: Record<string, string>;
    readonly beyondMoney: string;
  };
  readonly beyondMoney: { readonly bothSides: string; readonly lead: string };
}

const api = process.env.API_URL ?? "";
const fr = JSON.parse(readFileSync(new URL("../src/i18n/fr.json", import.meta.url), "utf8")) as Texts;
const en = JSON.parse(readFileSync(new URL("../src/i18n/en.json", import.meta.url), "utf8")) as Texts;

async function fromApi<T>(path: string): Promise<T> {
  const response = await fetch(new URL(path, api));
  expect(response.status, path).toBe(200);
  return (await response.json()) as T;
}

/** The year of the site, read from its wordmark, and the points beyond money of that year, asked of the API by the test. */
async function pointsOf(page: Page): Promise<{ year: number; points: Point[] }> {
  await page.goto(pathOf("beyondMoney", "fr"));
  const year = Number(await page.locator("[data-year]").textContent());
  return { year, points: await fromApi<Point[]>(`/sources/beyond-money?year=${year}`) };
}

/** The assumptions that the comparisons of the archetypes of the year give, by identifier. */
async function assumptionsOf(year: number): Promise<Map<string, { archetype: Archetype; comparison: Comparison }>> {
  const found = new Map<string, { archetype: Archetype; comparison: Comparison }>();
  for (const archetype of await fromApi<Archetype[]>(`/comparisons/archetypes?year=${year}`)) {
    const comparison = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
    for (const assumption of comparison.assumptions) {
      if (!found.has(assumption.id)) {
        found.set(assumption.id, { archetype, comparison });
      }
    }
  }
  return found;
}

test("shows every point of the API in its order, each with its rules, its date, its newcomer and its citations as served", async ({ page }) => {
  test.setTimeout(120_000);
  const { points } = await pointsOf(page);
  // The thirteen points of 2026 (task 3.15), served by GET /sources/beyond-money (task 4.4).
  expect(points).toHaveLength(13);

  await expect(page.locator("h1")).toHaveText("Au-delà de l’argent");
  const sections = page.locator("[data-point]");
  await expect(sections).toHaveCount(points.length);
  await expect(page.locator(".bm-index a")).toHaveText(points.map((point) => point.title));

  for (const [index, point] of points.entries()) {
    await test.step(point.id, async () => {
      const section = sections.nth(index);
      await expect(section).toHaveAttribute("id", point.id);
      await expect(page.locator(".bm-index a").nth(index)).toHaveAttribute("href", `#${point.id}`);
      await expect(section.locator("h2")).toHaveText(point.title);
      await expect(section.locator(".bm-date time")).toHaveAttribute("datetime", point.recordedOn);
      await expect(section.locator(".bm-date time")).toHaveText(formatDate(point.recordedOn));
      await expect(section.locator("[data-newcomer]")).toHaveText(point.newcomer);

      const rules = point.bothSides ? [["bothSides", point.bothSides] as const] : (["ottawa", "gatineau"] as const).flatMap((side) => (point[side] ? [[side, point[side]] as const] : []));
      expect(rules.length).toBeGreaterThan(0);
      const sides = section.locator("[data-side]");
      await expect(sides).toHaveCount(rules.length);
      for (const [position, [side, rule]] of rules.entries()) {
        const block = sides.nth(position);
        await expect(block).toHaveAttribute("data-side", side);
        await expect(block.locator("h3")).toHaveText(side === "bothSides" ? fr.beyondMoney.bothSides : (fr.simulator.cities[side] ?? side));
        await expect(block.locator("[data-rule]")).toHaveText(rule.rule);
        // The citations, folded: read from the document, whether their block is open or not.
        const citations = await block.locator("[data-citation]").evaluateAll((items) =>
          items.map((item) => ({
            quote: item.querySelector("q")?.textContent ?? "",
            location: item.querySelector(".cite-loc")?.textContent ?? "",
            authority: item.querySelector("[data-authority]")?.textContent ?? "",
            publisher: item.querySelector(".src-pub")?.textContent ?? "",
            title: item.querySelector(".bm-source a")?.textContent ?? "",
            url: item.querySelector(".bm-source a")?.getAttribute("href") ?? "",
            level: item.querySelector(".level")?.textContent ?? "",
            levelCode: [...(item.querySelector(".level")?.classList ?? [])].find((name) => name.startsWith("level--"))?.slice("level--".length) ?? "",
            grid: item.querySelector(".cite-grid")?.textContent ?? "",
          })),
        );
        expect(citations).toEqual(
          rule.citations.map((citation) => ({
            quote: citation.quote,
            location: citation.location,
            authority: citation.source.authority,
            publisher: citation.source.publisher,
            title: citation.source.title,
            url: citation.source.url,
            level: fr.simulator.levels[citation.confidence],
            levelCode: citation.confidence,
            grid: expect.stringContaining(formatDate(citation.recordedOn)) as unknown as string,
          })),
        );
      }
    });
  }
});

test("serves every point and every assumption of the table of the links", async ({ page }) => {
  test.setTimeout(120_000);
  const { year, points } = await pointsOf(page);
  const assumptions = await assumptionsOf(year);
  for (const [assumption, point] of Object.entries(assumptionPoints)) {
    expect(points.map((candidate) => candidate.id), `the point of ${assumption}`).toContain(point);
    expect([...assumptions.keys()], "the assumptions of the comparisons of the archetypes").toContain(assumption);
  }
});

test("leads from an assumption of a result to its point", async ({ page }) => {
  test.setTimeout(120_000);
  const { year, points } = await pointsOf(page);
  const assumptions = await assumptionsOf(year);
  for (const [assumption, pointId] of Object.entries(assumptionPoints)) {
    await test.step(assumption, async () => {
      const found = assumptions.get(assumption);
      const point = points.find((candidate) => candidate.id === pointId);
      expect(found).toBeDefined();
      expect(point).toBeDefined();
      await page.goto(archetypePathOf(found?.archetype.code ?? "", "fr"));
      const link = page.locator(`[data-assumption="${assumption}"] a[data-beyond-money="${pointId}"]`).first();
      await expect(link).toHaveAttribute("href", beyondMoneyPointHref(pointId, "fr"));
      await expect(link).toHaveText(fr.simulator.beyondMoney.replace("{title}", point?.title ?? ""));
      await link.evaluate((element) => element.closest("details")?.setAttribute("open", ""));
      await link.click();
      await expect(page).toHaveURL(new RegExp(`${pathOf("beyondMoney", "fr")}#${pointId}$`));
      await expect(page.locator(`#${pointId}`)).toBeInViewport();
    });
  }
});

test("links the assumptions of a result that the simulator asks of the API in the browser", async ({ page }) => {
  const { year } = await pointsOf(page);
  const assumptions = await assumptionsOf(year);
  const found = assumptions.get("car.insurance-estimate");
  expect(found).toBeDefined();
  await page.goto(`${pathOf("home", "fr")}?${found?.archetype.query ?? ""}`);
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  const links = page.locator('[data-assumptions] [data-assumption="car.insurance-estimate"] a[data-beyond-money="car-insurance-regime"]');
  await expect(links).toHaveCount(1);
  await expect(links).toHaveAttribute("href", beyondMoneyPointHref("car-insurance-regime", "fr"));
});

test("has the English page, its layout alone until the launch", async ({ page }) => {
  await page.goto(pathOf("beyondMoney", "en"));
  await expect(page.locator(".lead")).toHaveText(en.beyondMoney.lead);
  await expect(page.locator("[data-point]")).toHaveCount(0);
});

test("is accessible (axe), every block of citations open", async ({ page }) => {
  await page.goto(pathOf("beyondMoney", "fr"));
  await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
  const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
  expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
});

test("holds in its width", async ({ page }) => {
  await page.goto(pathOf("beyondMoney", "fr"));
  await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
  const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
  expect(overflow).toBeLessThanOrEqual(0);
});
