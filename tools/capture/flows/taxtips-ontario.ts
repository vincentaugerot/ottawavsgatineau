import type { Page } from 'playwright';
import { CaptureError } from '../src/errors.ts';
import { householdAdults, parseEnglishAmount, requireOfferedYear, wholeHousehold, type Flow, type FlowAmount, type FlowInputs, type ReferenceCase } from '../src/flow.ts';

/**
 * The Canadian income tax calculator of TaxTips.ca, in English, which offers two tax years (2025 and 2026 on 2026-11-28): a spreadsheet
 * published as a page, which computes in the page the federal and provincial tax of the year, line by line, with the CPP and EI of an
 * employment income, rounded to the dollar.
 *
 * It is the second calculator of the Ontario tax, which has no official oracle (docs/architecture.md, D5): a private source, authority C.
 * The flow chooses Ontario and the year of the case, which the calculator must offer (a year it does not offer fails the reading with
 * `year-not-offered`, task 5.1, rather than computing another year), a birth year that gives an age of 40 in the year (the case says under 65), a single person not
 * eligible to the Canada workers benefit (a refundable benefit, outside the cases), and enters the employment income of the case, all of
 * it pensionable and insurable (the default of the calculator). It reads each line by the label of its row and its column: 6 for the
 * federal amount, 8 for the provincial one, 10 for the total of a line of income.
 * For a couple (task 2.7), it answers « N » to « Are you single? », gives the spouse the same birth year and no Canada workers benefit,
 * and enters adult 1 as the taxpayer and adult 2 as the spouse. The calculator computes each of them, the spouse in its own columns: 10
 * for a federal amount, 12 for a provincial one or the total of a line of income. The flow reads the lines of the taxpayer, then the
 * spouse amount and the amounts transferred from the spouse, then the same lines of the spouse, under keys that start with `spouse-`.
 * For a family (task 2.13), it answers « Y » to the dependants, and on the tab « Dependants » gives the number of children by the age
 * groups of the calculator (6 or less, 7 to 16, 17, at December 31); a parent alone claims its first child as an eligible dependant
 * (equivalent to spouse), of its age and without net income. It enters the childcare deduction of line 21400 of the case (the line
 * `federal.childcare-expense-deduction` of the adult who claims it), which the calculator does not check against its limits, and reads it
 * with the refundable Ontario childcare access credit (CARE) it computes, and the eligible dependant amounts of a parent alone.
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

/** The lines that a family has, read for each adult. */
export const FAMILY_LINES: readonly TaxTipsLine[] = [
  { key: 'childcare-deduction', label: 'Child care costs, Line 21400', row: /^Child care costs - not checked to see if exceeding limits/, column: TOTAL },
  { key: 'ontario-care-credit', label: 'ON refundable CARE childcare credit', row: /^ON refundable CARE childcare credit/, column: PROVINCIAL },
];

/** The lines of the eligible dependant of a parent alone, in the row of the spouse amount. */
export const ELIGIBLE_DEPENDANT_LINES: readonly TaxTipsLine[] = [
  { key: 'federal-eligible-dependant-amount', label: 'Spouse/equivalent amount (eligible dependant), federal, Line 30400', row: /^Spouse\/equivalent, plus family caregiver amt .* Line 30300/, column: FEDERAL },
  { key: 'ontario-eligible-dependant-amount', label: 'Spouse/equivalent amount (eligible dependant), ON, Line 30400', row: /^Spouse\/equivalent, plus family caregiver amt .* Line 30300/, column: PROVINCIAL },
];

/** The childcare deduction of an adult of a case, in dollars, or none. */
function childcareDeductionOf(referenceCase: ReferenceCase, adult: number | null): string | undefined {
  const line = adult === null ? 'federal.childcare-expense-deduction' : `adult-${adult}.federal.childcare-expense-deduction`;
  const amount = referenceCase.lines[line];
  if (amount === undefined) {
    return undefined;
  }
  if (!Number.isInteger(amount)) {
    throw new CaptureError('invalid-argument', `The calculator takes dollars, and the line ${line} of ${referenceCase.id} is ${amount}.`);
  }
  return String(amount);
}

/** What the flow enters on the tab « Dependants » for the children of a case, none without children. */
function dependantsOf(referenceCase: ReferenceCase): FlowInputs {
  const children = referenceCase.children;
  if (children.length === 0) {
    return {};
  }
  const count = (from: number, to: number) => String(children.filter((child) => child.age >= from && child.age <= to).length);
  const inputs: Record<string, string> = { dependants: 'Y', childrenAged6OrLess: count(0, 6), childrenAged7To16: count(7, 16), childrenAged17: count(17, 17) };
  if (referenceCase.adults.length === 1) {
    Object.assign(inputs, { eligibleDependant: 'Y', eligibleDependantAge: String(children[0]!.age), eligibleDependantNetIncome: '0' });
  }
  return inputs;
}

/** The column of the spouse for a column of the taxpayer: 10 for a federal amount, 12 for a provincial one or a total of income. */
export function spouseColumn(column: number): number {
  return column === FEDERAL ? 10 : 12;
}

export const flow: Flow = {
  name: 'taxtips-ontario',
  url: 'https://www.taxtips.ca/calculators/canadian-tax/canadian-tax-calculator.htm',
  description: 'Canadian income tax calculator of TaxTips.ca: a single person, a parent alone or a couple of Ontario, the year of the case, with employment income, children and childcare deduction.',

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
    const adults = householdAdults(referenceCase, 'taxtips-ontario');
    const dependants = dependantsOf(referenceCase);
    const [first, second] = adults;
    if (second === undefined) {
      const deduction = childcareDeductionOf(referenceCase, null);
      return { ...single, employmentIncome: String(first!.employmentIncome), ...dependants, ...(deduction === undefined ? {} : { childcareDeduction: deduction }) };
    }
    const deductions = [childcareDeductionOf(referenceCase, 1), childcareDeductionOf(referenceCase, 2)];
    const inputs: FlowInputs = {
      ...single,
      employmentIncome: String(first!.employmentIncome),
      single: 'N',
      spouseBirthYear: String(referenceCase.year - AGE),
      spouseWorkersBenefit: 'N',
      spouseEmploymentIncome: String(second.employmentIncome),
      ...dependants,
      ...(deductions[0] === undefined ? {} : { childcareDeduction: deductions[0] }),
      ...(deductions[1] === undefined ? {} : { spouseChildcareDeduction: deductions[1] }),
    };
    return inputs;
  },

  async run(page, inputs, record) {
    await page.selectOption('#prov', inputs['province'] ?? '');
    const years = await page.locator('#taxyear option').evaluateAll((options) => options.map((option) => (option as HTMLOptionElement).value || (option.textContent ?? '')));
    requireOfferedYear('taxtips-ontario', inputs['year'] ?? '', years);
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
    const family = inputs['dependants'] !== undefined;
    if (family) {
      await page.selectOption('#Dependants', inputs['dependants'] ?? '');
      await tab(page, 'sheet-2');
      await page.selectOption('#ChildrenList', 'Y');
      for (const [field, key] of [['children6andless', 'childrenAged6OrLess'], ['kidsfit', 'childrenAged7To16'], ['XLEW_2_9_5', 'childrenAged17']] as const) {
        await page.fill(`[id="${field}"]`, inputs[key] ?? '0');
        await page.press(`[id="${field}"]`, 'Tab');
      }
      if (inputs['eligibleDependant'] !== undefined) {
        await page.selectOption('#equivtospouse', inputs['eligibleDependant']);
        await page.selectOption('#spouseequiv', inputs['eligibleDependant']);
        await page.selectOption('#agechild', inputs['eligibleDependantAge'] ?? '');
        await page.fill('#equivnetinc', inputs['eligibleDependantNetIncome'] ?? '');
        await page.press('#equivnetinc', 'Tab');
      }
      await tab(page, 'sheet-1');
    }
    const income = await fieldOf(page, /^Employment \(T4 box 14\)/, FEDERAL);
    await enter(page, income, inputs['employmentIncome'] ?? '', lineField(income, TOTAL));
    if (couple) {
      // The spouse enters its income in column 8 of the section of income, and its total shows in column 12.
      const spouseIncome = await fieldOf(page, /^Employment \(T4 box 14\)/, PROVINCIAL);
      await enter(page, spouseIncome, inputs['spouseEmploymentIncome'] ?? '', lineField(income, spouseColumn(TOTAL)));
    }
    if (inputs['childcareDeduction'] !== undefined) {
      const deduction = await fieldOf(page, FAMILY_LINES[0]!.row, FEDERAL);
      await enter(page, deduction, inputs['childcareDeduction'], lineField(deduction, TOTAL));
    }
    if (inputs['spouseChildcareDeduction'] !== undefined) {
      const deduction = await fieldOf(page, FAMILY_LINES[0]!.row, PROVINCIAL);
      await enter(page, deduction, inputs['spouseChildcareDeduction'], lineField(deduction, spouseColumn(TOTAL)));
    }
    await record(page);
    const amounts: FlowAmount[] = [];
    const read = async (line: TaxTipsLine, column: number, key: string, label: string): Promise<void> => {
      const value = await page.locator(`[id="${await fieldOf(page, line.row, column)}"]`).inputValue();
      amounts.push({ key, label, amount: parseEnglishAmount(value) });
    };
    const own = [...LINES, ...(couple ? COUPLE_LINES : []), ...(family ? FAMILY_LINES : []), ...(inputs['eligibleDependant'] !== undefined ? ELIGIBLE_DEPENDANT_LINES : [])];
    for (const line of own) {
      await read(line, line.column, line.key, line.label);
    }
    if (couple) {
      for (const line of [...LINES, ...COUPLE_LINES, ...(family ? FAMILY_LINES : [])]) {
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

/**
 * Shows a tab of the spreadsheet, « Tax » (`sheet-1`) or « Dependants » (`sheet-2`): its link is clicked in the page, since the banner of
 * consent of the site covers it for a click of the mouse.
 */
async function tab(page: Page, sheet: string): Promise<void> {
  await page.evaluate((href) => document.querySelector<HTMLAnchorElement>(`a[href="#${href}"]`)?.click(), sheet);
  await page.locator(`#${sheet}`).waitFor({ state: 'visible' });
}

function lineField(id: string, column: number): string {
  return id.replace(/_\d+$/, `_${column}`);
}
