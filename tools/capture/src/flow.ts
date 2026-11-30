import { readFileSync } from 'node:fs';
import type { Page } from 'playwright';
import { CaptureError } from './errors.ts';

/**
 * A scripted run of an online calculator (an oracle of the reference cases, docs/architecture.md, D5): it fills the form with the
 * data of one case, records the text of each result page and reads the amounts. The capture keeps the text of every page it records,
 * the screenshot of the last one and the amounts in `amounts.json`.
 */
export interface Flow {
  /** The name given to `--flow`, the name of its file in `tools/capture/flows/`. */
  readonly name: string;
  /** The official URL of the calculator, opened unless `--url` gives another one (the tests give a local page). */
  readonly url: string;
  /** What the flow enters and reads, in one sentence, for `--help`. */
  readonly description: string;
  /**
   * The values entered in the form for a case, or for one adult of a couple when `adult` (from 1) is given, for a calculator that computes
   * one adult only. Throws an `invalid-argument` error for a case the flow does not cover, or an adult it does not take.
   */
  inputsOf(referenceCase: ReferenceCase, adult?: number): FlowInputs;
  /** Fills the form of the loaded page, records each result page with `record`, and returns the amounts read on them. */
  run(page: Page, inputs: FlowInputs, record: Recorder): Promise<readonly FlowAmount[]>;
}

export type FlowInputs = Readonly<Record<string, string>>;

/** Records the text of the current page, its form fields written as their values, and returns it. */
export type Recorder = (page: Page) => Promise<string>;

/** An amount read on a result page: `null` when the calculator shows none (a dash), in dollars otherwise, as shown. */
export interface FlowAmount {
  readonly key: string;
  /** The label of the amount on the result page, and how the flow derived it when it adds several amounts. */
  readonly label: string;
  readonly amount: number | null;
}

/** The fields of a reference case of `data/reference-cases/` that a flow uses (format in `data/reference-cases/README.md`). */
export interface ReferenceCase {
  readonly id: string;
  readonly year: number;
  readonly side: string;
  /** `workplace` is null for an adult without employment income, who has none. */
  readonly adults: readonly { readonly age: string; readonly employmentIncome: number; readonly workplace: string | null }[];
  /** The children of the household (task 2.13), each with its age at December 31 and its childcare, null for a child without any. */
  readonly children: readonly ReferenceChild[];
  readonly livesAlone: boolean;
  /** The annual rent of the household (task 2.12), null for a case without it. */
  readonly annualRent: number | null;
  /** Whether the household owns its home (`household.housing` `owner`, task 5.19) rather than rents. */
  readonly owner: boolean;
  /** The amount of each line of the case, by its identifier (`federal.net-income`, `adult-2.federal.net-income`). */
  readonly lines: Readonly<Record<string, number>>;
}

/**
 * A child of a household: its age at December 31 of the year of the case, and its childcare, days per week and whether the place is
 * subsidized, with the daily rate of a place that is not (the rate the household pays in Gatineau, task 2.9).
 */
export interface ReferenceChild {
  readonly age: number;
  readonly childcare: { readonly daysPerWeek: number; readonly subsidized: boolean; readonly dailyRate: number | null } | null;
}

/** Reads a case file of `data/reference-cases/`. */
export function readCase(path: string): ReferenceCase {
  let json: unknown;
  try {
    json = JSON.parse(readFileSync(path, 'utf8'));
  } catch (error) {
    throw new CaptureError('invalid-argument', `Cannot read the case ${path}: ${error instanceof Error ? error.message.split('\n')[0] : String(error)}`);
  }
  const value = json as {
    id?: unknown;
    year?: unknown;
    side?: unknown;
    household?: {
      adults?: { age?: unknown; employmentIncome?: unknown; workplace?: unknown }[];
      children?: { age?: unknown; childcare?: { daysPerWeek?: unknown; subsidized?: unknown; dailyRate?: unknown } }[];
      livesAlone?: unknown;
      annualRent?: unknown;
      housing?: unknown;
    };
    lines?: { id?: unknown; amount?: unknown }[];
  };
  const adults = value.household?.adults;
  if (
    typeof value.id !== 'string' ||
    typeof value.year !== 'number' ||
    typeof value.side !== 'string' ||
    !Array.isArray(adults) ||
    !Array.isArray(value.household?.children) ||
    !value.household.children.every(
      (child) =>
        typeof child.age === 'number' &&
        (child.childcare === undefined ||
          (typeof child.childcare.daysPerWeek === 'number' &&
            typeof child.childcare.subsidized === 'boolean' &&
            (child.childcare.dailyRate === undefined || typeof child.childcare.dailyRate === 'number'))),
    ) ||
    typeof value.household?.livesAlone !== 'boolean' ||
    (value.household.annualRent !== undefined && typeof value.household.annualRent !== 'number') ||
    (value.household.housing !== undefined && typeof value.household.housing !== 'string') ||
    (value.lines !== undefined && (!Array.isArray(value.lines) || !value.lines.every((line) => typeof line.id === 'string' && typeof line.amount === 'number'))) ||
    !adults.every(
      (adult) =>
        typeof adult.age === 'string' &&
        typeof adult.employmentIncome === 'number' &&
        (typeof adult.workplace === 'string' || (adult.workplace === undefined && adult.employmentIncome === 0)),
    )
  ) {
    throw new CaptureError('invalid-argument', `${path} is not a reference case of data/reference-cases/ (see its README).`);
  }
  return {
    id: value.id,
    year: value.year,
    side: value.side,
    adults: adults.map((adult) => ({
      age: adult.age as string,
      employmentIncome: adult.employmentIncome as number,
      workplace: typeof adult.workplace === 'string' ? adult.workplace : null,
    })),
    children: value.household.children.map((child) => ({
      age: child.age as number,
      childcare:
        child.childcare === undefined
          ? null
          : {
              daysPerWeek: child.childcare.daysPerWeek as number,
              subsidized: child.childcare.subsidized as boolean,
              dailyRate: typeof child.childcare.dailyRate === 'number' ? child.childcare.dailyRate : null,
            },
    })),
    livesAlone: value.household.livesAlone,
    annualRent: typeof value.household.annualRent === 'number' ? value.household.annualRent : null,
    owner: value.household.housing === 'owner',
    lines: Object.fromEntries((value.lines ?? []).map((line) => [line.id as string, line.amount as number])),
  };
}

/** The one adult of a case of a single person under 65 without children. */
export function singleAdult(referenceCase: ReferenceCase, flow: string): ReferenceCase['adults'][number] {
  const adult = referenceCase.adults[0];
  if (referenceCase.adults.length !== 1 || adult === undefined || referenceCase.children.length !== 0 || adult.age !== 'under-65') {
    throw new CaptureError('invalid-argument', `The flow ${flow} covers a single person under 65 without children, and ${referenceCase.id} is not one.`);
  }
  return adult;
}

/** The two adults of a case of a couple under 65 without children (task 2.7), adult 1 then adult 2. */
export function coupleAdults(
  referenceCase: ReferenceCase,
  flow: string,
): readonly [ReferenceCase['adults'][number], ReferenceCase['adults'][number]] {
  const [first, second] = referenceCase.adults;
  if (
    referenceCase.adults.length !== 2 ||
    first === undefined ||
    second === undefined ||
    referenceCase.children.length !== 0 ||
    referenceCase.livesAlone ||
    first.age !== 'under-65' ||
    second.age !== 'under-65'
  ) {
    throw new CaptureError('invalid-argument', `The flow ${flow} covers a couple under 65 without children, and ${referenceCase.id} is not one.`);
  }
  return [first, second];
}

/**
 * The adults of a household under 65, with or without children (task 2.13), for a flow that enters the whole household: the single person
 * or the single parent, or the couple, adult 1 then adult 2.
 */
export function householdAdults(referenceCase: ReferenceCase, flow: string): readonly ReferenceCase['adults'][number][] {
  const adults = referenceCase.adults;
  if (adults.length < 1 || adults.length > 2 || !adults.every((adult) => adult.age === 'under-65') || (adults.length === 2 && referenceCase.livesAlone)) {
    throw new CaptureError('invalid-argument', `The flow ${flow} covers one or two adults under 65, and ${referenceCase.id} is not such a household.`);
  }
  return adults;
}

/**
 * The adult whose data a flow that computes one adult enters: the single person, without `adult`, or adult `adult` (from 1) of a couple,
 * which must name it.
 */
export function oneAdult(referenceCase: ReferenceCase, flow: string, adult: number | undefined): ReferenceCase['adults'][number] {
  if (referenceCase.adults.length === 1) {
    if (adult !== undefined) {
      throw new CaptureError('invalid-argument', `--adult chooses an adult of a couple, and ${referenceCase.id} has one adult.`);
    }
    return singleAdult(referenceCase, flow);
  }
  const adults = coupleAdults(referenceCase, flow);
  if (adult === undefined) {
    throw new CaptureError('invalid-argument', `The flow ${flow} computes one adult: give --adult 1 or --adult 2 for the couple ${referenceCase.id}.`);
  }
  const chosen = adults[adult - 1];
  if (chosen === undefined) {
    throw new CaptureError('invalid-argument', `--adult ${adult} is not an adult of ${referenceCase.id}: 1 or 2.`);
  }
  return chosen;
}

/**
 * Checks that a calculator offers the year that a flow enters, among the years its page lists (task 5.1): a calculator that does not
 * offer it, not yet or no longer, fails the reading with `year-not-offered`, rather than computing another year. `what` names the year
 * the calculator asks for, such as the base year of the benefits.
 */
export function requireOfferedYear(flow: string, wanted: string, offered: readonly string[], what = 'year'): void {
  const years = [...new Set(offered.map((value) => value.trim()).filter((value) => /^\d{4}$/.test(value)))];
  if (!years.includes(wanted)) {
    throw new CaptureError(
      'year-not-offered',
      `The calculator of the flow ${flow} offers ${years.length === 0 ? `no ${what}` : `the ${what}s ${years.join(', ')}`}, and not ${wanted}: ` +
        `the flow reads the ${what} of the case, never another one. Take the reading once the calculator offers ${wanted}.`,
    );
  }
}

/** The weekdays (Monday to Friday) of a year, the days of a place five days a week in the cases of that year (data/reference-cases/README.md). */
export function weekdaysOf(year: number): number {
  let days = 0;
  for (let day = new Date(Date.UTC(year, 0, 1)); day.getUTCFullYear() === year; day.setUTCDate(day.getUTCDate() + 1)) {
    if (day.getUTCDay() !== 0 && day.getUTCDay() !== 6) {
      days++;
    }
  }
  return days;
}

/** Refuses `--adult` for a flow that enters the whole household. */
export function wholeHousehold(referenceCase: ReferenceCase, flow: string, adult: number | undefined): void {
  if (adult !== undefined) {
    throw new CaptureError('invalid-argument', `The flow ${flow} enters the whole household of ${referenceCase.id}: --adult does not apply.`);
  }
}

/**
 * The visible text of the page (`innerText`), each visible form field written in its place as its value: the text of an input, the
 * label of the selected option, `[x]` or `[ ]` for a box. A calculator shows its results in read-only fields, which `innerText`
 * leaves out. The page is restored before the function returns.
 */
export async function pageText(page: Page): Promise<string> {
  return page.evaluate(() => {
    const restore: (() => void)[] = [];
    for (const field of Array.from(document.querySelectorAll<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>('input, select, textarea'))) {
      if (field instanceof HTMLInputElement && ['hidden', 'button', 'submit', 'reset', 'image'].includes(field.type)) {
        continue;
      }
      const style = getComputedStyle(field);
      if (style.display === 'none' || style.visibility === 'hidden') {
        continue;
      }
      let value: string;
      if (field instanceof HTMLSelectElement) {
        value = field.selectedOptions[0]?.text ?? '';
      } else if (field instanceof HTMLInputElement && (field.type === 'checkbox' || field.type === 'radio')) {
        value = field.checked ? '[x]' : '[ ]';
      } else {
        value = field.value;
      }
      const shown = document.createElement('span');
      shown.textContent = ` ${value} `;
      field.before(shown);
      const display = field.style.display;
      field.style.display = 'none';
      restore.push(() => {
        shown.remove();
        field.style.display = display;
      });
    }
    try {
      return document.body?.innerText ?? '';
    } finally {
      for (const undo of restore) {
        undo();
      }
    }
  });
}

/**
 * An amount written the French way, `16 452,00`, `−1 003` or `-4 632,07` (spaces or non-breaking spaces between thousands, a decimal
 * comma, a minus or hyphen sign), and `null` for a dash that means "none" (a horizontal bar U+2015, an em dash U+2014 or an en dash
 * U+2013) or an empty field.
 */
export function parseFrenchAmount(text: string): number | null {
  const value = text.replace(/[\s  $]/g, '');
  if (value === '' || /^[\u2015\u2014\u2013]$/.test(value)) {
    return null;
  }
  const match = /^([−-])?(\d+)(?:,(\d{1,2}))?$/.exec(value);
  if (match === null) {
    throw new CaptureError('navigation-failed', `"${text}" is not an amount.`);
  }
  const amount = Number(`${match[2]}.${match[3] ?? '0'}`);
  return match[1] === undefined ? amount : -amount;
}

/**
 * An amount written the English way, `4,632`, `$11,139`, `(2,996)` (parentheses for a negative amount) or `-` (zero, in the format of a
 * spreadsheet), and `null` for an empty field or one that says the line does not apply (`n/a in ON`).
 */
export function parseEnglishAmount(text: string): number | null {
  const value = text.replace(/[\s $]/g, '');
  if (value === '' || /^n\/a/i.test(value)) {
    return null;
  }
  if (value === '-') {
    return 0;
  }
  const match = /^(\()?(-)?(\d{1,3}(?:,\d{3})*|\d+)(?:\.(\d{1,2}))?(\))?$/.exec(value);
  if (match === null || (match[1] === undefined) !== (match[5] === undefined)) {
    throw new CaptureError('navigation-failed', `"${text}" is not an amount.`);
  }
  const amount = Number(`${match[3]!.replace(/,/g, '')}.${match[4] ?? '0'}`);
  return match[1] !== undefined || match[2] !== undefined ? -amount : amount;
}

/** Adds amounts in cents, so that ten amounts to the cent add up to the cent. */
export function sum(amounts: readonly number[]): number {
  return amounts.reduce((total, amount) => total + Math.round(amount * 100), 0) / 100;
}
