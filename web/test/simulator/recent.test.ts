import { describe, expect, it } from "vitest";
import { formatMoney } from "../../src/format/canadian.ts";
import {
  readRecent,
  recentLabel,
  recentLimit,
  recentStorageKey,
  recentWhen,
  renderRecent,
  withRecent,
  writeRecent,
  type RecentSimulation,
  type RecentStorage,
} from "../../src/simulator/recent.ts";
import { context, ownerResponse, query, response } from "../fixtures/comparison.ts";

/** A storage of the browser in memory, or one that refuses every write, as a full storage does. */
class MemoryStorage implements RecentStorage {
  readonly items = new Map<string, string>();
  private readonly refuses: boolean;
  constructor(refuses = false) {
    this.refuses = refuses;
  }
  getItem(key: string): string | null {
    return this.items.get(key) ?? null;
  }
  setItem(key: string, value: string): void {
    if (this.refuses) {
      throw new DOMException("The quota has been exceeded.", "QuotaExceededError");
    }
    this.items.set(key, value);
  }
  removeItem(key: string): void {
    this.items.delete(key);
  }
}

const simulation = (income: number, savedAt = "2026-12-02T23:42:00.000Z"): RecentSimulation => ({
  query: `year=2026&income=${income}`,
  label: `Une personne, ${income}`,
  savedAt,
});

describe("the latest simulations kept in the browser", () => {
  it("are none without a storage, or with a storage that holds none or something else", () => {
    expect(readRecent(undefined)).toEqual([]);
    const storage = new MemoryStorage();
    expect(readRecent(storage)).toEqual([]);
    storage.items.set(recentStorageKey, "{not json");
    expect(readRecent(storage)).toEqual([]);
    storage.items.set(recentStorageKey, JSON.stringify({ query: "income=1" }));
    expect(readRecent(storage)).toEqual([]);
  });

  it("leave out what is not a simulation, and keep no more than the limit", () => {
    const storage = new MemoryStorage();
    const kept = [1, 2, 3, 4, 5, 6].map((income) => simulation(income * 10000));
    storage.items.set(
      recentStorageKey,
      JSON.stringify([{ query: "", label: "vide", savedAt: kept[0]?.savedAt }, { query: "income=1", label: "sans date", savedAt: "hier" }, 42, ...kept]),
    );
    expect(readRecent(storage)).toEqual(kept.slice(0, recentLimit));
  });

  it("are written, read back, and removed from the storage once empty", () => {
    const storage = new MemoryStorage();
    const list = [simulation(55000), simulation(42000)];
    writeRecent(storage, list);
    expect(readRecent(storage)).toEqual(list);
    writeRecent(storage, []);
    expect(storage.items.has(recentStorageKey)).toBe(false);
  });

  it("let the simulator go on when the storage refuses to keep them", () => {
    expect(() => writeRecent(new MemoryStorage(true), [simulation(55000)])).not.toThrow();
    expect(() => writeRecent(undefined, [simulation(55000)])).not.toThrow();
  });

  it("put the latest on top, move a household compared again up instead of showing it twice, and keep five", () => {
    const list = [1, 2, 3, 4, 5].reduce<RecentSimulation[]>((kept, income) => withRecent(kept, simulation(income * 10000)), []);
    expect(list.map((item) => item.query)).toEqual([50000, 40000, 30000, 20000, 10000].map((income) => `year=2026&income=${income}`));

    // The same household, its parameters in another order.
    const again = withRecent(list, { query: "income=30000&year=2026", label: "de nouveau", savedAt: "2026-12-03T14:00:00.000Z" });
    expect(again).toHaveLength(recentLimit);
    expect(again[0]).toEqual({ query: "income=30000&year=2026", label: "de nouveau", savedAt: "2026-12-03T14:00:00.000Z" });
    expect(again.filter((item) => item.query.includes("income=30000"))).toHaveLength(1);

    const sixth = withRecent(list, simulation(60000));
    expect(sixth).toHaveLength(recentLimit);
    expect(sixth[0]?.query).toBe("year=2026&income=60000");
    expect(sixth.some((item) => item.query === "year=2026&income=10000")).toBe(false);
  });
});

describe("what the list shows of a simulation", () => {
  it("describes the household from the response, in a few words, and never an amount that the API computed", () => {
    expect(recentLabel(response, context)).toBe(`Une personne, ${formatMoney(55000, { cents: false })} · 1 enfant · locataire, une chambre · 1 auto`);
    const couple = { ...ownerResponse, adults: [response.adults[0], { ...response.adults[0], number: 2, employmentIncome: 42000 }], children: [], cars: [] };
    expect(recentLabel(couple as typeof response, context)).toBe(
      `Un couple, ${formatMoney(55000, { cents: false })} et ${formatMoney(42000, { cents: false })} · propriétaire`,
    );
  });

  it("says when it was compared, in Ottawa", () => {
    expect(recentWhen(simulation(55000, "2026-12-02T23:42:00.000Z"), context)).toBe("le 2 décembre 2026 à 18 h 42");
    // Past midnight in UTC, still the evening before in Ottawa.
    expect(recentWhen(simulation(55000, "2026-12-03T03:00:00.000Z"), context)).toBe("le 2 décembre 2026 à 22 h");
  });

  it("is a button that compares its household again, its texts escaped, the household of the page pressed", () => {
    const list = [{ ...simulation(55000), query, label: "Une <personne>" }, simulation(42000)];
    const html = renderRecent(list, context, "heatingIncluded=true&year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom");
    expect([...html.matchAll(/data-recent="([^"]+)"/g)].map((match) => match[1])).toEqual([query.replaceAll("&", "&#38;"), "year=2026&#38;income=42000"]);
    expect([...html.matchAll(/aria-pressed="(true|false)"/g)].map((match) => match[1])).toEqual(["true", "false"]);
    expect(html).toContain('<span class="recent-label">Une &#60;personne&#62;</span>');
    expect(renderRecent([], context, query)).toBe("");
  });
});
