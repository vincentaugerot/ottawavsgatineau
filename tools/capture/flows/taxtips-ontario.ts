import type { Page } from 'playwright';
import { CaptureError } from '../src/errors.ts';
import { parseEnglishAmount, singleAdult, type Flow, type FlowAmount } from '../src/flow.ts';

/**
 * The Canadian income tax calculator of TaxTips.ca, 2025 and 2026, in English: a spreadsheet published as a page, which computes in the
 * page the federal and provincial tax of the year, line by line, with the CPP and EI of an employment income, rounded to the dollar.
 *
 * It is the second calculator of the Ontario tax, which has no official oracle (docs/architecture.md, D5): a private source, authority C.
 * The flow chooses Ontario and 2026, a birth year that gives an age of 40 in the year (the case says under 65), a single person not
 * eligible to the Canada workers benefit (a refundable benefit, outside the cases), and enters the employment income of the case, all of
 * it pensionable and insurable (the default of the calculator). It reads each line by the label of its row and its column: 6 for the
 * federal amount, 8 for the provincial one, 10 for the total of a line of income.
 */
export const AGE = 40;

const FEDERAL = 6;
const PROVINCIAL = 8;
const TOTAL = 10;

/** The lines read on the page: the label of their row, matched on the text of its cells, and the column of the amount. */
export const LINES: readonly { readonly key: string; readonly label: string; readonly row: RegExp; readonly column: number }[] = [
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

export const flow: Flow = {
  name: 'taxtips-ontario',
  url: 'https://www.taxtips.ca/calculators/canadian-tax/canadian-tax-calculator.htm',
  description: 'Canadian income tax calculator of TaxTips.ca: a single person of Ontario, 2026, with an employment income.',

  inputsOf(referenceCase) {
    const adult = singleAdult(referenceCase, 'taxtips-ontario');
    if (referenceCase.side !== 'ottawa') {
      throw new CaptureError('invalid-argument', `The flow taxtips-ontario covers a resident of Ontario, and ${referenceCase.id} is not one.`);
    }
    return {
      province: 'ON',
      year: String(referenceCase.year),
      birthYear: String(referenceCase.year - AGE),
      workersBenefit: 'N',
      employmentIncome: String(adult.employmentIncome),
    };
  },

  async run(page, inputs, record) {
    await page.selectOption('#prov', inputs['province'] ?? '');
    await page.selectOption('#taxyear', inputs['year'] ?? '');
    await page.fill('#byear', inputs['birthYear'] ?? '');
    await page.press('#byear', 'Tab');
    await page.selectOption('#witb', inputs['workersBenefit'] ?? '');
    const income = await fieldOf(page, /^Employment \(T4 box 14\)/, FEDERAL);
    await page.fill(`[id="${income}"]`, inputs['employmentIncome'] ?? '');
    // The spreadsheet computes when a field loses the focus.
    await page.press(`[id="${income}"]`, 'Tab');
    await page.waitForFunction(
      ([id, expected]) => (document.getElementById(id!) as HTMLInputElement | null)?.value.replace(/[^\d]/g, '') === expected,
      [lineField(income, TOTAL), inputs['employmentIncome'] ?? ''],
    );
    await record(page);
    const amounts: FlowAmount[] = [];
    for (const line of LINES) {
      const value = await page.locator(`[id="${await fieldOf(page, line.row, line.column)}"]`).inputValue();
      amounts.push({ key: line.key, label: line.label, amount: parseEnglishAmount(value) });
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

function lineField(id: string, column: number): string {
  return id.replace(/_\d+$/, `_${column}`);
}
