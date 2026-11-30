// The pages of the household archetypes from end to end (task 4.7): the site served as built, the API of the same commit, a
// browser. One page per archetype of GET /comparisons/archetypes, no more, no less, each showing the figures of GET /comparisons
// of its query, asked of the API by the test itself.
import { join } from "node:path";
import { readFileSync, readdirSync, statSync } from "node:fs";
import { fileURLToPath } from "node:url";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { referenceCaseUrl } from "../src/archetypes/render.ts";
import { formatMoney, formatSignedMoney } from "../src/format/canadian.ts";
import { archetypePathOf, pathOf } from "../src/i18n/pages.ts";

type Comparison = Schemas["ComparisonDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];

const api = process.env.API_URL ?? "";
const fr = JSON.parse(readFileSync(new URL("../src/i18n/fr.json", import.meta.url), "utf8")) as { simulator: { levels: Record<string, string> } };
// The site that scripts/e2e.ts built and serves.
const built = fileURLToPath(new URL("../dist-e2e/", import.meta.url));

async function fromApi<T>(path: string): Promise<T> {
  const response = await fetch(new URL(path, api));
  expect(response.status, path).toBe(200);
  return (await response.json()) as T;
}

/** The archetypes of the year of the site: the year of its wordmark, read from the API at build time. */
async function archetypesOf(page: Page): Promise<{ year: number; archetypes: Archetype[] }> {
  await page.goto(pathOf("archetypes", "fr"));
  const year = Number(await page.locator("[data-year]").textContent());
  return { year, archetypes: await fromApi<Archetype[]>(`/comparisons/archetypes?year=${year}`) };
}

test("has one page per archetype of the API, no more, no less, and lists them in its order", async ({ page }) => {
  const { archetypes } = await archetypesOf(page);
  expect(archetypes.length).toBeGreaterThan(0);
  for (const [folder, locale] of [["fr/foyers-types", "fr"], ["en/household-types", "en"]] as const) {
    const pages = readdirSync(join(built, folder)).filter((name) => statSync(join(built, folder, name)).isDirectory());
    expect(pages.sort(), locale).toEqual(archetypes.map((archetype) => archetype.code).sort());
  }

  const rows = page.locator("[data-archetype-row]");
  await expect(rows).toHaveCount(archetypes.length);
  for (const [index, archetype] of archetypes.entries()) {
    const comparison = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
    const row = rows.nth(index);
    await expect(row).toHaveAttribute("data-archetype-row", archetype.code);
    await expect(row.locator("a")).toHaveText(archetype.name);
    await expect(row.locator("a")).toHaveAttribute("href", archetypePathOf(archetype.code, "fr"));
    await expect(row.locator(".arch-desc")).toHaveText(archetype.description);
    await expect(row.locator('[data-list-remaining="ottawa"]')).toHaveText(formatMoney(comparison.remaining.ottawa, { cents: false }));
    await expect(row.locator('[data-list-remaining="gatineau"]')).toHaveText(formatMoney(comparison.remaining.gatineau, { cents: false }));
    await expect(row.locator('[data-list-remaining="gap"]')).toHaveText(formatSignedMoney(comparison.remaining.gap, { cents: false }));
  }
});

test("shows on the page of each archetype the figures of GET /comparisons of its query", async ({ page }) => {
  test.setTimeout(120_000);
  const { year, archetypes } = await archetypesOf(page);
  for (const archetype of archetypes) {
    await test.step(archetype.code, async () => {
      const comparison = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
      await page.goto(archetypePathOf(archetype.code, "fr"));

      await expect(page.locator("h1")).toHaveText(archetype.name);
      await expect(page.locator(".arch-hero .lead")).toHaveText(archetype.description);
      await expect(page).toHaveTitle(`${archetype.name} : ce qu’il reste à Ottawa et à Gatineau`);
      expect(await page.locator('meta[name="description"]').getAttribute("content")).toContain(
        `il reste ${formatMoney(comparison.remaining.ottawa, { cents: false })} par an à Ottawa et ${formatMoney(comparison.remaining.gatineau, { cents: false })} à Gatineau`,
      );

      for (const side of ["ottawa", "gatineau"] as const) {
        await expect(page.locator(`[data-remaining="${side}"]`)).toHaveText(formatMoney(comparison.remaining[side], { cents: false }));
        await expect(page.locator(`[data-monthly="${side}"]`)).toHaveText(formatMoney(comparison.monthlyRemaining[side]));
      }
      const sorted = [...comparison.lines].sort((first, second) => Math.abs(second.gap) - Math.abs(first.gap));
      const rows = page.locator("[data-line-row]");
      await expect(rows).toHaveCount(sorted.length);
      const details = page.locator("[data-line-detail]");
      await expect(details).toHaveCount(sorted.length);
      for (const [index, line] of sorted.entries()) {
        const cells = rows.nth(index).locator("td");
        await expect(rows.nth(index)).toHaveAttribute("data-line-row", line.id);
        await expect(cells.nth(0)).toHaveText(formatMoney(line.ottawa));
        await expect(cells.nth(1)).toHaveText(formatMoney(line.gatineau));
        await expect(cells.nth(2)).toHaveText(formatSignedMoney(line.gap));
        await expect(cells.nth(3)).toHaveText(fr.simulator.levels[line.confidence.level] ?? "");
      }
      // The detail of each line, folded: read from the document, whether its block is open or not.
      const written = await details.evaluateAll((blocks) =>
        blocks.map((block) => {
          const steps = (selector: string): [string, string][] =>
            [...block.querySelectorAll(selector)].map((row) => [row.getAttribute("data-step") ?? "", row.querySelector("td.num")?.textContent ?? ""]);
          return {
            id: block.getAttribute("data-line-detail"),
            gap: block.querySelector(".ld-gap .num")?.textContent,
            summary: { ottawa: steps(':scope > .ld-body > .ld-sides [data-trace="ottawa"] [data-step]'), gatineau: steps(':scope > .ld-body > .ld-sides [data-trace="gatineau"] [data-step]') },
            full: { ottawa: steps('.ld-all [data-trace="ottawa"] [data-step]'), gatineau: steps('.ld-all [data-trace="gatineau"] [data-step]') },
            sources: block.querySelectorAll(".sources tbody > tr").length,
            citations: block.querySelectorAll(".citations li").length,
          };
        }),
      );
      for (const [index, line] of sorted.entries()) {
        const detail = written[index];
        expect(detail?.id).toBe(line.id);
        expect(detail?.gap).toBe(formatSignedMoney(line.gap));
        const long = line.trace.ottawa.length > 10 || line.trace.gatineau.length > 10;
        for (const side of ["ottawa", "gatineau"] as const) {
          const steps = long ? detail?.full[side] : detail?.summary[side];
          expect(steps, `${line.id}, ${side}`).toEqual(line.trace[side].map((step) => [step.lineId, formatMoney(step.amount)]));
        }
        expect(detail?.sources).toBe(line.sources.length);
        expect(detail?.citations).toBe(line.sources.reduce((count, source) => count + source.citations.length, 0));
      }
      await expect(page.locator(".lines tfoot td").nth(2)).toHaveText(formatSignedMoney(comparison.remaining.gap));
      await expect(page.locator(".cash-flow")).toHaveCount(comparison.cashFlows.length);
      // The purchase of the house of an owner, apart (task 5.21).
      await expect(page.locator("#achat")).toHaveCount(comparison.purchase ? 1 : 0);
      for (const side of comparison.purchase ? (["ottawa", "gatineau"] as const) : []) {
        await expect(page.locator(`[data-purchase="${side}"]`)).toHaveText(formatMoney(comparison.purchase?.[side] ?? 0, { cents: false }));
        await expect(page.locator(`[data-purchase-trace="${side}"] [data-step]`)).toHaveCount(comparison.purchase?.trace[side].length ?? 0);
      }
      await expect(page.locator("[data-assumptions] li")).toHaveCount(comparison.assumptions.length);
      await expect(page.locator("[data-result-edition]")).toContainText(comparison.edition.fingerprint.slice(0, 8));

      await expect(page.locator('[data-case="ottawa"] code')).toHaveText(archetype.ottawaCase);
      await expect(page.locator('[data-case="ottawa"] a')).toHaveAttribute("href", referenceCaseUrl(year, archetype.ottawaCase));
      await expect(page.locator('[data-case="gatineau"] code')).toHaveText(archetype.gatineauCase);
      await expect(page.locator('[data-case="gatineau"] a')).toHaveAttribute("href", referenceCaseUrl(year, archetype.gatineauCase));
      await expect(page.locator("[data-simulator-link]")).toHaveAttribute("href", `${pathOf("home", "fr")}?${archetype.query}`);

      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
      expect(overflow).toBeLessThanOrEqual(0);
    });
  }
});

test("opens the detail of a line from the sheet, and the simulator with the household", async ({ page }) => {
  const { archetypes } = await archetypesOf(page);
  const famille = archetypes.find((archetype) => archetype.code === "famille-garderie") ?? archetypes[0];
  if (famille === undefined) {
    throw new Error("No archetype.");
  }
  await page.goto(archetypePathOf(famille.code, "fr"));
  const last = page.locator("[data-line-row]").last();
  const id = (await last.getAttribute("data-line-row")) ?? "";
  await expect(page.locator(`#poste-${id}`)).not.toHaveAttribute("open", "");
  await last.locator("a").click();
  await expect(page.locator(`#poste-${id}`)).toHaveAttribute("open", "");
  await expect(page.locator(`#poste-${id} .ld-side`).first()).toBeVisible();

  await page.locator("[data-simulator-link]").click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  expect(new URL(page.url()).search).toBe(`?${famille.query}`);
  await expect(page.locator("#feuille")).toHaveText(famille.name);
});

test.describe("accessibility (axe)", () => {
  const scan = async (page: Page): Promise<void> => {
    const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
    expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
  };

  test("the list of the archetypes", async ({ page }) => {
    await page.goto(pathOf("archetypes", "fr"));
    await scan(page);
  });

  test("the page of an archetype, every detail open", async ({ page }) => {
    const { archetypes } = await archetypesOf(page);
    for (const archetype of archetypes.filter((candidate) => ["famille-garderie", "navetteur"].includes(candidate.code))) {
      await page.goto(archetypePathOf(archetype.code, "fr"));
      await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
      await scan(page);
    }
  });
});
