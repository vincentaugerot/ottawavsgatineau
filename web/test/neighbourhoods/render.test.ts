import { describe, expect, it } from "vitest";
import { formatDate, formatMoney, formatSignedMoney } from "../../src/format/canadian.ts";
import type { City, Neighbourhood } from "../../src/neighbourhoods/data.ts";
import {
  lineOf,
  placeMeta,
  renderEdition,
  renderGrades,
  renderNeighbourhoodList,
  renderPairList,
  renderPairRents,
  renderRentNotes,
  renderRents,
  renderSideLine,
  rentSources,
  type NeighbourhoodContext,
  type Rent,
} from "../../src/neighbourhoods/render.ts";
import { context as simulatorContext, fr, rentAssumption, response, source } from "../fixtures/comparison.ts";

const context: NeighbourhoodContext = { ...simulatorContext, n: fr.neighbourhoods, locale: "fr" };

const schl = (quote: string): Rent["source"] => ({
  id: "schl-loyers-quartiers-ottawa",
  publisher: "Société canadienne d’hypothèques et de logement",
  title: "Ottawa, loyer moyen",
  url: "https://www.cmhc-schl.gc.ca/",
  authority: "B",
  citations: [{ quote, location: "Tableau", recordedOn: "2026-11-26", interpretation: 1, verification: "captured", validUntil: "2026-12-31", confidence: "to-confirm" }],
});
const rent = (bedrooms: string, monthlyRent: number, grade: string, quote = `${bedrooms} ${monthlyRent}`): Rent => ({ bedrooms, monthlyRent, grade, confidence: "to-confirm", source: schl(quote) });

const city: City = {
  city: "ottawa",
  rents: [rent("studio", 1332, "a"), rent("one-bedroom", 1597, "a"), rent("two-bedrooms", 1918, "a"), rent("three-bedrooms-or-more", 2078, "a")],
};
const centreVille: Neighbourhood = {
  city: "ottawa",
  code: "centre-ville",
  name: "Centre-ville",
  bedrooms: ["studio", "one-bedroom"],
  rents: [rent("studio", 1358, "a", "Centre-ville 1 358 a 1 601 a"), rent("one-bedroom", 1601, "d", "Centre-ville 1 358 a 1 601 a")],
  across: "hull",
};
const hull: Neighbourhood = { city: "gatineau", code: "hull", name: "Hull <centre>", bedrooms: ["one-bedroom"], rents: [rent("one-bedroom", 1153, "b")], across: "centre-ville" };

describe("the rents of a neighbourhood", () => {
  const html = renderRents(centreVille.rents, city.rents, context, true);

  it("writes each number of bedrooms of the city, the rent of the neighbourhood in whole dollars, its grade and its confidence", () => {
    expect([...html.matchAll(/<tr[^>]*data-rent="([^"]+)"/g)].map((match) => match[1])).toEqual(["studio", "one-bedroom", "two-bedrooms", "three-bedrooms-or-more"]);
    expect(html).toContain(`<td data-label="Loyer par mois" class="num rent-amount">${formatMoney(1358, { cents: false })}</td>`);
    expect(html).toContain('<abbr class="grade-letter" title="excellente">a</abbr> <span class="grade-text">excellente</span>');
    expect(html).toContain('<span class="grade-text">passable, à utiliser avec prudence</span>');
    expect(html).toContain('<span class="level level--to-confirm">À confirmer</span>');
  });

  it("says where the SCHL does not publish a rent, never an estimate, and why", () => {
    expect(html).toContain('<tr class="rent-missing" data-rent="two-bedrooms"><th scope="row">Deux chambres</th><td data-label="Loyer par mois" class="rent-none" colspan="3">Non publié</td>');
    expect(html).not.toContain(formatMoney(1918, { cents: false }).replace("1", "x"));
    expect(html).toContain(fr.neighbourhoods.rents.notPublishedHelp);
  });

  it("puts the average of the city beside each rent of a neighbourhood, and not on the page of the city", () => {
    expect(html).toContain(`<td data-label="Moyenne de la ville" class="num rent-average">${formatMoney(1918, { cents: false })}</td>`);
    const average = renderRents(city.rents, city.rents, context, false);
    expect(average).not.toContain("rent-average");
    expect(average).not.toContain("Non publié");
  });
});

describe("what the SCHL measures and the sources of the rents", () => {
  it("shows the assumptions of the line « Loyer » as the API writes them, the grades, and each source once with every citation", () => {
    const html = renderRentNotes(centreVille.rents, response, context);
    expect(html).toContain(`<ul class="assumptions" data-rent-measures>${rentAssumption}</ul>`);
    expect(html).not.toContain("Une hypothèse des impôts.");
    expect(html.match(/<span class="grade-letter">/g)).toHaveLength(4);
    expect(rentSources(centreVille.rents)).toHaveLength(1);
    expect(rentSources(centreVille.rents)[0]?.citations).toHaveLength(2);
    expect(centreVille.rents[0]?.source.citations).toHaveLength(1);
    expect(html.match(/<q>Centre-ville 1 358 a 1 601 a<\/q>/g)).toHaveLength(2);
  });
});

describe("a line of the household of a page", () => {
  const line = lineOf(response, "taxes-and-contributions");

  it("shows its amount per year on its side, its confidence, and its calculation folded with its assumptions and its sources", () => {
    const html = renderSideLine(line, "ottawa", "Impôts", context, response, "heating-included");
    expect(html).toContain('<div class="side-line" data-side-line="taxes-and-contributions" data-variant="heating-included">');
    expect(html).toContain(`<span class="figure-big num" data-amount>${formatMoney(11138.72)}</span> par an`);
    expect(html).toContain('<details class="side-detail"><summary>');
    expect(html.match(/data-step="federal\.step-\d+"/g)).toHaveLength(11);
    expect(html).toContain('<li data-assumption="workplace.ottawa">Une hypothèse des impôts.</li>');
    expect(html).toContain(`<q>${source.citations[0]?.quote}</q>`);
    expect(html).not.toContain("quebec.tax");
  });

  it("fails the build when the API does not give the line, rather than show nothing", () => {
    expect(() => lineOf(response, "transit")).toThrow(/no line « transit »/);
  });
});

describe("the list of the neighbourhoods of a city", () => {
  const html = renderNeighbourhoodList(city, [centreVille], context);

  it("links the average of the city and each neighbourhood to its page, each rent in whole dollars with its grade", () => {
    expect(html).toContain('<tr data-neighbourhood-row=""><th scope="row"><a class="poste" href="/fr/quartiers/ottawa/">La moyenne de la ville</a></th>');
    expect(html).toContain('<a class="poste" href="/fr/quartiers/ottawa/centre-ville/">Centre-ville</a>');
    expect(html).toContain(`${formatMoney(1358, { cents: false })} <abbr class="grade-letter" title="excellente">a</abbr>`);
    expect(html.match(/<th scope="col" class="num">/g)).toHaveLength(4);
  });

  it("writes a dot where the SCHL does not publish a rent, and says so to a screen reader", () => {
    const row = html.slice(html.indexOf('data-neighbourhood-row="centre-ville"'));
    expect(row.match(/<span class="visually-hidden">Non publié<\/span>/g)).toHaveLength(2);
  });
});

describe("the grades of the SCHL", () => {
  it("writes each letter with what it means, for the list of the neighbourhoods as for the page of a place (task 5.30)", () => {
    const html = renderGrades(context);
    expect(html).toBe(
      '<ul class="grades"><li><span class="grade-letter">a</span> excellente</li><li><span class="grade-letter">b</span> très bonne</li><li><span class="grade-letter">c</span> bonne</li><li><span class="grade-letter">d</span> passable, à utiliser avec prudence</li></ul>',
    );
    expect(renderRentNotes(centreVille.rents, response, context)).toContain(html);
  });
});

describe("the pairs across the river", () => {
  it("links each pair to its page, each name escaped", () => {
    const html = renderPairList([{ ottawa: centreVille, gatineau: hull }], context);
    expect(html).toContain('<li data-pair="centre-ville/hull"><a href="/fr/quartiers/face-a-face/ottawa-centre-ville-gatineau-hull/">');
    expect(html).toContain("Hull &#60;centre&#62;");
  });

  it("writes the rents of both, and the yearly gap of the line « Loyer » for each number of bedrooms that both publish", () => {
    const html = renderPairRents(centreVille, hull, city.rents, [{ bedrooms: "one-bedroom", response }], context);
    const one = html.slice(html.indexOf('data-rent="one-bedroom"'), html.indexOf('data-rent="two-bedrooms"'));
    expect(one).toContain(formatMoney(1601, { cents: false }));
    expect(one).toContain(formatMoney(1153, { cents: false }));
    expect(one).toContain(`data-rent-gap>${formatSignedMoney(-2844, { cents: false })}</td>`);
    const studio = html.slice(html.indexOf('data-rent="studio"'), html.indexOf('data-rent="one-bedroom"'));
    expect(studio).toContain('class="rent-none">Non publié</td>');
    expect(studio).toContain("data-rent-gap></td>");
  });
});

describe("the title, the description and the edition of a page", () => {
  it("names the neighbourhood and its city, or the city alone, without any figure", () => {
    expect(placeMeta("ottawa", centreVille, context).title).toBe("Centre-ville, Ottawa : loyer, électricité et transport");
    expect(placeMeta("gatineau", undefined, context).title).toBe("Gatineau, la moyenne de la ville : loyer, électricité et transport");
    expect(placeMeta("ottawa", centreVille, context).description).not.toMatch(/\d/);
  });

  it("writes the edition of the response and the day of its confidence levels", () => {
    const html = renderEdition(response, context);
    expect(html).toContain('<span class="num" title="bef07c6e0123456789abcdef0123456789abcdef0123456789abcdef01234567">bef07c6e</span>');
    expect(html).toContain(`Niveaux de confiance au ${formatDate("2026-11-27")}.`);
  });
});
