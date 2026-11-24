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
  /** The values entered in the form for a case. Throws an `invalid-argument` error for a case the flow does not cover. */
  inputsOf(referenceCase: ReferenceCase): FlowInputs;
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
  readonly adults: readonly { readonly age: string; readonly employmentIncome: number; readonly workplace: string }[];
  readonly childrenCount: number;
  readonly livesAlone: boolean;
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
    household?: { adults?: { age?: unknown; employmentIncome?: unknown; workplace?: unknown }[]; children?: unknown[]; livesAlone?: unknown };
  };
  const adults = value.household?.adults;
  if (
    typeof value.id !== 'string' ||
    typeof value.year !== 'number' ||
    typeof value.side !== 'string' ||
    !Array.isArray(adults) ||
    !Array.isArray(value.household?.children) ||
    typeof value.household?.livesAlone !== 'boolean' ||
    !adults.every((adult) => typeof adult.age === 'string' && typeof adult.employmentIncome === 'number' && typeof adult.workplace === 'string')
  ) {
    throw new CaptureError('invalid-argument', `${path} is not a reference case of data/reference-cases/ (see its README).`);
  }
  return {
    id: value.id,
    year: value.year,
    side: value.side,
    adults: adults.map((adult) => ({ age: adult.age as string, employmentIncome: adult.employmentIncome as number, workplace: adult.workplace as string })),
    childrenCount: value.household.children.length,
    livesAlone: value.household.livesAlone,
  };
}

/** The one adult of a case of a single person under 65 without children: the only household the flows cover so far. */
export function singleAdult(referenceCase: ReferenceCase, flow: string): ReferenceCase['adults'][number] {
  const adult = referenceCase.adults[0];
  if (referenceCase.adults.length !== 1 || adult === undefined || referenceCase.childrenCount !== 0 || adult.age !== 'under-65') {
    throw new CaptureError('invalid-argument', `The flow ${flow} covers a single person under 65 without children, and ${referenceCase.id} is not one.`);
  }
  return adult;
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
