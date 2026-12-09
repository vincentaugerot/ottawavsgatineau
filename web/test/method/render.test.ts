import { describe, expect, it } from "vitest";
import type { Schemas } from "../../src/api/client.ts";
import { referenceCaseUrl } from "../../src/archetypes/render.ts";
import { formatDate } from "../../src/format/canadian.ts";
import { messagesOf } from "../../src/i18n/index.ts";
import type { ReferenceCase } from "../../src/method/cases.ts";
import { cashFlow, postes, purchase, type Poste } from "../../src/method/postes.ts";
import {
  captureUrl,
  levelCounts,
  renderEdition,
  renderGrid,
  renderIndex,
  renderMethod,
  renderMethods,
  renderNotCovered,
  renderPoste,
  renderSource,
  renderSources,
  renderSourcesLink,
  sections,
  usesOf,
  type MethodContext,
  type MethodView,
} from "../../src/method/render.ts";
import { points } from "../beyond-money/fixture.ts";

const fr = messagesOf("fr");
const context: MethodContext = {
  t: fr.simulator,
  m: fr.method,
  archetypeHref: (code) => `/fr/foyers-types/${code}/`,
  pointHref: (id) => `/fr/au-dela-de-l-argent/#${id}`,
  sourceHref: (id) => `/fr/methode/sources/#source-${id}`,
  sourcesHref: "/fr/methode/sources/",
  neighbourhoodsHref: "/fr/quartiers/",
  beyondMoneyHref: "/fr/au-dela-de-l-argent/",
  privacyHref: "/fr/confidentialite/",
};

type Source = Schemas["SourceDto"];
type Citation = Source["citations"][number];

const citation = (path: string, confidence: string, extra: Partial<Citation> = {}): Citation => ({
  file: "data/2026/federal/payroll.json",
  year: 2026,
  path,
  value: 0.0595,
  quote: "Le taux <de cotisation> est de 5,95 %.",
  location: "Page 3",
  capture: "2026-11-24-cra-taux",
  recordedOn: "2026-11-24",
  interpretation: { level: 1, justification: "Lu tel quel." },
  verification: { status: "captured", by: "agent", on: "2026-11-24", note: null },
  validUntil: null,
  confidence,
  ...extra,
});

const sources: Source[] = [
  {
    id: "cra-taux",
    publisher: "Agence du revenu du Canada",
    title: "Taux du RPC",
    url: "https://www.canada.ca/fr",
    authority: "A",
    authorityJustification: "Elle fixe le taux.",
    language: "fr",
    citations: [citation("$.cpp.baseRate", "to-confirm"), citation("$.cpp.rent", "official", { validUntil: "2026-12-31", interpretation: { level: 3, justification: "Une lecture." } })],
  },
  { id: "cra-cdrp", publisher: "Agence du revenu du Canada", title: "Calculateur des retenues", url: "https://www.canada.ca/cdrp", authority: "A", authorityJustification: "Un oracle.", language: "fr", citations: [] },
  { id: "ontario-loi", publisher: "Gouvernement de l’Ontario", title: "Loi", url: "https://www.ontario.ca/fr", authority: "A", authorityJustification: "La loi.", language: "fr", citations: [] },
  { id: "zumper", publisher: "Zumper", title: "Loyers affichés", url: "https://www.zumper.com", authority: "C", authorityJustification: "Privée.", language: "en", citations: [] },
  {
    id: "estimation-panier",
    publisher: "Ottawa vs Gatineau",
    title: "Méthode : le panier",
    url: "https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/methods/panier.md",
    authority: "D",
    authorityJustification: "Notre estimation.",
    language: "fr",
    citations: [citation("$.basket", "estimate")],
  },
];

const ottawa: ReferenceCase = {
  id: "ottawa-single-55000",
  year: 2026,
  side: "ottawa",
  household: { description: "Un foyer." },
  worksheet: "docs/reference-cases/2026/ottawa-single-55000.md",
  forms: [{ id: "t1", source: "cra-taux", capture: "c" }],
  lines: [
    { id: "cpp.base", amount: 1 },
    { id: "total.taxes-and-contributions", amount: 2 },
    { id: "housing.rent", amount: 3 },
    { id: "sales-tax.total", amount: 4 },
  ],
  oracles: [
    {
      source: "cra-cdrp",
      capture: "2026-11-24-cra-cdrp-ottawa-single-55000",
      flow: "cra-pdoc",
      lines: [
        { label: "Impôt fédéral", amount: 4632.1, add: ["federal.net-tax"], expected: 4632.07, gap: 0.03 },
        { label: "Assurance <médicaments>", amount: 766, add: ["total.income-tax"], expected: 0, gap: 766, explanation: "Une hypothèse différente." },
      ],
      counterCheck: { on: "2026-11-30", capture: "x" },
    },
  ],
  verification: { status: "captured", by: "agent", on: "2026-11-26" },
};

const gatineau: ReferenceCase = {
  ...ottawa,
  id: "gatineau-transport-commuter-55000",
  side: "gatineau",
  worksheet: "docs/reference-cases/2026/gatineau-transport-commuter-55000.md",
  lines: [
    { id: "adult-1.quebec.tax", amount: 1 },
    { id: "withholding.federal", amount: 2 },
    { id: "transit.total", amount: 3 },
  ],
  oracles: [{ source: "cra-cdrp", capture: "2026-11-25-cra-cdrp-g", flow: "cra-pdoc", adult: 1, lines: [{ label: "Retenue", amount: 10, add: ["withholding.federal"], expected: 10, gap: 0 }] }],
};

const labels = new Map(postes.filter((poste): poste is Exclude<Poste, typeof cashFlow> => poste !== cashFlow).map((poste) => [poste, `Poste ${poste}`] as const));

const view: MethodView = {
  edition: { year: 2026, edition: { years: [2026], fingerprint: "bef07c6e0123456789abcdef0123456789abcdef0123456789abcdef01234567" }, computedOn: "2026-11-27" },
  sources,
  labels,
  archetypes: [{ code: "navetteur", name: "Navetteur", description: "Un navetteur.", query: "year=2026", ottawaCase: "ottawa-transport-single-55000", gatineauCase: "gatineau-transport-commuter-55000" }],
  points: points.map((point) => point),
  cases: [gatineau, ottawa],
};

function textOf(html: string): string {
  return html.replace(/<[^>]+>/g, " ").replace(/[\s  ]+/g, " ");
}

describe("the page Méthode et sources", () => {
  it("indexes its sections, each a link to its anchor", () => {
    const html = renderIndex(context);
    expect([...html.matchAll(/<a href="#([^"]+)">/g)].map((match) => match[1])).toEqual([...sections]);
    const page = renderMethod(view, context);
    for (const section of sections) {
      expect(page).toContain(`<section class="mt-section" id="${section}"`);
    }
  });

  it("explains the grid: each authority, interpretation and verification, then each level and the levels of the day", () => {
    const html = renderGrid(view, context);
    for (const letter of ["A", "B", "C", "D"]) {
      expect(html).toContain(`data-authority>${letter}</abbr>`);
    }
    for (const level of ["1", "2", "3"]) {
      expect(html).toContain(`<span class="num">${level}</span>`);
    }
    for (const status of ["capturée par un agent", "contre-vérifiée par une seconde lecture", "revue par une seconde lecture", "contestée"]) {
      expect(html).toContain(`<dt>${status}</dt>`);
    }
    expect(html).toContain('<span class="level level--to-confirm">À confirmer</span>');
    expect(textOf(html)).toContain(textOf(`Au ${formatDate("2026-11-27")}, l’API compte 3 valeurs citées dans les données du calcul : 1 au niveau « Officiel », 1 au niveau « Estimation », 1 au niveau « À confirmer ».`));
    expect(levelCounts(sources)).toEqual([
      { level: "official", count: 1 },
      { level: "estimate", count: 1 },
      { level: "to-confirm", count: 1 },
    ]);
  });

  it("says what the level « À confirmer » means, under its anchor, which every result links to (task 5.13)", () => {
    const html = renderGrid(view, context);
    const block = /<div class="mt-level mt-to-confirm" id="a-confirmer" data-to-confirm>([\s\S]*?)<\/div>/.exec(html)?.[1] ?? "";
    expect(block).toContain("<h3>Ce que veut dire « À confirmer »</h3>");
    const text = textOf(block);
    expect(text).toContain("Une valeur « À confirmer » a été relevée à sa source avec l’outil de capture du dépôt");
    expect(text).toContain("Il lui manque une seconde lecture");
    expect(text).toContain("Ce n’est pas une erreur signalée : le calcul utilise la valeur telle qu’elle est citée, et le niveau ne change aucun montant.");
    expect(text).toContain("Ce n’est pas non plus un chiffre officiel");
    expect(text).toContain("reste « À confirmer » jusqu’à une nouvelle capture.");
    // The levels of the day and the procedure follow it, in the same block.
    expect(block).toContain("data-levels-today");
    expect(block).toContain("contre-verification.md");
  });

  it("lists the cases of a line item, each with its worksheet, its verification and the oracles that check it", () => {
    const html = renderPoste(view, "taxes-and-contributions", context);
    expect(html).toMatch(/^<article class="mt-poste" id="poste-taxes-and-contributions" data-poste="taxes-and-contributions"/);
    expect(html).toContain("<h3 id=\"poste-taxes-and-contributions-titre\">Poste taxes-and-contributions</h3>");
    expect([...html.matchAll(/data-reference-case="([^"]+)"/g)].map((match) => match[1])).toEqual(["gatineau-transport-commuter-55000", "ottawa-single-55000"]);
    expect(html).toContain(`href="${referenceCaseUrl(2026, "ottawa-single-55000")}" rel="noreferrer" data-worksheet>`);
    expect(textOf(html)).toContain("2 lignes du poste. Vérification : capturée par un agent, le 26 novembre 2026.");
    expect(textOf(html)).toContain("Une ligne du poste.");
    // The oracle compares two amounts of the taxes for the case of Ottawa, none for that of Gatineau (its withholding is the cash flow).
    expect(html).toContain('<li class="mt-oracle" data-oracle="cra-cdrp" data-compared="2"><a href="/fr/methode/sources/#source-cra-cdrp">Calculateur des retenues</a> : 2 montants comparés');
    expect(html).toContain(`<a href="${captureUrl("2026-11-24-cra-cdrp-ottawa-single-55000")}" rel="noreferrer">`);
    expect(textOf(html)).toContain("relevé refait en seconde lecture le 30 novembre 2026");
    expect(html).toContain("<summary>L’écart que le cas explique</summary>");
    expect(html).toContain("Assurance &#60;médicaments&#62;");
    expect(textOf(html)).toContain("oracle 766,00 $, cas 0,00 $, écart +766,00 $");
    expect(html).not.toContain("Impôt fédéral</span>");
    expect(html).toContain("data-no-case-oracle");
    expect(html).not.toContain("data-no-oracle");
  });

  it("says that no oracle checks a line item of the cost of living, and links the rents to the neighbourhoods", () => {
    const rent = renderPoste(view, "rent", context);
    expect([...rent.matchAll(/data-reference-case="([^"]+)"/g)].map((match) => match[1])).toEqual(["ottawa-single-55000"]);
    expect(rent).toContain(`<p class="mt-no-oracle" data-no-oracle>${fr.method.postes.noOracle}</p>`);
    expect(rent).toContain('<a href="/fr/quartiers/">');
    expect(rent).not.toContain("mt-oracle");
    expect(renderPoste(view, "sales-tax", context)).toContain("data-no-oracle");
  });

  it("names the cash flow apart, with its cases and its oracle, and the archetype that a case checks", () => {
    const html = renderPoste(view, cashFlow, context);
    expect(html).toContain(`<h3 id="poste-cash-flow-titre">${fr.simulator.cash.heading}</h3>`);
    expect([...html.matchAll(/data-reference-case="([^"]+)"/g)].map((match) => match[1])).toEqual(["gatineau-transport-commuter-55000"]);
    expect(textOf(html)).toContain("le revenu de l’adulte 1");
    expect(html).toContain('<a href="/fr/foyers-types/navetteur/" data-archetype="navetteur">Foyer type : Navetteur</a>');
    expect(renderPoste(view, "transit", context)).toContain('data-archetype="navetteur"');
  });

  it("names the purchase of the house apart, as the API names it, and says why it is not a line item of what is left (task 5.21)", () => {
    const html = renderPoste(view, purchase, context);
    expect(html).toContain('<h3 id="poste-purchase-titre">Poste purchase</h3>');
    expect(html).toContain(`<p>${fr.method.postes.purchase}</p>`);
    expect(renderPoste(view, "property-tax", context)).toContain('<h3 id="poste-property-tax-titre">Poste property-tax</h3>');
  });

  it("names the mortgage among what the site does not cover, no longer the owners", () => {
    const html = renderNotCovered(context);
    expect(html).toContain(fr.method.notCovered.items.mortgage);
    expect(html).not.toContain("les propriétaires :");
  });

  it("lists the methods of the estimates: the sources of authority D", () => {
    const html = renderMethods(view, context);
    expect([...html.matchAll(/data-method="([^"]+)"/g)].map((match) => match[1])).toEqual(["estimation-panier"]);
    expect(html).toContain('<a href="https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/methods/panier.md" rel="noreferrer">Méthode : le panier</a>');
    expect(html).toContain('<a href="/fr/methode/sources/#source-estimation-panier">La valeur qu’elle donne, et son niveau</a>');
  });

  it("gives the edition: the year, the years, the whole fingerprint and the day of the calculation", () => {
    const html = renderEdition(view, context);
    expect(html).toContain("<dd data-edition-year>2026</dd>");
    expect(html).toContain("<dd data-edition-years>2026</dd>");
    expect(html).toContain(`data-edition-fingerprint>${view.edition.edition.fingerprint}</code>`);
    expect(html).toContain("« bef07c6e »");
    expect(html).toContain(`<time datetime="2026-11-27">${formatDate("2026-11-27")}</time>`);
  });

  it("says what the site does not cover, and that it is an estimate, not tax advice", () => {
    const html = renderNotCovered(context);
    expect(html.match(/<li>/g)).toHaveLength(Object.keys(fr.method.notCovered.items).length);
    expect(html).toContain("<strong>Estimation, pas un avis fiscal.</strong>");
    expect(html).toContain('<a href="/fr/au-dela-de-l-argent/">');
  });

  it("gives each source its anchor, its authority, what cites it and each citation with its grid and its level", () => {
    const html = renderSource(view, sources[0]!, context);
    expect(html).toMatch(/^<article class="mt-source" id="source-cra-taux" data-source="cra-taux"/);
    expect(html).toContain('<abbr title="fixe la valeur" data-authority>A</abbr> <a href="https://www.canada.ca/fr" rel="noreferrer">Taux du RPC</a>');
    expect(textOf(html)).toContain("Son autorité : Elle fixe le taux.");
    expect(textOf(html)).toContain("Citée par 2 valeurs du calcul ; les formulaires de 2 cas de référence.");
    expect(html).toContain("<summary>Les 2 valeurs citées, leur grille et leur niveau</summary>");
    expect(html.match(/<li data-citation>/g)).toHaveLength(2);
    expect(html).toContain("<q>Le taux &#60;de cotisation&#62; est de 5,95 %.</q>");
    expect(textOf(html)).toContain("data/2026/federal/payroll.json $.cpp.baseRate , valeur lue 0,0595");
    expect(textOf(html)).toContain("relevée le 24 novembre 2026, règle interprétée d’un texte, capturée par un agent, valable jusqu’au 31 décembre 2026.");
    expect(html).toContain(`<a href="${captureUrl("2026-11-24-cra-taux")}" rel="noreferrer">Sa capture : 2026-11-24-cra-taux</a>`);
    expect(html).toContain('<span class="level level--official">Officiel</span>');
  });

  it("names what cites a source without citation: the oracles of the cases, the points beyond money, or nothing", () => {
    expect(usesOf(view, "cra-cdrp")).toEqual({ forms: 0, oracles: 2, points: [] });
    expect(textOf(renderSource(view, sources[1]!, context))).toContain("Citée par les oracles de 2 cas de référence.");
    const law = renderSource(view, sources[2]!, context);
    expect(law).toContain('au-delà de l’argent : <a href="/fr/au-dela-de-l-argent/#rent-increases" data-point-link="rent-increases">L’encadrement des loyers</a>, <a href="/fr/au-dela-de-l-argent/#bridges-and-commute"');
    expect(law).not.toContain("<details");
    expect(textOf(renderSource(view, sources[3]!, context))).toContain(fr.method.sources.unused);
  });

  it("leads to the page of the sources, each authority with its number of sources, and holds none of them (task 5.14a)", () => {
    const html = renderSourcesLink(view, context);
    expect(html).toMatch(/^<section class="mt-section" id="sources"/);
    expect([...html.matchAll(/data-authority-link="([^"]+)"><a href="([^"]+)">/g)].map((match) => [match[1], match[2]])).toEqual([
      ["A", "/fr/methode/sources/#autorite-A"],
      ["C", "/fr/methode/sources/#autorite-C"],
      ["D", "/fr/methode/sources/#autorite-D"],
    ]);
    expect(textOf(html)).toContain("Autorité A : fixe la valeur 3 sources");
    expect(html).toContain(`<a class="btn" href="/fr/methode/sources/" data-sources-link>${fr.method.sources.open}</a>`);
    const page = renderMethod(view, context);
    expect(page).not.toContain("data-source=");
    expect(page).not.toContain("data-citation");
    // Every link of the page to a source names the page of the sources, never an anchor of its own.
    expect(page).not.toMatch(/href="#source-/);
    expect([...page.matchAll(/href="([^"]*#source-[^"]+)"/g)].every((match) => match[1]?.startsWith("/fr/methode/sources/#"))).toBe(true);
  });
});

describe("the page of the sources", () => {
  it("indexes the authorities, then groups the sources by authority, in the order of the grid", () => {
    const html = renderSources(view, context);
    const index = /<nav class="bm-index mt-index"[\s\S]*?<\/nav>/.exec(html)?.[0] ?? "";
    expect([...index.matchAll(/<a href="#([^"]+)">/g)].map((match) => match[1])).toEqual(["autorite-A", "autorite-C", "autorite-D"]);
    expect([...html.matchAll(/data-authority-group="([^"]+)"/g)].map((match) => match[1])).toEqual(["A", "C", "D"]);
    expect([...html.matchAll(/<article class="mt-source" id="source-([^"]+)"/g)].map((match) => match[1])).toEqual(sources.map((source) => source.id));
    expect(html).toContain('<section class="mt-section mt-authority" id="autorite-A" data-authority-group="A" aria-labelledby="autorite-A-titre">');
    expect(html).toContain("<h2 id=\"autorite-A-titre\">Autorité A : fixe la valeur</h2>");
    expect(html).toMatch(/<h3 id="source-cra-taux-titre"><abbr title="fixe la valeur" data-authority>A<\/abbr>/);
  });
});
