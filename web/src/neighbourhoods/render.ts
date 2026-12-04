// The HTML of the pages of the neighbourhoods (task 4.8): the rents of a neighbourhood or of the average of a city, with their grade,
// their confidence and their source; one line of the comparison of the household of the page on its side (the electricity and the
// heating, the public transit), with its trace, its assumptions and its sources; the list of the neighbourhoods of a city; the
// rents of two neighbourhoods across the river. Pure functions of the responses of the API and the texts of the page, as
// src/simulator/render.ts, whose traces, sources and confidence tags they reuse: every figure comes from the API (D7), every text
// from src/i18n/.
import type { Schemas } from "../api/client.ts";
import { formatDate, formatMoney, formatSignedMoney } from "../format/canadian.ts";
import type { Locale, Messages } from "../i18n/index.ts";
import { cityPathOf, neighbourhoodPathOf, pairPathOf } from "../i18n/index.ts";
import { escapeHtml as esc, fill, levelTag, renderAssumption, renderSources, renderTrace, type Side, type SimulatorContext } from "../simulator/render.ts";
import type { City, Neighbourhood } from "./data.ts";

type Comparison = Schemas["ComparisonDto"];
type Line = Schemas["LineItemDto"];
type Source = Schemas["LineSourceDto"];

/** A rent as the API serves it, of a neighbourhood or of the average of a city: the same shape. */
export type Rent = Schemas["NeighbourhoodRentDto"] | Schemas["CityRentDto"];

/** The texts of these pages and those of the simulator, whose traces and sources they reuse, and the language of the links. */
export interface NeighbourhoodContext extends SimulatorContext {
  readonly n: Messages["neighbourhoods"];
  readonly locale: Locale;
}

/** The name of a bedroom code, as the simulator writes it. */
function bedroomsName(context: NeighbourhoodContext, code: string): string {
  return (context.t.bedrooms as Readonly<Record<string, string>>)[code] ?? code;
}

/** The grade of the SCHL, its letter and what it means. */
function gradeTag(context: NeighbourhoodContext, grade: string): string {
  const meaning = (context.n.grades as Readonly<Record<string, string>>)[grade] ?? grade;
  return `<span class="grade"><abbr class="grade-letter" title="${esc(meaning)}">${esc(grade)}</abbr> <span class="grade-text">${esc(meaning)}</span></span>`;
}

/** The sources of rents, each source once, with the citations of the rents that cite it, in their order. */
export function rentSources(rents: readonly Rent[]): Source[] {
  const sources: Source[] = [];
  for (const rent of rents) {
    const known = sources.find((source) => source.id === rent.source.id);
    if (known === undefined) {
      sources.push({ ...rent.source, citations: [...rent.source.citations] });
    } else {
      known.citations.push(...rent.source.citations);
    }
  }
  return sources;
}

/** The title and the description of the page of a neighbourhood, or of the average of a city, for its search result. */
export function placeMeta(city: Side, neighbourhood: Neighbourhood | undefined, context: NeighbourhoodContext): { title: string; description: string } {
  const values = { city: context.t.cities[city], name: neighbourhood?.name ?? "" };
  return neighbourhood === undefined
    ? { title: fill(context.n.cityTitle, values), description: fill(context.n.cityDescription, values) }
    : { title: fill(context.n.pageTitle, values), description: fill(context.n.pageDescription, values) };
}

/**
 * The rents of a neighbourhood, or of the average of a city, by number of bedrooms, in the order of the average of the city, which
 * publishes them all: each with its monthly rent, its grade and its confidence, « Non publié » where the SCHL does not publish it;
 * the average of the city beside those of a neighbourhood.
 */
export function renderRents(rents: readonly Rent[], average: readonly Rent[], context: NeighbourhoodContext, withAverage: boolean): string {
  const t = context.n.rents;
  const rows = average
    .map((cityRent) => {
      const rent = rents.find((candidate) => candidate.bedrooms === cityRent.bedrooms);
      const name = bedroomsName(context, cityRent.bedrooms);
      const averageCell = withAverage ? `<td data-label="${esc(t.average)}" class="num rent-average">${formatMoney(cityRent.monthlyRent, { cents: false })}</td>` : "";
      if (rent === undefined) {
        return `<tr class="rent-missing" data-rent="${esc(cityRent.bedrooms)}"><th scope="row">${esc(name)}</th><td data-label="${esc(t.monthly)}" class="rent-none" colspan="3">${esc(t.notPublished)}</td>${averageCell}</tr>`;
      }
      return `<tr data-rent="${esc(rent.bedrooms)}"><th scope="row">${esc(name)}</th><td data-label="${esc(t.monthly)}" class="num rent-amount">${formatMoney(rent.monthlyRent, { cents: false })}</td><td data-label="${esc(t.grade)}">${gradeTag(context, rent.grade)}</td><td data-label="${esc(t.confidence)}">${levelTag(context, rent.confidence)}</td>${averageCell}</tr>`;
    })
    .join("\n");
  const missing = average.some((cityRent) => !rents.some((rent) => rent.bedrooms === cityRent.bedrooms));
  return `<table class="lines rents">
<caption class="visually-hidden">${esc(t.caption)}</caption>
<thead><tr><th scope="col">${esc(t.bedrooms)}</th><th scope="col" class="num">${esc(t.monthly)}</th><th scope="col">${esc(t.grade)}</th><th scope="col">${esc(t.confidence)}</th>${withAverage ? `<th scope="col" class="num">${esc(t.average)}</th>` : ""}</tr></thead>
<tbody>
${rows}
</tbody>
</table>
${missing ? `<p class="help rent-help">${esc(t.notPublishedHelp)}</p>` : ""}`;
}

/** The grades of the SCHL, each letter with what it means. */
export function renderGrades(context: NeighbourhoodContext): string {
  const grades = Object.entries(context.n.grades as Readonly<Record<string, string>>)
    .map(([grade, meaning]) => `<li><span class="grade-letter">${esc(grade)}</span> ${esc(meaning)}</li>`)
    .join("");
  return `<ul class="grades">${grades}</ul>`;
}

/** What the SCHL measures, as the API says it of the line « Loyer », the meaning of its grades, then the sources of the rents. */
export function renderRentNotes(rents: readonly Rent[], response: Comparison, context: NeighbourhoodContext): string {
  const t = context.n.rents;
  const measures = response.assumptions.filter((assumption) => assumption.lines?.includes("rent") === true);
  return `<div class="detail-grid">
<div class="block">
<h3>${esc(t.measures)}</h3>
<ul class="assumptions" data-rent-measures>${measures.map((assumption) => renderAssumption(assumption, context)).join("")}</ul>
<h3>${esc(t.gradesHeading)}</h3>
<p class="help">${esc(t.gradesLead)}</p>
${renderGrades(context)}
</div>
<div class="block">
<h3>${esc(t.sources)}</h3>
${renderSources(rentSources(rents), t.sources, context)}
<p class="help">${esc(context.t.detail.authorities)}</p>
</div>
</div>`;
}

/** The line of a response, by its id: the page fails to build when the API does not give it, rather than show nothing. */
export function lineOf(response: Comparison, id: string): Line {
  const line = response.lines.find((candidate) => candidate.id === id);
  if (line === undefined) {
    throw new Error(`GET /comparisons: no line « ${id} » for the household of the page.`);
  }
  return line;
}

/**
 * One line of the comparison of the household of a page, on its side: its amount and its confidence, then its calculation folded.
 * Its variant, such as the heating in the rent or not, tells apart two blocks of the same line.
 */
export function renderSideLine(line: Line, side: Side, heading: string, context: NeighbourhoodContext, response: Comparison, variant?: string): string {
  const t = context.t.detail;
  const assumptions = response.assumptions.filter((assumption) => assumption.lines?.includes(line.id) === true);
  return `<div class="side-line" data-side-line="${esc(line.id)}"${variant === undefined ? "" : ` data-variant="${esc(variant)}"`}>
<h3>${esc(heading)}</h3>
<p class="side-amount">${fill(esc(context.n.energy.perYear), { amount: `<span class="figure-big num" data-amount>${formatMoney(line[side])}</span>` })} ${levelTag(context, line.confidence.level)}</p>
<details class="side-detail"><summary>${esc(context.n.detail)}</summary>
${renderTrace(line.trace[side], fill(t.trace, { city: context.t.cities[side] }), context)}
<h4>${esc(t.assumptions)}</h4>
<ul class="assumptions">${assumptions.map((assumption) => renderAssumption(assumption, context)).join("")}</ul>
<h4>${esc(t.sources)}</h4>
${renderSources(line.sources, t.sourcesCaption, context)}
<p class="help">${esc(fill(t.oldest, { date: formatDate(line.confidence.oldestRecordedOn) }))} ${esc(t.authorities)}</p>
</details>
</div>`;
}

/** The monthly rent of each number of bedrooms of a list of rents, for the table of the neighbourhoods. */
function rentCell(rents: readonly Rent[], bedrooms: string, label: string, context: NeighbourhoodContext): string {
  const rent = rents.find((candidate) => candidate.bedrooms === bedrooms);
  return rent === undefined
    ? `<td data-label="${esc(label)}" class="num rent-none"><span aria-hidden="true">·</span><span class="visually-hidden">${esc(context.n.rents.notPublished)}</span></td>`
    : `<td data-label="${esc(label)}" class="num">${formatMoney(rent.monthlyRent, { cents: false })} <abbr class="grade-letter" title="${esc((context.n.grades as Readonly<Record<string, string>>)[rent.grade] ?? rent.grade)}">${esc(rent.grade)}</abbr></td>`;
}

/** The average of a city and its neighbourhoods, each with its monthly rent for each number of bedrooms and the link to its page. */
export function renderNeighbourhoodList(city: City, neighbourhoods: readonly Neighbourhood[], context: NeighbourhoodContext): string {
  const t = context.n;
  const name = context.t.cities[city.city as Side];
  const columns = city.rents.map((rent) => rent.bedrooms);
  const head = columns.map((bedrooms) => `<th scope="col" class="num">${esc(bedroomsName(context, bedrooms))}</th>`).join("");
  const row = (href: string, label: string, rents: readonly Rent[], code: string): string =>
    `<tr data-neighbourhood-row="${esc(code)}"><th scope="row"><a class="poste" href="${esc(href)}">${esc(label)}</a></th>${columns
      .map((bedrooms) => rentCell(rents, bedrooms, bedroomsName(context, bedrooms), context))
      .join("")}</tr>`;
  const rows = [
    row(cityPathOf(city.city, context.locale), t.cityAverage, city.rents, ""),
    ...neighbourhoods.map((neighbourhood) => row(neighbourhoodPathOf(neighbourhood.city, neighbourhood.code, context.locale), neighbourhood.name, neighbourhood.rents, neighbourhood.code)),
  ].join("\n");
  return `<table class="lines neighbourhood-list" data-city-list="${esc(city.city)}">
<caption class="visually-hidden">${esc(fill(t.list.caption, { city: name }))}</caption>
<thead><tr><th scope="col">${esc(t.list.neighbourhood)}</th>${head}</tr></thead>
<tbody>
${rows}
</tbody>
</table>`;
}

/** The pairs of neighbourhoods across the river, each a link to its page. */
export function renderPairList(pairs: readonly { readonly ottawa: Neighbourhood; readonly gatineau: Neighbourhood }[], context: NeighbourhoodContext): string {
  return `<ul class="pair-list">${pairs
    .map(
      ({ ottawa, gatineau }) =>
        `<li data-pair="${esc(`${ottawa.code}/${gatineau.code}`)}"><a href="${esc(pairPathOf(ottawa.code, gatineau.code, context.locale))}"><span class="pair-side">${esc(ottawa.name)} <small>${esc(context.t.cities.ottawa)}</small></span><span class="pair-and" aria-hidden="true">↔</span><span class="visually-hidden">${esc(context.t.household.and)}</span><span class="pair-side">${esc(gatineau.name)} <small>${esc(context.t.cities.gatineau)}</small></span></a></li>`,
    )
    .join("")}</ul>`;
}

/**
 * The rents of two neighbourhoods across the river, by number of bedrooms: the monthly rent of each, with its grade and its
 * confidence, and, for each number both publish, the gap per year of the line « Loyer » that the API computes for it.
 */
export function renderPairRents(
  ottawa: Neighbourhood,
  gatineau: Neighbourhood,
  average: readonly Rent[],
  byBedrooms: readonly { readonly bedrooms: string; readonly response: Comparison }[],
  context: NeighbourhoodContext,
): string {
  const t = context.n;
  const cell = (rents: readonly Rent[], bedrooms: string, label: string): string => {
    const rent = rents.find((candidate) => candidate.bedrooms === bedrooms);
    return rent === undefined
      ? `<td data-label="${esc(label)}" class="rent-none">${esc(t.rents.notPublished)}</td>`
      : `<td data-label="${esc(label)}" class="num">${formatMoney(rent.monthlyRent, { cents: false })} <span class="pair-grade">${gradeTag(context, rent.grade)} ${levelTag(context, rent.confidence)}</span></td>`;
  };
  const rows = average
    .map(({ bedrooms }) => {
      const compared = byBedrooms.find((item) => item.bedrooms === bedrooms);
      const gap = compared === undefined ? "" : formatSignedMoney(lineOf(compared.response, "rent").gap, { cents: false });
      return `<tr data-rent="${esc(bedrooms)}"><th scope="row">${esc(bedroomsName(context, bedrooms))}</th>${cell(ottawa.rents, bedrooms, ottawa.name)}${cell(gatineau.rents, bedrooms, gatineau.name)}<td data-label="${esc(t.pairs.yearlyGap)}" class="num" data-rent-gap>${gap}</td></tr>`;
    })
    .join("\n");
  return `<table class="lines rents pair-rents">
<caption class="visually-hidden">${esc(t.pairs.rentsCaption)}</caption>
<thead><tr><th scope="col">${esc(t.rents.bedrooms)}</th><th scope="col" class="num">${esc(ottawa.name)} <small>${esc(context.t.cities.ottawa)}</small></th><th scope="col" class="num">${esc(gatineau.name)} <small>${esc(context.t.cities.gatineau)}</small></th><th scope="col" class="num">${esc(t.pairs.yearlyGap)}</th></tr></thead>
<tbody>
${rows}
</tbody>
</table>`;
}

/** The edition of a response and the day of its confidence levels. */
export function renderEdition(response: Comparison, context: NeighbourhoodContext): string {
  return `<p class="edition" data-result-edition>${fill(esc(context.n.edition), {
    years: esc(response.edition.years.join(", ")),
    fingerprint: `<span class="num" title="${esc(response.edition.fingerprint)}">${esc(response.edition.fingerprint.slice(0, 8))}</span>`,
    date: esc(formatDate(response.confidenceOn)),
  })}</p>`;
}
