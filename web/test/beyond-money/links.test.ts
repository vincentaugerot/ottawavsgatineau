import { describe, expect, it } from "vitest";
import { assumptionPoints, beyondMoneyLinks } from "../../src/beyond-money/links.ts";
import type { BeyondMoneyPoint } from "../../src/beyond-money/data.ts";
import { beyondMoneyPointHref, pathOf } from "../../src/i18n/index.ts";

/** A point of each identifier of the table, as the API would serve it, its title named after it. */
const served: BeyondMoneyPoint[] = [...new Set(Object.values(assumptionPoints))].map((id) => ({ id, title: `Titre ${id}`, recordedOn: "2026-11-27", newcomer: "" }));

describe("the links of the assumptions to the points beyond money", () => {
  it("lead each assumption of the table to its point, its title from the API and its anchor on the page of its language", () => {
    for (const locale of ["fr", "en"] as const) {
      const links = beyondMoneyLinks(served, locale);
      expect(Object.keys(links).sort()).toEqual(Object.keys(assumptionPoints).sort());
      for (const [assumption, point] of Object.entries(assumptionPoints)) {
        expect(links[assumption]).toEqual({ point, title: `Titre ${point}`, href: `${pathOf("beyondMoney", locale)}#${point}` });
      }
    }
    expect(beyondMoneyPointHref("rent-increases", "fr")).toBe("/fr/au-dela-de-l-argent/#rent-increases");
  });

  it("lead the assumptions that the task names: the rent of the SCHL, the car insurance, the childcare", () => {
    expect(assumptionPoints["housing.rent-source"]).toBe("rent-increases");
    expect(assumptionPoints["car.insurance-estimate"]).toBe("car-insurance-regime");
    expect(assumptionPoints["childcare.days"]).toBe("childcare-scarcity");
  });

  it("stop the build on a point that the API does not serve", () => {
    const missing = served.filter((point) => point.id !== "rent-increases");
    expect(() => beyondMoneyLinks(missing, "fr")).toThrow(/no point « rent-increases », to which the assumption « housing\.rent-source » leads/);
  });
});
