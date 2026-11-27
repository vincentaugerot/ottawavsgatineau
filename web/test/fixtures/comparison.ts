// A response of GET /comparisons and the context of the simulator, written for the tests of the HTML that the site writes of a
// response: the simulator (test/simulator/render.test.ts), the pages of the household archetypes (test/archetypes/) and of the
// neighbourhoods (test/neighbourhoods/).
import type { Schemas } from "../../src/api/client.ts";
import { messagesOf } from "../../src/i18n/index.ts";
import type { SimulatorContext } from "../../src/simulator/render.ts";

type Comparison = Schemas["ComparisonDto"];
type Step = Schemas["StepDto"];

export const fr = messagesOf("fr");
export const query = "year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true";
export const context: SimulatorContext = {
  t: fr.simulator,
  forms: fr.forms,
  archetypes: [{ code: "navetteur", name: "Navetteur vers Ottawa", description: "Une personne qui travaille à Ottawa.", query, ottawaCase: "o", gatineauCase: "g" }],
  neighbourhoods: [
    { city: "ottawa", code: "kanata", name: "Kanata", bedrooms: ["one-bedroom"], rents: [] },
    { city: "ottawa", code: "alta-vista", name: "Alta Vista", bedrooms: ["one-bedroom", "studio"], rents: [] },
    { city: "ottawa", code: "barrhaven", name: "Barrhaven", bedrooms: ["three-bedrooms-or-more"], rents: [] },
    { city: "gatineau", code: "hull", name: "Hull", bedrooms: ["one-bedroom"], rents: [] },
  ],
  beyondMoney: { "housing.rent-source": { point: "rent-increases", title: "L’encadrement <des> loyers", href: "/fr/au-dela-de-l-argent/#rent-increases" } },
};

/** The assumption of the rent with its link to the point beyond money of the context, escaped. */
export const rentAssumption =
  '<li data-assumption="housing.rent-source">Une hypothèse du loyer. <a class="beyond-link" href="/fr/au-dela-de-l-argent/#rent-increases" data-beyond-money="rent-increases">Au-delà de l’argent : L’encadrement &#60;des&#62; loyers</a></li>';

export const step = (lineId: string, amount: number, form: string | null = null, formLine: string | null = null): Step => ({ lineId, label: `Ligne ${lineId}`, form, formLine, amount });

export const source: Schemas["LineSourceDto"] = {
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

export const response: Comparison = {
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
