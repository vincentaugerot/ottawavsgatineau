// The HTML of the pages of the household archetypes (task 4.7): the list of the archetypes with what is left to each, and their
// reference cases. The page of one shows the sheet of the simulator written whole (task 5.26), each line a folded block.
// Pure functions of the responses of the API and the texts of the page, as src/simulator/render.ts, whose sheet, traces and
// sources they reuse: every figure comes from the response (D7), every text from src/i18n/.
import type { Schemas } from "../api/client.ts";
import { formatMoney, formatSignedMoney } from "../format/canadian.ts";
import type { Messages } from "../i18n/index.ts";
import { escapeHtml as esc, fill, type SimulatorContext } from "../simulator/render.ts";

type Comparison = Schemas["ComparisonDto"];
type Archetype = Schemas["HouseholdArchetypeDto"];

/** The texts of these pages and those of the simulator, whose sheet and detail they reuse. */
export interface ArchetypeContext extends SimulatorContext {
  readonly a: Messages["archetypes"];
}

/** The repository whose docs/reference-cases/ holds the worksheet of each reference case (D5). */
export const repository = "https://github.com/vincentaugerot/ottawavsgatineau";

/** The worksheet of a reference case of a year, in the repository: docs/reference-cases/<year>/<case>.md. */
export function referenceCaseUrl(year: number, caseId: string): string {
  return `${repository}/blob/main/docs/reference-cases/${encodeURIComponent(String(year))}/${encodeURIComponent(caseId)}.md`;
}

/** The anchor of the detail of a line, written in the sheet itself since task 5.26. */
export { lineAnchor } from "../simulator/render.ts";

/** The address of the simulator with the household of an archetype: the home page, its query as the API writes it. */
export function simulatorHref(homePath: string, archetype: Archetype): string {
  return `${homePath}?${archetype.query}`;
}

/** The title and the description of the page of an archetype, for its search result: its name and what is left on each side. */
export function archetypeMeta(archetype: Archetype, response: Comparison, context: ArchetypeContext): { title: string; description: string } {
  const amounts = {
    name: archetype.name,
    ottawa: formatMoney(response.remaining.ottawa, { cents: false }),
    gatineau: formatMoney(response.remaining.gatineau, { cents: false }),
  };
  return { title: fill(context.a.pageTitle, amounts), description: fill(context.a.pageDescription, amounts) };
}

/** The list of the archetypes: each with its name, its description and what is left to it per year on each side. */
export function renderArchetypeList(
  items: readonly { readonly archetype: Archetype; readonly response: Comparison; readonly href: string }[],
  context: ArchetypeContext,
): string {
  const t = context.a;
  const cities = context.t.cities;
  const gapLabel = context.t.result.gap;
  const rows = items
    .map(({ archetype, response, href }) => {
      const cell = (label: string, text: string, side: string): string =>
        `<td data-label="${esc(label)}" class="num" data-list-remaining="${side}">${text}</td>`;
      return `<tr data-archetype-row="${esc(archetype.code)}">
<th scope="row"><a class="poste" href="${esc(href)}">${esc(archetype.name)}</a><span class="arch-desc">${esc(archetype.description)}</span></th>
${cell(cities.ottawa, formatMoney(response.remaining.ottawa, { cents: false }), "ottawa")}${cell(cities.gatineau, formatMoney(response.remaining.gatineau, { cents: false }), "gatineau")}${cell(gapLabel, formatSignedMoney(response.remaining.gap, { cents: false }), "gap")}
</tr>`;
    })
    .join("\n");
  return `<table class="lines arch-list">
<caption class="visually-hidden">${esc(t.caption)}</caption>
<thead><tr><th scope="col">${esc(t.household)}</th><th scope="col" class="num">${esc(cities.ottawa)}</th><th scope="col" class="num">${esc(cities.gatineau)}</th><th scope="col" class="num">${esc(gapLabel)}</th></tr></thead>
<tbody>
${rows}
</tbody>
</table>`;
}

/** The two reference cases that check an archetype, each with the worksheet of its side. */
export function renderReferenceCases(archetype: Archetype, year: number, context: ArchetypeContext): string {
  const t = context.a.cases;
  const cases = [
    { side: "ottawa", label: t.ottawa, id: archetype.ottawaCase },
    { side: "gatineau", label: t.gatineau, id: archetype.gatineauCase },
  ];
  return `<ul class="cases-list">${cases
    .map(
      (item) =>
        `<li data-case="${esc(item.side)}"><span class="case-side">${esc(item.label)}</span><code class="case-id">${esc(item.id)}</code><a href="${esc(referenceCaseUrl(year, item.id))}" rel="noreferrer">${esc(t.sheet)}<span class="visually-hidden"> : ${esc(item.id)}</span></a></li>`,
    )
    .join("")}</ul>`;
}
