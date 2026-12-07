// The pages of the neighbourhoods from end to end (task 4.8): the site served as built, the API of the same commit, a browser.
// One page per neighbourhood of GET /housing/neighbourhoods and per city of GET /housing/cities, no more, no less, and one per pair
// that the API names (across); each rent that of the API, with its grade and its confidence; the electricity and the heating, its
// heating in the rent and not, and the public transit, those of GET /comparisons of the household of the page, asked of the API by
// the test itself; the gap of the rent of a pair, that of GET /comparisons for each number of bedrooms that both publish.
import { join } from "node:path";
import { readFileSync, readdirSync, statSync } from "node:fs";
import { fileURLToPath } from "node:url";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { formatMoney, formatSignedMoney } from "../src/format/canadian.ts";
import { cityPathOf, neighbourhoodPathOf, pairPathOf, pairSlug, pathOf } from "../src/i18n/pages.ts";

type Comparison = Schemas["ComparisonDto"];
type Neighbourhood = Schemas["NeighbourhoodDto"];
type City = Schemas["CityDto"];

const api = process.env.API_URL ?? "";
const fr = JSON.parse(readFileSync(new URL("../src/i18n/fr.json", import.meta.url), "utf8")) as {
  simulator: { levels: Record<string, string> };
  neighbourhoods: { grades: Record<string, string>; rents: { notPublished: string } };
};
// The site that scripts/e2e.ts built and serves.
const built = fileURLToPath(new URL("../dist-e2e/", import.meta.url));

async function fromApi<T>(path: string): Promise<T> {
  const response = await fetch(new URL(path, api));
  expect(response.status, path).toBe(200);
  return (await response.json()) as T;
}

/** The cities and the neighbourhoods of the year of the site: the year of its wordmark, read from the API at build time. */
async function neighbourhoodsOf(page: Page): Promise<{ cities: City[]; neighbourhoods: Neighbourhood[] }> {
  await page.goto(pathOf("neighbourhoods", "fr"));
  const year = Number(await page.locator("[data-year]").textContent());
  return { cities: await fromApi<City[]>(`/housing/cities?year=${year}`), neighbourhoods: await fromApi<Neighbourhood[]>(`/housing/neighbourhoods?year=${year}`) };
}

function foldersIn(folder: string): string[] {
  return readdirSync(join(built, folder)).filter((name) => statSync(join(built, folder, name)).isDirectory());
}

/** The query of the link to the simulator of the page: the household whose figures the page shows. */
async function simulatorQuery(page: Page): Promise<string> {
  const href = (await page.locator("[data-simulator-link]").getAttribute("href")) ?? "";
  return href.slice(href.indexOf("?") + 1);
}

test("has one page per city, per neighbourhood and per pair of the API, no more, no less, in each language", async ({ page }) => {
  const { cities, neighbourhoods } = await neighbourhoodsOf(page);
  const pairs = neighbourhoods.filter((neighbourhood) => neighbourhood.city === "ottawa" && neighbourhood.across);
  expect(pairs.length).toBeGreaterThan(0);
  for (const [folder, pairFolder] of [["fr/quartiers", "face-a-face"], ["en/neighbourhoods", "face-to-face"]] as const) {
    expect(foldersIn(folder).sort()).toEqual([...cities.map((city) => city.city), pairFolder].sort());
    for (const city of cities) {
      expect(foldersIn(join(folder, city.city)).sort(), city.city).toEqual(neighbourhoods.filter((neighbourhood) => neighbourhood.city === city.city).map((neighbourhood) => neighbourhood.code).sort());
    }
    expect(foldersIn(join(folder, pairFolder)).sort()).toEqual(pairs.map((ottawa) => pairSlug(ottawa.code, ottawa.across ?? "")).sort());
  }

  // The list: each city and its neighbourhoods in the order of the API, each rent of the API with its grade, each pair.
  for (const city of cities) {
    const rows = page.locator(`[data-city-list="${city.city}"] tbody tr`);
    const own = neighbourhoods.filter((neighbourhood) => neighbourhood.city === city.city);
    await expect(rows).toHaveCount(own.length + 1);
    await expect(rows.first().locator("a")).toHaveAttribute("href", cityPathOf(city.city, "fr"));
    for (const [index, neighbourhood] of own.entries()) {
      const row = rows.nth(index + 1);
      await expect(row).toHaveAttribute("data-neighbourhood-row", neighbourhood.code);
      await expect(row.locator("a")).toHaveText(neighbourhood.name);
      for (const [column, { bedrooms }] of city.rents.entries()) {
        const rent = neighbourhood.rents.find((candidate) => candidate.bedrooms === bedrooms);
        await expect(row.locator("td").nth(column)).toHaveText(rent === undefined ? `·${fr.neighbourhoods.rents.notPublished}` : `${formatMoney(rent.monthlyRent, { cents: false })} ${rent.grade}`);
      }
    }
  }
  // Above the tables, what each grade means: every grade that the API gives a rent of the list (task 5.30).
  const legend = page.locator(".rent-legend");
  await expect(legend).toBeVisible();
  const used = new Set([...cities.flatMap((city) => city.rents), ...neighbourhoods.flatMap((neighbourhood) => neighbourhood.rents)].map((rent) => rent.grade));
  for (const grade of used) {
    await expect(legend.locator(".grades li").filter({ has: page.locator(".grade-letter", { hasText: new RegExp(`^${grade}$`) }) })).toHaveText(`${grade} ${fr.neighbourhoods.grades[grade] ?? "-"}`);
  }
  const legendTop = (await legend.boundingBox())?.y ?? Infinity;
  expect(legendTop).toBeLessThan((await page.locator("[data-city-list]").first().boundingBox())?.y ?? 0);

  await expect(page.locator("[data-pair]")).toHaveCount(pairs.length);
  for (const ottawa of pairs) {
    await expect(page.locator(`[data-pair="${ottawa.code}/${ottawa.across ?? ""}"] a`)).toHaveAttribute("href", pairPathOf(ottawa.code, ottawa.across ?? "", "fr"));
  }
});

test("shows on the page of each city and each neighbourhood its rents, and the energy and the transit of GET /comparisons", async ({ page }) => {
  test.setTimeout(240_000);
  const { cities, neighbourhoods } = await neighbourhoodsOf(page);
  const places = cities.flatMap((city) => [
    { city: city.city, neighbourhood: undefined as Neighbourhood | undefined, average: city.rents },
    ...neighbourhoods.filter((neighbourhood) => neighbourhood.city === city.city).map((neighbourhood) => ({ city: city.city, neighbourhood, average: city.rents })),
  ]);
  for (const { city, neighbourhood, average } of places) {
    await test.step(`${city}/${neighbourhood?.code ?? ""}`, async () => {
      await page.goto(neighbourhood === undefined ? cityPathOf(city, "fr") : neighbourhoodPathOf(city, neighbourhood.code, "fr"));
      const rents = neighbourhood?.rents ?? average;
      const rows = page.locator(".rents tbody tr");
      await expect(rows).toHaveCount(average.length);
      for (const [index, { bedrooms, monthlyRent }] of average.entries()) {
        const row = rows.nth(index);
        const rent = rents.find((candidate) => candidate.bedrooms === bedrooms);
        await expect(row).toHaveAttribute("data-rent", bedrooms);
        if (rent === undefined) {
          await expect(row.locator(".rent-none")).toHaveText(fr.neighbourhoods.rents.notPublished);
        } else {
          await expect(row.locator(".rent-amount")).toHaveText(formatMoney(rent.monthlyRent, { cents: false }));
          await expect(row.locator(".grade-letter")).toHaveText(rent.grade);
          await expect(row.locator(".grade-text")).toHaveText(fr.neighbourhoods.grades[rent.grade] ?? "");
          await expect(row.locator(".level")).toHaveText(fr.simulator.levels[rent.confidence] ?? "");
        }
        if (neighbourhood !== undefined) {
          await expect(row.locator(".rent-average")).toHaveText(formatMoney(monthlyRent, { cents: false }));
        }
      }
      // Each citation of each rent, under its source, once.
      const citations = rents.reduce((count, rent) => count + rent.source.citations.length, 0);
      await expect(page.locator(".place-rents .citations li")).toHaveCount(citations);

      const query = await simulatorQuery(page);
      const params = new URLSearchParams(query);
      expect(params.get("workplace")).toBe(city);
      expect(params.get(`${city}Neighbourhood`)).toBe(neighbourhood?.code ?? null);
      const heated = await fromApi<Comparison>(`/comparisons?${query}`);
      params.set("heatingIncluded", "false");
      const unheated = await fromApi<Comparison>(`/comparisons?${params.toString()}`);
      const side = city as "ottawa" | "gatineau";
      for (const [variant, response] of [["heating-included", heated], ["heating-excluded", unheated]] as const) {
        const line = response.lines.find((candidate) => candidate.id === "electricity-and-heating");
        const block = page.locator(`[data-side-line="electricity-and-heating"][data-variant="${variant}"]`);
        await expect(block.locator("[data-amount]")).toHaveText(formatMoney(line?.[side] ?? Number.NaN));
        await expect(block.locator(".side-amount .level")).toHaveText(fr.simulator.levels[line?.confidence.level ?? ""] ?? "");
        const steps = await block.locator("[data-step]").evaluateAll((rows) => rows.map((row) => [row.getAttribute("data-step"), row.querySelector("td.num")?.textContent]));
        expect(steps).toEqual(line?.trace[side].map((step) => [step.lineId, formatMoney(step.amount)]));
      }
      const transit = heated.lines.find((candidate) => candidate.id === "transit");
      await expect(page.locator('[data-side-line="transit"] [data-amount]')).toHaveText(formatMoney(transit?.[side] ?? Number.NaN));

      const across = neighbourhood?.across;
      await expect(page.locator("[data-pair-link]")).toHaveCount(across ? 1 : 0);
      await expect(page.locator("[data-result-edition]")).toContainText(heated.edition.fingerprint.slice(0, 8));
      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
      expect(overflow).toBeLessThanOrEqual(0);
    });
  }
});

test("shows on the page of each pair the rents of both, the gap of the rent and the sheet of GET /comparisons", async ({ page }) => {
  test.setTimeout(120_000);
  const { cities, neighbourhoods } = await neighbourhoodsOf(page);
  const average = cities[0]?.rents ?? [];
  for (const ottawa of neighbourhoods.filter((neighbourhood) => neighbourhood.city === "ottawa" && neighbourhood.across)) {
    const gatineau = neighbourhoods.find((neighbourhood) => neighbourhood.city === "gatineau" && neighbourhood.code === ottawa.across);
    if (gatineau === undefined) {
      throw new Error(`${ottawa.code} faces « ${String(ottawa.across)} », which the API does not serve.`);
    }
    expect(gatineau.across).toBe(ottawa.code);
    await test.step(`${ottawa.code}/${gatineau.code}`, async () => {
      await page.goto(pairPathOf(ottawa.code, gatineau.code, "fr"));
      await expect(page.locator("[data-editorial]")).toBeVisible();
      const query = await simulatorQuery(page);
      const params = new URLSearchParams(query);
      expect(params.get("ottawaNeighbourhood")).toBe(ottawa.code);
      expect(params.get("gatineauNeighbourhood")).toBe(gatineau.code);

      const rows = page.locator(".pair-rents tbody tr");
      await expect(rows).toHaveCount(average.length);
      for (const [index, { bedrooms }] of average.entries()) {
        const row = rows.nth(index);
        const cells = row.locator("td");
        for (const [column, neighbourhood] of [ottawa, gatineau].entries()) {
          const rent = neighbourhood.rents.find((candidate) => candidate.bedrooms === bedrooms);
          if (rent === undefined) {
            await expect(cells.nth(column)).toHaveText(fr.neighbourhoods.rents.notPublished);
          } else {
            await expect(cells.nth(column)).toContainText(formatMoney(rent.monthlyRent, { cents: false }));
            await expect(cells.nth(column).locator(".grade-letter")).toHaveText(rent.grade);
          }
        }
        const both = ottawa.bedrooms.includes(bedrooms) && gatineau.bedrooms.includes(bedrooms);
        if (both) {
          params.set("bedrooms", bedrooms);
          params.set("heatingIncluded", "true");
          const response = await fromApi<Comparison>(`/comparisons?${params.toString()}`);
          const rent = response.lines.find((line) => line.id === "rent");
          await expect(row.locator("[data-rent-gap]")).toHaveText(formatSignedMoney(rent?.gap ?? Number.NaN, { cents: false }));
        } else {
          await expect(row.locator("[data-rent-gap]")).toHaveText("");
        }
      }

      const comparison = await fromApi<Comparison>(`/comparisons?${query}`);
      for (const side of ["ottawa", "gatineau"] as const) {
        await expect(page.locator(`[data-remaining="${side}"]`)).toHaveText(formatMoney(comparison.remaining[side], { cents: false }));
      }
      const byEffect = [...comparison.lines].sort((first, second) => Math.abs(second.effect) - Math.abs(first.effect));
      // What is received, then what is paid, each block the largest effect first (task 5.32).
      const sorted = [...byEffect.filter((line) => line.direction === "received"), ...byEffect.filter((line) => line.direction !== "received")];
      const lines = page.locator("[data-line-row]");
      await expect(lines).toHaveCount(sorted.length);
      for (const [index, line] of sorted.entries()) {
        await expect(lines.nth(index)).toHaveAttribute("data-line-row", line.id);
        await expect(lines.nth(index).locator('summary [data-line-amount="ottawa"]')).toHaveText(formatMoney(line.ottawa, { cents: false }));
        await expect(lines.nth(index).locator('summary [data-line-amount="gatineau"]')).toHaveText(formatMoney(line.gatineau, { cents: false }));
      }
      await expect(page.locator("[data-line-detail]")).toHaveCount(sorted.length);
      const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
      expect(overflow).toBeLessThanOrEqual(0);
    });
  }
});

test("opens the simulator with the household of a neighbourhood", async ({ page }) => {
  await page.goto(neighbourhoodPathOf("ottawa", "centre-ville", "fr"));
  const query = await simulatorQuery(page);
  await page.locator("[data-simulator-link]").click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  expect(new URL(page.url()).search).toBe(`?${query}`);
});

test.describe("accessibility (axe)", () => {
  const scan = async (page: Page): Promise<void> => {
    const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
    expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
  };

  test("the list of the neighbourhoods", async ({ page }) => {
    await page.goto(pathOf("neighbourhoods", "fr"));
    await scan(page);
  });

  test("the page of a city, of a neighbourhood and of a pair, every detail open", async ({ page }) => {
    for (const path of [cityPathOf("gatineau", "fr"), neighbourhoodPathOf("gatineau", "centre-ville", "fr"), pairPathOf("centre-ville", "centre-ville", "fr")]) {
      await page.goto(path);
      await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
      await scan(page);
    }
  });
});
