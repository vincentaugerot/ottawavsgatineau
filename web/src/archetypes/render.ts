// The HTML of the pages of the household archetypes (task 4.7): the list of the archetypes with what is left to each, and, on
// the page of one, the detail of every line written at build time, one folded block per line, so that the page needs no island.
// Pure functions of the responses of the API and the texts of the page, as src/simulator/render.ts, whose sheet, traces and
// sources they reuse: every figure comes from the response (D7), every text from src/i18n/.
import type { Schemas } from "../api/client.ts";
import { formatDate, formatMoney, formatNumber, formatSignedMoney } from "../format/canadian.ts";
import type { Messages } from "../i18n/index.ts";
import {
  escapeHtml as esc,
  fill,
  levelTag,
  renderAssumption,
  renderSources,
  renderTrace,
  sides,
  sortedLines,
  traceSummary,
  traceSummaryAfter,
  type SimulatorContext,
} from "../simulator/render.ts";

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

/** The anchor of the detail of a line on the page of an archetype. */
export function lineAnchor(lineId: string): string {
  return `poste-${lineId}`;
}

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

/**
 * The detail of every line of a response, the largest gap first, each in a folded block whose summary says its direction, its
 * gap and its confidence: the trace of each side (the lines that count first when it is long, then all of them on demand), the
 * assumptions that the API names under the line, and its sources with the values read from each. The first one is open.
 */
export function renderLineDetails(response: Comparison, context: ArchetypeContext): string {
  const t = context.t.detail;
  return sortedLines(response.lines)
    .map((line, index) => {
      const long = line.trace.ottawa.length > traceSummaryAfter || line.trace.gatineau.length > traceSummaryAfter;
      const traces = (full: boolean): string =>
        `<div class="ld-sides">${sides
          .map((side) => {
            const city = context.t.cities[side];
            const caption = long ? fill(full ? t.traceAll : t.traceSummary, { city }) : fill(t.trace, { city });
            return `<div class="ld-side" data-trace="${side}">${renderTrace(full ? line.trace[side] : traceSummary(line.trace[side]), caption, context)}</div>`;
          })
          .join("")}</div>`;
      const more = fill(t.more, { ottawa: formatNumber(line.trace.ottawa.length), gatineau: formatNumber(line.trace.gatineau.length) });
      const assumptions = response.assumptions.filter((assumption) => assumption.lines?.includes(line.id) === true);
      const direction = (context.t.directions as Readonly<Record<string, string>>)[line.direction] ?? line.direction;
      const gap = fill(esc(context.a.gap), { gap: `<span class="num">${formatSignedMoney(line.gap)}</span>` });
      return `<details class="line-detail" id="${esc(lineAnchor(line.id))}" data-line-detail="${esc(line.id)}"${index === 0 ? " open" : ""}>
<summary><span class="ld-name">${esc(line.label)}</span><span class="ld-meta"><span class="dir dir--${esc(line.direction)}">${esc(direction)}</span><span class="ld-gap">${gap}</span>${levelTag(context, line.confidence.level)}</span></summary>
<div class="ld-body">
${traces(false)}
${long ? `<details class="ld-all"><summary>${esc(more)}</summary>${traces(true)}</details>` : ""}
<div class="detail-grid">
<div class="block">
<h3>${esc(t.assumptions)}</h3>
<ul class="assumptions">${assumptions.length === 0 ? `<li class="help">${esc(t.noAssumption)}</li>` : assumptions.map((assumption) => renderAssumption(assumption, context)).join("")}</ul>
</div>
<div class="block">
<h3>${esc(t.sources)}</h3>
${renderSources(line.sources, t.sourcesCaption, context)}
<p class="help">${esc(fill(t.oldest, { date: formatDate(line.confidence.oldestRecordedOn) }))} ${esc(t.authorities)}</p>
</div>
</div>
</div>
</details>`;
    })
    .join("\n");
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
