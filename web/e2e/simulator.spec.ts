// The simulator of the home page from end to end (task 4.6): the site served as built, the API of the same commit, a browser.
// Every figure the page shows is checked against GET /comparisons of the same query, asked of the API by the test itself.
import { readFileSync } from "node:fs";
import AxeBuilder from "@axe-core/playwright";
import { expect, test, type Page } from "@playwright/test";
import type { Schemas } from "../src/api/client.ts";
import { formatMoney } from "../src/format/canadian.ts";
import { toConfirmAnchor, toConfirmHref } from "../src/i18n/pages.ts";
import { serializeHousehold, parseHousehold } from "../src/simulator/household.ts";

type Comparison = Schemas["ComparisonDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];

const api = process.env.API_URL ?? "";
const fr = JSON.parse(readFileSync(new URL("../src/i18n/fr.json", import.meta.url), "utf8")) as {
  simulator: { levels: Record<string, string>; directions: Record<string, string>; status: Record<string, string>; result: { toConfirmLink: string } };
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

/** Opens the form over the result, as « Modifier le foyer » does: it is never in the page (task 5.29). */
async function editHousehold(page: Page): Promise<void> {
  await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-panel", "modal");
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
  // The lines from the largest effect on what is left to the smallest (task 5.26), each bar towards the side that the API favours.
  const rows = page.locator("[data-line-row]");
  const byEffect = [...comparison.lines].sort((first, second) => Math.abs(second.effect) - Math.abs(first.effect));
  // What is received, then what is paid, each block the largest effect first (task 5.32).
  const sorted = [...byEffect.filter((line) => line.direction === "received"), ...byEffect.filter((line) => line.direction !== "received")];
  await expect(rows).toHaveCount(sorted.length);
  for (const [index, line] of sorted.entries()) {
    const row = rows.nth(index);
    await expect(row).toHaveAttribute("data-line-row", line.id);
    await expect(row.locator('[data-line-amount="ottawa"]')).toHaveText(formatMoney(line.ottawa, { cents: false }));
    await expect(row.locator('[data-line-amount="gatineau"]')).toHaveText(formatMoney(line.gatineau, { cents: false }));
    await expect(row.locator(".gl-meta .level")).toHaveText(fr.simulator.levels[line.confidence.level] ?? "");
    await expect(row.locator(".gl-meta .dir")).toHaveText(fr.simulator.directions[line.direction] ?? "");
    if (line.effect !== 0) {
      await expect(row.locator(`.gl-half--${line.effect > 0 ? "g" : "o"} .gl-v`)).toHaveText(`+${formatMoney(Math.abs(line.effect), { cents: false })}`);
    }
  }
  const sum = comparison.lines.reduce((total, line) => total + Math.round(line.effect * 100), 0);
  expect(sum, "the effects of the lines add up to the gap of what is left").toBe(Math.round(comparison.remaining.gap * 100));
  if (comparison.remaining.gap !== 0) {
    await expect(page.locator("[data-remaining-row] .gl-v")).toHaveText(`+${formatMoney(Math.abs(comparison.remaining.gap), { cents: false })}`);
    await expect(page.locator(".verdict-gap")).toHaveText(formatMoney(Math.abs(comparison.remaining.gap), { cents: false }));
  }
  await expect(page.locator("[data-result-edition]")).toContainText(comparison.edition.fingerprint.slice(0, 8));
  // The purchase of the house, apart (task 5.21): what it costs once on each side and each step of its trace.
  const purchase = comparison.purchase;
  await expect(page.locator("#achat")).toHaveCount(purchase ? 1 : 0);
  if (purchase) {
    await expect(page.locator("#achat-titre")).toHaveText(purchase.label);
    for (const side of ["ottawa", "gatineau"] as const) {
      expect(await textOf(page, `[data-purchase="${side}"]`)).toBe(formatMoney(purchase[side], { cents: false }));
      const steps = page.locator(`[data-purchase-trace="${side}"] [data-step]`);
      await expect(steps).toHaveCount(purchase.trace[side].length);
      for (const [index, step] of purchase.trace[side].entries()) {
        await expect(steps.nth(index)).toHaveAttribute("data-step", step.lineId);
        await expect(steps.nth(index).locator("td.num")).toHaveText(formatMoney(step.amount));
      }
    }
  }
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

        await expect(page.locator(`[data-archetype="${archetype.query}"]`)).toHaveAttribute("aria-pressed", "true");
        // Opened by its address, the page shows the result and folds the form (task 5.26).
        await expect(page.locator("[data-simulator]")).toHaveAttribute("data-panel", "closed");
        await expect(page.locator("#foyer")).toBeHidden();
        await expectFigures(page, body);
        await expect(page.locator("#income-0")).toHaveValue(new URLSearchParams(archetype.query).get("income") ?? "");
        await expect(page.locator("[data-share]")).toHaveValue(new URL(`/fr/?${archetype.query}`, page.url()).href);
        await expect(page.locator(".cash-flow")).toHaveCount(body.cashFlows.length);

        // The form gives back the query of its address, parameter for parameter.
        await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
        await expect(page.locator("#foyer-titre")).toBeFocused();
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
  await editHousehold(page);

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
  await expect(page.locator(".cash-flow")).toHaveCount(1);
  // Compared, the form folds and the result takes the focus.
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-panel", "closed");
  await expect(page.locator("#resultat")).toBeFocused();

  // The previous address gives back the previous household.
  await page.goBack();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  expect(new URL(page.url()).search).toBe("");
  await expect(page.locator("#income-1")).toHaveCount(0);
});

test("keeps the households compared with Comparer in the browser, the latest first, and compares one again in a click (task 5.25)", async ({ page }) => {
  const recent = page.locator("[data-recent-box]");
  const items = page.locator("[data-recent]");
  await page.goto("/fr/");
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  await expect(recent).toBeHidden();

  // Two households compared with the button: the latest on top.
  for (const income of ["61000", "73000"]) {
    await editHousehold(page);
    await page.locator("#income-0").fill(income);
    await page.getByRole("button", { name: "Comparer", exact: true }).click();
    await expect(page).toHaveURL(new RegExp(`income=${income}`));
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  }
  await expect(recent).toBeVisible();
  await expect(items).toHaveCount(2);
  await expect(items.nth(0).locator(".recent-label")).toHaveText(`Une personne, ${formatMoney(73000, { cents: false })} · locataire, une chambre`);
  await expect(items.nth(1).locator(".recent-label")).toHaveText(`Une personne, ${formatMoney(61000, { cents: false })} · locataire, une chambre`);
  await expect(items.nth(0)).toHaveAttribute("aria-pressed", "true");
  const first = new URL(page.url()).search.slice(1).replace("73000", "61000");

  // A household archetype is one click away already: it does not enter the list.
  const archetypes = await page.locator("[data-archetype]").all();
  await archetypes[archetypes.length - 1]?.click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  await expect(items).toHaveCount(2);

  // The list stays in the browser; a click compares the same household again, with the figures of the API, and moves it up.
  await page.reload();
  await expect(items).toHaveCount(2);
  await items.nth(1).click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
  expect(new URL(page.url()).search.slice(1)).toBe(first);
  await expect(page.locator("#income-0")).toHaveValue("61000");
  const { body } = await fromApi<Comparison>(`/comparisons?${first}`);
  await expectFigures(page, body);
  await expect(items.nth(0).locator(".recent-label")).toHaveText(`Une personne, ${formatMoney(61000, { cents: false })} · locataire, une chambre`);
  await expect(items.nth(0)).toHaveAttribute("aria-pressed", "true");
  await expect(items).toHaveCount(2);

  // Cleared: nothing left in the browser.
  await page.getByRole("button", { name: "Effacer l’historique", exact: true }).click();
  await expect(recent).toBeHidden();
  await expect(page.locator("[data-status]")).toHaveText("L’historique de vos simulations est effacé.");
  expect(await page.evaluate(() => window.localStorage.getItem("ottawavsgatineau.simulations.v1"))).toBeNull();
  await page.reload();
  await expect(recent).toBeHidden();
});

test.describe("an owner (task 5.21)", () => {
  test("chooses to own, gives the price of each side and a first home, and compares: the figures of the API, the purchase apart", async ({ page }) => {
    await page.goto("/fr/");
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
    await editHousehold(page);

    await page.locator("label[for='tenure-choice-2']").click();
    await expect(page.locator("[name='bedrooms-choice']")).toHaveCount(0);
    await expect(page.locator("#home-price-ottawa")).toHaveValue("");
    await expect(page.locator("#home-price-gatineau")).toHaveValue("");
    await expect(page.locator("#first-home")).not.toBeChecked();
    await page.locator("#home-price-ottawa").fill("400 000");
    await page.locator("#home-price-gatineau").fill("500000");
    await page.locator("label[for='first-home']").click();
    await page.locator("label[for='workplace-0-choice-1']").click();
    await page.getByRole("button", { name: "Comparer", exact: true }).click();
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");

    const query = new URL(page.url()).search.slice(1);
    expect(query).toBe("year=2026&income=55000&workplace=ottawa&ottawaHomePrice=400000&gatineauHomePrice=500000&firstHome=true");
    const { status, body } = await fromApi<Comparison>(`/comparisons?${query}`);
    expect(status).toBe(200);
    expect(body.home).toEqual({ ottawaPrice: 400000, gatineauPrice: 500000, firstHome: true });
    await expectFigures(page, body);
    await expect(page.locator("[data-household]")).toContainText(`${formatMoney(400000, { cents: false })} à Ottawa`);
    await expect(page.locator("[data-not-counted]")).not.toContainText("Loyer");

    // The line of the owner opens its detail like any other.
    const property = body.lines.find((line) => line.id === "property-tax");
    expect(property).toBeDefined();
    await page.locator("[data-line='property-tax']").click();
    await expect(page.locator("[data-line='property-tax']")).toHaveAttribute("aria-expanded", "true");
    await expect(page.locator("#detail-property-tax [data-trace='ottawa'] [data-step]")).toHaveCount(property?.trace.ottawa.length ?? 0);

    // Its address gives back the same household, and a tenant again drops the house.
    await page.reload();
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
    await expect(page.locator("#home-price-ottawa")).toHaveValue("400000");
    await expect(page.locator("#first-home")).toBeChecked();
    await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
    await page.locator("label[for='tenure-choice-1']").click();
    await expect(page.locator("#home-price-ottawa")).toHaveCount(0);
    await expect(page.locator("[data-share]")).toHaveValue(new URL("/fr/?year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=false", page.url()).href);

    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);
    expect(overflow).toBeLessThanOrEqual(0);
  });

  test("shows each 400 of the house under its field", async ({ page }) => {
    const cases: readonly (readonly [string, Readonly<Record<string, string>>])[] = [
      ["year=2026&income=55000&ottawaHomePrice=49999&gatineauHomePrice=10000001&firstHome=false", { ottawaHomePrice: "home-price-ottawa", gatineauHomePrice: "home-price-gatineau" }],
      ["year=2026&income=55000&ottawaHomePrice=500000&gatineauHomePrice=abc&firstHome=false", { gatineauHomePrice: "home-price-gatineau" }],
      ["year=2026&income=55000&ottawaHomePrice=500000&gatineauHomePrice=500000&firstHome=oui", { firstHome: "first-home" }],
    ];
    for (const [query, fields] of cases) {
      await test.step(query, async () => {
        const { status, body } = await fromApi<{ errors: Record<string, string[]> }>(`/comparisons?${query}`);
        expect(status).toBe(400);
        expect(Object.keys(body.errors).sort()).toEqual(Object.keys(fields).sort());
        await opened(page, query, "invalid");
        for (const [parameter, field] of Object.entries(fields)) {
          await expect(page.locator(`#${field}-error`)).toContainText(body.errors[parameter]?.[0] ?? "-");
          await expect(page.locator(`[data-errors] a[href="#${field}"]`)).toBeVisible();
        }
      });
    }

    // An owner who gives no price: the API says so under the field.
    await page.goto("/fr/");
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
    await editHousehold(page);
    await page.locator("label[for='tenure-choice-2']").click();
    await page.getByRole("button", { name: "Comparer", exact: true }).click();
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "invalid");
    await expect(page.locator("[data-errors]")).toBeFocused();
    expect(new URL(page.url()).search).toBe("?year=2026&income=55000&ottawaHomePrice=&gatineauHomePrice=&firstHome=false");
    await expect(page.locator("#home-price-ottawa-error")).toContainText("Ce champ est vide");
  });
});

test("opens the detail of a line: its trace on each side, its assumptions and its sources with the values read", async ({ page }) => {
  const archetypes = await archetypesOf(page);
  const navetteur = archetypes.find((archetype) => archetype.code === "navetteur") ?? archetypes[0];
  if (navetteur === undefined) {
    throw new Error("No archetype.");
  }
  const { body } = await fromApi<Comparison>(`/comparisons?${navetteur.query}`);
  await opened(page, navetteur.query);

  // A click on a line unfolds its detail under it, and folds the one open before (task 5.26).
  for (const line of body.lines) {
    const button = page.locator(`[data-line="${line.id}"]`);
    await button.click();
    await expect(button).toHaveAttribute("aria-expanded", "true");
    await expect(button).toBeFocused();
    await expect(page.locator('[data-line][aria-expanded="true"]')).toHaveCount(1);
    const detail = page.locator(`#detail-${line.id}`);
    await expect(detail).toBeVisible();
    const own = body.assumptions.filter((assumption) => assumption.lines?.includes(line.id) === true);
    await expect(detail.locator("[data-line-assumptions] li")).toHaveCount(Math.max(own.length, 1));
    await expect(detail.locator(".sources tbody > tr")).toHaveCount(line.sources.length);
    await expect(detail.locator(".citations li")).toHaveCount(line.sources.reduce((count, source) => count + source.citations.length, 0));
    await expect(detail.locator("[data-trace='ottawa'] [data-step]").last()).toHaveAttribute("data-step", line.trace.ottawa.at(-1)?.lineId ?? "");
  }
  const last = body.lines.at(-1)?.id ?? "";
  await page.locator(`[data-line="${last}"]`).click();
  await expect(page.locator(`#detail-${last}`)).toBeHidden();

  // Its calculation, its sources and its assumptions in tabs, the arrows moving from one to the next.
  await page.locator("[data-line='taxes-and-contributions']").click();
  await page.locator("#tab-taxes-and-contributions-calc").focus();
  await page.keyboard.press("ArrowRight");
  await expect(page.locator("#tab-taxes-and-contributions-sources")).toBeFocused();
  await expect(page.locator("#tab-taxes-and-contributions-sources")).toHaveAttribute("aria-selected", "true");
  await expect(page.locator("#panel-taxes-and-contributions-sources")).toBeVisible();
  await expect(page.locator("#panel-taxes-and-contributions-calc")).toBeHidden();
  await page.keyboard.press("ArrowLeft");
  await expect(page.locator("#panel-taxes-and-contributions-calc")).toBeVisible();
  await page.locator("[data-action='trace']").click();
  const taxes = body.lines.find((line) => line.id === "taxes-and-contributions");
  await expect(page.locator("#detail-taxes-and-contributions [data-trace='gatineau'] [data-step]")).toHaveCount(taxes?.trace.gatineau.length ?? 0);
  await expect(page.locator("#detail-taxes-and-contributions [data-trace='ottawa'] [data-step]")).toHaveCount(taxes?.trace.ottawa.length ?? 0);
});

test("shows a bar of the verdict in the margin once the verdict scrolls out, which opens the form over the result (tasks 5.26 and 5.27)", async ({ page }) => {
  const archetypes = await archetypesOf(page);
  const first = archetypes[0];
  if (first === undefined) {
    throw new Error("No archetype.");
  }
  await opened(page, first.query);
  const mini = page.locator("[data-mini]");
  await expect(mini).toBeHidden();
  await page.locator("[data-remaining-row]").evaluate((row) => row.scrollIntoView({ block: "start" }));
  await expect(mini).toBeVisible();
  // The page keeps the height of the bar free at its foot, so that the keyboard focus never hides under it.
  const height = await mini.evaluate((bar) => (bar as HTMLElement).offsetHeight);
  await expect.poll(() => page.evaluate(() => getComputedStyle(document.documentElement).scrollPaddingBottom)).toBe(`${height}px`);
  const scrolled = await page.evaluate(() => window.scrollY);
  await page.locator("[data-mini-edit]").click();
  await expect(page.locator("[data-simulator]")).toHaveAttribute("data-panel", "modal");
  await expect(page.locator("#foyer-titre")).toBeFocused();
  // The modal opens where the person reads: the page under it does not move.
  expect(await page.evaluate(() => window.scrollY)).toBe(scrolled);
});

test("opens the form as a modal over the result, which a household compared or Échap closes (tasks 5.27 and 5.29)", async ({ page }) => {
  const archetypes = await archetypesOf(page);
  const first = archetypes[0];
  if (first === undefined) {
    throw new Error("No archetype.");
  }
  const simulator = page.locator("[data-simulator]");
  const dialog = page.getByRole("dialog", { name: "Votre foyer" });
  const income = new URLSearchParams(first.query).get("income") ?? "";

  // Without household too, the form is not in the page (task 5.29): the result takes the whole width, and « Modifier le foyer »
  // opens the form over it.
  await page.goto("/fr/");
  await expect(simulator).toHaveAttribute("data-state", "ready");
  await expect(simulator).toHaveAttribute("data-panel", "closed");
  await expect(dialog).toBeHidden();
  const widths = await page.locator(".sim-layout").evaluate((layout) => {
    const style = getComputedStyle(layout);
    const content = layout.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight);
    return { content, result: layout.querySelector(".sim-result-col")?.getBoundingClientRect().width ?? 0 };
  });
  expect(widths.result).toBeCloseTo(widths.content, 0);
  await editHousehold(page);
  await expect(dialog).toBeVisible();
  expect(await page.locator("#foyer").evaluate((element) => element.matches(":modal"))).toBe(true);
  await page.keyboard.press("Escape");
  await expect(simulator).toHaveAttribute("data-panel", "closed");

  // With one, « Modifier le foyer » opens it over the result, the page under it inert.
  await opened(page, first.query);
  await expect(dialog).toBeHidden();
  await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
  await expect(simulator).toHaveAttribute("data-panel", "modal");
  await expect(dialog).toBeVisible();
  expect(await page.locator("#foyer").evaluate((element) => element.matches(":modal"))).toBe(true);
  await expect(page.getByRole("button", { name: "Comparer", exact: true })).toBeInViewport();

  // Échap closes it and drops what was changed without comparing it.
  await page.locator("#income-0").fill("12345");
  await page.keyboard.press("Escape");
  await expect(simulator).toHaveAttribute("data-panel", "closed");
  await expect(dialog).toBeHidden();
  await expect(page.getByRole("button", { name: "Modifier le foyer", exact: true })).toBeFocused();
  await expect(page.locator("#income-0")).toHaveValue(income);
  expect(new URL(page.url()).search).toBe(`?${first.query}`);

  // Fermer closes it too.
  await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
  await page.getByRole("button", { name: "Fermer", exact: true }).click();
  await expect(simulator).toHaveAttribute("data-panel", "closed");

  // A household compared closes it, and the result takes the focus.
  await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
  await page.locator("#income-0").fill("64000");
  await page.getByRole("button", { name: "Comparer", exact: true }).click();
  await expect(page).toHaveURL(/income=64000/);
  await expect(simulator).toHaveAttribute("data-state", "ready");
  await expect(simulator).toHaveAttribute("data-panel", "closed");
  await expect(page.locator("#resultat")).toBeFocused();
  await expect(page.locator("#income-0")).toHaveValue("64000");

  // A 400 keeps it open on its errors.
  await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
  await page.locator("#income-0").fill("");
  await page.getByRole("button", { name: "Comparer", exact: true }).click();
  await expect(simulator).toHaveAttribute("data-state", "invalid");
  await expect(simulator).toHaveAttribute("data-panel", "modal");
  await expect(page.locator("[data-errors]")).toBeFocused();
});

test("says under the result what « À confirmer » means when a line has it, as the island renders it, and leads to the method (task 5.13)", async ({ page }) => {
  const archetypes = await archetypesOf(page);
  let shown: string | undefined;
  for (const archetype of archetypes) {
    const { body } = await fromApi<Comparison>(`/comparisons?${archetype.query}`);
    const toConfirm = body.lines.some((line) => line.confidence.level === "to-confirm");
    await opened(page, archetype.query);
    await expect(page.locator("[data-result] [data-to-confirm]"), archetype.code).toHaveCount(toConfirm ? 1 : 0);
    if (toConfirm) {
      await expect(page.locator("[data-result] [data-to-confirm]")).toContainText(fr.simulator.result.toConfirmLink);
      shown ??= archetype.query;
    }
  }
  expect(shown, "an archetype with a line to confirm").toBeDefined();
  await opened(page, shown ?? "");
  const link = page.locator("[data-result] [data-to-confirm] a");
  await expect(link).toHaveAttribute("href", toConfirmHref("fr"));
  await link.focus();
  await page.keyboard.press("Enter");
  await expect(page).toHaveURL(new RegExp(`${toConfirmHref("fr")}$`));
  await expect(page.locator(`#${toConfirmAnchor}`)).toBeInViewport();
});

test.describe("accessibility (axe)", () => {
  const scan = async (page: Page): Promise<void> => {
    const results = await new AxeBuilder({ page }).withTags(["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22aa"]).analyze();
    expect(results.violations.map((violation) => `${violation.id}: ${violation.nodes.map((node) => node.target.join(" ")).join(", ")}`)).toEqual([]);
  };

  test("the page with the default archetype, its detail and its values read open", async ({ page }) => {
    await page.goto("/fr/");
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
    await page.locator("[data-line]").first().click();
    await page.locator(".gl-detail:not([hidden]) details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
    await page.locator("[data-line-detail]:not([hidden]) [data-tab='sources']").click();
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

  test("the latest simulations of the person (task 5.25)", async ({ page }) => {
    await page.goto("/fr/");
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-state", "ready");
    await editHousehold(page);
    await page.getByRole("button", { name: "Comparer", exact: true }).click();
    await expect(page.locator("[data-recent]")).toHaveCount(1);
    await scan(page);
  });

  test("an owner, its purchase apart open, and the errors of a 400 of the house (task 5.21)", async ({ page }) => {
    await opened(page, "year=2026&income=55000&workplace=ottawa&ottawaHomePrice=400000&gatineauHomePrice=500000&firstHome=true");
    await page.locator("[data-line='property-tax']").click();
    await page.locator("#achat details").evaluateAll((all) => all.forEach((details) => details.setAttribute("open", "")));
    await scan(page);
    await opened(page, "year=2026&income=55000&ottawaHomePrice=49999&gatineauHomePrice=500000&firstHome=oui", "invalid");
    await scan(page);
  });

  test("the form open as a modal over the result (task 5.27)", async ({ page }) => {
    const archetypes = await archetypesOf(page);
    await opened(page, archetypes[0]?.query ?? "");
    await page.getByRole("button", { name: "Modifier le foyer", exact: true }).click();
    await expect(page.locator("[data-simulator]")).toHaveAttribute("data-panel", "modal");
    await scan(page);
  });
});
