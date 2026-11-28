import type { Page } from 'playwright';
import { CaptureError } from '../src/errors.ts';
import { oneAdult, parseFrenchAmount, requireOfferedYear, sum, type Flow, type FlowAmount, type FlowInputs } from '../src/flow.ts';

/**
 * The online payroll deductions calculator of the CRA (PDOC, « Calculateur en direct de retenues sur la paie », CDRP), in French.
 *
 * It has no annual pay period any more: the fewest is 10 a year. The flow pays the annual salary of the case in 10 equal pays, the 15th
 * of each month from March to December, and replays the year as an employer does: each pay enters, as its year-to-date amounts, the
 * totals that the calculator gave on the previous pay (« Total pour ce dossier »), so that the contributions stop at their annual
 * maximums. The contributions of the year are the totals of the tenth pay; the tax withheld in the year is the sum of the ten pays.
 * The personal credits are those of claim code 1 on the federal and provincial TD1 forms, the basic personal amount alone, which the
 * calculator reduces itself for a high income, from the pay of the period (T4127, formula of the BPAF).
 * The calculator computes the federal tax, and the provincial tax of every province but Quebec, whose tax Revenu Québec withholds.
 * The province of employment is that of the workplace of the adult, the city of the employer, and not the side of the case: a commuter of
 * Gatineau who works in Ottawa is paid in Ontario, a resident of Ottawa who works in Gatineau in Quebec.
 * It computes the pay of one employee: for a couple, `--adult` chooses the adult whose salary it enters, one reading per adult with
 * employment income, claim code 1 for each (an employer withholds without the spouse amount, which the T1 claims).
 * The pays are those of the year of the case, which the calculator must offer: one that does not offer it yet fails the reading
 * (`year-not-offered`, task 5.1), rather than paying another year.
 */
export const PERIODS = 10;

const CLAIM_CODE = 'CLAIM_CODE_1';

const PROVINCES: Readonly<Record<string, string>> = { ottawa: 'ONTARIO', gatineau: 'QUEBEC' };

const YEAR_TO_DATE = {
  pensionableEarnings: 'Montant cumulatif annuel des gains ouvrant droit à pension',
  pension: 'Montant cumulatif annuel de la cotisation au',
  secondPension: 'Montant cumulatif annuel de la deuxième cotisation supplémentaire',
  insurableEarnings: 'Montant cumulatif annuel des gains assurables',
  ei: "Montant cumulatif annuel des cotisations à l'AE",
} as const;

type YearToDate = Record<keyof typeof YEAR_TO_DATE, number>;

/** The amounts of one result page of the calculator. */
export interface PdocResult {
  readonly federalTax: number;
  readonly provincialTax: number;
  /** Base and first additional contributions to the CPP, or to the QPP for a pay in Quebec. */
  readonly pension: number;
  /** Second additional contribution to the CPP (CPP2), or to the QPP (QPP2). */
  readonly secondPension: number;
  readonly ei: number;
  /** « Retenues des cotisations supplémentaires du RPC » (or du RRQ), shown under « Autres montants ». */
  readonly additionalPension: number;
  /** « Total pour ce dossier » of the year-to-date table: the amounts entered plus those of this pay. */
  readonly total: YearToDate;
}

export const flow: Flow = {
  name: 'cra-pdoc',
  url: 'https://apps.cra-arc.gc.ca/ebci/rhpd/beta/entry',
  description: 'CRA payroll deductions online calculator: the annual salary in 10 pays of the year of the case, year to date replayed from pay to pay.',

  inputsOf(referenceCase, number) {
    const adult = oneAdult(referenceCase, 'cra-pdoc', number);
    if (adult.workplace === null) {
      throw new CaptureError('invalid-argument', `The flow cra-pdoc computes a pay, and adult ${number ?? 1} of ${referenceCase.id} has no employment income.`);
    }
    const province = PROVINCES[adult.workplace];
    if (province === undefined) {
      throw new CaptureError('invalid-argument', `The flow cra-pdoc needs a province of employment, and ${referenceCase.id} works at ${adult.workplace}.`);
    }
    const cents = Math.round(adult.employmentIncome * 100);
    if (cents % PERIODS !== 0) {
      throw new CaptureError('invalid-argument', `${adult.employmentIncome} $ does not split into ${PERIODS} pays to the cent.`);
    }
    return {
      year: String(referenceCase.year),
      province,
      periods: String(PERIODS),
      salaryPerPeriod: (cents / PERIODS / 100).toFixed(2),
      claimCode: CLAIM_CODE,
    };
  },

  async run(page, inputs, record) {
    await page.locator('label', { hasText: 'Salaire' }).first().click();
    await page.locator('main button.next').click();
    const results: PdocResult[] = [];
    for (let period = 1; period <= PERIODS; period++) {
      const result = parsePdocResult(await record(await pay(page, inputs, period, results.at(-1)?.total)));
      results.push(result);
      if (period < PERIODS) {
        await page.getByText('Passer au calcul suivant').click();
      }
    }
    return amountsOf(results);
  },
};

async function pay(page: Page, inputs: FlowInputs, period: number, yearToDate: YearToDate | undefined): Promise<Page> {
  await page.waitForURL(/\/step1\b/);
  const selects = page.locator('main select');
  await selects.nth(0).selectOption(input(inputs, 'province'));
  await selects.nth(1).selectOption('TEN_10PP');
  const years = await selects.nth(2).locator('option').evaluateAll((options) => options.map((option) => (option as HTMLOptionElement).value));
  requireOfferedYear('cra-pdoc', input(inputs, 'year'), years);
  await selects.nth(2).selectOption(input(inputs, 'year'));
  await selects.nth(3).selectOption(String(period + 2).padStart(2, '0'));
  await selects.nth(4).selectOption('15');
  await page.locator('main button.next').click();

  await page.waitForURL(/\/step2\b/);
  await page.getByLabel('Revenu de salaires ou de traitement par période de paie').fill(input(inputs, 'salaryPerPeriod'));
  await page.locator('main button.next').click();

  await page.waitForURL(/\/step3\b/);
  await page.locator('label', { hasText: 'Codes de demande' }).first().click();
  // One claim code for the federal TD1, and one for the provincial TD1 outside Quebec.
  const claims = page.locator('main select');
  await claims.first().waitFor();
  for (let index = 0; index < (await claims.count()); index++) {
    await claims.nth(index).selectOption(input(inputs, 'claimCode'));
  }
  for (const [key, label] of Object.entries(YEAR_TO_DATE) as [keyof YearToDate, string][]) {
    // The calculator refuses a zero ("Seulement une valeur supérieure à zéro"): an empty field means none.
    const amount = yearToDate?.[key] ?? 0;
    await page.getByLabel(label).first().fill(amount > 0 ? amount.toFixed(2) : '');
  }
  await page.locator('main button', { hasText: 'Calculer' }).click();
  try {
    await page.waitForURL(/\/results\b/, { timeout: 15_000 });
    await page.getByText('Total des retenues').first().waitFor();
  } catch (error) {
    const errors = await page.locator('main').innerText().catch(() => '');
    const message = errors.split('\n').filter((line) => /^Erreur/.test(line.trim())).join(' ');
    throw new CaptureError('navigation-failed', `Pay ${period} of ${PERIODS} was not calculated: ${message || 'no result page'}.`, { cause: error });
  }
  return page;
}

/** Reads the amounts of a result page of the calculator from its text. */
export function parsePdocResult(text: string): PdocResult {
  const lines = text.split('\n');
  const cells = (pattern: RegExp): number[] => {
    const line = lines.find((candidate) => pattern.test(candidate));
    if (line === undefined) {
      throw new CaptureError('navigation-failed', `No line ${pattern} on the result page of the calculator.`);
    }
    return line
      .split('\t')
      .slice(1)
      // A note such as « (Maximum) », once the annual maximum is reached, is not an amount.
      .filter((cell) => cell.trim() !== '' && !/\p{L}/u.test(cell))
      .map((cell) => parseFrenchAmount(cell) ?? 0);
  };
  const one = (pattern: RegExp): number => {
    const [amount] = cells(pattern);
    if (amount === undefined) {
      throw new CaptureError('navigation-failed', `No amount on the line ${pattern} of the result page of the calculator.`);
    }
    return amount;
  };
  const total = (pattern: RegExp): number => {
    const amounts = cells(pattern);
    if (amounts.length < 2) {
      throw new CaptureError('navigation-failed', `No total on the line ${pattern} of the year-to-date table of the calculator.`);
    }
    return amounts[1]!;
  };
  const additional = lines.findIndex((line) => /^Retenues des cotisations supplémentaires du (RPC|RRQ)\s*$/.test(line));
  const additionalPension = additional < 0 ? null : parseFrenchAmount(lines[additional + 1] ?? '');
  if (additionalPension === null) {
    throw new CaptureError('navigation-failed', 'No amount « Retenues des cotisations supplémentaires » on the result page of the calculator.');
  }
  return {
    federalTax: one(/^Retenue d'impôt fédéral\t/),
    provincialTax: one(/^Retenue d'impôt provincial\t/),
    pension: one(/^Retenues pour le (RPC|RRQ)\s*(\(1\))?\t/),
    secondPension: one(/^Retenues pour le (RPC2|RRQ2)\s*(\(1\))?\t/),
    ei: one(/^Retenues pour l'AE\t/),
    additionalPension,
    total: {
      pensionableEarnings: total(/^Gains ouvrant droit à pension\t/),
      pension: total(/^Cotisations au (RPC|RRQ)\t/),
      secondPension: total(/^Cotisations au (RPC2|RRQ2)\t/),
      insurableEarnings: total(/^Gains assurables\t/),
      ei: total(/^Cotisations à l'AE retenues\t/),
    },
  };
}

/** The amounts of the year, from the result pages of its pays, after checking that each total adds up the pays. */
export function amountsOf(results: readonly PdocResult[]): FlowAmount[] {
  const last = results.at(-1);
  if (last === undefined) {
    throw new CaptureError('navigation-failed', 'No pay was calculated.');
  }
  for (const key of ['pension', 'secondPension', 'ei'] as const) {
    const added = sum(results.map((result) => result[key]));
    if (added !== last.total[key]) {
      throw new CaptureError('navigation-failed', `The ${key} of the ${results.length} pays add up to ${added}, and the calculator totals ${last.total[key]}: the year was not replayed.`);
    }
  }
  const pays = `somme des ${results.length} paies`;
  const tenth = `« Total pour ce dossier » de la paie ${results.length}`;
  return [
    { key: 'federal-tax', label: `Retenue d'impôt fédéral, ${pays}`, amount: sum(results.map((result) => result.federalTax)) },
    { key: 'provincial-tax', label: `Retenue d'impôt provincial, ${pays}`, amount: sum(results.map((result) => result.provincialTax)) },
    { key: 'pension', label: `Cotisations au RPC (au RRQ au Québec), ${tenth}`, amount: last.total.pension },
    { key: 'second-pension', label: `Cotisations au RPC2 (au RRQ2 au Québec), ${tenth}`, amount: last.total.secondPension },
    { key: 'ei', label: `Cotisations à l'AE retenues, ${tenth}`, amount: last.total.ei },
    { key: 'additional-pension', label: `Retenues des cotisations supplémentaires du RPC (du RRQ au Québec), ${pays}`, amount: sum(results.map((result) => result.additionalPension)) },
    { key: 'pensionable-earnings', label: `Gains ouvrant droit à pension, ${tenth}`, amount: last.total.pensionableEarnings },
    { key: 'insurable-earnings', label: `Gains assurables, ${tenth}`, amount: last.total.insurableEarnings },
  ];
}

function input(inputs: FlowInputs, key: string): string {
  const value = inputs[key];
  if (value === undefined) {
    throw new CaptureError('invalid-argument', `The flow cra-pdoc has no input ${key}.`);
  }
  return value;
}
