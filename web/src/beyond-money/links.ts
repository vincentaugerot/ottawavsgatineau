// The assumptions of a comparison that lead to a point beyond money (task 4.9): a choice of the site, not a value of the API. Each
// entry names an assumption by the identifier that GET /comparisons gives it (Assumption, in the domain of Comparison) and a point by
// the identifier that GET /sources/beyond-money gives it. The end-to-end tests check that the API serves each of them
// (e2e/beyond-money.spec.ts), and the build stops on a point that the API does not serve (beyondMoneyLinks). It imports no
// translation file, so that the end-to-end tests import it under Node.
import type { Locale } from "../i18n/locales.ts";
import { beyondMoneyPointHref } from "../i18n/pages.ts";
import type { BeyondMoneyPoint } from "./data.ts";

/** The point beyond money that each assumption leads to, in the order of the lines whose assumptions they are. */
export const assumptionPoints = {
  // The rent of the SCHL, below the rent a newcomer finds: what limits a rise, on each side.
  "housing.rent-source": "rent-increases",
  // The car insurance that the line « Auto » estimates: the regime of each province, private or shared with the SAAQ.
  "car.insurance-estimate": "car-insurance-regime",
  // The licence of an established year, not that of the year of arrival: what a newcomer does with the licence of elsewhere.
  "car.registration-and-licence": "driving-licence",
  // The days of care of a child, all year long: the place itself, scarce on both sides.
  "childcare.days": "childcare-scarcity",
  // The public transit of the adults alone: that of the children, which the comparison does not count.
  "transit.rule": "children-transit",
} as const satisfies Readonly<Record<string, string>>;

/** Where an assumption leads: the point, its title as the API serves it, and its anchor on the page. */
export interface BeyondMoneyLink {
  readonly point: string;
  readonly title: string;
  readonly href: string;
}

/** The links of the assumptions in a language, by assumption: the build stops when the API does not serve a point of the table. */
export function beyondMoneyLinks(points: readonly BeyondMoneyPoint[], locale: Locale): Readonly<Record<string, BeyondMoneyLink>> {
  return Object.fromEntries(
    Object.entries(assumptionPoints).map(([assumption, pointId]) => {
      const point = points.find((candidate) => candidate.id === pointId);
      if (point === undefined) {
        throw new Error(`GET /sources/beyond-money: no point « ${pointId} », to which the assumption « ${assumption} » leads (src/beyond-money/links.ts).`);
      }
      return [assumption, { point: point.id, title: point.title, href: beyondMoneyPointHref(point.id, locale) }];
    }),
  );
}
