import { describe, expect, it } from "vitest";
import type { Schemas } from "../../src/api/client.ts";
import { cashFlow, checkPostes, posteOf, postes, purchase, withoutAdult } from "../../src/method/postes.ts";
import { response, step } from "../fixtures/comparison.ts";

type Comparison = Schemas["ComparisonDto"];
type Line = Comparison["lines"][number];

/** A line item whose trace has one step on each side. */
function line(id: string, lineId: string): Line {
  return { ...response.lines[0]!, id, label: `Poste ${id}`, trace: { ottawa: [step(lineId, 1)], gatineau: [step(lineId, 2)] } };
}

/** A comparison with every line item of the table, each with a step of its own. */
const complete: Comparison = {
  ...response,
  lines: [
    line("taxes-and-contributions", "adult-2.federal.net-tax"),
    line("childcare", "childcare.total"),
    line("benefits", "benefits.total"),
    line("rent", "housing.rent"),
    line("property-tax", "property.total"),
    line("electricity-and-heating", "natural-gas.total"),
    line("sales-tax", "sales-tax.total"),
    line("car", "car.total"),
    line("transit", "adult-1.transit.total"),
  ],
  purchase: line(purchase, "purchase.total"),
};

describe("the line items of the lines of a case", () => {
  it("are named by the prefixes of the line identifiers, the adult of a couple left out", () => {
    expect(withoutAdult("adult-2.federal.net-tax")).toBe("federal.net-tax");
    expect(posteOf("adult-2.federal.net-tax")).toBe("taxes-and-contributions");
    expect(posteOf("total.taxes-and-contributions")).toBe("taxes-and-contributions");
    expect(posteOf("qpip.premium")).toBe("taxes-and-contributions");
    expect(posteOf("childcare.quebec-credit.rate")).toBe("childcare");
    expect(posteOf("benefits.total")).toBe("benefits");
    expect(posteOf("housing.rent")).toBe("rent");
    expect(posteOf("housing.energy")).toBe("electricity-and-heating");
    expect(posteOf("electricity.total")).toBe("electricity-and-heating");
    expect(posteOf("natural-gas.delivery")).toBe("electricity-and-heating");
    expect(posteOf("sales-tax.basket.general")).toBe("sales-tax");
    expect(posteOf("car.insurance")).toBe("car");
    expect(posteOf("adult-1.transit.total")).toBe("transit");
    expect(posteOf("withholding.federal")).toBe(cashFlow);
    expect(posteOf("adult-1.settlement.quebec-balance")).toBe(cashFlow);
    expect(posteOf("instalments.quebec")).toBe(cashFlow);
    expect(posteOf("property.water.consumption-charges")).toBe("property-tax");
    expect(posteOf("purchase.first-home-refund")).toBe(purchase);
  });

  it("never match a prefix that is only the start of a word", () => {
    expect(posteOf("eidolon.total")).toBeUndefined();
    expect(posteOf("housing")).toBeUndefined();
    expect(posteOf("cars.total")).toBeUndefined();
  });

  it("are those of the calculation, then the cash flow and the purchase of the house", () => {
    expect(postes).toEqual(["taxes-and-contributions", "childcare", "benefits", "rent", "property-tax", "electricity-and-heating", "sales-tax", "car", "transit", cashFlow, purchase]);
  });
});

describe("the check of the table against the API", () => {
  it("names each line item as the API does", () => {
    const labels = checkPostes([complete, response]);
    expect([...labels.keys()]).toEqual(postes.filter((poste) => poste !== cashFlow));
    expect(labels.get("rent")).toBe("Poste rent");
    expect(labels.get(purchase)).toBe("Poste purchase");
  });

  it("stops on a line item of the API that the table does not have", () => {
    expect(() => checkPostes([{ ...complete, lines: [...complete.lines, line("pets", "pets.food")] }])).toThrow(/« pets » has no prefixes/);
  });

  it("stops on a step that falls under another line item", () => {
    expect(() => checkPostes([{ ...complete, lines: [line("rent", "housing.energy"), ...complete.lines.slice(1)] }])).toThrow(/« housing.energy » of the line item « rent » falls under « electricity-and-heating »/);
    expect(() => checkPostes([{ ...complete, cashFlows: [{ ...response.cashFlows[0]!, trace: [step("federal.net-tax", 1)] }] }])).toThrow(/of a cash flow falls under « taxes-and-contributions »/);
    expect(() => checkPostes([{ ...complete, purchase: line(purchase, "property.total") }])).toThrow(/« property.total » of the purchase falls under « property-tax »/);
  });

  it("stops on a purchase that is not the line item of the table", () => {
    expect(() => checkPostes([{ ...complete, purchase: line("home", "purchase.total") }])).toThrow(/the line item « home », not « purchase »/);
  });

  it("stops when no comparison names a line item of the table", () => {
    expect(() => checkPostes([{ ...complete, lines: complete.lines.filter((item) => item.id !== "car") }])).toThrow(/line item « car »/);
    expect(() => checkPostes([{ ...complete, purchase: null }])).toThrow(/line item « purchase »/);
  });
});
