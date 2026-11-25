import type { Page } from 'playwright';
import { CaptureError } from '../src/errors.ts';
import { coupleAdults, parseEnglishAmount, singleAdult, wholeHousehold, type Flow, type FlowAmount, type FlowInputs } from '../src/flow.ts';

/**
 * The Canadian income tax calculator of TaxTips.ca, 2025 and 2026, in English: a spreadsheet published as a page, which computes in the
 * page the federal and provincial tax of the year, line by line, with the CPP and EI of an employment income, rounded to the dollar.
 *
 * It is the second calculator of the Ontario tax, which has no official oracle (docs/architecture.md, D5): a private source, authority C.
 * The flow chooses Ontario and 2026, a birth year that gives an age of 40 in the year (the case says under 65), a single person not
 * eligible to the Canada workers benefit (a refundable benefit, outside the cases), and enters the employment income of the case, all of
 * it pensionable and insurable (the default of the calculator). It reads each line by the label of its row and its column: 6 for the
 * federal amount, 8 for the provincial one, 10 for the total of a line of income.
 * For a couple (task 2.7), it answers « N » to « Are you single? », gives the spouse the same birth year and no Canada workers benefit,
 * and enters adult 1 as the taxpayer and adult 2 as the spouse. The calculator computes each of them, the spouse in its own columns: 10
 * for a federal amount, 12 for a provincial one or the total of a line of income. The flow reads the lines of the taxpayer, then the
 * spouse amount and the amounts transferred from the spouse, then the same lines of the spouse, under keys that start with `spouse-`.
 */
export const AGE = 40;

const FEDERAL = 6;
const PROVINCIAL = 8;
const TOTAL = 10;

/** A line read on the page: the label of its row, matched on the text of its cells, and the column of the amount of the taxpayer. */
export interface TaxTipsLine {
  readonly key: string;
  readonly label: string;
  readonly row: RegExp;
  readonly column: number;
}

/** The lines read on the page for a single person, and for each adult of a couple. */
export const LINES: readonly TaxTipsLine[] = [
  { key: 'cpp-enhanced-deduction', label: 'Deduction for enhanced CPP contributions on employment income, 22215', row: /Deduction for enhanced CPP contributions on employment income/, column: TOTAL },
  { key: 'federal-tax-before-credits', label: 'Federal tax before non-refundable tax credits (A), Line 40400', row: /tax before non-refundable tax credits \(A\) Line 40400/, column: FEDERAL },
  { key: 'ontario-tax-before-credits', label: 'ON tax before non-refundable tax credits (A), Line 40400', row: /tax before non-refundable tax credits \(A\) Line 40400/, column: PROVINCIAL },
  { key: 'federal-basic-personal-amount', label: 'Basic personal amount, federal, Line 30000', row: /^Basic personal amount .* Line 30000/, column: FEDERAL },
  { key: 'ontario-basic-personal-amount', label: 'Basic personal amount, ON, Line 30000', row: /^Basic personal amount .* Line 30000/, column: PROVINCIAL },
  { key: 'federal-ei-amount', label: 'Employment insurance, federal, Lines 31200', row: /^Employment insurance Lines 31200/, column: FEDERAL },
  { key: 'ontario-ei-amount', label: 'Employment insurance, ON, Lines 31200', row: /^Employment insurance Lines 31200/, column: PROVINCIAL },
  { key: 'federal-cpp-amount', label: 'CPP on employment earnings (excluding enhanced CPP), federal, Line 30800', row: /^CPP on empl earnings .* Line 30800/, column: FEDERAL },
  { key: 'ontario-cpp-amount', label: 'CPP on employment earnings (excluding enhanced CPP), ON, Line 30800', row: /^CPP on empl earnings .* Line 30800/, column: PROVINCIAL },
  { key: 'federal-canada-employment-amount', label: 'Canada employment credit amount, Line 31260', row: /^Canada employment credit amount .* Line 31260/, column: FEDERAL },
  { key: 'federal-credit-amounts', label: 'Subtotal for non-refundable tax credits (B), federal, Line 33500', row: /^Subtotal for non-refundable tax credits \(B\) Line 33500/, column: FEDERAL },
  { key: 'ontario-credit-amounts', label: 'Subtotal for non-refundable tax credits (B), ON, Line 33500', row: /^Subtotal for non-refundable tax credits \(B\) Line 33500/, column: PROVINCIAL },
  { key: 'federal-non-refundable-credits', label: 'Line 33800 Non-refundable tax credits, federal', row: /^Line 33800 Non-refundable tax credits @/, column: FEDERAL },
  { key: 'ontario-non-refundable-credits', label: 'Line 33800 Non-refundable tax credits, ON', row: /^Line 33800 Non-refundable tax credits @/, column: PROVINCIAL },
  { key: 'federal-tax-after-credits', label: 'Tax subtotal before dividend tax credits (A) - (C), federal', row: /^Tax subtotal before dividend tax credits \(A\) - \(C\)/, column: FEDERAL },
  { key: 'ontario-tax-after-credits', label: 'Tax subtotal before dividend tax credits (A) - (C), ON', row: /^Tax subtotal before dividend tax credits \(A\) - \(C\)/, column: PROVINCIAL },
  { key: 'ontario-surtax', label: 'Ontario provincial surtax', row: /^Ontario provincial surtax/, column: PROVINCIAL },
  { key: 'federal-basic-tax', label: 'Subtotal basic federal tax (zero if negative), Line 42900', row: /^Subtotal basic federal tax and ON tax .* Line 42900/, column: FEDERAL },
  { key: 'ontario-basic-tax', label: 'Subtotal basic ON tax (zero if negative), Line 42900', row: /^Subtotal basic federal tax and ON tax .* Line 42900/, column: PROVINCIAL },
  { key: 'federal-net-tax', label: 'Fed Line 42000 Net federal tax', row: /^Fed Line 42000 Net federal tax/, column: FEDERAL },
  { key: 'ontario-tax-reduction', label: 'Tax reduction - non-refundable, can’t exceed tax prior to reduction', row: /^Tax reduction - non-refundable/, column: PROVINCIAL },
  { key: 'ontario-lift-credit', label: 'ON low income individuals and families tax (LIFT) credit - non-refundable', row: /^ON low income individuals and families tax \(LIFT\) credit/, column: PROVINCIAL },
  { key: 'ontario-health-premium', label: 'Ontario health premium', row: /^Ontario health premium/, column: PROVINCIAL },
  { key: 'ontario-tax', label: 'Provincial or territorial tax (zero if negative), Line 42800', row: /^Provincial or territorial tax .* Line 42800/, column: PROVINCIAL },
  { key: 'total-income-tax', label: 'Total federal and ON income taxes', row: /^Total federal and ON income taxes/, column: FEDERAL },
  { key: 'cpp-paid', label: 'CPP & enhanced CPP paid on employment income', row: /^CPP & enhanced CPP paid on employment income/, column: FEDERAL },
  { key: 'ei-paid', label: 'EI paid on employment income', row: /^EI paid on employment income/, column: FEDERAL },
  { key: 'total', label: 'Total taxes, clawbacks, CPP/EI premiums', row: /^Total taxes, clawbacks, CPP\/EI premiums/, column: FEDERAL },
];

/** The lines that only a couple has, read for each adult. */
export const COUPLE_LINES: readonly TaxTipsLine[] = [
  { key: 'federal-spouse-amount', label: 'Spouse/equivalent amount, federal, Line 30300', row: /^Spouse\/equivalent, plus family caregiver amt .* Line 30300/, column: FEDERAL },
  { key: 'ontario-spouse-amount', label: 'Spouse/equivalent amount, ON, Line 30300', row: /^Spouse\/equivalent, plus family caregiver amt .* Line 30300/, column: PROVINCIAL },
  { key: 'federal-spouse-transfer', label: 'Amounts transferred from spouse, federal, Schedule 2 Line 32600', row: /^Amounts transferred from spouse Schedule 2 Line 32600/, column: FEDERAL },
  { key: 'ontario-spouse-transfer', label: 'Amounts transferred from spouse, ON, Schedule 2 Line 32600', row: /^Amounts transferred from spouse Schedule 2 Line 32600/, column: PROVINCIAL },
];

/** The column of the spouse for a column of the taxpayer: 10 for a federal amount, 12 for a provincial one or a total of income. */
export function spouseColumn(column: number): number {
  return column === FEDERAL ? 10 : 12;
}

export const flow: Flow = {
  name: 'taxtips-ontario',
  url: 'https://www.taxtips.ca/calculators/canadian-tax/canadian-tax-calculator.htm',
  description: 'Canadian income tax calculator of TaxTips.ca: a single person or a couple of Ontario, 2026, with employment income.',

  inputsOf(referenceCase, adult) {
    wholeHousehold(referenceCase, 'taxtips-ontario', adult);
    if (referenceCase.side !== 'ottawa') {
      throw new CaptureError('invalid-argument', `The flow taxtips-ontario covers a resident of Ontario, and ${referenceCase.id} is not one.`);
    }
    const single = {
      province: 'ON',
      year: String(referenceCase.year),
      birthYear: String(referenceCase.year - AGE),
      workersBenefit: 'N',
    };
    if (referenceCase.adults.length === 1) {
      return { ...single, employmentIncome: String(singleAdult(referenceCase, 'taxtips-ontario').employmentIncome) };
    }
    const [first, second] = coupleAdults(referenceCase, 'taxtips-ontario');
    const inputs: FlowInputs = {
      ...single,
      employmentIncome: String(first.employmentIncome),
      single: 'N',
      spouseBirthYear: String(referenceCase.year - AGE),
      spouseWorkersBenefit: 'N',
      spouseEmploymentIncome: String(second.employmentIncome),
    };
    return inputs;
  },

  async run(page, inputs, record) {
    await page.selectOption('#prov', inputs['province'] ?? '');
    await page.selectOption('#taxyear', inputs['year'] ?? '');
    await page.fill('#byear', inputs['birthYear'] ?? '');
    await page.press('#byear', 'Tab');
    await page.selectOption('#witb', inputs['workersBenefit'] ?? '');
    const couple = inputs['spouseEmploymentIncome'] !== undefined;
    if (couple) {
      await page.selectOption('#single', inputs['single'] ?? '');
      await page.fill('#sbyear', inputs['spouseBirthYear'] ?? '');
      await page.press('#sbyear', 'Tab');
      await page.selectOption('#witbspouse', inputs['spouseWorkersBenefit'] ?? '');
    }
    const income = await fieldOf(page, /^Employment \(T4 box 14\)/, FEDERAL);
    await enter(page, income, inputs['employmentIncome'] ?? '', lineField(income, TOTAL));
    if (couple) {
      // The spouse enters its income in column 8 of the section of income, and its total shows in column 12.
      const spouseIncome = await fieldOf(page, /^Employment \(T4 box 14\)/, PROVINCIAL);
      await enter(page, spouseIncome, inputs['spouseEmploymentIncome'] ?? '', lineField(income, spouseColumn(TOTAL)));
    }
    await record(page);
    const amounts: FlowAmount[] = [];
    const read = async (line: TaxTipsLine, column: number, key: string, label: string): Promise<void> => {
      const value = await page.locator(`[id="${await fieldOf(page, line.row, column)}"]`).inputValue();
      amounts.push({ key, label, amount: parseEnglishAmount(value) });
    };
    for (const line of couple ? [...LINES, ...COUPLE_LINES] : LINES) {
      await read(line, line.column, line.key, line.label);
    }
    if (couple) {
      for (const line of [...LINES, ...COUPLE_LINES]) {
        await read(line, spouseColumn(line.column), `spouse-${line.key}`, `${line.label}, spouse`);
      }
    }
    return amounts;
  },
};

/** The id of the field of a column in the first row whose label matches: `XLEW_1_<row>_<column>` in the spreadsheet. */
async function fieldOf(page: Page, row: RegExp, column: number): Promise<string> {
  const id = await page.evaluate(
    ([source, flags, wanted]) => {
      const pattern = new RegExp(source as string, flags as string);
      for (const tr of Array.from(document.querySelectorAll('tr'))) {
        const cells = Array.from(tr.querySelectorAll('td'));
        // A label is the text of a cell, or the value of a read-only field of column 2 (a label the spreadsheet computes).
        const label = cells
          .map((cell) => {
            const field = cell.querySelector<HTMLInputElement>('input');
            if (field === null) {
              return cell.querySelector('select') === null ? cell.innerText.trim() : '';
            }
            return /_2$/.test(field.id) ? field.value.trim() : '';
          })
          .filter((text) => text !== '')
          .join(' ')
          .replace(/\s+/g, ' ');
        if (!pattern.test(label)) {
          continue;
        }
        const field = Array.from(tr.querySelectorAll<HTMLInputElement>('input')).find((input) => new RegExp(`^XLEW_\\d+_\\d+_${wanted}$`).test(input.id));
        if (field !== undefined) {
          return field.id;
        }
      }
      return null;
    },
    [row.source, row.flags, column] as const,
  );
  if (id === null) {
    throw new CaptureError('navigation-failed', `No field in column ${column} of a row ${row} on the page of the calculator.`);
  }
  return id;
}

/** Enters an income in its field and waits until the spreadsheet shows it in the total of its line, which it computes on the blur. */
async function enter(page: Page, field: string, income: string, total: string): Promise<void> {
  await page.fill(`[id="${field}"]`, income);
  await page.press(`[id="${field}"]`, 'Tab');
  await page.waitForFunction(
    ([id, expected]) => {
      const shown = (document.getElementById(id!) as HTMLInputElement | null)?.value ?? '';
      return expected === '0' ? /^\s*-?\s*$|^\s*\$?0\s*$/.test(shown) : shown.replace(/[^\d]/g, '') === expected;
    },
    [total, income],
  );
}

function lineField(id: string, column: number): string {
  return id.replace(/_\d+$/, `_${column}`);
}
