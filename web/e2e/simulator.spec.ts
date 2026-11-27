// The simulator of the home page from end to end (task 4.6): the site served as built, the API of the same commit, a browser.
// Every figure the page shows is checked against GET /comparisons of the same query, asked of the API by the test itself.
import { readFileSync } from "node:fs";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { formatMoney, formatSignedMoney } from "../src/format/canadian.ts";
import { serializeHousehold, parseHousehold } from "../src/simulator/household.ts";

type Comparison = Schemas["ComparisonDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];

const api = process.env.API_URL ?? "";
const fr = JSON.parse(readFileSync(new URL("../src/i18n/fr.json", import.meta.url), "utf8")) as {
  simulator: { levels: Record<string, string>; directions: Record<string, string>; status: Record<string, string> };
  forms: Record<string, string>;
};

async function fromApi<T>(path: string): Promise<{ status: number; body: T }> {
  const response = await fetch(new URL(path, api));
  return { status: response.status, body: (await response.json()) as T };
}

async function archetypesOf(page: Page): Promise<Archetype[]> {
  await page.goto("/fr/");
  const data = JSON.parse((await page.locator("[data-simulator-data]").textContent()) ?? "{}") as { archetypes: Archetype[] };
  return data.archetypes;
}

async function opened(page: Page, query: string, state: "ready" | "invalid" = "ready"): Promise<void> {
  await page.goto(`/fr/?${query}`);
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", state);
}

/** The text of an element, its no-break spaces as the formats write them. */
async function textOf(page: Page, selector: string): Promise<string> {
  return ((await page.locator(selector).first().textContent()) ?? "").trim();
}

async function expectFigures(page: Page, comparison: Comparison): Promise<void> {
  for (const side of ["ottawa", "gatineau"] as const) {
    expect(await textOf(page, `[data-remaining="${side}"]`)).toBe(formatMoney(comparison.remaining[side], { cents: false }));
    expect(await textOf(page, `[data-monthly="${side}"]`)).toBe(formatMoney(comparison.monthlyRemaining[side]));
  }
  const rows = page.locator("[data-line-row]");
  const sorted = [...comparison.lines].sort((first, second) => Math.abs(second.gap) - Math.abs(first.gap));
  await expect(rows).toHaveCount(sorted.length);
  for (const [index, line] of sorted.entries()) {
    const row = rows.nth(index);
    await expect(row).toHaveAttribute("data-line-row", line.id);
    const cells = row.locator("td");
    await expect(cells.nth(0)).toHaveText(formatMoney(line.ottawa));
    await expect(cells.nth(1)).toHaveText(formatMoney(line.gatineau));
    await expect(cells.nth(2)).toHaveText(formatSignedMoney(line.gap));
    await expect(cells.nth(3)).toHaveText(fr.simulator.levels[line.confidence.level] ?? "");
    await expect(row.locator(".dir")).toHaveText(fr.simulator.directions[line.direction] ?? "");
  }
  await expect(page.locator(".lines tfoot td").nth(2)).toHaveText(formatSignedMoney(comparison.remaining.gap));
  await expect(page.locator("[data-result-edition]")).toContainText(comparison.edition.fingerprint.slice(0, 8));
}

test.describe("each household archetype opened by its address", () => {
  test("shows the figures of GET /comparisons, fills its form and keeps its address", async ({ page }) => {
    const archetypes = await archetypesOf(page);
    expect(archetypes.length).toBeGreaterThan(0);
    for (const archetype of archetypes) {
      await test.step(archetype.code, async () => {
        const { status, body } = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
        expect(status).toBe(200);
        await opened(page, archetype.query);

        await expect(page.locator("#feuille")).toHaveText(archetype.name);
        await expect(page.locator(`[data-archetype="${archetype.query}"]`)).toHaveAttribute("aria-pressed", "true");
        await expectFigures(page, body);
        await expect(page.locator("#income-0")).toHaveValue(new URLSearchParams(archetype.query).get("income") ?? "");
        await expect(page.locator("[data-share]")).toHaveValue(new URL(`/fr/?${archetype.query}`, page.url()).href);
        await expect(page.locator(".cash-flow")).toHaveCount(body.cashFlows.length);

        // The form gives back the query of its address, parameter for parameter.
        await page.getByRole("button", { name: "Comparer", exact: true }).click();
        await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
        expect(new URL(page.url()).search).toBe(`?${archetype.query}`);

        // The page fits its width: nothing scrolls sideways, at 375 px as at 1 440 px.
        const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
        expect(overflow).toBeLessThanOrEqual(0);
      });
    }
  });

  test("names every form of their traces", async ({ page }) => {
    const archetypes = await archetypesOf(page);
    for (const archetype of archetypes) {
      const { body } = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
      const steps = [...body.lines.flatMap((line) => [...line.trace.ottawa, ...line.trace.gatineau]), ...body.cashFlows.flatMap((cashFlow) => cashFlow.trace)];
      for (const step of steps.filter((candidate) => candidate.form !== null)) {
        expect(fr.forms[step.form ?? ""], `${archetype.code}: the form ${step.form} has no name in src/i18n/fr.json`).toBeDefined();
      }
    }
  });
});

test("the page built shows the default archetype before the API answers, and the same figures after", async ({ page }) => {
  const archetypes = await archetypesOf(page);
  const first = archetypes[0];
  if (first === undefined) {
    throw new Error("No archetype.");
  }
  const { body } = await fromApi<Comparison>(`/comparisons?${first.query}`);
  await page.route((url) => url.href.startsWith(`${api}/comparisons?`), (route) => route.abort());
  await page.goto("/fr/");
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "failed");
  await expect(page.locator("[data-status]")).toHaveText(fr.simulator.status.failed ?? "");
  await expectFigures(page, body);
  expect(new URL(page.url()).search).toBe("");
});

test("shows each 400 of the API under its field, and in the summary above the form", async ({ page }) => {
  const query = "year=2026&income=1000000.01&child=8,5&bedrooms=studio&ottawaNeighbourhood=barrhaven&heatingIncluded=false&car=0";
  const { status, body } = await fromApi<{ errors: Record<string, string[]> }>(`/comparisons?${query}`);
  expect(status).toBe(400);
  expect(Object.keys(body.errors).sort()).toEqual(["car[0]", "child[0]", "income", "ottawaNeighbourhood"]);

  await opened(page, query, "invalid");

  const fields: Record<string, string> = { income: "income-0", "child[0]": "child-0", ottawaNeighbourhood: "neighbourhood-ottawa", "car[0]": "car-0" };
  for (const [parameter, field] of Object.entries(fields)) {
    await expect(page.locator(`#${field}-error`)).toContainText(body.errors[parameter]?.[0] ?? "-");
  }
  await expect(page.locator("#income-0")).toHaveAttribute("aria-invalid", "true");
  await expect(page.locator("#income-0")).toHaveAttribute("aria-describedby", "income-0-error");
  const summary = page.locator("[data-errors]");
  await expect(summary).toBeVisible();
  await expect(summary.locator("li")).toHaveCount(4);
  await expect(summary.locator('a[href="#neighbourhood-ottawa"]')).toBeVisible();

  // A value that does not read as its type is answered under its field too.
  await opened(page, "year=2026&income=abc", "invalid");
  await expect(page.locator("#income-0-error")).toContainText("« abc » n'est pas un montant");

  // Corrected, the household compares.
  await page.locator("#income-0").fill("55000");
  await page.getByRole("button", { name: "Comparer", exact: true }).click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  await expect(page.locator("[data-errors]")).toBeHidden();
  expect(new URL(page.url()).search).toBe("?year=2026&income=55000");
});

test("writes the household of the form into the address, and compares it", async ({ page }) => {
  await page.goto("/fr/");
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");

  await page.getByText("Un couple", { exact: true }).click();
  await page.locator("#income-1").fill("42 000");
  await page.locator("[data-action='add-child']").click();
  await page.locator("#age-0").selectOption("2");
  await page.getByText("En service de garde", { exact: true }).click();
  await page.locator("label[for='days-0-choice-2']").click();
  await page.getByText("Non subventionnée", { exact: true }).click();
  await page.locator("#rate-0").fill("54.50");
  await page.locator("label[for='workplace-0-choice-1']").click();
  await page.getByText("Va au bureau en transport en commun", { exact: true }).first().click();
  await page.locator("label[for='car-count-choice-1']").click();
  await page.locator("#mileage-0").fill("12000");
  await page.getByRole("button", { name: "Comparer", exact: true }).click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");

  const query = new URL(page.url()).search.slice(1);
  expect(query).toBe(
    "year=2026&income=55000&workplace=ottawa&secondIncome=42000&child=2,3,54.50&bedrooms=one-bedroom&heatingIncluded=true&car=12000&transitTeleworkDays=2",
  );
  expect(serializeHousehold(parseHousehold(query))).toBe(query);
  const { body } = await fromApi<Comparison>(`/comparisons?${query}`);
  await expectFigures(page, body);
  await expect(page.locator("#feuille")).toHaveText("Votre foyer");
  await expect(page.locator(".cash-flow")).toHaveCount(1);

  // The previous address gives back the previous household.
  await page.goBack();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  expect(new URL(page.url()).search).toBe("");
  await expect(page.locator("#income-1")).toHaveCount(0);
});

test("opens the detail of a line: its trace on each side, its assumptions and its sources with the values read", async ({ page }) => {
  const archetypes = await archetypesOf(page);
  const navetteur = archetypes.find((archetype) => archetype.code === "navetteur") ?? archetypes[0];
  if (navetteur === undefined) {
    throw new Error("No archetype.");
  }
  const { body } = await fromApi<Comparison>(`/comparisons?${navetteur.query}`);
  await opened(page, navetteur.query);

  for (const line of body.lines) {
    await page.locator(`[data-line="${line.id}"]`).click();
    await expect(page.locator("#detail-titre")).toHaveText(line.label);
    await expect(page.locator("#detail-titre")).toBeFocused();
    const own = body.assumptions.filter((assumption) => assumption.lines?.includes(line.id) === true);
    await expect(page.locator("[data-line-assumptions] li")).toHaveCount(Math.max(own.length, 1));
    await expect(page.locator("#detail .sources tbody > tr")).toHaveCount(line.sources.length);
    await expect(page.locator("#detail .citations li")).toHaveCount(line.sources.reduce((count, source) => count + source.citations.length, 0));
    await expect(page.locator("[data-trace='ottawa'] [data-step]").last()).toHaveAttribute("data-step", line.trace.ottawa.at(-1)?.lineId ?? "");
  }

  await page.locator("[data-line='taxes-and-contributions']").click();
  await page.locator("#tab-ottawa").focus();
  await page.keyboard.press("ArrowRight");
  await expect(page.locator("#tab-gatineau")).toBeFocused();
  await expect(page.locator("#tab-gatineau")).toHaveAttribute("aria-selected", "true");
  await expect(page.locator("[data-trace='gatineau']")).toBeVisible();
  await expect(page.locator("[data-trace='ottawa']")).toBeHidden();
  await page.locator("[data-action='trace']").click();
  const taxes = body.lines.find((line) => line.id === "taxes-and-contributions");
  await expect(page.locator("[data-trace='gatineau'] [data-step]")).toHaveCount(taxes?.trace.gatineau.length ?? 0);
});

test.describe("accessibility (axe)", () => {
  const scan = async (page: Page): Promise<void> => {
    const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
    expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
  };

  test("the page with the default archetype, its detail and its values read open", async ({ page }) => {
    await page.goto("/fr/");
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
    await page.locator("#detail details").first().evaluate((details) => details.setAttribute("open", ""));
    await page.locator(".all-assumptions details").evaluate((details) => details.setAttribute("open", ""));
    await scan(page);
  });

  test("a household with children, a cash flow and the errors of a 400", async ({ page }) => {
    const archetypes = await archetypesOf(page);
    for (const archetype of archetypes.filter((candidate) => ["famille-garderie", "navetteur"].includes(candidate.code))) {
      await opened(page, archetype.query);
      await page.locator(".cash-flow details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
      await scan(page);
    }
    await opened(page, "year=2026&income=1000000.01&child=8,5&car=0", "invalid");
    await scan(page);
  });
});
