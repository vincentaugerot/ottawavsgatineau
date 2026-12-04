import { describe, expect, it } from "vitest";
import {
  childToken,
  errorsOf,
  fieldOf,
  newAdult,
  newChild,
  normalizeQuery,
  parseHousehold,
  serializeHousehold,
  tenureOf,
  withTenure,
  type HouseholdState,
} from "../../src/simulator/household.ts";

// The queries of the eight household archetypes of 2026, as GET /comparisons/archetypes writes them (tasks 4.2, 5.21 and 5.28).
const archetypes = [
  "year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=true",
  "year=2026&income=55000&secondIncome=55000&bedrooms=two-bedrooms&heatingIncluded=false&car=15000",
  "year=2026&income=85000&secondIncome=55000&child=2,5&bedrooms=two-bedrooms&heatingIncluded=false&car=15000",
  "year=2026&income=85000&secondIncome=55000&child=1,5&child=3,5&bedrooms=three-bedrooms-or-more&heatingIncluded=false&car=15000&car=8000",
  "year=2026&income=85000&secondIncome=55000&child=2,5&child=7&child=9&bedrooms=three-bedrooms-or-more&heatingIncluded=false&car=15000&car=8000",
  "year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2",
  "year=2026&income=55000&workplace=gatineau&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2",
  "year=2026&income=120000&secondIncome=0&child=7&car=15000&ottawaHomePrice=750000&gatineauHomePrice=475000&firstHome=false",
];

describe("the query of a household", () => {
  it.each(archetypes)("reads and writes back the query of an archetype, parameter for parameter: %s", (query) => {
    expect(serializeHousehold(parseHousehold(query))).toBe(query);
    expect(serializeHousehold(parseHousehold(`?${query}`))).toBe(query);
  });

  it("reads every parameter into the form", () => {
    const household = parseHousehold(
      "year=2026&income=85000&workplace=ottawa&secondIncome=42000.50&secondWorkplace=gatineau&child=1,5&child=3,4,54.50&child=9&bedrooms=studio&ottawaNeighbourhood=kanata&gatineauNeighbourhood=hull&heatingIncluded=false&car=15000&car=8000&transitTeleworkDays=2&secondTransitTeleworkDays=0",
    );

    expect(household.year).toBe("2026");
    expect(household.adults).toEqual([
      { income: "85000", workplace: "ottawa", transit: true, telework: "2" },
      { income: "42000.50", workplace: "gatineau", transit: true, telework: "0" },
    ]);
    expect(household.children).toEqual([
      { age: "1", care: true, days: "5", subsidized: true, rate: "", extra: "" },
      { age: "3", care: true, days: "4", subsidized: false, rate: "54.50", extra: "" },
      { age: "9", care: false, days: "5", subsidized: true, rate: "", extra: "" },
    ]);
    expect(household.bedrooms).toBe("studio");
    expect(household.ottawaNeighbourhood).toBe("kanata");
    expect(household.gatineauNeighbourhood).toBe("hull");
    expect(household.heatingIncluded).toBe("false");
    expect(household.cars).toEqual(["15000", "8000"]);
  });

  it("writes the parameters in the order of the API, whatever the order of the address", () => {
    expect(normalizeQuery("car=9000&income=30000&heatingIncluded=true&bedrooms=studio&year=2026&child=4")).toBe(
      "year=2026&income=30000&child=4&bedrooms=studio&heatingIncluded=true&car=9000",
    );
  });

  it("keeps every value as written, so that the API answers what it refuses under its field", () => {
    const query = "year=2026&income=abc&secondIncome=&child=8,5&child=3,5,54,9&ottawaNeighbourhood=kanata&heatingIncluded=oui&car=0&transitTeleworkDays=7";
    const household = parseHousehold(query);

    expect(household.adults[0].workplace).toBe("");
    expect(household.adults[0].transit).toBe(true);
    expect(household.children[1]?.extra).toBe("9");
    expect(serializeHousehold(household)).toBe(query);
  });

  it("writes a household changed in its form", () => {
    const household: HouseholdState = {
      ...parseHousehold(archetypes[0] ?? ""),
      adults: [newAdult(), { ...newAdult(), income: "42000" }],
      children: [{ ...newChild(), age: "2", care: true, days: "3", subsidized: false, rate: "54.50" }],
      cars: ["12000"],
    };

    expect(serializeHousehold(household)).toBe("year=2026&income=&secondIncome=42000&child=2,3,54.50&bedrooms=one-bedroom&heatingIncluded=true&car=12000");
  });

  it("writes a child by its age, its days of care, then the daily rate of a place that is not subsidized", () => {
    expect(childToken({ ...newChild(), age: "4" })).toBe("4");
    expect(childToken({ ...newChild(), age: "4", care: true })).toBe("4,5");
    expect(childToken({ ...newChild(), age: "4", care: true, days: "2", subsidized: false, rate: "60" })).toBe("4,2,60");
    expect(childToken({ ...newChild(), age: "4", care: false, subsidized: false, rate: "60" })).toBe("4");
  });

  it("encodes what a query string cannot hold, and keeps the commas of a child", () => {
    const household = { ...parseHousehold("year=2026&income=1"), ottawaNeighbourhood: "a b&c" };
    expect(serializeHousehold(household)).toBe("year=2026&income=1&ottawaNeighbourhood=a%20b%26c");
    expect(parseHousehold(serializeHousehold(household)).ottawaNeighbourhood).toBe("a b&c");
  });
});

describe("the dwelling of a household, rented or owned (task 5.21)", () => {
  const tenant = parseHousehold(archetypes[0] ?? "");
  const owner = parseHousehold(archetypes.find((query) => query.includes("HomePrice")) ?? "");
  const none = parseHousehold("year=2026&income=55000&car=15000");

  it("reads how the household lives from the parameters of its address", () => {
    expect(tenureOf(tenant)).toBe("tenant");
    expect(tenureOf(owner)).toBe("owner");
    expect(tenureOf(none)).toBe("");
    expect(tenureOf(parseHousehold("year=2026&income=1&ottawaHomePrice=500000"))).toBe("owner");
    expect(tenureOf(parseHousehold("year=2026&income=1&bedrooms=studio&ottawaHomePrice=500000&gatineauHomePrice=500000"))).toBe("owner");
    expect(owner.ottawaHomePrice).toBe("750000");
    expect(owner.gatineauHomePrice).toBe("475000");
    expect(owner.firstHome).toBe("false");
  });

  it("writes the house last, in the order of QueryOf, each value as written and only those the address gives", () => {
    expect(serializeHousehold({ ...owner, ottawaHomePrice: "7 5", firstHome: "oui" })).toBe(
      "year=2026&income=120000&secondIncome=0&child=7&car=15000&ottawaHomePrice=7%205&gatineauHomePrice=475000&firstHome=oui",
    );
    expect(normalizeQuery("year=2026&income=1&ottawaHomePrice=500000")).toBe("year=2026&income=1&ottawaHomePrice=500000");
    expect(normalizeQuery("firstHome=true&gatineauHomePrice=2&year=2026&income=1&ottawaHomePrice=1")).toBe(
      "year=2026&income=1&ottawaHomePrice=1&gatineauHomePrice=2&firstHome=true",
    );
  });

  it("becomes an owner with two empty prices and no first home, and drops the rented dwelling", () => {
    const bought = withTenure(tenant, "owner");
    expect(serializeHousehold(bought)).toBe("year=2026&income=55000&ottawaHomePrice=&gatineauHomePrice=&firstHome=false");
    expect(tenureOf(bought)).toBe("owner");
  });

  it("becomes a tenant of one bedroom, heating not included, and drops the house", () => {
    expect(serializeHousehold(withTenure(owner, "tenant"))).toBe("year=2026&income=120000&secondIncome=0&child=7&bedrooms=one-bedroom&heatingIncluded=false&car=15000");
    expect(serializeHousehold(withTenure(none, "tenant"))).toBe("year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=false&car=15000");
  });

  it("counts no dwelling at all, and keeps the household that already lives as chosen", () => {
    expect(serializeHousehold(withTenure(owner, ""))).toBe("year=2026&income=120000&secondIncome=0&child=7&car=15000");
    expect(serializeHousehold(withTenure(tenant, ""))).toBe("year=2026&income=55000");
    expect(withTenure(owner, "owner")).toBe(owner);
    expect(withTenure(tenant, "tenant")).toBe(tenant);
  });

  it("leaves one dwelling of an address that gives both, once a person chooses", () => {
    const both = parseHousehold("year=2026&income=1&bedrooms=studio&heatingIncluded=true&ottawaHomePrice=500000&gatineauHomePrice=500000");
    expect(serializeHousehold(withTenure(both, "owner"))).toBe("year=2026&income=1&ottawaHomePrice=500000&gatineauHomePrice=500000&firstHome=false");
    expect(serializeHousehold(withTenure(both, "tenant"))).toBe("year=2026&income=1&bedrooms=studio&heatingIncluded=false");
  });
});

describe("the field of each parameter of a 400", () => {
  it("names the field under which its message shows", () => {
    expect(fieldOf("income")).toBe("income-0");
    expect(fieldOf("secondIncome")).toBe("income-1");
    expect(fieldOf("secondTransitTeleworkDays")).toBe("telework-1");
    expect(fieldOf("child[2]")).toBe("child-2");
    expect(fieldOf("car[0]")).toBe("car-0");
    expect(fieldOf("child")).toBe("children");
    expect(fieldOf("gatineauNeighbourhood")).toBe("neighbourhood-gatineau");
    expect(fieldOf("ottawaHomePrice")).toBe("home-price-ottawa");
    expect(fieldOf("gatineauHomePrice")).toBe("home-price-gatineau");
    expect(fieldOf("firstHome")).toBe("first-home");
    expect(fieldOf("year")).toBeUndefined();
  });

  it("gathers the messages of a field", () => {
    const errors = { "child[1]": ["Trop vieux."], income: ["Vide.", "Encore."], car: ["Trop d'autos."] };
    expect(errorsOf(errors, "income-0")).toEqual(["Vide.", "Encore."]);
    expect(errorsOf(errors, "child-1")).toEqual(["Trop vieux."]);
    expect(errorsOf(errors, "cars")).toEqual(["Trop d'autos."]);
    expect(errorsOf(errors, "income-1")).toEqual([]);
  });
});
