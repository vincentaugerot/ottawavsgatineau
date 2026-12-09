import { describe, expect, it } from "vitest";
import { formatMoney } from "../../src/format/canadian.ts";
import { parseHousehold } from "../../src/simulator/household.ts";
import {
  archetypeOf,
  escapeHtml,
  fill,
  householdText,
  renderArchetypes,
  renderErrorSummary,
  renderFields,
  renderAsideSection,
  renderComparison,
  renderPurchase,
  renderResult,
  renderToConfirm,
  sheetGroups,
  sortedLines,
  traceSummary,
} from "../../src/simulator/render.ts";
import { context, ownerResponse, query, rentAssumption, response, step } from "../fixtures/comparison.ts";

describe("the result (task 5.26)", () => {
  const html = renderResult({ response, query, selected: "taxes-and-contributions", tab: "calc", fullTrace: false }, context);
  // The same, its no-break spaces (between the parts of a date, src/format/canadian.ts) read as spaces.
  const text = html.replaceAll("\u00a0", " ");
  const whole = (amount: number): string => formatMoney(amount, { cents: false });

  it("orders the lines from the largest effect on what is left to the smallest, in absolute value", () => {
    expect(sortedLines(response.lines).map((line) => line.id)).toEqual(["rent", "taxes-and-contributions", "benefits"]);
    const reversed = { ...response, lines: response.lines.map((line) => (line.id === "benefits" ? { ...line, effect: -5000 } : line)) };
    expect(sortedLines(reversed.lines)[0]?.id).toBe("benefits");
  });

  it("puts what is received first, the gross income at its head, then what is paid, each block by effect, each with its rule (task 5.32)", () => {
    const groups = sheetGroups(response.lines);
    expect(groups.received.map((line) => line.id)).toEqual(["benefits"]);
    expect(groups.paid.map((line) => line.id)).toEqual(["rent", "taxes-and-contributions"]);
    expect([...html.matchAll(/data-line-row="([^"]+)"/g)].map((match) => match[1])).toEqual(["benefits", "rent", "taxes-and-contributions"]);
    expect([...html.matchAll(/data-line-group="([^"]+)"/g)].map((match) => match[1])).toEqual(["received", "paid"]);
    expect(html).toContain('<h3 class="gl-gh"><span class="gl-gt">Ce que vous recevez</span><span class="gl-gr">Le côté qui vous donne le plus l’emporte.</span></h3>');
    expect(html).toContain('<h3 class="gl-gh"><span class="gl-gt">Ce que vous payez</span><span class="gl-gr">Le côté qui vous coûte le moins l’emporte.</span></h3>');
    const received = html.slice(html.indexOf('data-line-group="received"'), html.indexOf('data-line-group="paid"'));
    expect(received).toContain("Revenu d’emploi brut");
    expect(received.indexOf("Revenu d’emploi brut")).toBeLessThan(received.indexOf('data-line-row="benefits"'));
    const paid = html.slice(html.indexOf('data-line-group="paid"'), html.indexOf("data-remaining-row"));
    expect(paid).toContain("data-not-counted");
  });

  it("puts the verdict first: the side where more is left, by year and by month, then what is left on each side", () => {
    expect(html.indexOf('id="feuille"')).toBeLessThan(html.indexOf("data-line-row"));
    expect(html).toContain(`<h2 id="feuille" class="verdict-title" data-verdict>À Gatineau, il vous reste <span class="num verdict-gap">${whole(1634.38)}</span> de plus par an.</h2>`);
    expect(html).toContain(`Soit <span class="num month-gap">${whole(136.2)}</span> de plus par mois.`);
    expect(html).toContain(`data-remaining="ottawa">${whole(25211.15)}</span>`);
    expect(html).toContain(`data-monthly="gatineau">${formatMoney(2237.13)}</span>`);
    expect(html).toContain('<div class="score is-best">');
    expect(html).toContain(`<span style="width:${((25211.15 / 55000) * 100).toFixed(2)}%"></span>`);
    expect(html).toContain(`La barre : la part du revenu brut de ${whole(55000)} qu’il vous reste.`);
    const same = renderResult({ response: { ...response, remaining: { ...response.remaining, gap: 0 } }, query, selected: "", tab: "calc", fullTrace: false }, context);
    expect(same).toContain("Il vous reste autant des deux côtés.");
    expect(same).not.toContain("score is-best");
  });

  it("draws each line from its amount in Ottawa towards the side that its effect favours, as the API signs it, then its amount in Gatineau", () => {
    const row = (id: string): string => new RegExp(`data-line-row="${id}">([\\s\\S]*?)</h4>`).exec(html)?.[1] ?? "";
    expect(row("rent")).toContain(`<span class="num" data-line-amount="ottawa">${whole(19164)}</span></span><span class="gl-bar" aria-hidden="true"><span class="gl-half gl-half--o"></span><span class="gl-half gl-half--g"><span class="gl-b" style="width:72.00%"></span><span class="gl-v num">+${whole(2844)}</span></span></span><span class="gl-amt gl-amt--gatineau is-better"><span class="gl-city">Gatineau </span><span class="num" data-line-amount="gatineau">${whole(16320)}</span>`);
    expect(row("rent")).toContain(`Sur ce poste, il vous reste ${whole(2844)} de plus à Gatineau : vous y payez moins.`);
    expect(row("taxes-and-contributions")).toContain(`<span class="gl-half gl-half--o"><span class="gl-v num">+${whole(1629.7)}</span><span class="gl-b" style="width:${((1629.7 / 2844) * 72).toFixed(2)}%"></span></span>`);
    expect(row("taxes-and-contributions")).toContain("gl-amt--ottawa is-better");
    expect(row("benefits")).toContain(`Sur ce poste, il vous reste ${whole(453.08)} de plus à Gatineau : vous y recevez plus.`);
    expect(row("benefits")).toContain('<span class="dir dir--received">Reçu</span>');
    expect(html).toContain('<span class="level level--estimate">Estimation</span>');
    expect(html).toContain(`data-remaining-row><div class="gl-cols"><span class="gl-label"><span class="gl-name">Il vous reste</span>`);
    const level = { ...response, lines: response.lines.map((line) => (line.id === "rent" ? { ...line, effect: 0 } : line)) };
    expect(renderResult({ response: level, query, selected: "", tab: "calc", fullTrace: false }, context)).toContain('<span class="gl-zero">aucun écart</span>');
  });

  it("names the lines it does not count", () => {
    expect(html).toContain("Garde des enfants (aucun enfant en garde)");
    expect(html).toContain("Transport en commun (aucun trajet déclaré)");
    expect(html).not.toContain("Loyer ou impôt foncier (aucun logement déclaré)");
  });

  it("opens the detail of the selected line under it: its sentence, then its calculation, its sources and its assumptions in tabs", () => {
    expect(html).toContain('aria-expanded="true" aria-controls="detail-taxes-and-contributions"');
    expect(html).toContain('<div class="gl-detail" id="detail-rent" data-line-detail="rent" hidden></div>');
    expect(html).toContain('data-line-effect>Sur ce poste, il vous reste');
    const ottawa = /data-trace="ottawa">([\s\S]*?)<\/div>/.exec(html)?.[1] ?? "";
    expect([...ottawa.matchAll(/data-step="([^"]+)"/g)].map((match) => match[1])).toEqual(["total.taxes-and-contributions"]);
    expect(html).toContain('data-trace="gatineau"');
    expect(html).toContain("Voir toutes les lignes (12 à Ottawa, 1 à Gatineau)");
    expect(html).toContain('id="tab-taxes-and-contributions-sources" aria-controls="panel-taxes-and-contributions-sources" aria-selected="false" tabindex="-1" data-tab="sources">Les sources (1)</button>');
    expect(html).toContain('data-tab="assumptions">Les hypothèses (1)</button>');
    expect(html).toContain('<div role="tabpanel" id="panel-taxes-and-contributions-sources" aria-labelledby="tab-taxes-and-contributions-sources" data-panel="sources" hidden>');
    expect(/data-line-assumptions>([\s\S]*?)<\/ul>/.exec(html)?.[1]).toBe('<li data-assumption="workplace.ottawa">Une hypothèse des impôts.</li>');
    expect(html).toContain("Taux &#60;fédéraux&#62;");
    expect(html).toContain("Les 2 valeurs lues");
    expect(text).toContain("relevée le 24 novembre 2026, lue telle quelle, capturée par un agent");
    expect(text).toContain("règle interprétée d’un texte, revue par une seconde lecture, valable jusqu’au 31 décembre 2026");

    const full = renderResult({ response, query, selected: "taxes-and-contributions", tab: "sources", fullTrace: true }, context);
    expect([...full.matchAll(/data-step="federal\./g)]).toHaveLength(11);
    expect(full).toContain("Voir les lignes qui comptent");
    expect(full).toContain("T1, annexe 8, partie 3, ligne 12");
    expect(full).toContain('aria-selected="true" tabindex="0" data-tab="sources"');
    expect(full).toContain('data-panel="calc" hidden>');
  });

  it("opens no detail until a line is chosen", () => {
    const closed = renderResult({ response, query, selected: "", tab: "calc", fullTrace: false }, context);
    expect(closed).not.toContain('aria-expanded="true"');
    expect(closed).not.toContain("data-line-effect");
  });

  it("writes every line whole on a page without island, each a folded block, the line of the largest effect open", () => {
    const page = renderComparison({ response, query, selected: "", tab: "calc", fullTrace: false }, context, "static", { household: true });
    expect([...page.matchAll(/<details class="gl-row" id="poste-([^"]+)"[^>]*?( open)?>/g)].map((match) => `${match[1]}${match[2] ?? ""}`)).toEqual(["benefits", "rent open", "taxes-and-contributions"]);
    expect(page).not.toContain('role="tab"');
    expect(page).toContain('<details class="ld-all"><summary>Voir toutes les lignes (12 à Ottawa, 1 à Gatineau)</summary>');
    expect(page).toContain("<h3>Les sources du poste</h3>");
    expect(page).toContain(`<p class="household" data-household>${escapeHtml(householdText(response, context))}</p>`);
    expect(page).toContain("Dépliez un poste");
  });

  it("links an assumption to the point beyond money it leads to, in the detail of its line and among all the assumptions", () => {
    const rent = renderResult({ response, query, selected: "rent", tab: "assumptions", fullTrace: false }, context);
    expect(/data-line-assumptions>([\s\S]*?)<\/ul>/.exec(rent)?.[1]).toBe(rentAssumption);
    expect(/data-assumptions>([\s\S]*?)<\/ul>/.exec(rent)?.[1]).toBe(`<li data-assumption="workplace.ottawa">Une hypothèse des impôts.</li>${rentAssumption}`);
    expect(renderResult({ response, query, selected: "rent", tab: "calc", fullTrace: false }, { ...context, beyondMoney: {} })).not.toContain("beyond-link");
  });

  it("says a line without an assumption of its own", () => {
    const benefits = renderResult({ response, query, selected: "benefits", tab: "assumptions", fullTrace: false }, context);
    expect(benefits).toContain("Aucune hypothèse propre à ce poste.");
    expect(benefits).not.toContain('data-action="trace"');
  });

  it("shows the cash flow apart, in a card with its due dates and its notes, then the assumptions and the edition", () => {
    expect(html).toContain('<section class="aside-section" id="tresorerie" aria-labelledby="a-part-titre">');
    expect(html).toContain("Vous, à Gatineau, employeur à Ottawa");
    expect(text).toContain("Aucun acompte exigé ; solde dû le 30 avril 2027.");
    expect(html).toContain("T4127, page 24, étape 6");
    expect(html).toContain("<li>Dix paies égales.</li>");
    expect(html).toContain("Lire les 2 hypothèses");
    expect(html).toContain('empreinte <span class="num" title="bef07c6e0123456789abcdef0123456789abcdef0123456789abcdef01234567">bef07c6e</span>');
    expect(text).toContain("Niveaux de confiance au 27 novembre 2026.");
    const without = renderResult({ response: { ...response, cashFlows: [] }, query, selected: "rent", tab: "calc", fullTrace: false }, context);
    expect(without).not.toContain('id="tresorerie"');
    expect(without).not.toContain("aside-section");
  });

  it("says under the sheet what the level « À confirmer » means, with the link to the page of the method (task 5.13)", () => {
    const sentence = /<p class="note note--level" data-to-confirm>([\s\S]*?)<\/p>/.exec(html)?.[1];
    expect(sentence).toBe(
      "« À confirmer » : le poste est calculé sur des valeurs relevées à leur source et capturées, dont une au moins attend encore la seconde lecture qui la retrouve ; ce n’est ni une erreur signalée, ni encore un chiffre officiel. " +
        '<a href="/fr/methode/#a-confirmer">Ce que dit chaque niveau</a>',
    );
    expect(html.indexOf("data-to-confirm")).toBeGreaterThan(html.indexOf('<p class="note">'));
    expect(html.indexOf("data-to-confirm")).toBeLessThan(html.indexOf("data-cash-flow"));
    expect(renderToConfirm(response, context)).toBe(`<p class="note note--level" data-to-confirm>${sentence}</p>`);
  });

  it("says nothing of the level « À confirmer » when no line of the sheet has it", () => {
    const confirmed = {
      ...response,
      lines: response.lines.map((line) => ({ ...line, confidence: { ...line.confidence, level: line.confidence.level === "to-confirm" ? "official" : line.confidence.level } })),
    };
    expect(renderToConfirm(confirmed, context)).toBe("");
    expect(renderResult({ response: confirmed, query, selected: "rent", tab: "calc", fullTrace: false }, context)).not.toContain("data-to-confirm");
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

describe("the result of an owner (task 5.21)", () => {
  const ownerQuery = "year=2026&income=55000&workplace=ottawa&ottawaHomePrice=400000&gatineauHomePrice=500000&firstHome=true";
  const html = renderResult({ response: ownerResponse, query: ownerQuery, selected: "property-tax", tab: "calc", fullTrace: false }, context);

  it("describes the house of each side, and never names the rent that an owner does not pay", () => {
    expect(householdText(ownerResponse, context)).toContain(
      `Une maison achetée ${formatMoney(400000, { cents: false })} à Ottawa ou ${formatMoney(500000, { cents: false })} à Gatineau, premier logement.`,
    );
    expect(householdText({ ...ownerResponse, home: { ottawaPrice: 1, gatineauPrice: 2, firstHome: false } }, context)).toContain("pas un premier logement.");
    expect(html).toContain('data-line-row="property-tax"');
    expect(html).not.toContain("Loyer ou impôt foncier");
    expect(renderResult({ response: { ...response, dwelling: null, lines: response.lines.filter((line) => line.id !== "rent") }, query, selected: "benefits", tab: "calc", fullTrace: false }, context)).toContain(
      "Loyer ou impôt foncier (aucun logement déclaré)",
    );
  });

  it("shows the purchase apart, in a card: what it costs once on each side, the side where it costs less, its traces, its assumptions and its sources", () => {
    const purchase = renderPurchase(ownerResponse, context);
    expect(purchase).toContain('<h3 id="achat-titre">Achat de la maison</h3>');
    expect(purchase).toContain(`data-purchase="ottawa">${formatMoney(-925, { cents: false })}</span>`);
    expect(purchase).toContain(`data-purchase="gatineau">${formatMoney(-2111.13, { cents: false })}</span>`);
    expect(purchase).toContain(`data-purchase-effect>L’achat coûte ${formatMoney(1186.13, { cents: false })} de moins à Gatineau.`);
    expect([...purchase.matchAll(/data-step="([^"]+)"/g)].map((match) => match[1])).toEqual([
      "purchase.transfer-tax",
      "purchase.first-home-refund",
      "purchase.total",
      "purchase.transfer-tax",
      "purchase.total",
    ]);
    expect(purchase).toContain(`${formatMoney(5610.5)}</td>`);
    expect(purchase).toContain('<li data-assumption="home.purchase">L’achat est compté à part.</li>');
    expect(purchase).not.toContain("home.mortgage-and-insurance");
    expect(purchase).toContain(context.t.purchase.lead);
    expect(purchase).toContain('<span class="level level--to-confirm">À confirmer</span>');
    expect(html.indexOf('id="achat"')).toBeLessThan(html.indexOf("data-cash-flow"));
    expect(html.indexOf('id="achat"')).toBeLessThan(html.indexOf('id="hypotheses-titre"'));
    expect(renderPurchase(response, context)).toBe("");
    expect(renderAsideSection({ ...response, cashFlows: [] }, context)).toBe("");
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

  it("asks how the household lives, then the fields of a tenant or of an owner (task 5.21)", () => {
    const none = renderFields(parseHousehold("year=2026&income=55000"), {}, context);
    expect(none).toContain('name="tenure-choice" id="tenure-choice-0" value="" checked');
    expect(none).not.toContain('name="bedrooms-choice"');
    expect(none).not.toContain('name="home-price-ottawa"');

    const tenant = renderFields(parseHousehold("year=2026&income=55000&bedrooms=studio&heatingIncluded=false"), {}, context);
    expect(tenant).toContain('name="tenure-choice" id="tenure-choice-1" value="tenant" checked');
    expect(tenant).toContain('name="bedrooms-choice" id="bedrooms-choice-0" value="studio" checked');
    expect(tenant).not.toContain('value="" checked><label for="bedrooms-choice');
    expect(tenant).not.toContain('name="first-home"');

    const owner = renderFields(parseHousehold("year=2026&income=55000&ottawaHomePrice=400000&gatineauHomePrice=&firstHome=true"), {}, context);
    expect(owner).toContain('name="tenure-choice" id="tenure-choice-2" value="owner" checked');
    expect(owner).toContain('<label for="home-price-ottawa">Prix de la maison à Ottawa</label>');
    expect(owner).toContain('id="home-price-ottawa" name="home-price-ottawa" type="text" inputmode="numeric" autocomplete="off" spellcheck="false" value="400000"');
    expect(owner).toContain('id="home-price-gatineau" name="home-price-gatineau" type="text" inputmode="numeric" autocomplete="off" spellcheck="false" value=""');
    expect(owner).toContain('<input type="checkbox" id="first-home" name="first-home" checked aria-describedby="first-home-help">');
    expect(owner).not.toContain('name="bedrooms-choice"');
    expect(owner).not.toContain('name="heating"');

    const both = renderFields(parseHousehold("year=2026&income=1&bedrooms=studio&ottawaHomePrice=1&gatineauHomePrice=1"), {}, context);
    expect(both).toContain('name="bedrooms-choice"');
    expect(both).toContain('name="home-price-ottawa"');
  });

  it("shows each message of a 400 of the house under its field", () => {
    const errors = { ottawaHomePrice: ["Le prix va de 50 000 $ à 10 000 000 $."], gatineauHomePrice: ["Vide."], firstHome: ["Ni true ni false."] };
    const html = renderFields(parseHousehold("year=2026&income=1&ottawaHomePrice=1&gatineauHomePrice=&firstHome=oui"), errors, context);
    expect(html).toContain('id="home-price-ottawa-error"');
    expect(html).toContain('id="home-price-gatineau-error"');
    expect(html).toContain('<input type="checkbox" id="first-home" name="first-home" aria-invalid="true" aria-describedby="first-home-help first-home-error">');
    expect(html).toMatch(/id="first-home-error"><span class="field-error-prefix">Erreur :<\/span> Ni true ni false\.<\/p>/);

    const summary = renderErrorSummary(errors, context);
    expect(summary).toContain('<a href="#home-price-ottawa">Prix de la maison à Ottawa</a> : Le prix va de 50 000 $ à 10 000 000 $.');
    expect(summary).toContain('<a href="#home-price-gatineau">Prix de la maison à Gatineau</a> : Vide.');
    expect(summary).toContain('<a href="#first-home">Premier achat</a> : Ni true ni false.');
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
