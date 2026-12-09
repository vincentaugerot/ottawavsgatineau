import { describe, expect, it } from "vitest";
import { renderBeyondMoney, renderIndex, renderPoint, rulesOf, type BeyondMoneyContext } from "../../src/beyond-money/render.ts";
import { formatDate } from "../../src/format/canadian.ts";
import { messagesOf } from "../../src/i18n/index.ts";
import { points } from "./fixture.ts";

const fr = messagesOf("fr");
const context: BeyondMoneyContext = { t: fr.simulator, b: fr.beyondMoney };
const [rent, bridges] = points as [(typeof points)[0], (typeof points)[0]];

/** The text of some HTML, its non-breaking spaces read as spaces. */
function textOf(html: string): string {
  return html.replace(/<[^>]+>/g, " ").replace(/[\s\u00a0\u202f]+/g, " ");
}

describe("the page beyond money", () => {
  it("lists the points in the order of the API, each a link to its anchor", () => {
    const html = renderIndex(points, context);
    expect([...html.matchAll(/<a href="#([^"]+)">/g)].map((match) => match[1])).toEqual(["rent-increases", "bridges-and-commute"]);
    expect(html).toContain("<a href=\"#rent-increases\">L’encadrement des loyers</a>");
  });

  it("gives each point its section, whose anchor is its identifier, its title and its date", () => {
    const html = renderPoint(rent, context);
    expect(html).toMatch(/^<article class="bm-point" id="rent-increases" data-point="rent-increases" aria-labelledby="rent-increases-titre">/);
    expect(html).toContain('<h2 id="rent-increases-titre">L’encadrement des loyers</h2>');
    expect(html).toContain(`Relevé le <time datetime="2026-11-27">${formatDate("2026-11-27")}</time>.`);
  });

  it("writes the rule of each side, Ottawa then Gatineau, or the rule of both sides alone", () => {
    expect(rulesOf(rent).map((rule) => rule.side)).toEqual(["ottawa", "gatineau"]);
    expect(rulesOf(bridges).map((rule) => rule.side)).toEqual(["bothSides"]);
    const two = renderPoint(rent, context);
    expect([...two.matchAll(/data-side="([^"]+)"/g)].map((match) => match[1])).toEqual(["ottawa", "gatineau"]);
    expect(two).toContain('<p class="bm-rule" data-rule>Une règle d’Ottawa.</p>');
    expect(two).toContain('<div class="bm-sides">');
    const one = renderPoint(bridges, context);
    expect([...one.matchAll(/data-side="([^"]+)"/g)].map((match) => match[1])).toEqual(["bothSides"]);
    expect(one).toContain("<h3 id=\"bridges-and-commute-bothSides\">Des deux côtés</h3>");
    expect(one).toContain('<div class="bm-sides bm-sides--one">');
  });

  it("writes each citation with its source, its grid and its level as the API serves it", () => {
    const html = renderPoint(rent, context);
    expect(html).toContain("<summary>Les 2 citations, leurs sources et leur niveau</summary>");
    expect(html).toContain("<summary>La citation, sa source et son niveau</summary>");
    expect(html.match(/<li data-citation>/g)).toHaveLength(3);
    expect([...html.matchAll(/<span class="level level--([a-z-]+)">([^<]+)<\/span>/g)].map((match) => [match[1], match[2]])).toEqual([
      ["to-confirm", "À confirmer"],
      ["official", "Officiel"],
      ["estimate", "Estimation"],
    ]);
    expect(html).toContain("<q>Le taux légal.</q>");
    expect(html).toContain('<abbr title="fixe la valeur" data-authority>A</abbr> <span class="src-pub">Gouvernement de l’Ontario</span> <a href="https://www.ontario.ca/fr" rel="noreferrer">Loi &#60;de 2006&#62;</a>');
    const text = textOf(html);
    expect(text).toContain("relevée le 27 novembre 2026, lue telle quelle, capturée par un agent.");
    expect(text).toContain("relevée le 27 novembre 2026, lue telle quelle, capturée par un agent, valable jusqu’au 31 décembre 2026.");
    expect(text).toContain("relevée le 27 novembre 2026, règle interprétée d’un texte, revue par une seconde lecture.");
    expect(html).toContain("Interprétation : Une lecture &#60;prudente&#62;.");
  });

  it("says what the point changes for a newcomer, escaped", () => {
    expect(renderPoint(rent, context)).toContain('<h3>Ce que cela change pour un nouvel arrivant</h3>\n<p data-newcomer>Ce que cela change &#38; pourquoi.</p>');
  });

  it("writes the index, every point and the day of the levels", () => {
    const html = renderBeyondMoney(points, "2026-11-27", context);
    expect(html.match(/<article class="bm-point"/g)).toHaveLength(2);
    expect(textOf(html)).toContain("Le niveau de confiance de chaque citation est celui du 27 novembre 2026");
  });
});
