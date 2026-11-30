// The lines of a reference case grouped by the line item of a comparison that they compute (task 4.10): a choice of the site, not a
// value of the API, on the stable line identifiers of data/reference-cases/README.md. The build checks it against the API (checkPostes):
// every step of the trace of every line of the comparisons of the archetypes falls under that line, and every line item of the API
// has its entry, so that a new line identifier or a new line item stops the build until this table names it. It imports no
// translation file, so that the end-to-end tests import it under Node.
import type { Schemas } from "../api/client.ts";

type Comparison = Schemas["ComparisonDto"];

/** The cash flow of an adult who works on the other side: not a line item of the result, but lines of the cases all the same. */
export const cashFlow = "cash-flow";

/** The purchase of the house of an owner (task 5.20): a line apart of the response, which never changes what is left. */
export const purchase = "purchase";

/**
 * The line items of a comparison in the order of the calculation (LineItem, in the domain of Comparison), each with the prefixes of
 * the identifiers of its lines: a prefix names the identifier itself or those that it starts followed by a full stop.
 */
export const postePrefixes = {
  "taxes-and-contributions": ["cpp", "qpp", "ei", "qpip", "federal", "ontario", "quebec", "total"],
  childcare: ["childcare"],
  benefits: ["benefits"],
  rent: ["housing.rent"],
  "property-tax": ["property"],
  "electricity-and-heating": ["housing.energy", "electricity", "natural-gas"],
  "sales-tax": ["sales-tax"],
  car: ["car"],
  transit: ["transit"],
  [cashFlow]: ["withholding", "settlement", "instalments"],
  [purchase]: ["purchase"],
} as const satisfies Readonly<Record<string, readonly string[]>>;

export type Poste = keyof typeof postePrefixes;

export const postes = Object.keys(postePrefixes) as Poste[];

/** A line identifier without the adult of a couple that prefixes it: adult-2.federal.net-tax is federal.net-tax. */
export function withoutAdult(lineId: string): string {
  return lineId.replace(/^adult-\d+\./, "");
}

/** The line item whose lines include this identifier, the longest prefix first (housing.rent before housing), or undefined. */
export function posteOf(lineId: string): Poste | undefined {
  const id = withoutAdult(lineId);
  let found: { poste: Poste; length: number } | undefined;
  for (const poste of postes) {
    for (const prefix of postePrefixes[poste] as readonly string[]) {
      if ((id === prefix || id.startsWith(`${prefix}.`)) && (found === undefined || prefix.length > found.length)) {
        found = { poste, length: prefix.length };
      }
    }
  }
  return found?.poste;
}

/**
 * The name of each line item, as the API serves it in the comparisons of the archetypes, the purchase of the house apart included,
 * after checking the table against them: the build stops on a line item of the API that the table does not have, on a step of a
 * trace that falls under another line item, and on a line item of the table that no comparison names (the page could not title it).
 */
export function checkPostes(comparisons: readonly Comparison[]): ReadonlyMap<Exclude<Poste, typeof cashFlow>, string> {
  const labels = new Map<Exclude<Poste, typeof cashFlow>, string>();
  for (const comparison of comparisons) {
    for (const line of comparison.lines) {
      if (!(line.id in postePrefixes) || line.id === cashFlow || line.id === purchase) {
        throw new Error(`GET /comparisons: the line item « ${line.id} » has no prefixes in src/method/postes.ts.`);
      }
      const poste = line.id as Exclude<Poste, typeof cashFlow>;
      labels.set(poste, labels.get(poste) ?? line.label);
      for (const step of [...line.trace.ottawa, ...line.trace.gatineau]) {
        if (posteOf(step.lineId) !== poste) {
          throw new Error(`GET /comparisons: the step « ${step.lineId} » of the line item « ${poste} » falls under « ${posteOf(step.lineId) ?? "none"} » in src/method/postes.ts.`);
        }
      }
    }
    if (comparison.purchase) {
      if (comparison.purchase.id !== purchase) {
        throw new Error(`GET /comparisons: the purchase of the house is the line item « ${comparison.purchase.id} », not « ${purchase} » of src/method/postes.ts.`);
      }
      labels.set(purchase, labels.get(purchase) ?? comparison.purchase.label);
      for (const step of [...comparison.purchase.trace.ottawa, ...comparison.purchase.trace.gatineau]) {
        if (posteOf(step.lineId) !== purchase) {
          throw new Error(`GET /comparisons: the step « ${step.lineId} » of the purchase falls under « ${posteOf(step.lineId) ?? "none"} » in src/method/postes.ts.`);
        }
      }
    }
    for (const flow of comparison.cashFlows) {
      for (const step of flow.trace) {
        if (posteOf(step.lineId) !== cashFlow) {
          throw new Error(`GET /comparisons: the step « ${step.lineId} » of a cash flow falls under « ${posteOf(step.lineId) ?? "none"} » in src/method/postes.ts.`);
        }
      }
    }
  }
  for (const poste of postes) {
    if (poste !== cashFlow && !labels.has(poste)) {
      throw new Error(`GET /comparisons: no comparison of the archetypes has the line item « ${poste} » of src/method/postes.ts, whose name the page needs.`);
    }
  }
  return labels;
}
