// The HTML of the simulator: its form, the summary of a 400, and the result of GET /comparisons (the sheet, the detail of a line,
// the cash flow apart, the assumptions and the edition). Pure functions of a household, a response and the texts of the page,
// the same at build time, for the prerendered default archetype, and in the browser, for every other household (task 4.6). Since
// task 5.26 the result puts its verdict first, then the gap line by line, each bar drawn on the effect that the API serves.
//
// Every figure comes from the response, written with the formats of src/format/canadian.ts; every text from src/i18n/ (D7). The
// only choices made here are those of the page: the order of the lines (what is received, then what is paid, the largest effect
// first in each, task 5.32), the lines of a long trace shown
// first (its totals), and which assumptions a line shows (those the API names under it).
import type { Schemas } from "../api/client.ts";
import { formatDate, formatMoney, formatNumber } from "../format/canadian.ts";
import type { BeyondMoneyLink } from "../beyond-money/links.ts";
import type { Messages } from "../i18n/index.ts";
import { errorsOf, fieldOf, hasDwelling, hasHome, normalizeQuery, tenureOf, type HouseholdState } from "./household.ts";

type Comparison = Schemas["ComparisonDto"];
type Line = Schemas["LineItemDto"];
type Step = Schemas["StepDto"];
type Source = Schemas["LineSourceDto"];
type Citation = Schemas["LineCitationDto"];
type Assumption = Schemas["AssumptionDto"];
type Errors = Readonly<Record<string, readonly string[]>>;

export type Side = "ottawa" | "gatineau";
export const sides: readonly Side[] = ["ottawa", "gatineau"];

/** What the page knows besides the household and the response: its texts and the lists that the API serves for the year. */
export interface SimulatorContext {
  readonly t: Messages["simulator"];
  readonly forms: Messages["forms"];
  readonly archetypes: readonly Schemas["HouseholdArchetypeDto"][];
  readonly neighbourhoods: readonly Schemas["NeighbourhoodDto"][];
  /** The point beyond money that an assumption leads to, by the identifier of the assumption (src/beyond-money/links.ts, task 4.9). */
  readonly beyondMoney: Readonly<Record<string, BeyondMoneyLink>>;
  /** What the level « À confirmer » means, on the page of the method (`toConfirmHref`, task 5.13). */
  readonly levelHref: string;
}

/** What the result shows of a response: the line whose detail is open (none: empty), its tab, and whether its whole trace is shown. */
export interface ResultView {
  readonly response: Comparison;
  /** The query of the response, to name the household archetype it is. */
  readonly query: string;
  readonly selected: string;
  readonly tab: DetailTab;
  readonly fullTrace: boolean;
}

/** A trace longer than this shows its totals first, then the whole trace on demand. */
export const traceSummaryAfter = 10;

// The line identifiers that a response may lack, in the order of the API, each with why the page names it « Non compté ».
const optionalLines = ["childcare", "rent", "electricity-and-heating", "car", "transit"] as const;

const interpretationKeys = { 1: "one", 2: "two", 3: "three" } as const;

/** The code of the level « À confirmer », as the API writes it (ReferenceNames). */
const toConfirm = "to-confirm";

export function escapeHtml(value: unknown): string {
  return String(value ?? "").replace(/[&<>"']/g, (character) => `&#${character.charCodeAt(0)};`);
}

const esc = escapeHtml;

/** A text of the translation files with its values: « Adulte {n} » with n = 2 is « Adulte 2 ». */
export function fill(template: string, values: Readonly<Record<string, string | number>>): string {
  return template.replace(/\{(\w+)\}/g, (match, name: string) => (name in values ? String(values[name]) : match));
}

/** The lines of a response, the largest effect on what is left first, in absolute value; lines of the same effect keep the order of the API. */
export function sortedLines(lines: readonly Line[]): Line[] {
  return [...lines].sort((first, second) => Math.abs(second.effect) - Math.abs(first.effect));
}

/**
 * The lines of the sheet in its two blocks (task 5.32): what is received, then what is paid, each block from the largest effect to
 * the smallest, so that each block reads one way, receiving more or paying less.
 */
export function sheetGroups(lines: readonly Line[]): { readonly received: Line[]; readonly paid: Line[] } {
  const sorted = sortedLines(lines);
  return { received: sorted.filter((line) => line.direction === "received"), paid: sorted.filter((line) => line.direction !== "received") };
}

/** The line of the largest effect. */
export function firstLine(response: Comparison): string {
  return sortedLines(response.lines)[0]?.id ?? "";
}

/** The steps of a trace shown first when it is long: its totals and its last step. */
export function traceSummary(trace: readonly Step[]): readonly Step[] {
  if (trace.length <= traceSummaryAfter) {
    return trace;
  }
  return trace.filter((step, index) => index === trace.length - 1 || isTotal(step.lineId));
}

function isTotal(lineId: string): boolean {
  return /(^|\.)total(\.|$)/.test(lineId.replace(/^adult-\d+\./, ""));
}

/** The household archetype whose query is this one, if any. */
export function archetypeOf(context: SimulatorContext, query: string): Schemas["HouseholdArchetypeDto"] | undefined {
  const normalized = normalizeQuery(query);
  return context.archetypes.find((archetype) => normalizeQuery(archetype.query) === normalized);
}

// The form.

function errorBlock(errors: Errors, field: string, context: SimulatorContext): string {
  const messages = errorsOf(errors, field);
  return messages.length === 0
    ? ""
    : `<p class="field-error" id="${field}-error"><span class="field-error-prefix">${esc(context.t.errors.prefix)}</span> ${messages.map(esc).join(" ")}</p>`;
}

function invalid(errors: Errors, field: string): string {
  return errorsOf(errors, field).length === 0 ? "" : ` aria-invalid="true" aria-describedby="${field}-error"`;
}

function invalidClass(errors: Errors, field: string): string {
  return errorsOf(errors, field).length === 0 ? "" : " is-invalid";
}

function segmented(
  errors: Errors,
  context: SimulatorContext,
  field: string,
  name: string,
  legend: string,
  options: readonly (readonly [string, string])[],
  value: string,
  help = "",
): string {
  const describedBy = [help === "" ? "" : `${field}-help`, errorsOf(errors, field).length === 0 ? "" : `${field}-error`].filter(Boolean).join(" ");
  return `<fieldset class="field${invalidClass(errors, field)}" id="${field}"${describedBy === "" ? "" : ` aria-describedby="${describedBy}"`}>
<legend>${esc(legend)}</legend>
<div class="seg">${options
    .map(
      ([optionValue, label], index) =>
        `<input type="radio" name="${name}" id="${name}-${index}" value="${esc(optionValue)}"${optionValue === value ? " checked" : ""}><label for="${name}-${index}">${esc(label)}</label>`,
    )
    .join("")}</div>
${help === "" ? "" : `<p class="help" id="${field}-help">${esc(help)}</p>`}${errorBlock(errors, field, context)}
</fieldset>`;
}

function textField(
  errors: Errors,
  context: SimulatorContext,
  field: string,
  name: string,
  label: string,
  value: string,
  unit: string,
  inputMode: "numeric" | "decimal",
  errorField = field,
): string {
  return `<div class="field${invalidClass(errors, errorField)}">
<label for="${name}">${esc(label)}</label>
<div class="unit-input"><input id="${name}" name="${name}" type="text" inputmode="${inputMode}" autocomplete="off" spellcheck="false" value="${esc(value)}"${invalid(errors, errorField)}><span aria-hidden="true">${esc(unit)}</span></div>
${errorField === field ? errorBlock(errors, field, context) : ""}
</div>`;
}

function checkbox(name: string, label: string, checked: boolean, extra = ""): string {
  return `<div class="check"><input type="checkbox" id="${name}" name="${name}"${checked ? " checked" : ""}${extra}><label for="${name}">${esc(label)}</label></div>`;
}

function dayOptions(from: number, to: number): (readonly [string, string])[] {
  return Array.from({ length: to - from + 1 }, (_, index) => {
    const day = String(from + index);
    return [day, day] as const;
  });
}

function ageLabel(t: Messages["simulator"], age: number): string {
  return age === 0 ? t.children.underOne : fill(age === 1 ? t.children.oneYear : t.children.years, { n: age });
}

function neighbourhoodSelect(state: HouseholdState, errors: Errors, context: SimulatorContext, city: Side): string {
  const field = `neighbourhood-${city}`;
  const value = city === "ottawa" ? state.ottawaNeighbourhood : state.gatineauNeighbourhood;
  const list = context.neighbourhoods
    .filter((neighbourhood) => neighbourhood.city === city && neighbourhood.bedrooms.includes(state.bedrooms))
    .sort((first, second) => first.name.localeCompare(second.name, "fr"));
  const known = value === "" || list.some((neighbourhood) => neighbourhood.code === value);
  const t = context.t;
  return `<div class="field${invalidClass(errors, field)}">
<label for="${field}">${esc(fill(t.dwelling.neighbourhood, { city: t.cities[city] }))}</label>
<select id="${field}" name="${field}"${invalid(errors, field)}>
<option value="">${esc(t.dwelling.average)}</option>
${list.map((neighbourhood) => `<option value="${esc(neighbourhood.code)}"${neighbourhood.code === value ? " selected" : ""}>${esc(neighbourhood.name)}</option>`).join("")}
${known ? "" : `<option value="${esc(value)}" selected>${esc(value)}</option>`}
</select>
${errorBlock(errors, field, context)}
</div>`;
}

/** The fields of the form for a household, each with the messages of a 400 under it. */
export function renderFields(state: HouseholdState, errors: Errors, context: SimulatorContext): string {
  const t = context.t;
  const couple = state.adults.length === 2;
  const adults = state.adults
    .map((adult, index) => {
      // The transit of an adult goes with its workplace; it still shows when the address gives it without one, for its 400.
      const transit = adult.workplace !== "" || adult.transit;
      return `<div class="person">
${couple ? `<h3 class="sub">${esc(fill(t.adults.adult, { n: index + 1 }))}</h3>` : ""}
${textField(errors, context, `income-${index}`, `income-${index}`, t.adults.income, adult.income, t.units.dollars, "decimal")}
${segmented(
  errors,
  context,
  `workplace-${index}`,
  `workplace-${index}-choice`,
  t.adults.workplace,
  [
    ["", t.adults.home],
    ["ottawa", t.adults.ottawa],
    ["gatineau", t.adults.gatineau],
  ],
  adult.workplace,
  index === 0 ? t.adults.workplaceHelp : "",
)}
${transit ? checkbox(`transit-${index}`, t.adults.transit, adult.transit) : ""}
${adult.transit ? segmented(errors, context, `telework-${index}`, `telework-${index}-choice`, t.adults.telework, dayOptions(0, 5), adult.telework) : ""}
</div>`;
    })
    .join("\n");

  const children = state.children
    .map((child, index) => {
      const field = `child-${index}`;
      const age = Number(child.age);
      const young = child.age !== "" && Number.isInteger(age) && age >= 0 && age <= 5;
      // The childcare of a child goes with its age; it still shows when the address gives it to an older one, for its 400.
      const care = young || child.care;
      const ages = Array.from({ length: 18 }, (_, value) => [String(value), ageLabel(t, value)] as const);
      const knownAge = child.age === "" || ages.some(([value]) => value === child.age);
      return `<div class="person${invalidClass(errors, field)}" id="${field}" tabindex="-1">
<div class="person-head"><h3 class="sub">${esc(fill(t.children.child, { n: index + 1 }))}</h3><button type="button" class="linkish" data-action="remove-child" data-index="${index}" aria-label="${esc(fill(t.children.removeLabel, { n: index + 1 }))}">${esc(t.children.remove)}</button></div>
<div class="field"><label for="age-${index}">${esc(t.children.age)}</label>
<select id="age-${index}" name="age-${index}"${invalid(errors, field)}><option value=""${child.age === "" ? " selected" : ""}>${esc(t.children.choose)}</option>${ages
        .map(([value, label]) => `<option value="${value}"${value === child.age ? " selected" : ""}>${esc(label)}</option>`)
        .join("")}${knownAge ? "" : `<option value="${esc(child.age)}" selected>${esc(child.age)}</option>`}</select></div>
${care ? checkbox(`care-${index}`, t.children.care, child.care) : ""}
${
  child.care
    ? `${segmented(errors, context, `days-${index}`, `days-${index}-choice`, t.children.days, dayOptions(1, 5), child.days)}
${segmented(
  errors,
  context,
  `place-${index}`,
  `place-${index}-choice`,
  t.children.place,
  [
    ["subsidized", t.children.subsidized],
    ["unsubsidized", t.children.unsubsidized],
  ],
  child.subsidized ? "subsidized" : "unsubsidized",
  t.children.placeHelp,
)}
${child.subsidized ? "" : textField(errors, context, `rate-${index}`, `rate-${index}`, t.children.rate, child.rate, t.units.dollars, "decimal", field)}`
    : ""
}
${errorBlock(errors, field, context)}
</div>`;
    })
    .join("\n");

  // The dwelling: how the household lives, then the fields of a tenant or of an owner. The fields of both show when the address
  // gives both, for the 400 that answers it.
  const tenure = segmented(
    errors,
    context,
    "tenure",
    "tenure-choice",
    t.dwelling.tenure,
    [
      ["", t.dwelling.none],
      ["tenant", t.dwelling.tenant],
      ["owner", t.dwelling.owner],
    ],
    tenureOf(state),
  );
  const rented = hasDwelling(state)
    ? `${segmented(
        errors,
        context,
        "bedrooms",
        "bedrooms-choice",
        t.dwelling.legend,
        Object.entries(t.bedrooms).map(([code, label]) => [code, label] as const),
        state.bedrooms,
      )}
<div class="pair">${neighbourhoodSelect(state, errors, context, "ottawa")}${neighbourhoodSelect(state, errors, context, "gatineau")}</div><p class="help">${esc(t.dwelling.help)}</p>
<div class="heating-field${invalidClass(errors, "heating")}">${checkbox("heating", t.dwelling.heating, state.heatingIncluded === "true", invalid(errors, "heating"))}${errorBlock(errors, "heating", context)}</div>`
    : "";
  const firstHomeInvalid = errorsOf(errors, "first-home").length > 0;
  const firstHomeDescription = `${firstHomeInvalid ? ' aria-invalid="true"' : ""} aria-describedby="first-home-help${firstHomeInvalid ? " first-home-error" : ""}"`;
  const owned = hasHome(state)
    ? `<div class="pair">${textField(errors, context, "home-price-ottawa", "home-price-ottawa", fill(t.home.price, { city: t.cities.ottawa }), state.ottawaHomePrice ?? "", t.units.dollars, "numeric")}${textField(errors, context, "home-price-gatineau", "home-price-gatineau", fill(t.home.price, { city: t.cities.gatineau }), state.gatineauHomePrice ?? "", t.units.dollars, "numeric")}</div>
<p class="help">${esc(t.home.help)}</p>
<div class="heating-field${invalidClass(errors, "first-home")}">${checkbox("first-home", t.home.firstHome, state.firstHome === "true", firstHomeDescription)}<p class="help" id="first-home-help">${esc(t.home.firstHomeHelp)}</p>${errorBlock(errors, "first-home", context)}</div>`
    : "";

  const cars = state.cars
    .map(
      (mileage, index) =>
        `<div class="car${invalidClass(errors, `car-${index}`)}" id="car-${index}" tabindex="-1">${textField(
          errors,
          context,
          `car-${index}`,
          `mileage-${index}`,
          fill(t.cars.mileage, { n: index + 1 }),
          mileage,
          t.units.kilometres,
          "numeric",
        )}</div>`,
    )
    .join("\n");
  const carCount = String(state.cars.length);
  const carOptions: (readonly [string, string])[] = [
    ["0", t.cars.none],
    ["1", t.cars.one],
    ["2", t.cars.two],
  ];

  return `<input type="hidden" name="year" value="${esc(state.year)}">
<fieldset class="group"><legend>${esc(t.groups.adults)}</legend>
${segmented(
  errors,
  context,
  "adults",
  "adults-choice",
  t.adults.legend,
  [
    ["1", t.adults.one],
    ["2", t.adults.two],
  ],
  String(state.adults.length),
)}
${adults}
</fieldset>
<fieldset class="group${invalidClass(errors, "children")}" id="children" tabindex="-1"><legend>${esc(t.groups.children)}</legend>
${children === "" ? `<p class="help">${esc(t.children.none)}</p>` : children}
${errorBlock(errors, "children", context)}
<button type="button" class="btn btn--small" data-action="add-child">${esc(t.children.add)}</button>
</fieldset>
<fieldset class="group"><legend>${esc(t.groups.dwelling)}</legend>
${tenure}
${rented}
${owned}
</fieldset>
<fieldset class="group${invalidClass(errors, "cars")}" id="cars" tabindex="-1"><legend>${esc(t.groups.cars)}</legend>
${segmented(errors, context, "car-count", "car-count-choice", t.cars.legend, carOptions, carOptions.some(([value]) => value === carCount) ? carCount : "")}
${cars}
${errorBlock(errors, "cars", context)}
</fieldset>`;
}

/** The name of the field of a parameter of a 400, in the summary of the errors. */
export function parameterName(parameter: string, context: SimulatorContext): string {
  const t = context.t.errors;
  const indexed = /^(child|car)\[(\d+)\]$/.exec(parameter);
  if (indexed !== null) {
    return fill(indexed[1] === "child" ? t.child : t.car, { n: Number(indexed[2]) + 1 });
  }
  switch (parameter) {
    case "year":
      return t.year;
    case "income":
    case "secondIncome":
      return fill(t.income, { n: parameter === "income" ? 1 : 2 });
    case "workplace":
    case "secondWorkplace":
      return fill(t.workplace, { n: parameter === "workplace" ? 1 : 2 });
    case "transitTeleworkDays":
    case "secondTransitTeleworkDays":
      return fill(t.telework, { n: parameter === "transitTeleworkDays" ? 1 : 2 });
    case "child":
      return t.children;
    case "car":
      return t.cars;
    case "bedrooms":
      return t.bedrooms;
    case "ottawaNeighbourhood":
      return fill(t.neighbourhood, { city: context.t.cities.ottawa });
    case "gatineauNeighbourhood":
      return fill(t.neighbourhood, { city: context.t.cities.gatineau });
    case "heatingIncluded":
      return t.heating;
    case "ottawaHomePrice":
      return fill(t.homePrice, { city: context.t.cities.ottawa });
    case "gatineauHomePrice":
      return fill(t.homePrice, { city: context.t.cities.gatineau });
    case "firstHome":
      return t.firstHome;
    default:
      return parameter;
  }
}

/** The summary of a 400, above the form: each parameter at fault, a link to its field, and the message of the API. */
export function renderErrorSummary(errors: Errors, context: SimulatorContext): string {
  const parameters = Object.keys(errors);
  if (parameters.length === 0) {
    return "";
  }
  return `<h3 id="errors-heading">${esc(context.t.errors.heading)}</h3><ul>${parameters
    .map((parameter) => {
      const field = fieldOf(parameter);
      const name = esc(parameterName(parameter, context));
      return `<li>${field === undefined ? name : `<a href="#${field}">${name}</a>`} : ${(errors[parameter] ?? []).map(esc).join(" ")}</li>`;
    })
    .join("")}</ul>`;
}

/** The buttons of the household archetypes, the one of the query pressed. */
export function renderArchetypes(context: SimulatorContext, query: string): string {
  const current = archetypeOf(context, query)?.code;
  return context.archetypes
    .map(
      (archetype) =>
        `<li><button type="button" class="chip" data-archetype="${esc(archetype.query)}" aria-pressed="${archetype.code === current}" aria-describedby="archetype-${esc(archetype.code)}">${esc(archetype.name)}</button><span class="visually-hidden" id="archetype-${esc(archetype.code)}">${esc(archetype.description)}</span></li>`,
    )
    .join("");
}

// The result.

export function levelTag(context: SimulatorContext, level: string): string {
  const name = (context.t.levels as Readonly<Record<string, string>>)[level] ?? level;
  return `<span class="level level--${esc(level)}">${esc(name)}</span>`;
}

function cityName(context: SimulatorContext, city: string | null | undefined): string {
  return (context.t.cities as Readonly<Record<string, string>>)[city ?? ""] ?? String(city ?? "");
}

function neighbourhoodName(context: SimulatorContext, city: Side, code: string | null): string {
  if (code === null) {
    return context.t.household.average;
  }
  return context.neighbourhoods.find((neighbourhood) => neighbourhood.city === city && neighbourhood.code === code)?.name ?? code;
}

/** The household of a response, in a sentence, from what the response says of it. */
export function householdText(response: Comparison, context: SimulatorContext): string {
  const t = context.t.household;
  const couple = response.adults.length > 1;
  const adults = response.adults.map((adult) => {
    const parts = [fill(t.income, { amount: formatMoney(adult.employmentIncome, { cents: false }) })];
    if (adult.workplace !== null) {
      parts.push(fill(t.employer, { city: cityName(context, adult.workplace) }));
    }
    if (adult.transit) {
      parts.push(fill(t.transit, { days: formatNumber(adult.transit.teleworkDaysPerWeek) }));
    }
    const text = parts.join(", ");
    return couple ? fill(t.adult, { n: adult.number, text }) : text;
  });
  const sentences = [`${couple ? t.couple : t.single}, ${adults.join(t.separator)}.`];
  if (response.children.length > 0) {
    const children = response.children.map((child) => {
      const age = child.age === 0 ? t.underOne : fill(child.age === 1 ? t.oneYear : t.years, { n: formatNumber(child.age) });
      if (child.childcare === null) {
        return age;
      }
      const place =
        child.childcare.subsidized || child.childcare.dailyRate === null
          ? t.subsidized
          : fill(t.rate, { rate: formatMoney(child.childcare.dailyRate) });
      return `${age}, ${fill(t.care, { days: formatNumber(child.childcare.daysPerWeek) })}, ${place}`;
    });
    sentences.push(fill(t.children, { list: children.join(t.separator) }));
  }
  if (response.dwelling) {
    const dwelling = response.dwelling;
    sentences.push(
      fill(t.dwelling, {
        bedrooms: (context.t.bedrooms as Readonly<Record<string, string>>)[dwelling.bedrooms] ?? dwelling.bedrooms,
        ottawa: neighbourhoodName(context, "ottawa", dwelling.ottawaNeighbourhood),
        gatineau: neighbourhoodName(context, "gatineau", dwelling.gatineauNeighbourhood),
        heating: dwelling.heatingIncluded ? t.heatingIncluded : t.heatingExcluded,
      }),
    );
  }
  if (response.home) {
    const home = response.home;
    sentences.push(
      fill(t.home, {
        ottawa: formatMoney(home.ottawaPrice, { cents: false }),
        gatineau: formatMoney(home.gatineauPrice, { cents: false }),
        first: home.firstHome ? t.firstHome : t.notFirstHome,
      }),
    );
  }
  if (response.cars && response.cars.length > 0) {
    const list = response.cars.map((car) => fill(t.kilometres, { km: formatNumber(car.annualKilometres) })).join(t.and);
    sentences.push(fill(response.cars.length > 1 ? t.cars : t.car, { list }));
  }
  return sentences.join(" ");
}

// The verdict, the gap line by line, and what stands apart (task 5.26, docs/design/maquette/resultat.html).

/** Whether a sheet is drawn by the island, its lines buttons that open their detail, or written whole for a page without island. */
export type SheetMode = "island" | "static";

const zero = (amount: number): boolean => Math.round(amount) === 0;

/** The city that an effect favours, as the API signs it: positive, more is left in Gatineau. */
function favoured(effect: number): Side {
  return effect > 0 ? "gatineau" : "ottawa";
}

/** A whole amount of dollars, without its sign: the side it favours is said apart. */
function dollars(amount: number): string {
  return formatMoney(Math.abs(amount), { cents: false });
}

/** The sentence of the effect of a line on what is left, for a screen reader and the head of its detail. */
function effectSentence(line: Line, context: SimulatorContext): string {
  const t = context.t.result;
  if (zero(line.effect)) {
    return t.lineSame;
  }
  const city = context.t.cities[favoured(line.effect)];
  return fill(line.direction === "received" ? t.lineReceived : t.linePaid, { amount: dollars(line.effect), city });
}

/**
 * The bar of an effect, drawn from the centre towards the side that it favours, its length that of the largest effect of the sheet
 * at most: a proportion to draw, never a figure written (decision of the maintainer of 2026-12-02).
 */
function effectBar(effect: number, largest: number, context: SimulatorContext): string {
  if (zero(effect)) {
    return `<span class="gl-bar" aria-hidden="true"><span class="gl-half gl-half--o"></span><span class="gl-half gl-half--g"><span class="gl-zero">${esc(context.t.result.noGap)}</span></span></span>`;
  }
  const width = largest <= 0 ? 0 : Math.min(1, Math.abs(effect) / largest) * 72;
  const bar = `<span class="gl-b" style="width:${width.toFixed(2)}%"></span>`;
  const value = `<span class="gl-v num">${esc(fill(context.t.result.gain, { amount: dollars(effect) }))}</span>`;
  return effect > 0
    ? `<span class="gl-bar" aria-hidden="true"><span class="gl-half gl-half--o"></span><span class="gl-half gl-half--g">${bar}${value}</span></span>`
    : `<span class="gl-bar" aria-hidden="true"><span class="gl-half gl-half--o">${value}${bar}</span><span class="gl-half gl-half--g"></span></span>`;
}

function amountCell(context: SimulatorContext, side: Side, amount: number, better = false): string {
  return `<span class="gl-amt gl-amt--${side}${better ? " is-better" : ""}"><span class="gl-city">${esc(context.t.cities[side])} </span><span class="num" data-line-amount="${side}">${formatMoney(amount, { cents: false })}</span></span>`;
}

/** Whether a side is the one where the line leaves more: the side that the API's effect favours. */
function better(line: Line, side: Side): boolean {
  return !zero(line.effect) && favoured(line.effect) === side;
}

/**
 * The verdict of a response: on which side more is left, how much per year and per month, then what is left on each side, with a
 * bar of the share of the gross income that is left. The household in a sentence first, on a page that does not show it elsewhere.
 */
export function renderVerdict(response: Comparison, context: SimulatorContext, options: { readonly household?: boolean } = {}): string {
  const t = context.t.result;
  const cities = context.t.cities;
  const gap = response.remaining.gap;
  const best: Side | undefined = zero(gap) ? undefined : favoured(gap);
  const verdict =
    best === undefined
      ? esc(t.same)
      : fill(esc(t.verdict), { city: esc(cities[best]), amount: `<span class="num verdict-gap">${dollars(gap)}</span>` });
  const monthly = best === undefined ? "" : fill(esc(t.verdictMonthly), { amount: `<span class="num month-gap">${dollars(response.monthlyRemaining.gap)}</span>` });
  const score = (side: Side): string => {
    const share = response.grossIncome > 0 ? Math.max(0, Math.min(1, response.remaining[side] / response.grossIncome)) * 100 : 0;
    return `<div class="score${side === best ? " is-best" : ""}">
<h3>${esc(cities[side])} <small>${esc(context.t.provinces[side])}</small>${side === best ? ` <span class="score-tag">${esc(t.most)}</span>` : ""}</h3>
<p class="score-figure"><span class="figure-big" data-remaining="${side}">${formatMoney(response.remaining[side], { cents: false })}</span> <span class="score-unit">${esc(t.perYearShort)}</span></p>
<p class="month">${fill(esc(t.perMonth), { amount: `<span class="num" data-monthly="${side}">${formatMoney(response.monthlyRemaining[side])}</span>` })}</p>
<span class="keep" aria-hidden="true"><span style="width:${share.toFixed(2)}%"></span></span>
</div>`;
  };
  return `<div class="verdict-block">
<div class="verdict-text">
<p class="kicker">${esc(fill(t.kicker, { year: response.year }))}</p>
<h2 id="feuille" class="verdict-title" data-verdict>${verdict}</h2>
<p class="lead verdict-lead">${monthly}${monthly === "" ? "" : " "}${esc(t.formula)}</p>
${options.household === true ? `<p class="household" data-household>${esc(householdText(response, context))}</p>` : ""}
</div>
<div class="scores">${score("ottawa")}${score("gatineau")}
<p class="help keep-note">${esc(fill(t.keep, { amount: formatMoney(response.grossIncome, { cents: false }) }))}</p>
</div>
</div>`;
}

/** The traces of a line on both sides, side by side: the lines that count first when it is long, or all of them. */
function renderTraces(line: Line, context: SimulatorContext, full: boolean): string {
  const t = context.t.detail;
  const long = line.trace.ottawa.length > traceSummaryAfter || line.trace.gatineau.length > traceSummaryAfter;
  return `<div class="gl-traces">${sides
    .map((side) => {
      const city = context.t.cities[side];
      const caption = long ? fill(full ? t.traceAll : t.traceSummary, { city }) : fill(t.trace, { city });
      return `<div class="gl-trace" data-trace="${side}">${renderTrace(full ? line.trace[side] : traceSummary(line.trace[side]), caption, context)}</div>`;
    })
    .join("")}</div>`;
}

function lineAssumptions(line: Line, response: Comparison): Assumption[] {
  return response.assumptions.filter((assumption) => assumption.lines?.includes(line.id) === true);
}

function renderLineAssumptions(line: Line, response: Comparison, context: SimulatorContext): string {
  const assumptions = lineAssumptions(line, response);
  return `<ul class="assumptions" data-line-assumptions>${
    assumptions.length === 0 ? `<li class="help">${esc(context.t.detail.noAssumption)}</li>` : assumptions.map((assumption) => renderAssumption(assumption, context)).join("")
  }</ul>`;
}

function renderLineSources(line: Line, context: SimulatorContext): string {
  const t = context.t.detail;
  return `${renderSources(line.sources, t.sourcesCaption, context)}<p class="help">${esc(fill(t.oldest, { date: formatDate(line.confidence.oldestRecordedOn) }))} ${esc(t.authorities)}</p>`;
}

/** The tabs of the detail of a line in the island. */
export const detailTabs = ["calc", "sources", "assumptions"] as const;
export type DetailTab = (typeof detailTabs)[number];

function detailHead(line: Line, context: SimulatorContext): string {
  const direction = (context.t.directions as Readonly<Record<string, string>>)[line.direction] ?? line.direction;
  return `<div class="gl-intro"><p data-line-effect>${esc(effectSentence(line, context))}</p><p class="gl-level">${esc(fill(context.t.detail.yearly, { direction }))} ${levelTag(context, line.confidence.level)}</p></div>`;
}

/** The detail of a line in the island: its sentence, then its calculation, its sources and its assumptions, one tab each. */
function renderIslandDetail(line: Line, view: ResultView, context: SimulatorContext): string {
  const t = context.t.detail;
  const long = line.trace.ottawa.length > traceSummaryAfter || line.trace.gatineau.length > traceSummaryAfter;
  const names: Record<DetailTab, string> = {
    calc: t.tabs.calc,
    sources: fill(t.tabs.sources, { count: formatNumber(line.sources.length) }),
    assumptions: fill(t.tabs.assumptions, { count: formatNumber(lineAssumptions(line, view.response).length) }),
  };
  const id = esc(line.id);
  const tabs = detailTabs
    .map(
      (tab) =>
        `<button type="button" role="tab" id="tab-${id}-${tab}" aria-controls="panel-${id}-${tab}" aria-selected="${tab === view.tab}" tabindex="${tab === view.tab ? 0 : -1}" data-tab="${tab}">${esc(names[tab])}</button>`,
    )
    .join("");
  const more = long
    ? `<button type="button" class="linkish trace-more" aria-expanded="${view.fullTrace}" data-action="trace">${esc(
        view.fullTrace ? t.less : fill(t.more, { ottawa: formatNumber(line.trace.ottawa.length), gatineau: formatNumber(line.trace.gatineau.length) }),
      )}</button>`
    : "";
  const panel = (tab: DetailTab, body: string): string =>
    `<div role="tabpanel" id="panel-${id}-${tab}" aria-labelledby="tab-${id}-${tab}" data-panel="${tab}"${tab === view.tab ? "" : " hidden"}>${body}</div>`;
  return `${detailHead(line, context)}
<div class="gl-tabs" role="tablist" aria-label="${esc(fill(t.tabsLabel, { line: line.label }))}">${tabs}</div>
${panel("calc", `${renderTraces(line, context, view.fullTrace)}${more}`)}
${panel("sources", renderLineSources(line, context))}
${panel("assumptions", renderLineAssumptions(line, view.response, context))}`;
}

/** The detail of a line written whole, for a page without island: its calculation, then its assumptions and its sources. */
function renderStaticDetail(line: Line, response: Comparison, context: SimulatorContext): string {
  const t = context.t.detail;
  const long = line.trace.ottawa.length > traceSummaryAfter || line.trace.gatineau.length > traceSummaryAfter;
  const more = fill(t.more, { ottawa: formatNumber(line.trace.ottawa.length), gatineau: formatNumber(line.trace.gatineau.length) });
  return `${detailHead(line, context)}
${renderTraces(line, context, false)}
${long ? `<details class="ld-all"><summary>${esc(more)}</summary>${renderTraces(line, context, true)}</details>` : ""}
<div class="detail-grid">
<div class="block"><h3>${esc(t.assumptions)}</h3>${renderLineAssumptions(line, response, context)}</div>
<div class="block"><h3>${esc(t.sources)}</h3>${renderLineSources(line, context)}</div>
</div>`;
}

/** The anchor of a line written whole on a page without island. */
export function lineAnchor(lineId: string): string {
  return `poste-${lineId}`;
}

/**
 * The sheet in two blocks (task 5.32): what is received, the gross income first, then what is paid, each block the largest effect
 * first, each row its amount in Ottawa, its bar from the centre towards the side where it leaves more, its amount in Gatineau, then
 * what is left. In the island a row opens its detail under it; on a page without island each row is a folded block written whole,
 * the line of the largest effect open.
 */
export function renderSheet(view: ResultView, context: SimulatorContext, mode: SheetMode = "island"): string {
  const { response } = view;
  const t = context.t.result;
  const cities = context.t.cities;
  const lines = sortedLines(response.lines);
  const groups = sheetGroups(response.lines);
  const opened = firstLine(response);
  const largest = Math.max(Math.abs(response.remaining.gap), ...lines.map((line) => Math.abs(line.effect)));
  const directions = context.t.directions as Readonly<Record<string, string>>;
  const cells = (line: Line): string => `<span class="gl-label"><span class="gl-name">${esc(line.label)}</span><span class="gl-meta"><span class="dir dir--${esc(line.direction)}">${esc(directions[line.direction] ?? line.direction)}</span>${levelTag(context, line.confidence.level)}</span></span>
${amountCell(context, "ottawa", line.ottawa, better(line, "ottawa"))}${effectBar(line.effect, largest, context)}${amountCell(context, "gatineau", line.gatineau, better(line, "gatineau"))}<span class="visually-hidden">${esc(effectSentence(line, context))}</span><span class="gl-chev" aria-hidden="true"></span>`;
  const rows = (group: readonly Line[]): string => group
    .map((line) => {
      const id = esc(line.id);
      if (mode === "static") {
        return `<details class="gl-row" id="${esc(lineAnchor(line.id))}" data-line-row="${id}" data-line-detail="${id}"${line.id === opened ? " open" : ""}>
<summary class="gl-cols">${cells(line)}</summary>
<div class="gl-detail">${renderStaticDetail(line, response, context)}</div>
</details>`;
      }
      const open = line.id === view.selected;
      return `<div class="gl-row${open ? " is-open" : ""}" data-line-row="${id}">
<h4 class="gl-h"><button type="button" class="gl-cols gl-btn" id="line-${id}" data-line="${id}" aria-expanded="${open}" aria-controls="detail-${id}">${cells(line)}</button></h4>
<div class="gl-detail" id="detail-${id}" data-line-detail="${id}"${open ? "" : " hidden"}>${open ? renderIslandDetail(line, view, context) : ""}</div>
</div>`;
    })
    .join("\n");
  const group = (key: "received" | "paid", body: string): string => `<div class="gl-group" data-line-group="${key}">
<h3 class="gl-gh"><span class="gl-gt">${esc(t[key])}</span><span class="gl-gr">${esc(t[key === "received" ? "receivedRule" : "paidRule"])}</span></h3>
${body}
</div>`;
  // An owner pays no rent: its line « Impôt foncier et services municipaux » takes the place of the rent, which it does not lack.
  const missing = optionalLines
    .filter((id) => !response.lines.some((line) => line.id === id) && !(id === "rent" && response.home))
    .map((id) => context.t.notCounted[id]);
  return `<div class="gap-sheet">
<div class="gl-head gl-cols" aria-hidden="true"><span>${esc(t.line)}</span><span class="gl-amt gl-amt--ottawa">${esc(cities.ottawa)}</span><span></span><span class="gl-amt gl-amt--gatineau">${esc(cities.gatineau)}</span><span></span></div>
${group("received", `<div class="gl-row gl-row--income"><div class="gl-cols"><span class="gl-label"><span class="gl-name">${esc(t.income)}</span><span class="gl-meta">${esc(t.sameIncome)}</span></span>${amountCell(context, "ottawa", response.grossIncome)}<span class="gl-bar" aria-hidden="true"><span class="gl-half gl-half--o"></span><span class="gl-half gl-half--g"></span></span>${amountCell(context, "gatineau", response.grossIncome)}<span></span></div></div>
${rows(groups.received)}`)}
${group("paid", `${rows(groups.paid)}
${missing.length === 0 ? "" : `<p class="not-counted" data-not-counted><strong>${esc(t.notCounted)}</strong> : ${missing.map(esc).join(" ; ")}.</p>`}`)}
<div class="gl-row gl-row--total" data-remaining-row><div class="gl-cols"><span class="gl-label"><span class="gl-name">${esc(t.remaining)}</span><span class="gl-meta">${esc(t.perYearRow)}</span></span>${amountCell(context, "ottawa", response.remaining.ottawa, !zero(response.remaining.gap) && favoured(response.remaining.gap) === "ottawa")}${effectBar(response.remaining.gap, largest, context)}${amountCell(context, "gatineau", response.remaining.gatineau, !zero(response.remaining.gap) && favoured(response.remaining.gap) === "gatineau")}<span class="visually-hidden">${esc(zero(response.remaining.gap) ? t.same : fill(t.verdict, { city: cities[favoured(response.remaining.gap)], amount: dollars(response.remaining.gap) }))}</span><span></span></div></div>
</div>
<p class="note">${esc(t.note)}</p>
${renderToConfirm(response, context)}`;
}

/** The verdict, then the section of the gap line by line. */
export function renderComparison(view: ResultView, context: SimulatorContext, mode: SheetMode = "island", options: { readonly household?: boolean } = {}): string {
  const t = context.t.result;
  return `<section class="result-sheet" id="resultat" aria-labelledby="feuille" tabindex="-1">
${renderVerdict(view.response, context, options)}
</section>
<section class="why" id="ecart" aria-labelledby="ecart-titre">
<div class="why-head"><h2 id="ecart-titre">${esc(t.why)}</h2><p class="help">${esc(mode === "static" ? t.whyLeadStatic : t.whyLead)}</p></div>
${renderSheet(view, context, mode)}
</section>`;
}

/**
 * What the level « À confirmer » means, in one sentence under the sheet, with the link to the page of the method (task 5.13): only
 * when a line of the sheet has that level, as the API computed it, so that the sentence never explains a level the reader does not see.
 */
export function renderToConfirm(response: Comparison, context: SimulatorContext): string {
  if (!response.lines.some((line) => line.confidence.level === toConfirm)) {
    return "";
  }
  const t = context.t.result;
  const level = (context.t.levels as Readonly<Record<string, string>>)[toConfirm] ?? toConfirm;
  return `<p class="note note--level" data-to-confirm>${esc(fill(t.toConfirm, { level }))} <a href="${esc(context.levelHref)}">${esc(t.toConfirmLink)}</a></p>`;
}

export function formName(context: SimulatorContext, step: Step): string {
  if (step.form === null) {
    return "";
  }
  const name = (context.forms as Readonly<Record<string, string>>)[step.form] ?? step.form;
  return step.formLine === null ? name : `${name}, ${step.formLine}`;
}

/** A trace as a table: each step, its form, its amount, the steps of each adult of a couple under their heading. */
export function renderTrace(trace: readonly Step[], caption: string, context: SimulatorContext, lastIsTotal = true): string {
  const t = context.t.detail;
  const withForms = trace.some((step) => step.form !== null);
  const columns = withForms ? 3 : 2;
  const grouped = trace.some((step) => /^adult-\d+\./.test(step.lineId));
  let group: string | undefined;
  const rows = trace
    .map((step, index) => {
      const adult = /^adult-(\d+)\./.exec(step.lineId);
      const name = adult === null ? t.household : fill(t.adult, { n: Number(adult[1]) });
      const head = grouped && name !== group ? `<tr class="group"><th colspan="${columns}" scope="colgroup">${esc(name)}</th></tr>` : "";
      group = name;
      const total = isTotal(step.lineId) || (lastIsTotal && index === trace.length - 1);
      return `${head}<tr${total ? ' class="total"' : ""} data-step="${esc(step.lineId)}"><td>${esc(step.label)}</td>${withForms ? `<td class="form">${esc(formName(context, step))}</td>` : ""}<td class="num">${formatMoney(step.amount)}</td></tr>`;
    })
    .join("");
  return `<table class="trace"><caption>${esc(caption)}</caption><thead><tr><th scope="col">${esc(t.step)}</th>${withForms ? `<th scope="col">${esc(t.form)}</th>` : ""}<th scope="col" class="num">${esc(t.amount)}</th></tr></thead><tbody>${rows}</tbody></table>`;
}

/** An assumption of a response, with the link to the point beyond money it leads to, if any (task 4.9). */
export function renderAssumption(assumption: Assumption, context: SimulatorContext): string {
  const link = context.beyondMoney[assumption.id];
  return `<li data-assumption="${esc(assumption.id)}">${esc(assumption.text)}${
    link === undefined ? "" : ` <a class="beyond-link" href="${esc(link.href)}" data-beyond-money="${esc(link.point)}">${esc(fill(context.t.beyondMoney, { title: link.title }))}</a>`
  }</li>`;
}

function renderCitation(citation: Citation, context: SimulatorContext): string {
  const t = context.t;
  const interpretation = interpretationKeys[citation.interpretation as 1 | 2 | 3];
  const parts = [
    fill(t.detail.recordedOn, { date: formatDate(citation.recordedOn) }),
    interpretation === undefined ? String(citation.interpretation) : t.interpretations[interpretation],
    (t.verifications as Readonly<Record<string, string>>)[citation.verification] ?? citation.verification,
  ];
  if (citation.validUntil) {
    parts.push(fill(t.detail.validUntil, { date: formatDate(citation.validUntil) }));
  }
  return `<li><q>${esc(citation.quote)}</q> <span class="cite-loc">${esc(citation.location)}</span> <span class="cite-grid">${esc(parts.join(", "))}</span> ${levelTag(context, citation.confidence)}</li>`;
}

/** The sources of a line or a cash flow: each with its authority, its document and the values read from it. */
export function renderSources(sources: readonly Source[], caption: string, context: SimulatorContext): string {
  const t = context.t;
  const rows = sources
    .map((source) => {
      const authority = (t.authorities as Readonly<Record<string, string>>)[source.authority] ?? source.authority;
      const count = source.citations.length;
      const summary = count === 1 ? t.detail.citation : fill(t.detail.citations, { count: formatNumber(count) });
      return `<tr><td><abbr title="${esc(authority)}">${esc(source.authority)}</abbr></td><td><span class="src-pub">${esc(source.publisher)}</span><a href="${esc(source.url)}" rel="noreferrer">${esc(source.title)}</a>${
        count === 0 ? "" : `<details class="citations"><summary>${esc(summary)}</summary><ul>${source.citations.map((citation) => renderCitation(citation, context)).join("")}</ul></details>`
      }</td></tr>`;
    })
    .join("");
  return `<table class="sources sources--sim"><caption class="visually-hidden">${esc(caption)}</caption><thead><tr><th scope="col">${esc(t.detail.authority)}</th><th scope="col">${esc(t.detail.document)}</th></tr></thead><tbody>${rows}</tbody></table>`;
}

/** The assumptions of a response, folded, then its edition. */
export function renderAssumptionsSection(response: Comparison, context: SimulatorContext): string {
  const t = context.t;
  const edition = fill(esc(t.edition), {
    years: esc(response.edition.years.join(", ")),
    fingerprint: `<span class="num" title="${esc(response.edition.fingerprint)}">${esc(response.edition.fingerprint.slice(0, 8))}</span>`,
    date: esc(formatDate(response.confidenceOn)),
  });
  return `<section class="all-assumptions" aria-labelledby="hypotheses-titre">
<h2 id="hypotheses-titre">${esc(t.assumptions.heading)}</h2>
<details><summary>${esc(fill(t.assumptions.read, { count: formatNumber(response.assumptions.length) }))}</summary><ul class="assumptions" data-assumptions>${response.assumptions.map((assumption) => renderAssumption(assumption, context)).join("")}</ul></details>
<p class="edition" data-result-edition>${edition}</p>
</section>`;
}


/** The cash flow of each adult who works on the other side, a card each: its trace, its due dates, its notes and its sources. */
export function renderCashFlows(response: Comparison, context: SimulatorContext): string {
  const t = context.t.cash;
  return response.cashFlows
    .map((cashFlow) => {
      const adult = response.adults.find((candidate) => candidate.number === cashFlow.adult);
      const who = response.adults.length > 1 ? fill(t.adult, { n: cashFlow.adult }) : t.you;
      const side = cityName(context, cashFlow.side);
      const dates = [
        cashFlow.instalmentDueDates.length === 0 ? t.noInstalment : fill(t.instalments, { dates: cashFlow.instalmentDueDates.map(formatDate).join(", ") }),
        ...(cashFlow.balanceDueDate === null ? [] : [fill(t.balance, { date: formatDate(cashFlow.balanceDueDate) })]),
      ].join(" ; ");
      return `<article class="card cash-flow" data-cash-flow="${cashFlow.adult}">
<p class="kicker">${esc(t.kicker)}</p>
<h3>${esc(fill(t.title, { who, side, workplace: cityName(context, adult?.workplace) }))}</h3>
<p class="card-say">${esc(t.lead)} ${levelTag(context, cashFlow.confidence.level)}</p>
${renderTrace(cashFlow.trace, fill(t.caption, { side }), context, false)}
<p class="due">${esc(dates)}.</p>
<details><summary>${esc(t.notes)}</summary><ul class="assumptions">${cashFlow.notes.map((note) => `<li>${esc(note.text)}</li>`).join("")}</ul></details>
<details><summary>${esc(t.sources)}</summary>${renderSources(cashFlow.sources, t.sources, context)}<p class="help">${esc(fill(context.t.detail.oldest, { date: formatDate(cashFlow.confidence.oldestRecordedOn) }))}</p></details>
</article>`;
    })
    .join("\n");
}

/**
 * The purchase of the house, a card (task 5.20): what it costs once on each side, on which side less and by how much (its effect,
 * as the API signs it), its trace side by side, its assumptions and its sources. It never changes what is left.
 */
export function renderPurchase(response: Comparison, context: SimulatorContext): string {
  const purchase = response.purchase;
  if (!purchase) {
    return "";
  }
  const t = context.t.purchase;
  const cities = context.t.cities;
  const assumptions = response.assumptions.filter((assumption) => assumption.lines?.includes(purchase.id) === true);
  const totals = sides
    .map((side) => `<div><span class="card-city">${esc(cities[side])}</span><span class="figure-mid num" data-purchase="${side}">${formatMoney(purchase[side], { cents: false })}</span></div>`)
    .join("");
  const say = zero(purchase.effect) ? t.same : fill(t.cheaper, { amount: dollars(purchase.effect), city: cities[favoured(purchase.effect)] });
  const traces = sides.map((side) => `<div data-purchase-trace="${side}">${renderTrace(purchase.trace[side], fill(t.caption, { city: cities[side] }), context)}</div>`).join("");
  return `<article class="card purchase-card" id="achat" aria-labelledby="achat-titre" data-purchase-line>
<p class="kicker">${esc(t.heading)}</p>
<h3 id="achat-titre">${esc(purchase.label)}</h3>
<div class="card-pair">${totals}</div>
<p class="card-say" data-purchase-effect>${esc(say)} ${levelTag(context, purchase.confidence.level)}</p>
<p class="help">${esc(t.lead)} ${esc(t.sign)}</p>
<details><summary>${esc(t.calculation)}</summary><div class="gl-traces">${traces}</div></details>
<details><summary>${esc(t.assumptions)}</summary><ul class="assumptions" data-purchase-assumptions>${assumptions.map((assumption) => renderAssumption(assumption, context)).join("")}</ul></details>
<details><summary>${esc(t.sources)}</summary>${renderSources(purchase.sources, t.sources, context)}<p class="help">${esc(fill(context.t.detail.oldest, { date: formatDate(purchase.confidence.oldestRecordedOn) }))}</p></details>
</article>`;
}

/** What stands apart from what is left: the purchase of the house and the cash flow, in cards; nothing without them. */
export function renderAsideSection(response: Comparison, context: SimulatorContext): string {
  const cards = [renderPurchase(response, context), response.cashFlows.length === 0 ? "" : renderCashFlows(response, context)].filter((card) => card !== "");
  if (cards.length === 0) {
    return "";
  }
  const t = context.t.aside;
  return `<section class="aside-section" id="${response.cashFlows.length > 0 ? "tresorerie" : "a-part"}" aria-labelledby="a-part-titre">
<h2 id="a-part-titre">${esc(t.heading)}</h2>
<p class="help">${esc(t.lead)}</p>
<div class="cards">${cards.join("\n")}</div>
</section>`;
}

/**
 * The result of a response: the verdict, the gap line by line with the detail of its open line, what stands apart (the purchase of
 * the house and the cash flow), the assumptions and the edition.
 */
export function renderResult(view: ResultView, context: SimulatorContext): string {
  return `${renderComparison(view, context, "island")}
${renderAsideSection(view.response, context)}
${renderAssumptionsSection(view.response, context)}`;
}
