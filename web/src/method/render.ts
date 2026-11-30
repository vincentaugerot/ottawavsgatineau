// The HTML of the page Méthode et sources (task 4.10, spec, section 5): the grid of confidence explained, each line item with its
// reference cases and their oracles, the methods of the estimates, the edition of the data, what the site does not cover, then the
// way to the page of the sources (task 5.14a), which holds every source of the year with its authority, what cites it and each of its
// citations with its grid and its confidence, under the same anchor #source-<id> as when the page of the method held them. Pure functions
// of the responses of the API, of the reference cases as their files write them and of the texts of the page, as
// src/simulator/render.ts: every level is the one the API computed (D3), every amount one that a file or the API gives (D7).
import type { Schemas } from "../api/client.ts";
import { shortFingerprint, type SiteEdition } from "../api/edition.ts";
import { repository, referenceCaseUrl } from "../archetypes/render.ts";
import { rulesOf } from "../beyond-money/render.ts";
import type { BeyondMoneyPoint } from "../beyond-money/data.ts";
import { formatDate, formatMoney, formatNumber, formatSignedMoney } from "../format/canadian.ts";
import { sourceAnchor, toConfirmAnchor, type Messages } from "../i18n/index.ts";
import { escapeHtml as esc, fill } from "../simulator/render.ts";
import type { Oracle, OracleComparison, ReferenceCase } from "./cases.ts";
import { cashFlow, posteOf, postes, purchase, type Poste } from "./postes.ts";

type Source = Schemas["SourceDto"];
type Citation = Source["citations"][number];

/** The texts of the page, those of the simulator that name the cities, the levels and the grid, and the addresses it links to. */
export interface MethodContext {
  readonly t: Messages["simulator"];
  readonly m: Messages["method"];
  readonly archetypeHref: (code: string) => string;
  readonly pointHref: (id: string) => string;
  /** A source on the page of the sources (`sourceHref`): every link to a source leads there, never to an anchor of its own page. */
  readonly sourceHref: (id: string) => string;
  /** The page of the sources, which the page of the method leads to. */
  readonly sourcesHref: string;
  readonly neighbourhoodsHref: string;
  readonly beyondMoneyHref: string;
  readonly privacyHref: string;
}

/** What the page shows, as the API and the files of the cases give it. */
export interface MethodView {
  readonly edition: SiteEdition;
  readonly sources: readonly Source[];
  readonly labels: ReadonlyMap<Exclude<Poste, typeof cashFlow>, string>;
  readonly archetypes: readonly Schemas["HouseholdArchetypeDto"][];
  readonly points: readonly BeyondMoneyPoint[];
  readonly cases: readonly ReferenceCase[];
}

/** The sections of the page, in their order, each with its anchor: the last one leads to the page of the sources. */
export const sections = ["grille", "postes", "methodes", "edition", "hors-champ", "sources"] as const;

/** The anchor of the group of an authority on the page of the sources. */
export function authorityAnchor(authority: string): string {
  return `autorite-${authority}`;
}

const interpretationKeys = { 1: "one", 2: "two", 3: "three" } as const;
const levelOrder = ["official", "estimate", "to-confirm"] as const;
const verificationOrder = ["captured", "counter-checked", "reviewed", "disputed"] as const;

function named(names: unknown, key: string): string {
  return (names as Readonly<Record<string, string>>)[key] ?? key;
}

function count(one: string, many: string, value: number): string {
  return value === 1 ? one : fill(many, { count: formatNumber(value) });
}

/** A confidence level, as the API computed it, in the words of the simulator. */
function levelTag(context: MethodContext, level: string): string {
  return `<span class="level level--${esc(level)}">${esc(named(context.t.levels, level))}</span>`;
}

/** The anchor of a line item on the page. */
export function posteAnchor(poste: Poste): string {
  return `poste-${poste}`;
}

/** A capture of data/captures/ in the repository, public at the launch (spec, section 7). */
export function captureUrl(captureId: string): string {
  return `${repository}/tree/main/data/captures/${encodeURIComponent(captureId)}`;
}

/** A file of the repository, such as the format of the reference cases. */
export function repositoryFileUrl(path: string, anchor?: string): string {
  return `${repository}/blob/main/${path.split("/").map(encodeURIComponent).join("/")}${anchor === undefined ? "" : `#${encodeURIComponent(anchor)}`}`;
}

// The index.

export function renderIndex(context: MethodContext): string {
  const m = context.m;
  const titles: Readonly<Record<(typeof sections)[number], string>> = {
    grille: m.grid.heading,
    postes: m.postes.heading,
    methodes: m.methods.heading,
    edition: m.edition.heading,
    "hors-champ": m.notCovered.heading,
    sources: m.sources.heading,
  };
  return `<nav class="bm-index mt-index" aria-labelledby="mt-index-titre">
<h2 id="mt-index-titre">${esc(m.index)}</h2>
<ol>${sections.map((section) => `<li><a href="#${section}">${esc(titles[section])}</a></li>`).join("")}</ol>
</nav>`;
}

// The grid of confidence.

/** How many citations of the registry have each level today, as the API computed it, the levels without any left out. */
export function levelCounts(sources: readonly Source[]): readonly { readonly level: string; readonly count: number }[] {
  const counts = new Map<string, number>();
  for (const citation of sources.flatMap((source) => source.citations)) {
    counts.set(citation.confidence, (counts.get(citation.confidence) ?? 0) + 1);
  }
  const known = levelOrder.filter((level) => counts.has(level));
  const others = [...counts.keys()].filter((level) => !(levelOrder as readonly string[]).includes(level));
  return [...known, ...others].map((level) => ({ level, count: counts.get(level) ?? 0 }));
}

export function renderGrid(view: MethodView, context: MethodContext): string {
  const { t, m } = context;
  const g = m.grid;
  const authorities = Object.keys(g.authorities)
    .map((letter) => `<dt><abbr title="${esc(named(t.authorities, letter))}" data-authority>${esc(letter)}</abbr> ${esc(named(t.authorities, letter))}</dt><dd>${esc(named(g.authorities, letter))}</dd>`)
    .join("");
  const interpretations = (Object.entries(interpretationKeys) as [string, keyof typeof g.interpretations][])
    .map(([level, key]) => `<dt><span class="num">${esc(level)}</span> ${esc(t.interpretations[key])}</dt><dd>${esc(g.interpretations[key])}</dd>`)
    .join("");
  const verifications = verificationOrder.map((status) => `<dt>${esc(named(t.verifications, status))}</dt><dd>${esc(named(g.verifications, status))}</dd>`).join("");
  const levels = (["to-confirm", "official", "estimate"] as const)
    .map((level) => `<dt>${levelTag(context, level)}</dt><dd>${esc(g.levels[level])}</dd>`)
    .join("");
  const toConfirm = named(t.levels, "to-confirm");
  const counts = levelCounts(view.sources);
  const total = counts.reduce((sum, item) => sum + item.count, 0);
  const today = fill(g.today, {
    date: formatDate(view.edition.computedOn),
    count: formatNumber(total),
    levels: counts.map((item) => fill(g.todayLevel, { count: formatNumber(item.count), level: named(t.levels, item.level) })).join(m.separator),
  });
  return `<section class="mt-section" id="grille" aria-labelledby="grille-titre">
<h2 id="grille-titre">${esc(g.heading)}</h2>
<p class="mt-lead">${esc(g.lead)}</p>
<div class="mt-measures">
<div class="mt-measure" data-measure="authority"><h3>${esc(g.authority)}</h3><p class="help">${esc(g.authorityLead)}</p><dl>${authorities}</dl></div>
<div class="mt-measure" data-measure="interpretation"><h3>${esc(g.interpretation)}</h3><p class="help">${esc(g.interpretationLead)}</p><dl>${interpretations}</dl></div>
<div class="mt-measure" data-measure="verification"><h3>${esc(g.verification)}</h3><p class="help">${esc(g.verificationLead)}</p><dl>${verifications}</dl></div>
</div>
<div class="mt-level">
<h3>${esc(g.level)}</h3>
<dl class="mt-levels">${levels}</dl>
<p>${esc(g.line)}</p>
</div>
<div class="mt-level mt-to-confirm" id="${toConfirmAnchor}" data-to-confirm>
<h3>${esc(fill(g.toConfirm.heading, { level: toConfirm }))}</h3>
<p>${esc(fill(g.toConfirm.recorded, { level: toConfirm }))}</p>
<p>${esc(g.toConfirm.meaning)}</p>
<p>${esc(fill(g.toConfirm.progress, { level: toConfirm }))}</p>
<p data-levels-today>${esc(today)}</p>
<p><a href="${esc(repositoryFileUrl("docs/sources/contre-verification.md"))}" rel="noreferrer">${esc(g.procedure)}</a></p>
</div>
</section>`;
}

// The line items and their reference cases.

/** The comparisons of an oracle that check a line of the line item: those whose added or subtracted lines fall under it. */
export function comparisonsOf(oracle: Oracle, poste: Poste): readonly OracleComparison[] {
  return oracle.lines.filter((comparison) => [...comparison.add, ...(comparison.subtract ?? [])].some((lineId) => posteOf(lineId) === poste));
}

/** The reference cases that have lines of the line item, in the order of their identifiers. */
export function casesOf(cases: readonly ReferenceCase[], poste: Poste): readonly ReferenceCase[] {
  return cases.filter((item) => item.lines.some((line) => posteOf(line.id) === poste));
}

function sourceTitle(view: MethodView, sourceId: string): string {
  return view.sources.find((source) => source.id === sourceId)?.title ?? sourceId;
}

function renderComparison(comparison: OracleComparison, context: MethodContext): string {
  const p = context.m.postes;
  const amounts = fill(p.comparison, { oracle: formatMoney(comparison.amount), expected: formatMoney(comparison.expected), gap: formatSignedMoney(comparison.gap) });
  return `<li data-comparison><span class="mt-comparison-label">${esc(comparison.label)}</span> <span class="cite-grid">${esc(amounts)}</span>${
    comparison.explanation === undefined ? "" : `<span class="bm-justification">${esc(fill(p.explanation, { explanation: comparison.explanation }))}</span>`
  }</li>`;
}

/**
 * One oracle of a case for a line item: its source, its record and how many amounts it compares with the lines of the line item,
 * then the gaps that the case explains, folded. The other amounts are within a dollar of the oracle, which ReferenceCasesTests
 * requires of a gap without explanation; the worksheet of the case gives each of them.
 */
function renderOracle(view: MethodView, oracle: Oracle, comparisons: readonly OracleComparison[], context: MethodContext): string {
  const p = context.m.postes;
  const title = sourceTitle(view, oracle.source);
  const compared = fill(comparisons.length === 1 ? p.oracleOne : p.oracle, { count: formatNumber(comparisons.length) });
  const details = [
    `<a href="${esc(captureUrl(oracle.capture))}" rel="noreferrer">${esc(fill(p.capture, { capture: oracle.capture }))}</a>`,
    oracle.adult === undefined ? "" : esc(fill(p.adult, { n: oracle.adult })),
    oracle.counterCheck === undefined ? "" : esc(fill(p.counterChecked, { date: formatDate(oracle.counterCheck.on) })),
  ].filter((part) => part !== "");
  const explained = comparisons.filter((comparison) => comparison.explanation !== undefined);
  const gaps =
    explained.length === 0
      ? ""
      : `<details class="citations"><summary>${esc(count(p.explainedOne, p.explained, explained.length))}</summary><ul>${explained.map((comparison) => renderComparison(comparison, context)).join("")}</ul></details>`;
  return `<li class="mt-oracle" data-oracle="${esc(oracle.source)}" data-compared="${comparisons.length}"><a href="${esc(context.sourceHref(oracle.source))}">${esc(title)}</a> : ${esc(compared)}, ${details.join(", ")}.${gaps}</li>`;
}

function renderCase(view: MethodView, item: ReferenceCase, poste: Poste, posteHasOracle: boolean, context: MethodContext): string {
  const { t, m } = context;
  const p = m.postes;
  const lines = item.lines.filter((line) => posteOf(line.id) === poste).length;
  const verification = fill(p.verification, { status: named(t.verifications, item.verification.status), date: formatDate(item.verification.on) });
  const archetypes = view.archetypes
    .filter((archetype) => archetype.ottawaCase === item.id || archetype.gatineauCase === item.id)
    .map((archetype) => `<a href="${esc(context.archetypeHref(archetype.code))}" data-archetype="${esc(archetype.code)}">${esc(fill(p.archetype, { name: archetype.name }))}</a>`);
  const oracles = item.oracles.map((oracle) => ({ oracle, comparisons: comparisonsOf(oracle, poste) })).filter((entry) => entry.comparisons.length > 0);
  return `<li class="mt-case" data-reference-case="${esc(item.id)}">
<p class="mt-case-head"><code class="case-id">${esc(item.id)}</code> <span class="case-side">${esc(named(t.cities, item.side))}</span></p>
<p class="mt-case-meta">${esc(count(p.lineOne, p.lines, lines))}. ${esc(verification)}.</p>
<p class="mt-case-links"><a href="${esc(referenceCaseUrl(item.year, item.id))}" rel="noreferrer" data-worksheet>${esc(p.sheet)}<span class="visually-hidden"> : ${esc(item.id)}</span></a>${archetypes.map((link) => ` ${link}`).join("")}</p>
${oracles.length > 0 ? `<ul class="mt-oracles">${oracles.map(({ oracle, comparisons }) => renderOracle(view, oracle, comparisons, context)).join("")}</ul>` : posteHasOracle ? `<p class="help" data-no-case-oracle>${esc(p.noCaseOracle)}</p>` : ""}
</li>`;
}

/** One line item: its name, its reference cases, the oracles that check it, or why none does. */
export function renderPoste(view: MethodView, poste: Poste, context: MethodContext): string {
  const p = context.m.postes;
  const label = poste === cashFlow ? context.t.cash.heading : (view.labels.get(poste) ?? poste);
  const cases = casesOf(view.cases, poste);
  const hasOracle = cases.some((item) => item.oracles.some((oracle) => comparisonsOf(oracle, poste).length > 0));
  const notes = [
    poste === cashFlow ? `<p>${esc(p.cashFlow)}</p>` : "",
    poste === purchase ? `<p>${esc(p.purchase)}</p>` : "",
    hasOracle ? `<p class="help">${esc(p.withinDollar)}</p>` : `<p class="mt-no-oracle" data-no-oracle>${esc(p.noOracle)}</p>`,
    poste === "rent" ? `<p><a href="${esc(context.neighbourhoodsHref)}">${esc(p.neighbourhoods)}</a></p>` : "",
  ].join("");
  const id = posteAnchor(poste);
  return `<article class="mt-poste" id="${esc(id)}" data-poste="${esc(poste)}" aria-labelledby="${esc(id)}-titre">
<h3 id="${esc(id)}-titre">${esc(label)}</h3>
<p data-poste-cases>${esc(count(p.caseOne, p.cases, cases.length))}</p>
${notes}
<ul class="mt-cases">
${cases.map((item) => renderCase(view, item, poste, hasOracle, context)).join("\n")}
</ul>
</article>`;
}

export function renderPostes(view: MethodView, context: MethodContext): string {
  const p = context.m.postes;
  const comparisons = view.cases.reduce((sum, item) => sum + item.oracles.reduce((inner, oracle) => inner + oracle.lines.length, 0), 0);
  const oracles = new Set(view.cases.flatMap((item) => item.oracles.map((oracle) => oracle.source)));
  const summary = fill(p.summary, {
    cases: formatNumber(view.cases.length),
    year: String(view.edition.year),
    comparisons: formatNumber(comparisons),
    oracles: formatNumber(oracles.size),
  });
  const shown = postes.filter((poste) => poste === cashFlow || view.labels.has(poste));
  return `<section class="mt-section" id="postes" aria-labelledby="postes-titre">
<h2 id="postes-titre">${esc(p.heading)}</h2>
<p class="mt-lead">${esc(p.lead)}</p>
<p data-cases-summary>${esc(summary)}</p>
<p><a href="${esc(repositoryFileUrl("data/reference-cases/README.md"))}" rel="noreferrer">${esc(p.format)}</a></p>
<nav class="mt-postes-index" aria-label="${esc(p.indexLabel)}"><ul>${shown
    .map((poste) => `<li><a href="#${esc(posteAnchor(poste))}">${esc(poste === cashFlow ? context.t.cash.heading : (view.labels.get(poste) ?? poste))}</a></li>`)
    .join("")}</ul></nav>
${shown.map((poste) => renderPoste(view, poste, context)).join("\n")}
</section>`;
}

// The methods of the estimates.

export function renderMethods(view: MethodView, context: MethodContext): string {
  const { t, m } = context;
  const estimates = view.sources.filter((source) => source.authority === "D");
  const items = estimates
    .map(
      (source) => `<li data-method="${esc(source.id)}">
<a href="${esc(source.url)}" rel="noreferrer">${esc(source.title)}</a>
<span class="src-pub">${esc(source.publisher)}</span>
<p>${esc(source.authorityJustification)}</p>
<p><a href="${esc(context.sourceHref(source.id))}">${esc(count(m.methods.valueOne, m.methods.values, source.citations.length))}</a></p>
</li>`,
    )
    .join("\n");
  return `<section class="mt-section" id="methodes" aria-labelledby="methodes-titre">
<h2 id="methodes-titre">${esc(m.methods.heading)}</h2>
<p class="mt-lead">${esc(fill(m.methods.lead, { authority: named(t.authorities, "D") }))}</p>
<ul class="mt-methods">${items}</ul>
</section>`;
}

// The edition.

export function renderEdition(view: MethodView, context: MethodContext): string {
  const e = context.m.edition;
  const { edition, computedOn, year } = view.edition;
  return `<section class="mt-section" id="edition" aria-labelledby="edition-titre">
<h2 id="edition-titre">${esc(e.heading)}</h2>
<p class="mt-lead">${esc(e.lead)}</p>
<dl class="mt-edition">
<dt>${esc(e.year)}</dt><dd data-edition-year>${esc(String(year))}</dd>
<dt>${esc(e.years)}</dt><dd data-edition-years>${esc(edition.years.join(context.m.separator))}</dd>
<dt>${esc(e.fingerprint)}</dt><dd><code class="mt-fingerprint" data-edition-fingerprint>${esc(edition.fingerprint)}</code> <span class="help">${esc(fill(e.short, { short: shortFingerprint(edition.fingerprint) }))}</span></dd>
<dt>${esc(e.computedOn)}</dt><dd><time datetime="${esc(computedOn)}">${esc(formatDate(computedOn))}</time></dd>
</dl>
<p><a href="${esc(repositoryFileUrl("data/README.md", "édition"))}" rel="noreferrer">${esc(e.recompute)}</a></p>
</section>`;
}

// What the site does not cover.

export function renderNotCovered(context: MethodContext): string {
  const n = context.m.notCovered;
  return `<section class="mt-section" id="hors-champ" aria-labelledby="hors-champ-titre">
<h2 id="hors-champ-titre">${esc(n.heading)}</h2>
<p class="mt-lead">${esc(n.lead)}</p>
<ul class="mt-not-covered">${Object.values(n.items)
    .map((item) => `<li>${esc(item)}</li>`)
    .join("")}</ul>
<p class="mt-disclaimer" data-disclaimer><strong>${esc(n.disclaimer)}</strong> ${esc(n.disclaimerText)}</p>
<p><a href="${esc(context.beyondMoneyHref)}">${esc(n.beyondMoney)}</a></p>
<p><a href="${esc(context.privacyHref)}" data-privacy-link>${esc(n.privacy)}</a></p>
</section>`;
}

// The sources.

/** What cites a source besides its citations: the forms and the oracles of the reference cases, and the points beyond money. */
export interface SourceUses {
  readonly forms: number;
  readonly oracles: number;
  readonly points: readonly BeyondMoneyPoint[];
}

export function usesOf(view: MethodView, sourceId: string): SourceUses {
  return {
    forms: view.cases.filter((item) => item.forms.some((form) => form.source === sourceId)).length,
    oracles: view.cases.filter((item) => item.oracles.some((oracle) => oracle.source === sourceId)).length,
    points: view.points.filter((point) => rulesOf(point).some(({ rule }) => rule.citations.some((citation) => citation.source.id === sourceId))),
  };
}

function renderCitation(citation: Citation, context: MethodContext): string {
  const { t, m } = context;
  const interpretation = interpretationKeys[citation.interpretation.level as 1 | 2 | 3];
  const grid = [
    fill(t.detail.recordedOn, { date: formatDate(citation.recordedOn) }),
    interpretation === undefined ? String(citation.interpretation.level) : t.interpretations[interpretation],
    named(t.verifications, citation.verification.status),
  ];
  if (citation.validUntil) {
    grid.push(fill(t.detail.validUntil, { date: formatDate(citation.validUntil) }));
  }
  return `<li data-citation>
<q>${esc(citation.quote)}</q>
<span class="cite-loc">${esc(citation.location)}</span>
<span class="cite-loc mt-path"><code>${esc(citation.file)}</code> <code>${esc(citation.path)}</code>, ${esc(fill(m.sources.value, { value: formatNumber(citation.value, 10) }))}</span>
<span class="cite-grid">${esc(grid.join(", "))}.</span>
<span class="bm-justification">${esc(fill(m.sources.justification, { justification: citation.interpretation.justification }))}</span>
<a href="${esc(captureUrl(citation.capture))}" rel="noreferrer">${esc(fill(m.sources.capture, { capture: citation.capture }))}</a>
${levelTag(context, citation.confidence)}
</li>`;
}

export function renderSource(view: MethodView, source: Source, context: MethodContext): string {
  const { t, m } = context;
  const s = m.sources;
  const uses = usesOf(view, source.id);
  const parts = [
    source.citations.length === 0 ? "" : esc(count(s.valueOne, s.values, source.citations.length)),
    uses.forms === 0 ? "" : esc(count(s.formOne, s.forms, uses.forms)),
    uses.oracles === 0 ? "" : esc(count(s.oracleOne, s.oracles, uses.oracles)),
    uses.points.length === 0
      ? ""
      : `${esc(s.points)} ${uses.points.map((point) => `<a href="${esc(context.pointHref(point.id))}" data-point-link="${esc(point.id)}">${esc(point.title)}</a>`).join(esc(m.separator))}`,
  ].filter((part) => part !== "");
  const usedBy = parts.length === 0 ? esc(s.unused) : fill(esc(s.usedBy), { uses: parts.join(esc(s.usesSeparator)) });
  const citations =
    source.citations.length === 0
      ? ""
      : `<details class="citations"><summary>${esc(count(s.citationOne, s.citations, source.citations.length))}</summary><ul class="bm-citations">${source.citations.map((citation) => renderCitation(citation, context)).join("")}</ul></details>`;
  const id = sourceAnchor(source.id);
  return `<article class="mt-source" id="${esc(id)}" data-source="${esc(source.id)}" aria-labelledby="${esc(id)}-titre">
<h3 id="${esc(id)}-titre"><abbr title="${esc(named(t.authorities, source.authority))}" data-authority>${esc(source.authority)}</abbr> <a href="${esc(source.url)}" rel="noreferrer">${esc(source.title)}</a></h3>
<p class="src-pub">${esc(source.publisher)}</p>
<p class="mt-authority-why">${esc(fill(s.authority, { justification: source.authorityJustification }))}</p>
<p class="mt-uses" data-uses>${usedBy}</p>
${citations}
</article>`;
}

/** The authorities of the grid, in its order, then any other that a source has, each with the sources of the year that have it. */
export function authorityGroups(sources: readonly Source[], authorities: readonly string[]): readonly { readonly authority: string; readonly sources: readonly Source[] }[] {
  const unknown = [...new Set(sources.map((source) => source.authority))].filter((authority) => !authorities.includes(authority));
  return [...authorities, ...unknown]
    .map((authority) => ({ authority, sources: sources.filter((source) => source.authority === authority) }))
    .filter((group) => group.sources.length > 0);
}

/** The lead of the sources: how many sources the year has, on the day of the calculation. */
export function sourcesLead(view: MethodView, context: MethodContext): string {
  return fill(context.m.sources.lead, { count: formatNumber(view.sources.length), date: formatDate(view.edition.computedOn) });
}

/**
 * The last section of the page of the method (task 5.14a): the sources of the year are on their own page, which this section leads
 * to, with the number of sources of each authority, each a link to its group there.
 */
export function renderSourcesLink(view: MethodView, context: MethodContext): string {
  const { t, m } = context;
  const s = m.sources;
  const groups = authorityGroups(view.sources, Object.keys(m.grid.authorities))
    .map(
      ({ authority, sources }) =>
        `<li data-authority-link="${esc(authority)}"><a href="${esc(`${context.sourcesHref}#${authorityAnchor(authority)}`)}">${esc(fill(s.group, { authority, name: named(t.authorities, authority) }))}</a> <span class="help">${esc(count(s.groupOne, s.groupCount, sources.length))}</span></li>`,
    )
    .join("");
  return `<section class="mt-section" id="sources" aria-labelledby="sources-titre">
<h2 id="sources-titre">${esc(s.heading)}</h2>
<p class="mt-lead">${esc(sourcesLead(view, context))}</p>
<ul class="mt-authorities">${groups}</ul>
<p><a class="btn" href="${esc(context.sourcesHref)}" data-sources-link>${esc(s.open)}</a></p>
</section>`;
}

/** The index of the page of the sources: the group of each authority. */
export function renderSourcesIndex(view: MethodView, context: MethodContext): string {
  const { t, m } = context;
  return `<nav class="bm-index mt-index" aria-labelledby="mt-index-titre">
<h2 id="mt-index-titre">${esc(m.index)}</h2>
<ol>${authorityGroups(view.sources, Object.keys(m.grid.authorities))
    .map(({ authority }) => `<li><a href="#${esc(authorityAnchor(authority))}">${esc(fill(m.sources.group, { authority, name: named(t.authorities, authority) }))}</a></li>`)
    .join("")}</ol>
</nav>`;
}

/**
 * The page of the sources below its heading (task 5.14a): its index, then the sources of the year of the site by authority, as the
 * page of the method showed them until then, each group a section of the page.
 */
export function renderSources(view: MethodView, context: MethodContext): string {
  const { t, m } = context;
  const s = m.sources;
  const groups = authorityGroups(view.sources, Object.keys(m.grid.authorities))
    .map(({ authority, sources }) => {
      const id = authorityAnchor(authority);
      return `<section class="mt-section mt-authority" id="${esc(id)}" data-authority-group="${esc(authority)}" aria-labelledby="${esc(id)}-titre">
<h2 id="${esc(id)}-titre">${esc(fill(s.group, { authority, name: named(t.authorities, authority) }))}</h2>
<p class="help">${esc(count(s.groupOne, s.groupCount, sources.length))}</p>
<div class="mt-sources">
${sources.map((source) => renderSource(view, source, context)).join("\n")}
</div>
</section>`;
    })
    .join("\n");
  return [renderSourcesIndex(view, context), groups].join("\n");
}

/** The whole page of the method below its heading. */
export function renderMethod(view: MethodView, context: MethodContext): string {
  return [renderIndex(context), renderGrid(view, context), renderPostes(view, context), renderMethods(view, context), renderEdition(view, context), renderNotCovered(context), renderSourcesLink(view, context)].join("\n");
}
