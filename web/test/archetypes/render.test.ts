import { describe, expect, it } from "vitest";
import {
  archetypeMeta,
  lineAnchor,
  referenceCaseUrl,
  renderArchetypeList,
  renderReferenceCases,
  simulatorHref,
  type ArchetypeContext,
} from "../../src/archetypes/render.ts";
import { formatMoney, formatNumber, formatSignedMoney } from "../../src/format/canadian.ts";
import { renderComparison } from "../../src/simulator/render.ts";
import { context as simulatorContext, fr, query, response } from "../fixtures/comparison.ts";

const archetype = { code: "navetteur", name: "Navetteur vers Ottawa", description: "Une personne qui travaille à Ottawa.", query, ottawaCase: "ottawa-transport-commuter-55000", gatineauCase: "gatineau-transport-commuter-55000" };
const context: ArchetypeContext = { ...simulatorContext, a: fr.archetypes };

describe("the list of the archetypes", () => {
  const html = renderArchetypeList([{ archetype, response, href: "/fr/foyers-types/navetteur/" }], context);

  it("links each archetype to its page, with its name and its description", () => {
    expect(html).toContain('<tr data-archetype-row="navetteur">');
    expect(html).toContain('<a class="poste" href="/fr/foyers-types/navetteur/">Navetteur vers Ottawa</a>');
    expect(html).toContain('<span class="arch-desc">Une personne qui travaille à Ottawa.</span>');
  });

  it("shows what is left to it per year on each side and the gap, in whole dollars, as the API computed them", () => {
    expect(html).toContain(`data-list-remaining="ottawa">${formatMoney(response.remaining.ottawa, { cents: false })}</td>`);
    expect(html).toContain(`data-list-remaining="gatineau">${formatMoney(response.remaining.gatineau, { cents: false })}</td>`);
    expect(html).toContain(`data-list-remaining="gap">${formatSignedMoney(response.remaining.gap, { cents: false })}</td>`);
  });
});

describe("the page of an archetype", () => {
  const html = renderComparison({ response, query, selected: "", tab: "calc", fullTrace: false }, context, "static", { household: true });

  it("writes every line in the sheet itself, what is received then what is paid, each a folded block, the largest effect open (tasks 5.26, 5.32)", () => {
    expect([...html.matchAll(/data-line-detail="([^"]+)"/g)].map((match) => match[1])).toEqual(["benefits", "rent", "taxes-and-contributions"]);
    expect(html.match(/<details class="gl-row"[^>]*>/g)).toEqual([
      '<details class="gl-row" id="poste-benefits" data-line-row="benefits" data-line-detail="benefits">',
      '<details class="gl-row" id="poste-rent" data-line-row="rent" data-line-detail="rent" open>',
      '<details class="gl-row" id="poste-taxes-and-contributions" data-line-row="taxes-and-contributions" data-line-detail="taxes-and-contributions">',
    ]);
    expect(lineAnchor("rent")).toBe("poste-rent");
    expect(html).not.toContain("<button");
  });

  it("sums up each line by its direction, its amounts, its bar and its level", () => {
    expect(html).toContain(`<span class="gl-v num">+${formatMoney(2844, { cents: false })}</span>`);
    expect(html).toContain('<span class="dir dir--received">Reçu</span>');
    expect(html).toContain('<span class="level level--estimate">Estimation</span>');
  });

  it("shows the trace of both sides, the lines that count first of a long one, then all of them on demand", () => {
    const taxes = html.slice(html.indexOf('id="poste-taxes-and-contributions"'), html.indexOf("data-remaining-row"));
    expect(taxes.match(/<div class="gl-trace" data-trace="(ottawa|gatineau)">/g)).toHaveLength(4);
    expect(taxes).toContain("Ottawa, les lignes qui comptent");
    expect(taxes).toContain("Ottawa, toutes les lignes");
    expect(taxes).toContain(`<details class="ld-all"><summary>Voir toutes les lignes (${formatNumber(12)} à Ottawa, ${formatNumber(1)} à Gatineau)</summary>`);
    expect(taxes.match(/data-step="federal\.step-\d+"/g)).toHaveLength(11);

    const rent = html.slice(html.indexOf('id="poste-rent"'), html.indexOf('id="poste-taxes-and-contributions"'));
    expect(rent).not.toContain("ld-all");
    expect(rent).toContain("Ottawa, le calcul");
  });

  it("shows the assumptions that the API names under each line, and its sources with the values read", () => {
    const taxes = html.slice(html.indexOf('id="poste-taxes-and-contributions"'), html.indexOf("data-remaining-row"));
    expect(taxes).toContain('<li data-assumption="workplace.ottawa">Une hypothèse des impôts.</li>');
    expect(taxes).not.toContain("Une hypothèse du loyer.");
    expect(taxes).toContain("Taux &#60;fédéraux&#62;");
    expect(taxes).toContain("<q>15 %</q>");
    const benefits = html.slice(html.indexOf('id="poste-benefits"'), html.indexOf('id="poste-rent"'));
    expect(benefits).toContain(fr.simulator.detail.noAssumption);
  });

  it("links each side to the worksheet of its reference case", () => {
    const cases = renderReferenceCases(archetype, 2026, context);
    expect(referenceCaseUrl(2026, "ottawa-transport-commuter-55000")).toBe(
      "https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/reference-cases/2026/ottawa-transport-commuter-55000.md",
    );
    expect(cases).toContain(`<code class="case-id">ottawa-transport-commuter-55000</code><a href="${referenceCaseUrl(2026, "ottawa-transport-commuter-55000")}"`);
    expect(cases).toContain(`href="${referenceCaseUrl(2026, "gatineau-transport-commuter-55000")}"`);
  });

  it("opens the simulator with its query, and has a title and a description with what is left on each side", () => {
    expect(simulatorHref("/fr/", archetype)).toBe(`/fr/?${query}`);
    const meta = archetypeMeta(archetype, response, context);
    expect(meta.title).toBe("Navetteur vers Ottawa : ce qu’il reste à Ottawa et à Gatineau");
    expect(meta.description).toBe(
      `Navetteur vers Ottawa : il reste ${formatMoney(response.remaining.ottawa, { cents: false })} par an à Ottawa et ${formatMoney(response.remaining.gatineau, { cents: false })} à Gatineau, chaque poste avec son calcul, sa source et sa confiance.`,
    );
  });
});
