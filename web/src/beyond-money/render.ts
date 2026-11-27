// The HTML of the page « Au-delà de l'argent » (task 4.9): the index of the points, then each point in its section, whose anchor is
// its identifier, with the rule of each side (or one rule of both sides), what it changes for a newcomer, its date, and the
// citations of each rule with their source and the confidence of each, as GET /sources/beyond-money serves them. Pure functions of
// the response and the texts of the page, as src/simulator/render.ts: every text of a point comes from the API (D7), every other
// text from src/i18n/, and the page writes no level of its own (D3).
import { formatDate, formatNumber } from "../format/canadian.ts";
import type { Messages } from "../i18n/index.ts";
import { escapeHtml as esc, fill, sides, type Side } from "../simulator/render.ts";
import type { BeyondMoneyPoint } from "./data.ts";

type Rule = NonNullable<BeyondMoneyPoint["bothSides"]>;
type Citation = Rule["citations"][number];

/** The texts of the page, and those of the simulator that name the cities, the levels and the grid of confidence. */
export interface BeyondMoneyContext {
  readonly t: Messages["simulator"];
  readonly b: Messages["beyondMoney"];
}

const interpretationKeys = { 1: "one", 2: "two", 3: "three" } as const;

function named(names: unknown, key: string): string {
  return (names as Readonly<Record<string, string>>)[key] ?? key;
}

/** The confidence of a citation, as the API computed it, in the words of the simulator. */
function levelTag(context: BeyondMoneyContext, level: string): string {
  return `<span class="level level--${esc(level)}">${esc(named(context.t.levels, level))}</span>`;
}

/** The sides of a point that have a rule, in the order of the page: Ottawa then Gatineau, or both sides alone. */
export function rulesOf(point: BeyondMoneyPoint): readonly { readonly side: Side | "bothSides"; readonly rule: Rule }[] {
  if (point.bothSides) {
    return [{ side: "bothSides", rule: point.bothSides }];
  }
  return sides.flatMap((side) => {
    const rule = point[side];
    return rule ? [{ side, rule }] : [];
  });
}

function renderCitation(citation: Citation, context: BeyondMoneyContext): string {
  const t = context.t;
  const interpretation = interpretationKeys[citation.interpretation.level as 1 | 2 | 3];
  const grid = [
    fill(t.detail.recordedOn, { date: formatDate(citation.recordedOn) }),
    interpretation === undefined ? String(citation.interpretation.level) : t.interpretations[interpretation],
    named(t.verifications, citation.verification.status),
  ];
  if (citation.validUntil) {
    grid.push(fill(t.detail.validUntil, { date: formatDate(citation.validUntil) }));
  }
  const source = citation.source;
  return `<li data-citation>
<q>${esc(citation.quote)}</q>
<span class="cite-loc">${esc(citation.location)}</span>
<span class="bm-source"><abbr title="${esc(named(t.authorities, source.authority))}" data-authority>${esc(source.authority)}</abbr> <span class="src-pub">${esc(source.publisher)}</span> <a href="${esc(source.url)}" rel="noreferrer">${esc(source.title)}</a></span>
<span class="cite-grid">${esc(grid.join(", "))}.</span>
<span class="bm-justification">${esc(fill(context.b.justification, { justification: citation.interpretation.justification }))}</span>
${levelTag(context, citation.confidence)}
</li>`;
}

function renderRule(point: BeyondMoneyPoint, side: Side | "bothSides", rule: Rule, context: BeyondMoneyContext): string {
  const heading = side === "bothSides" ? context.b.bothSides : context.t.cities[side];
  const count = rule.citations.length;
  const summary = count === 1 ? context.b.citation : fill(context.b.citations, { count: formatNumber(count) });
  const id = `${point.id}-${side}`;
  return `<section class="bm-side" data-side="${esc(side)}" aria-labelledby="${esc(id)}">
<h3 id="${esc(id)}">${esc(heading)}</h3>
<p class="bm-rule" data-rule>${esc(rule.rule)}</p>
<details class="citations"><summary>${esc(summary)}</summary><ul class="bm-citations">${rule.citations.map((citation) => renderCitation(citation, context)).join("")}</ul></details>
</section>`;
}

/** One point: its title, its date, the rule of each side with its citations, then what it changes for a newcomer. */
export function renderPoint(point: BeyondMoneyPoint, context: BeyondMoneyContext): string {
  const rules = rulesOf(point);
  return `<article class="bm-point" id="${esc(point.id)}" data-point="${esc(point.id)}" aria-labelledby="${esc(point.id)}-titre">
<header class="bm-head">
<h2 id="${esc(point.id)}-titre">${esc(point.title)}</h2>
<p class="bm-date">${fill(esc(context.b.recordedOn), { date: `<time datetime="${esc(point.recordedOn)}">${esc(formatDate(point.recordedOn))}</time>` })}</p>
</header>
<div class="bm-sides${rules.length === 1 ? " bm-sides--one" : ""}">
${rules.map(({ side, rule }) => renderRule(point, side, rule, context)).join("\n")}
</div>
<div class="bm-newcomer">
<h3>${esc(context.b.newcomer)}</h3>
<p data-newcomer>${esc(point.newcomer)}</p>
</div>
</article>`;
}

/** The index of the points, each a link to its section, in the order of the API. */
export function renderIndex(points: readonly BeyondMoneyPoint[], context: BeyondMoneyContext): string {
  return `<nav class="bm-index" aria-labelledby="bm-index-titre">
<h2 id="bm-index-titre">${esc(context.b.index)}</h2>
<ol>${points.map((point) => `<li><a href="#${esc(point.id)}">${esc(point.title)}</a></li>`).join("")}</ol>
</nav>`;
}

/** The whole page below its heading: the index, every point, then the day of the levels. */
export function renderBeyondMoney(points: readonly BeyondMoneyPoint[], confidenceOn: string, context: BeyondMoneyContext): string {
  return `${renderIndex(points, context)}
<div class="bm-points">
${points.map((point) => renderPoint(point, context)).join("\n")}
</div>
<p class="help bm-levels" data-levels-on>${esc(fill(context.b.levelsOn, { date: formatDate(confidenceOn) }))} ${esc(context.t.detail.authorities)}</p>`;
}
