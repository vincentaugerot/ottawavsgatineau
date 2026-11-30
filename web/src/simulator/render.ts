// The HTML of the simulator: its form, the summary of a 400, and the result of GET /comparisons (the sheet, the detail of a line,
// the cash flow apart, the assumptions and the edition). Pure functions of a household, a response and the texts of the page,
// the same at build time, for the prerendered default archetype, and in the browser, for every other household (task 4.6).
//
// Every figure comes from the response, written with the formats of src/format/canadian.ts; every text from src/i18n/ (D7). The
// only choices made here are those of the page: the order of the lines (the largest gap first), the lines of a long trace shown
// first (its totals), and which assumptions a line shows (those the API names under it).
import type { Schemas } from "../api/client.ts";
import { formatDate, formatMoney, formatNumber, formatSignedMoney } from "../format/canadian.ts";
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

/** What the result shows of a response: the line whose detail is open, its side, and whether its whole trace is shown. */
export interface ResultView {
  readonly response: Comparison;
  /** The query of the response, to name the household archetype it is. */
  readonly query: string;
  readonly selected: string;
  readonly side: Side;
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

/** The lines of a response, the largest gap first, in absolute value; lines of the same gap keep the order of the API. */
export function sortedLines(lines: readonly Line[]): Line[] {
  return [...lines].sort((first, second) => Math.abs(second.gap) - Math.abs(first.gap));
}

/** The line whose detail opens first: the largest gap. */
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

function moneyCell(label: string, amount: number | undefined, signed = false): string {
  const text = amount === undefined ? "" : signed ? formatSignedMoney(amount) : formatMoney(amount);
  return `<td data-label="${esc(label)}" class="num">${text}</td>`;
}

/** How the sheet names its lines: buttons that open their detail (the simulator), or links to it (a page without island). */
export interface SheetOptions {
  /** The address of the detail of each line, on a page whose details are all written: its lines are then links. */
  readonly lineHref?: (lineId: string) => string;
  /** The heading of the sheet, when it is not the name of the archetype of the query. */
  readonly heading?: string;
}

export function renderSheet(view: ResultView, context: SimulatorContext, options: SheetOptions = {}): string {
  const { response } = view;
  const t = context.t.result;
  const cities = context.t.cities;
  const heading = options.heading ?? archetypeOf(context, view.query)?.name ?? t.heading;
  const lineHref = options.lineHref;
  const gap = response.remaining.gap;
  const verdict =
    gap === 0
      ? esc(t.same)
      : fill(esc(t.verdict), {
          city: esc(gap > 0 ? cities.gatineau : cities.ottawa),
          amount: `<span class="num">${formatMoney(Math.abs(gap))}</span>`,
          monthly: `<span class="num month-gap">${formatMoney(Math.abs(response.monthlyRemaining.gap))}</span>`,
        });
  const side = (city: Side): string => `<div class="side">
<h3>${esc(cities[city])} <small>${esc(context.t.provinces[city])}</small></h3>
<p class="left">${esc(t.perYear)}</p>
<span class="figure-big" data-remaining="${city}">${formatMoney(response.remaining[city], { cents: false })}</span>
<p class="month">${fill(esc(t.perMonth), { amount: `<span class="num" data-monthly="${city}">${formatMoney(response.monthlyRemaining[city])}</span>` })}</p>
</div>`;
  const rows = sortedLines(response.lines)
    .map((line) => {
      const selected = lineHref === undefined && line.id === view.selected;
      const name =
        lineHref === undefined
          ? `<button type="button" class="poste" data-line="${esc(line.id)}" aria-controls="detail" aria-pressed="${selected}">${esc(line.label)}</button>`
          : `<a class="poste" href="${esc(lineHref(line.id))}">${esc(line.label)}</a>`;
      return `<tr class="${selected ? "is-selected" : ""}" data-line-row="${esc(line.id)}">
<th scope="row">${name}<span class="dir dir--${esc(line.direction)}">${esc((context.t.directions as Readonly<Record<string, string>>)[line.direction] ?? line.direction)}</span></th>
${moneyCell(cities.ottawa, line.ottawa)}${moneyCell(cities.gatineau, line.gatineau)}${moneyCell(t.gap, line.gap, true)}<td data-label="${esc(t.confidence)}">${levelTag(context, line.confidence.level)}</td>
</tr>`;
    })
    .join("\n");
  // An owner pays no rent: its line « Impôt foncier et services municipaux » takes the place of the rent, which it does not lack.
  const missing = optionalLines
    .filter((id) => !response.lines.some((line) => line.id === id) && !(id === "rent" && response.home))
    .map((id) => context.t.notCounted[id]);
  return `<div class="sheet">
<div class="sheet-head"><h2 id="feuille">${esc(heading)}</h2><p>${esc(fill(t.year, { year: response.year }))}</p></div>
<p class="household" data-household>${esc(householdText(response, context))}</p>
<div class="sides">${side("ottawa")}${side("gatineau")}</div>
<p class="verdict" data-verdict>${verdict}</p>
<table class="lines lines--sim">
<caption class="visually-hidden">${esc(t.caption)}</caption>
<thead><tr><th scope="col">${esc(t.line)}</th><th scope="col" class="num">${esc(cities.ottawa)}</th><th scope="col" class="num">${esc(cities.gatineau)}</th><th scope="col" class="num">${esc(t.gap)}</th><th scope="col">${esc(t.confidence)}</th></tr></thead>
<tbody>
<tr class="income"><th scope="row">${esc(t.income)}</th>${moneyCell(cities.ottawa, response.grossIncome)}${moneyCell(cities.gatineau, response.grossIncome)}<td data-label="${esc(t.gap)}" class="num"></td><td data-label="${esc(t.confidence)}"></td></tr>
${rows}
</tbody>
<tfoot><tr><th scope="row">${esc(t.remaining)}</th>${moneyCell(cities.ottawa, response.remaining.ottawa)}${moneyCell(cities.gatineau, response.remaining.gatineau)}${moneyCell(t.gap, gap, true)}<td data-label="${esc(t.confidence)}"></td></tr></tfoot>
</table>
${missing.length === 0 ? "" : `<p class="not-counted" data-not-counted><strong>${esc(t.notCounted)}</strong> : ${missing.map(esc).join(" ; ")}.</p>`}
<p class="note">${esc(t.note)}</p>
${renderToConfirm(response, context)}
</div>`;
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

function renderDetail(view: ResultView, context: SimulatorContext): string {
  const { response } = view;
  const line = response.lines.find((candidate) => candidate.id === view.selected);
  if (line === undefined) {
    return "";
  }
  const t = context.t.detail;
  const long = line.trace.ottawa.length > traceSummaryAfter || line.trace.gatineau.length > traceSummaryAfter;
  const panels = sides
    .map((side) => {
      const city = context.t.cities[side];
      const trace = view.fullTrace ? line.trace[side] : traceSummary(line.trace[side]);
      const caption = long ? fill(view.fullTrace ? t.traceAll : t.traceSummary, { city }) : fill(t.trace, { city });
      return `<div role="tabpanel" id="panel-${side}" aria-labelledby="tab-${side}" data-trace="${side}"${side === view.side ? "" : " hidden"}>${renderTrace(trace, caption, context)}</div>`;
    })
    .join("");
  const tabs = sides
    .map(
      (side) =>
        `<button type="button" role="tab" id="tab-${side}" aria-controls="panel-${side}" aria-selected="${side === view.side}" tabindex="${side === view.side ? 0 : -1}" data-side="${side}">${esc(context.t.cities[side])}</button>`,
    )
    .join("");
  const more = long
    ? `<button type="button" class="btn trace-more" aria-expanded="${view.fullTrace}" data-action="trace">${esc(
        view.fullTrace ? t.less : fill(t.more, { ottawa: formatNumber(line.trace.ottawa.length), gatineau: formatNumber(line.trace.gatineau.length) }),
      )}</button>`
    : "";
  const assumptions = response.assumptions.filter((assumption) => assumption.lines?.includes(line.id) === true);
  const direction = (context.t.directions as Readonly<Record<string, string>>)[line.direction] ?? line.direction;
  return `<div class="detail-head">
<p class="kicker">${esc(t.kicker)}</p>
<h2 id="detail-titre" tabindex="-1">${esc(line.label)}</h2>
<p class="detail-level">${esc(fill(t.yearly, { direction }))} ${levelTag(context, line.confidence.level)}</p>
</div>
<div class="sheet switch">
<div role="tablist" aria-label="${esc(t.sides)}">${tabs}</div>
${panels}
${more}
</div>
<div class="detail-grid">
<div class="block">
<h3>${esc(t.assumptions)}</h3>
<ul class="assumptions" data-line-assumptions>${assumptions.length === 0 ? `<li class="help">${esc(t.noAssumption)}</li>` : assumptions.map((assumption) => renderAssumption(assumption, context)).join("")}</ul>
</div>
<div class="block">
<h3>${esc(t.sources)}</h3>
${renderSources(line.sources, t.sourcesCaption, context)}
<p class="help">${esc(fill(t.oldest, { date: formatDate(line.confidence.oldestRecordedOn) }))} ${esc(t.authorities)}</p>
</div>
</div>`;
}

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
      return `<article class="sheet cash-flow" data-cash-flow="${cashFlow.adult}">
<div class="sheet-head"><h3>${esc(fill(t.title, { who, side, workplace: cityName(context, adult?.workplace) }))}</h3><p>${levelTag(context, cashFlow.confidence.level)}</p></div>
${renderTrace(cashFlow.trace, fill(t.caption, { side }), context, false)}
<p class="due">${esc(dates)}.</p>
<details><summary>${esc(t.notes)}</summary><ul class="assumptions">${cashFlow.notes.map((note) => `<li>${esc(note.text)}</li>`).join("")}</ul></details>
<details><summary>${esc(t.sources)}</summary>${renderSources(cashFlow.sources, t.sources, context)}<p class="help">${esc(fill(context.t.detail.oldest, { date: formatDate(cashFlow.confidence.oldestRecordedOn) }))}</p></details>
</article>`;
    })
    .join("\n");
}

/** The cash flow of each adult who works on the other side, apart: nothing without one. */
export function renderCashSection(response: Comparison, context: SimulatorContext): string {
  const t = context.t.cash;
  if (response.cashFlows.length === 0) {
    return "";
  }
  return `<section class="cash" id="tresorerie" aria-labelledby="tresorerie-titre">
<p class="kicker">${esc(t.kicker)}</p>
<h2 id="tresorerie-titre">${esc(t.heading)}</h2>
<p class="lead">${esc(t.lead)}</p>
${renderCashFlows(response, context)}
</section>`;
}

/**
 * The purchase of the house, apart (task 5.20): what it costs once on each side, its trace side by side, its assumptions and its
 * sources. It never changes what is left; nothing without a house.
 */
export function renderPurchaseSection(response: Comparison, context: SimulatorContext): string {
  const purchase = response.purchase;
  if (!purchase) {
    return "";
  }
  const t = context.t.purchase;
  const cities = context.t.cities;
  const assumptions = response.assumptions.filter((assumption) => assumption.lines?.includes(purchase.id) === true);
  const totals = sides
    .map(
      (side) => `<div class="side">
<h3>${esc(cities[side])} <small>${esc(context.t.provinces[side])}</small></h3>
<p class="left">${esc(t.once)}</p>
<span class="figure-big" data-purchase="${side}">${formatMoney(purchase[side], { cents: false })}</span>
</div>`,
    )
    .join("");
  const traces = sides.map((side) => `<div data-purchase-trace="${side}">${renderTrace(purchase.trace[side], fill(t.caption, { city: cities[side] }), context)}</div>`).join("");
  return `<section class="purchase" id="achat" aria-labelledby="achat-titre">
<p class="kicker">${esc(t.kicker)}</p>
<h2 id="achat-titre">${esc(purchase.label)}</h2>
<p class="lead">${esc(t.lead)}</p>
<article class="sheet purchase-sheet" data-purchase-line>
<div class="sheet-head"><h3>${esc(t.heading)}</h3><p>${levelTag(context, purchase.confidence.level)}</p></div>
<div class="sides">${totals}</div>
<p class="help">${esc(t.sign)}</p>
<div class="purchase-traces">${traces}</div>
<details><summary>${esc(t.assumptions)}</summary><ul class="assumptions" data-purchase-assumptions>${assumptions.map((assumption) => renderAssumption(assumption, context)).join("")}</ul></details>
<details><summary>${esc(t.sources)}</summary>${renderSources(purchase.sources, t.sources, context)}<p class="help">${esc(fill(context.t.detail.oldest, { date: formatDate(purchase.confidence.oldestRecordedOn) }))}</p></details>
</article>
</section>`;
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

/**
 * The result of a response: the sheet, the detail of its selected line, the cash flow and the purchase of the house apart, the
 * assumptions and the edition.
 */
export function renderResult(view: ResultView, context: SimulatorContext): string {
  return `<section class="result-sheet" id="resultat" aria-labelledby="feuille" tabindex="-1">
${renderSheet(view, context)}
</section>
<section class="detail" id="detail" aria-labelledby="detail-titre">
${renderDetail(view, context)}
</section>
${renderCashSection(view.response, context)}
${renderPurchaseSection(view.response, context)}
${renderAssumptionsSection(view.response, context)}`;
}
