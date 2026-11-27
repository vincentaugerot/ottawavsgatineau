import { describe, expect, it } from "vitest";
import type { Schemas } from "../../src/api/client.ts";
import { dwellingQuery, pairsOf, placeArchetype, sideOf, type Neighbourhood } from "../../src/neighbourhoods/data.ts";

type Archetype = Schemas["HouseholdArchetypeDto"];

const archetype = (code: string, query: string): Archetype => ({ code, name: code, description: code, query, ottawaCase: "o", gatineauCase: "g" });
const archetypes = [
  archetype("personne-seule", "year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=true"),
  archetype("couple", "year=2026&income=55000&workplace=ottawa&secondIncome=55000&secondWorkplace=ottawa&transitTeleworkDays=1"),
  archetype("navetteur", "year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2"),
  archetype("cas-inverse", "year=2026&income=55000&workplace=gatineau&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2"),
];
const neighbourhood = (city: string, code: string, bedrooms: string[], across?: string): Neighbourhood => ({ city, code, name: code, bedrooms, rents: [], ...(across === undefined ? {} : { across }) });

describe("the household of the pages of a city", () => {
  it("is the first archetype of one adult whose employer is in that city, by public transit", () => {
    expect(placeArchetype(archetypes, "ottawa").code).toBe("navetteur");
    expect(placeArchetype(archetypes, "gatineau").code).toBe("cas-inverse");
  });

  it("fails the build when the API serves none", () => {
    expect(() => placeArchetype(archetypes.slice(0, 2), "gatineau")).toThrow(/no archetype of one adult/);
  });

  it("knows the two cities, and only them", () => {
    expect(sideOf("gatineau")).toBe("gatineau");
    expect(() => sideOf("montreal")).toThrow(/montreal/);
  });
});

describe("the dwelling of the household of a page", () => {
  const navetteur = archetypes[2] as Archetype;

  it("puts it in the neighbourhood with the number of bedrooms of the archetype when the SCHL publishes it there, in the order of the API", () => {
    expect(dwellingQuery(navetteur, { ottawa: neighbourhood("ottawa", "glebe", ["studio", "one-bedroom"]) }, true)).toBe(
      "year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&ottawaNeighbourhood=glebe&heatingIncluded=true&transitTeleworkDays=2",
    );
  });

  it("takes the first number of bedrooms that the neighbourhood publishes otherwise, its heating in the rent or not", () => {
    expect(dwellingQuery(navetteur, { ottawa: neighbourhood("ottawa", "barrhaven", ["three-bedrooms-or-more"]) }, false)).toBe(
      "year=2026&income=55000&workplace=ottawa&bedrooms=three-bedrooms-or-more&ottawaNeighbourhood=barrhaven&heatingIncluded=false&transitTeleworkDays=2",
    );
  });

  it("keeps the average of the city without a neighbourhood", () => {
    expect(dwellingQuery(navetteur, {}, true)).toBe(navetteur.query);
  });

  it("takes for a pair a number of bedrooms that both publish, or the one asked, and fails without any", () => {
    const ottawa = neighbourhood("ottawa", "orleans-est", ["one-bedroom", "three-bedrooms-or-more"]);
    const gatineau = neighbourhood("gatineau", "masson-angers", ["three-bedrooms-or-more"]);
    expect(dwellingQuery(archetypes[0] as Archetype, { ottawa, gatineau }, true)).toBe(
      "year=2026&income=55000&bedrooms=three-bedrooms-or-more&ottawaNeighbourhood=orleans-est&gatineauNeighbourhood=masson-angers&heatingIncluded=true",
    );
    expect(dwellingQuery(archetypes[0] as Archetype, { ottawa, gatineau }, true, "studio")).toContain("bedrooms=studio&");
    expect(() => dwellingQuery(archetypes[0] as Archetype, { ottawa, gatineau: neighbourhood("gatineau", "x", ["studio"]) }, true)).toThrow(/both publish/);
  });
});

describe("the pairs of neighbourhoods", () => {
  it("are those that the API names, each neighbourhood of Ottawa with the one it faces, in the order of the API", () => {
    const pairs = pairsOf([
      neighbourhood("ottawa", "centre-ville", [], "centre-ville"),
      neighbourhood("ottawa", "glebe", []),
      neighbourhood("gatineau", "centre-ville", [], "centre-ville"),
      neighbourhood("ottawa", "orleans-est", [], "masson-angers"),
      neighbourhood("gatineau", "masson-angers", [], "orleans-est"),
    ]);
    expect(pairs.map(({ ottawa, gatineau }) => `${ottawa.code}/${gatineau.code}`)).toEqual(["centre-ville/centre-ville", "orleans-est/masson-angers"]);
  });

  it("fail the build when a neighbourhood does not face back the one that faces it", () => {
    expect(() => pairsOf([neighbourhood("ottawa", "glebe", [], "hull"), neighbourhood("gatineau", "hull", [])])).toThrow(/does not face it back/);
  });
});
