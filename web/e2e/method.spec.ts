// The page Méthode et sources and the page of the sources from end to end (tasks 4.10 and 5.14a): the site served as built, the API
// of the same commit, a browser. Every source of the year of the site on the page of the sources (GET /sources?year=, task 5.2), with
// its authority, its document and each citation of that year with its text and its level as the API serves them, and the sources
// that nothing of any year cites; the line items named as GET /comparisons names them; each case of an archetype linked to it; the
// edition of the comparisons; the oracle of a case that leads to its source on the other page; and each page accessible and within
// its width.
import { readFileSync } from "node:fs";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { archetypePathOf, pathOf, sourcesPathOf } from "../src/i18n/pages.ts";
import { readReferenceCases, referenceCaseYears } from "../src/method/cases.ts";
import { cashFlow, postes } from "../src/method/postes.ts";
import { sourcesOfYear, sourcesUsedBy } from "../src/method/sources.ts";

type Source = Schemas["SourceDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];
type Comparison = Schemas["ComparisonDto"];
type Point = Schemas["BeyondMoneyPointDto"];

const api = process.env.API_URL ?? "";
const en = JSON.parse(readFileSync(new URL("../src/i18n/en.json", import.meta.url), "utf8")) as { method: { lead: string } };

async function fromApi<T>(path: string): Promise<T> {
  const response = await fetch(new URL(path, api));
  expect(response.status, path).toBe(200);
  return (await response.json()) as T;
}

/** The year of the site, read from its wordmark on the page of the method, or on another page. */
async function open(page: Page, path = pathOf("method", "fr")): Promise<number> {
  await page.goto(path);
  return Number(await page.locator("[data-year]").textContent());
}

// The points beyond money of a year, none for a year that has none (400).
async function pointsOf(year: number): Promise<Point[]> {
  const response = await fetch(new URL(`/sources/beyond-money?year=${year}`, api));
  return response.status === 400 ? [] : ((await response.json()) as Point[]);
}

test("shows every source of the year on the page of the sources, with its authority, its document and each citation of the year with its text and its level as served", async ({ page }) => {
  test.setTimeout(120_000);
  const year = await open(page, sourcesPathOf("fr"));
  const registry = await fromApi<Source[]>("/sources");
  const ofYear = await fromApi<Source[]>(`/sources?year=${year}`);
  expect(ofYear.length).toBeGreaterThan(0);
  const otherYears = referenceCaseYears().filter((other) => other !== year);
  const sources = sourcesOfYear({
    registry,
    ofYear,
    usedInYear: sourcesUsedBy(readReferenceCases(year), await pointsOf(year)),
    usedInOtherYears: sourcesUsedBy(
      otherYears.flatMap((other) => readReferenceCases(other)),
      (await Promise.all(otherYears.map(pointsOf))).flat(),
    ),
  });
  // Each source of the year with its citations as GET /sources?year= serves them, and no citation of another year.
  for (const source of ofYear) {
    expect(sources.find((item) => item.id === source.id)).toEqual(source);
  }
  expect(sources.flatMap((source) => source.citations).every((citation) => citation.year === year)).toBe(true);
  // What the page writes of each source, read at once in the browser: 782 citations in 2026, too many for one locator each.
  const shown = await page.locator("[data-source]").evaluateAll((articles) =>
    articles.map((article) => ({
      id: article.getAttribute("data-source"),
      authority: article.querySelector("h3 [data-authority]")?.textContent,
      title: article.querySelector("h3 a")?.textContent,
      url: article.querySelector("h3 a")?.getAttribute("href"),
      publisher: article.querySelector(".src-pub")?.textContent,
      citations: [...article.querySelectorAll("[data-citation]")].map((citation) => ({
        quote: citation.querySelector("q")?.textContent,
        level: [...(citation.querySelector(".level")?.classList ?? [])].find((name) => name.startsWith("level--"))?.slice("level--".length),
      })),
    })),
  );
  const authorities = ["A", "B", "C", "D"];
  const expected = [...sources]
    .sort((first, second) => authorities.indexOf(first.authority) - authorities.indexOf(second.authority))
    .map((source) => ({
      id: source.id,
      authority: source.authority,
      title: source.title,
      url: source.url,
      publisher: source.publisher,
      citations: source.citations.map((citation) => ({ quote: citation.quote, level: citation.confidence })),
    }));
  expect(shown).toEqual(expected);
});

test("names each line item as the comparisons do, and links the cases of each archetype to its page", async ({ page }) => {
  test.setTimeout(120_000);
  const year = await open(page);
  const archetypes = await fromApi<Archetype[]>(`/comparisons/archetypes?year=${year}`);
  const labels = new Map<string, string>();
  for (const archetype of archetypes) {
    const comparison = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
    for (const line of [...comparison.lines, ...(comparison.purchase ? [comparison.purchase] : [])]) {
      labels.set(line.id, line.label);
    }
  }
  await expect(page.locator("[data-poste]")).toHaveCount(postes.length);
  for (const poste of postes.filter((candidate) => candidate !== cashFlow)) {
    await expect(page.locator(`[data-poste="${poste}"] > h3`)).toHaveText(labels.get(poste) ?? "-");
  }
  for (const archetype of archetypes) {
    for (const caseId of [archetype.ottawaCase, archetype.gatineauCase]) {
      const item = page.locator(`[data-poste="taxes-and-contributions"] [data-reference-case="${caseId}"]`);
      await expect(item.locator(`a[data-archetype="${archetype.code}"]`)).toHaveAttribute("href", archetypePathOf(archetype.code, "fr"));
    }
  }
});

test("gives the edition of the comparisons: their years and their whole fingerprint", async ({ page }) => {
  const year = await open(page);
  const [first] = await fromApi<Archetype[]>(`/comparisons/archetypes?year=${year}`);
  const comparison = await fromApi<Comparison>(`/comparisons?${first?.query ?? ""}`);
  await expect(page.locator("[data-edition-fingerprint]")).toHaveText(comparison.edition.fingerprint);
  await expect(page.locator("[data-edition-years]")).toHaveText(comparison.edition.years.join(", "));
});

test("holds no source on the page of the method, and leads to the page of the sources", async ({ page }) => {
  await open(page);
  await expect(page.locator("[data-source]")).toHaveCount(0);
  await page.locator("[data-sources-link]").click();
  await expect(page).toHaveURL(new RegExp(`${sourcesPathOf("fr")}$`));
  await expect(page.locator("[data-source]").first()).toBeVisible();
  await page.locator("[data-method-link]").click();
  await expect(page).toHaveURL(new RegExp(`${pathOf("method", "fr")}$`));
});

test("leads from the oracle of a case to its source, on the page of the sources", async ({ page }) => {
  await open(page);
  const link = page.locator('[data-poste="taxes-and-contributions"] [data-oracle="cra-cdrp"] > a').first();
  await expect(link).toHaveAttribute("href", `${sourcesPathOf("fr")}#source-cra-cdrp`);
  await link.click();
  await expect(page).toHaveURL(new RegExp(`${sourcesPathOf("fr")}#source-cra-cdrp$`));
  await expect(page.locator("#source-cra-cdrp")).toBeInViewport();
});

test("has the English pages, their layout alone until the launch", async ({ page }) => {
  for (const path of [pathOf("method", "en"), sourcesPathOf("en")]) {
    await page.goto(path);
    await expect(page.locator(".lead")).toHaveText(en.method.lead);
    await expect(page.locator("[data-poste], [data-source]")).toHaveCount(0);
  }
});

for (const [name, path] of [
  ["the page of the method", pathOf("method", "fr")],
  ["the page of the sources", sourcesPathOf("fr")],
] as const) {
  test(`${name}: is accessible (axe), every block open`, async ({ page }) => {
    test.setTimeout(240_000);
    await open(page, path);
    await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
    const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
    expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.slice(0, 5).map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
  });

  test(`${name}: holds in its width, every block open`, async ({ page }) => {
    await open(page, path);
    await page.locator("details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflow).toBeLessThanOrEqual(0);
  });
}
