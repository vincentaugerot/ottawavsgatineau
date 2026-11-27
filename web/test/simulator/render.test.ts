import { describe, expect, it } from "vitest";
import type { Schemas } from "../../src/api/client.ts";
import { formatMoney, formatSignedMoney } from "../../src/format/canadian.ts";
import { messagesOf } from "../../src/i18n/index.ts";
import { parseHousehold } from "../../src/simulator/household.ts";
import {
  archetypeOf,
  escapeHtml,
  fill,
  householdText,
  renderArchetypes,
  renderErrorSummary,
  renderFields,
  renderResult,
  sortedLines,
  traceSummary,
  type SimulatorContext,
} from "../../src/simulator/render.ts";

type Comparison = Schemas["ComparisonDto"];
type Step = Schemas["StepDto"];

const fr = messagesOf("fr");
const query = "year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true";
const context: SimulatorContext = {
  t: fr.simulator,
  forms: fr.forms,
  archetypes: [{ code: "navetteur", name: "Navetteur vers Ottawa", description: "Une personne qui travaille à Ottawa.", query, ottawaCase: "o", gatineauCase: "g" }],
  neighbourhoods: [
    { city: "ottawa", code: "kanata", name: "Kanata", bedrooms: ["one-bedroom"] },
    { city: "ottawa", code: "alta-vista", name: "Alta Vista", bedrooms: ["one-bedroom", "studio"] },
    { city: "ottawa", code: "barrhaven", name: "Barrhaven", bedrooms: ["three-bedrooms-or-more"] },
    { city: "gatineau", code: "hull", name: "Hull", bedrooms: ["one-bedroom"] },
  ],
};

const step = (lineId: string, amount: number, form: string | null = null, formLine: string | null = null): Step => ({ lineId, label: `Ligne ${lineId}`, form, formLine, amount });

const source: Schemas["LineSourceDto"] = {
  id: "cra",
  publisher: "Agence du revenu du Canada",
  title: "Taux <fédéraux>",
  url: "https://www.canada.ca/fr.html",
  authority: "A",
  citations: [
    { quote: "15 %", location: "Tableau 1", recordedOn: "2026-11-24", interpretation: 1, verification: "captured", confidence: "to-confirm" },
    { quote: "1 234 $", location: "Tableau 2", recordedOn: "2026-11-25", interpretation: 3, verification: "reviewed", validUntil: "2026-12-31", confidence: "official" },
  ],
};

const response: Comparison = {
  year: 2026,
  grossIncome: 55000,
  adults: [{ number: 1, employmentIncome: 55000, workplace: "ottawa", transit: { teleworkDaysPerWeek: 2 } }],
  children: [{ number: 1, age: 3, childcare: { daysPerWeek: 5, subsidized: false, dailyRate: 54.5 } }],
  dwelling: { bedrooms: "one-bedroom", ottawaNeighbourhood: "kanata", gatineauNeighbourhood: null, heatingIncluded: true },
  cars: [{ number: 1, annualKilometres: 15000 }],
  lines: [
    {
      id: "taxes-and-contributions",
      label: "Impôts et cotisations",
      direction: "paid",
      ottawa: 11138.72,
      gatineau: 12768.42,
      gap: 1629.7,
      confidence: { level: "to-confirm", oldestRecordedOn: "2026-11-24" },
      sources: [source],
      trace: {
        ottawa: [...Array.from({ length: 11 }, (_, index) => step(`federal.step-${index}`, index, "t1-schedule-8", "partie 3, ligne 12")), step("total.taxes-and-contributions", 11138.72)],
        gatineau: [step("quebec.tax", 12768.42, "tp1", "450")],
      },
    },
    {
      id: "benefits",
      label: "Allocations et crédits remboursables",
      direction: "received",
      ottawa: 513.87,
      gatineau: 966.95,
      gap: 453.08,
      confidence: { level: "official", oldestRecordedOn: "2026-11-24" },
      sources: [],
      trace: { ottawa: [step("benefits.total", 513.87)], gatineau: [step("benefits.total", 966.95)] },
    },
    {
      id: "rent",
      label: "Loyer",
      direction: "paid",
      ottawa: 19164,
      gatineau: 16320,
      gap: -2844,
      confidence: { level: "estimate", oldestRecordedOn: "2026-11-26" },
      sources: [],
      trace: { ottawa: [step("housing.rent", 19164)], gatineau: [step("housing.rent", 16320)] },
    },
  ],
  remaining: { ottawa: 25211.15, gatineau: 26845.53, gap: 1634.38 },
  monthlyRemaining: { ottawa: 2100.93, gatineau: 2237.13, gap: 136.2 },
  assumptions: [
    { id: "workplace.ottawa", text: "Une hypothèse des impôts.", lines: ["taxes-and-contributions"] },
    { id: "housing.rent-source", text: "Une hypothèse du loyer.", lines: ["rent"] },
  ],
  cashFlows: [
    {
      adult: 1,
      side: "gatineau",
      trace: [step("withholding.federal", 4632.1, "t4127-page-24", "étape 6"), step("settlement.quebec-balance", 1557.26)],
      confidence: { level: "to-confirm", oldestRecordedOn: "2026-11-24" },
      sources: [source],
      instalmentDueDates: [],
      balanceDueDate: "2027-04-30",
      notes: [{ id: "cash-flow.pay-periods", text: "Dix paies égales." }],
    },
  ],
  edition: { years: [2026], fingerprint: "bef07c6e0123456789abcdef0123456789abcdef0123456789abcdef01234567" },
  confidenceOn: "2026-11-27",
};

describe("the result", () => {
  const html = renderResult({ response, query, selected: "taxes-and-contributions", side: "ottawa", fullTrace: false }, context);
  // The same, its no-break spaces (between the parts of a date, src/format/canadian.ts) read as spaces.
  const text = html.replaceAll("\u00a0", " ");

  it("orders the lines from the largest gap to the smallest, in absolute value", () => {
    expect(sortedLines(response.lines).map((line) => line.id)).toEqual(["rent", "taxes-and-contributions", "benefits"]);
    expect([...html.matchAll(/data-line-row="([^"]+)"/g)].map((match) => match[1])).toEqual(["rent", "taxes-and-contributions", "benefits"]);
  });

  it("shows what is left on each side by year and by month, and each line with its direction, its amounts, its gap and its level", () => {
    expect(html).toContain(`data-remaining="ottawa">${formatMoney(25211.15, { cents: false })}</span>`);
    expect(html).toContain(`data-monthly="gatineau">${formatMoney(2237.13)}</span>`);
    expect(html).toContain(formatSignedMoney(-2844));
    expect(html).toContain(formatSignedMoney(1634.38));
    expect(html).toContain('<span class="dir dir--received">Reçu</span>');
    expect(html).toContain('<span class="level level--estimate">Estimation</span>');
    expect(html).toContain(`<span class="num">${formatMoney(1634.38)}</span>`);
    expect(html).toContain("À Gatineau, il vous reste");
  });

  it("names the archetype of its query, and the lines it does not count", () => {
    expect(html).toContain('<h2 id="feuille">Navetteur vers Ottawa</h2>');
    expect(html).toContain("Garde des enfants (aucun enfant en garde)");
    expect(html).toContain("Transport en commun (aucun trajet déclaré)");
    expect(html).not.toContain("Loyer (aucun logement déclaré)");
    expect(renderResult({ response, query: "year=2026&income=1", selected: "rent", side: "ottawa", fullTrace: false }, context)).toContain(
      '<h2 id="feuille">Votre foyer</h2>',
    );
  });

  it("opens the detail of the selected line: the totals of a long trace, the forms, its assumptions, its sources and the values read", () => {
    expect(html).toContain('<h2 id="detail-titre" tabindex="-1">Impôts et cotisations</h2>');
    const ottawa = /data-trace="ottawa">([\s\S]*?)<\/div>/.exec(html)?.[1] ?? "";
    expect([...ottawa.matchAll(/data-step="([^"]+)"/g)].map((match) => match[1])).toEqual(["total.taxes-and-contributions"]);
    expect(html).toContain("Voir toutes les lignes (12 à Ottawa, 1 à Gatineau)");
    expect(/data-line-assumptions>([\s\S]*?)<\/ul>/.exec(html)?.[1]).toBe("<li>Une hypothèse des impôts.</li>");
    expect(html).toContain("Taux &#60;fédéraux&#62;");
    expect(html).toContain("Les 2 valeurs lues");
    expect(text).toContain("relevée le 24 novembre 2026, lue telle quelle, capturée par un agent");
    expect(text).toContain("règle interprétée d’un texte, revue par le mainteneur, valable jusqu’au 31 décembre 2026");
    expect(html).toContain('<div role="tabpanel" id="panel-gatineau" aria-labelledby="tab-gatineau" data-trace="gatineau" hidden>');

    const full = renderResult({ response, query, selected: "taxes-and-contributions", side: "gatineau", fullTrace: true }, context);
    expect([...full.matchAll(/data-step="federal\./g)]).toHaveLength(11);
    expect(full).toContain("Voir les lignes qui comptent");
    expect(full).toContain("T1, annexe 8, partie 3, ligne 12");
    expect(full).toContain('aria-selected="true" tabindex="0" data-side="gatineau"');
  });

  it("says a line without an assumption of its own", () => {
    const benefits = renderResult({ response, query, selected: "benefits", side: "ottawa", fullTrace: false }, context);
    expect(benefits).toContain("Aucune hypothèse propre à ce poste.");
    expect(benefits).not.toContain("data-action=\"trace\"");
  });

  it("shows the cash flow apart, its due dates and its notes, then the assumptions and the edition", () => {
    expect(html).toContain("Vous, à Gatineau, employeur à Ottawa");
    expect(text).toContain("Aucun acompte exigé ; solde dû le 30 avril 2027.");
    expect(html).toContain("T4127, page 24, étape 6");
    expect(html).toContain("<li>Dix paies égales.</li>");
    expect(html).toContain("Lire les 2 hypothèses");
    expect(html).toContain('empreinte <span class="num" title="bef07c6e0123456789abcdef0123456789abcdef0123456789abcdef01234567">bef07c6e</span>');
    expect(text).toContain("Niveaux de confiance au 27 novembre 2026.");
    const without = renderResult({ response: { ...response, cashFlows: [] }, query, selected: "rent", side: "ottawa", fullTrace: false }, context);
    expect(without).not.toContain('id="tresorerie"');
  });

  it("describes the household from the response", () => {
    expect(householdText(response, context)).toBe(
      `Une personne, ${formatMoney(55000, { cents: false })} par an, employeur à Ottawa, au bureau en transport en commun, 2 jours de télétravail par semaine. ` +
        `Enfants : 3 ans, en garde 5 jours par semaine, place à ${formatMoney(54.5)} par jour. ` +
        "Une chambre, Kanata à Ottawa, moyenne de la ville à Gatineau, chauffage compris. " +
        "Auto : 15 000 km par an.",
    );
  });
});

describe("the form", () => {
  it("shows a field for each parameter of the household, and only the neighbourhoods that publish its bedrooms", () => {
    const html = renderFields(parseHousehold("year=2026&income=55000&workplace=ottawa&child=3,5,54&bedrooms=one-bedroom&heatingIncluded=true&car=12000&transitTeleworkDays=2"), {}, context);
    expect(html).toContain('id="income-0" name="income-0" type="text" inputmode="decimal" autocomplete="off" spellcheck="false" value="55000"');
    expect(html).toContain('name="workplace-0-choice" id="workplace-0-choice-1" value="ottawa" checked');
    expect(html).toContain('name="telework-0-choice" id="telework-0-choice-2" value="2" checked');
    expect(html).toContain('<option value="3" selected>3 ans</option>');
    expect(html).toContain('id="rate-0" name="rate-0"');
    expect(html).toContain("Alta Vista</option>");
    expect(html).toContain("Kanata</option>");
    expect(html).not.toContain("Barrhaven");
    expect(html).toContain('<input type="checkbox" id="heating" name="heating" checked>');
    expect(html).toContain('value="12000"');
    expect(html).toContain('<input type="hidden" name="year" value="2026">');
  });

  it("hides what goes with an absent choice, unless the address gives it", () => {
    const plain = renderFields(parseHousehold("year=2026&income=55000&child=8"), {}, context);
    expect(plain).not.toContain('name="transit-0"');
    expect(plain).not.toContain('name="care-0"');
    expect(plain).not.toContain('name="neighbourhood-ottawa"');
    expect(plain).not.toContain('name="heating"');

    const given = renderFields(parseHousehold("year=2026&income=55000&child=8,5&ottawaNeighbourhood=nowhere&heatingIncluded=true&transitTeleworkDays=2"), {}, context);
    expect(given).toContain('name="transit-0" checked');
    expect(given).toContain('name="care-0" checked');
    expect(given).toContain('<option value="nowhere" selected>nowhere</option>');
    expect(given).toContain('name="heating" checked');
  });

  it("shows each message of a 400 under its field, and in a summary that links to it", () => {
    const errors = { income: ["Le revenu manque."], "child[0]": ["Trop vieux pour la garde."], year: ["Une année des données."] };
    const html = renderFields(parseHousehold("year=2025&income=&child=8,5"), errors, context);
    expect(html).toContain('id="income-0-error"');
    expect(html).toContain('aria-invalid="true" aria-describedby="income-0-error"');
    expect(html).toMatch(/id="child-0-error"><span class="field-error-prefix">Erreur :<\/span> Trop vieux pour la garde\.<\/p>/);

    const summary = renderErrorSummary(errors, context);
    expect(summary).toContain('<a href="#income-0">Revenu, adulte 1</a> : Le revenu manque.');
    expect(summary).toContain('<a href="#child-0">Enfant 1</a> : Trop vieux pour la garde.');
    expect(summary).toContain("<li>Année du calcul : Une année des données.</li>");
    expect(renderErrorSummary({}, context)).toBe("");
  });

  it("presses the archetype of the query, whatever the order of its parameters", () => {
    expect(archetypeOf(context, "heatingIncluded=true&year=2026&bedrooms=one-bedroom&income=55000&workplace=ottawa")?.code).toBe("navetteur");
    expect(renderArchetypes(context, query)).toContain('aria-pressed="true"');
    expect(renderArchetypes(context, "year=2026&income=1")).toContain('aria-pressed="false"');
  });
});

describe("the helpers", () => {
  it("escape what the API writes, and fill the texts", () => {
    expect(escapeHtml(`<a href="x">l'été & co</a>`)).toBe("&#60;a href=&#34;x&#34;&#62;l&#39;été &#38; co&#60;/a&#62;");
    expect(fill("Adulte {n}, {missing}", { n: 2 })).toBe("Adulte 2, {missing}");
  });

  it("keep a short trace whole, and the totals and the last step of a long one", () => {
    const short = [step("a", 1), step("b", 2)];
    expect(traceSummary(short)).toBe(short);
    const long = [...Array.from({ length: 10 }, (_, index) => step(`adult-1.x-${index}`, index)), step("adult-1.total.income-tax", 1), step("y", 2)];
    expect(traceSummary(long).map((candidate) => candidate.lineId)).toEqual(["adult-1.total.income-tax", "y"]);
  });
});
