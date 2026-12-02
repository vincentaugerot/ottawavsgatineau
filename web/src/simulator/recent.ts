// The latest simulations of a person (task 5.25): the households that the person compared with the button Comparer, kept in their
// browser alone (localStorage), never sent anywhere, so that a click compares the same household again. Each entry keeps the query
// of GET /comparisons, a short description of the household written from the response, and the instant of the comparison: never
// an amount that the API computed, since a click asks the API again, with the data and the levels of the day (D7).
import type { Schemas } from "../api/client.ts";
import { formatDate, formatMoney, formatNumber, formatTime, siteTimeZone } from "../format/canadian.ts";
import { normalizeQuery } from "./household.ts";
import { escapeHtml as esc, fill, type SimulatorContext } from "./render.ts";

type Comparison = Schemas["ComparisonDto"];

/** One simulation kept: its query, its description, and the instant of its comparison (ISO 8601, UTC). */
export interface RecentSimulation {
  readonly query: string;
  readonly label: string;
  readonly savedAt: string;
}

/** How many simulations the browser keeps, the latest first. */
export const recentLimit = 5;

/** The key of the list in the storage of the browser; a new shape of the list takes a new version. */
export const recentStorageKey = "ottawavsgatineau.simulations.v1";

/** What the list needs of the storage of the browser, so that a test gives its own. */
export type RecentStorage = Pick<Storage, "getItem" | "setItem" | "removeItem">;

/** The storage of the browser, or undefined where the browser refuses it (storage disabled, some private modes). */
export function browserStorage(): RecentStorage | undefined {
  try {
    const storage = window.localStorage;
    return storage ?? undefined;
  } catch {
    return undefined;
  }
}

function isSimulation(value: unknown): value is RecentSimulation {
  if (typeof value !== "object" || value === null) {
    return false;
  }
  const { query, label, savedAt } = value as Record<string, unknown>;
  return typeof query === "string" && query !== "" && typeof label === "string" && typeof savedAt === "string" && !Number.isNaN(Date.parse(savedAt));
}

/** The simulations kept, the latest first; whatever the storage holds that is not one is left out, and nothing at all without it. */
export function readRecent(storage: RecentStorage | undefined): RecentSimulation[] {
  if (storage === undefined) {
    return [];
  }
  try {
    const value: unknown = JSON.parse(storage.getItem(recentStorageKey) ?? "[]");
    return Array.isArray(value) ? value.filter(isSimulation).slice(0, recentLimit) : [];
  } catch {
    return [];
  }
}

/** Keeps the list; a storage that is full or refused keeps nothing, and the simulator goes on. */
export function writeRecent(storage: RecentStorage | undefined, simulations: readonly RecentSimulation[]): void {
  try {
    if (simulations.length === 0) {
      storage?.removeItem(recentStorageKey);
    } else {
      storage?.setItem(recentStorageKey, JSON.stringify(simulations));
    }
  } catch {
    // Nothing to keep: the list stays the one of this page.
  }
}

/** The list with a simulation on top: the same household, whatever the order of its parameters, moves up instead of showing twice. */
export function withRecent(simulations: readonly RecentSimulation[], simulation: RecentSimulation): RecentSimulation[] {
  const key = normalizeQuery(simulation.query);
  return [simulation, ...simulations.filter((other) => normalizeQuery(other.query) !== key)].slice(0, recentLimit);
}

/** The household of a response, in a few words: its adults and their incomes, its children, its dwelling and its cars. */
export function recentLabel(response: Comparison, context: SimulatorContext): string {
  const t = context.t.recent;
  const incomes = response.adults.map((adult) => formatMoney(adult.employmentIncome, { cents: false }));
  const parts = [
    response.adults.length > 1 ? fill(t.couple, { first: incomes[0] ?? "", second: incomes[1] ?? "" }) : fill(t.single, { income: incomes[0] ?? "" }),
  ];
  if (response.children.length > 0) {
    parts.push(fill(response.children.length === 1 ? t.child : t.children, { n: formatNumber(response.children.length) }));
  }
  if (response.dwelling) {
    const bedrooms = (context.t.bedrooms as Readonly<Record<string, string>>)[response.dwelling.bedrooms] ?? response.dwelling.bedrooms;
    parts.push(fill(t.tenant, { bedrooms: bedrooms.toLocaleLowerCase("fr-CA") }));
  }
  if (response.home) {
    parts.push(t.owner);
  }
  const cars = response.cars?.length ?? 0;
  if (cars > 0) {
    parts.push(fill(cars === 1 ? t.car : t.cars, { n: formatNumber(cars) }));
  }
  return parts.join(t.separator);
}

// The day of an instant in Ottawa, as an ISO date.
function dayOf(instant: string): string {
  return new Intl.DateTimeFormat("en-CA", { timeZone: siteTimeZone, year: "numeric", month: "2-digit", day: "2-digit" }).format(new Date(instant));
}

/** When a simulation was compared: « le 2 décembre 2026 à 18 h 42 ». */
export function recentWhen(simulation: RecentSimulation, context: SimulatorContext): string {
  return fill(context.t.recent.when, { date: formatDate(dayOf(simulation.savedAt)), time: formatTime(simulation.savedAt) });
}

/** The items of the list: a button each, which compares its household again; the household of the page is pressed. */
export function renderRecent(simulations: readonly RecentSimulation[], context: SimulatorContext, query: string): string {
  const current = normalizeQuery(query);
  return simulations
    .map(
      (simulation) =>
        `<li><button type="button" class="recent-item" data-recent="${esc(simulation.query)}" aria-pressed="${normalizeQuery(simulation.query) === current}"><span class="recent-label">${esc(simulation.label)}</span> <span class="recent-when">${esc(recentWhen(simulation, context))}</span></button></li>`,
    )
    .join("");
}
