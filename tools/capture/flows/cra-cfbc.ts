import type { Page } from 'playwright';
import { CaptureError } from '../src/errors.ts';
import { householdAdults, parseFrenchAmount, requireOfferedYear, wholeHousehold, type Flow, type FlowAmount, type FlowInputs } from '../src/flow.ts';

/**
 * The child and family benefits calculator of the CRA (« Calculateur de prestations pour enfants et familles »), in French.
 *
 * It estimates the benefits that the CRA pays from July to June after the return of a base year: for the base year 2025, those paid from
 * July 2026 to June 2027, the period of the cases of 2026 (docs/architecture.md, D6, the income of the case taken as stable). For a
 * resident of Ontario without children, it gives the Canada groceries and essentials benefit (ACEBE, by quarter), the Ontario Trillium
 * benefit and its two credits (the Ontario energy and property tax credit, CIOCEIF, and the Ontario sales tax credit, CTVO, by month), and
 * the advance payments of the Canada workers benefit (AACT, by year). The flow starts on the page of the calculator on canada.ca, whose
 * link opens the application (the application refuses a direct visit), chooses the base year, the year of the case less one, a resident
 * of Canada in Ontario, single or married, without children, born on January 1 of the year of the case less 40 (the case says under 65),
 * not eligible to the disability supplement. It enters the net income of the return (the line `federal.net-income` of the case, of each
 * adult for a couple), the working income (the employment income of the household) and, for Ontario, the annual rent of the household
 * (`household.annualRent`), no property tax, no energy cost on a reserve nor long-term care, outside Northern Ontario and outside a
 * student residence. The calculator takes dollars without cents.
 * For an owner (`household.housing` `owner`, task 5.19), it enters no rent and, as the property tax paid, the occupancy cost of the
 * Ontario energy and property tax credit of the case (its line `benefits.ontario-energy-property.occupancy-cost`, the municipal and
 * school taxes of the year), rounded to the dollar, the calculator taking dollars without cents.
 * It reads each amount of the summary by the label of its row, as shown, and writes the amount of the period beside it: four quarters of
 * the ACEBE, twelve months of the Ontario benefits. A household whose benefits are all zero gets the total alone, without any row: each
 * row it does not show is read as none.
 * For a family (task 2.13), it enters the number of children and adds each child, born on January 1 of the year of the case less its age
 * at December 31, not disabled and not in shared custody; the summary then gives the Canada child benefit (ACE) and the Ontario child
 * benefit (POE), by month.
 * The calculator offers two base years (2025 and 2024 on 2026-11-28): a case whose base year it does not offer fails the reading
 * (`year-not-offered`, task 5.1), rather than estimating the benefits of another period.
 */
export const AGE = 40;

/** The line of a case of an owner whose amount is the property tax paid in the year, municipal and school (task 5.19). */
const OWNER_OCCUPANCY_COST = 'benefits.ontario-energy-property.occupancy-cost';

/** A row of the summary of the calculator, and the annual amount the flow derives from it. */
export interface CfbcRow {
  readonly key: string;
  readonly row: RegExp;
  readonly label: string;
  /** The number of payments of the period, for a row that gives one payment: the flow writes their sum under `annualKey`. */
  readonly payments?: { readonly count: number; readonly annualKey: string; readonly annualLabel: string };
}

export const ROWS: readonly CfbcRow[] = [
  {
    key: 'groceries-quarterly',
    row: /^Le montant trimestriel de l.Allocation canadienne pour l.épicerie et les besoins essentiels$/,
    label: 'Le montant trimestriel de l’Allocation canadienne pour l’épicerie et les besoins essentiels',
    payments: { count: 4, annualKey: 'groceries', annualLabel: 'Allocation canadienne pour l’épicerie et les besoins essentiels, montant trimestriel × 4' },
  },
  {
    key: 'child-benefit-monthly',
    row: /^Montant mensuel d.allocation canadienne pour enfants$/,
    label: 'Montant mensuel d’allocation canadienne pour enfants',
    payments: { count: 12, annualKey: 'child-benefit', annualLabel: 'Allocation canadienne pour enfants, montant mensuel × 12' },
  },
  {
    key: 'ontario-child-benefit-monthly',
    row: /^Montant mensuel de la prestation ontarienne pour enfants$/,
    label: 'Montant mensuel de la prestation ontarienne pour enfants',
    payments: { count: 12, annualKey: 'ontario-child-benefit', annualLabel: 'Prestation ontarienne pour enfants, montant mensuel × 12' },
  },
  {
    key: 'trillium-monthly',
    row: /^Montant mensuel de la prestation trillium de l.Ontario$/,
    label: 'Montant mensuel de la prestation trillium de l’Ontario',
    payments: { count: 12, annualKey: 'trillium', annualLabel: 'Prestation Trillium de l’Ontario, montant mensuel × 12' },
  },
  {
    key: 'energy-property-monthly',
    row: /^Montant mensuel du crédit d.impôt de l.Ontario pour les coûts d.énergie et l.impôt foncier$/,
    label: 'Montant mensuel du crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier',
    payments: { count: 12, annualKey: 'energy-property', annualLabel: 'Crédit d’impôt de l’Ontario pour les coûts d’énergie et l’impôt foncier, montant mensuel × 12' },
  },
  {
    key: 'sales-tax-monthly',
    row: /^Montant mensuel du crédit de taxe de vente de l.Ontario$/,
    label: 'Montant mensuel du crédit de taxe de vente de l’Ontario',
    payments: { count: 12, annualKey: 'sales-tax', annualLabel: 'Crédit de taxe de vente de l’Ontario, montant mensuel × 12' },
  },
  { key: 'workers-advance', row: /^Montant annuel de l.AACT$/, label: 'Montant annuel de l’AACT (avance de l’Allocation canadienne pour les travailleurs)' },
  { key: 'workers-advance-total', row: /^Montant total annuel$/, label: 'Montant total annuel de l’AACT' },
];

const TOTAL = { key: 'total', label: 'Le montant total estimé de prestation' } as const;

/**
 * The amounts of the summary, from its total and its rows as shown (label, amount): each row of `ROWS` and the sum of its payments of the
 * period, null for a row the summary does not show. A row of the summary that the flow does not know is refused, since it would be a
 * benefit the reading leaves out.
 */
export function amountsOf(total: string, rows: readonly (readonly [string, string])[]): FlowAmount[] {
  const shown = rows.map(([label, amount]) => [label.replace(/\s+/g, ' ').trim(), amount] as const);
  for (const [label] of shown) {
    if (!ROWS.some((row) => row.row.test(label)) && !/^Montant trimestriel de l.AACT/.test(label)) {
      throw new CaptureError('navigation-failed', `The summary of the calculator has a row the flow does not read: "${label}".`);
    }
  }
  const amounts: FlowAmount[] = [{ key: TOTAL.key, label: TOTAL.label, amount: parseFrenchAmount(total) }];
  for (const row of ROWS) {
    const found = shown.filter(([label]) => row.row.test(label));
    if (found.length > 1) {
      throw new CaptureError('navigation-failed', `The summary of the calculator has ${found.length} rows "${row.label}".`);
    }
    const amount = found[0] === undefined ? null : parseFrenchAmount(found[0][1]);
    amounts.push({ key: row.key, label: row.label, amount });
    if (row.payments !== undefined) {
      amounts.push({ key: row.payments.annualKey, label: row.payments.annualLabel, amount: amount === null ? null : Math.round(amount * 100 * row.payments.count) / 100 });
    }
  }
  return amounts;
}

const PROVINCES: Readonly<Record<string, string>> = { ottawa: 'ON' };

export const flow: Flow = {
  name: 'cra-cfbc',
  url: 'https://www.canada.ca/fr/agence-revenu/services/prestations-enfants-familles/calculateur-prestations-enfants-familles.html',
  description: 'CRA child and family benefits calculator: a single person, a parent alone or a couple of Ontario and their children, base year of the case less one.',

  inputsOf(referenceCase, adult) {
    wholeHousehold(referenceCase, 'cra-cfbc', adult);
    const province = PROVINCES[referenceCase.side];
    if (province === undefined) {
      throw new CaptureError('invalid-argument', `The flow cra-cfbc covers a resident of Ontario, and ${referenceCase.id} is not one.`);
    }
    const occupancyCost = referenceCase.lines[OWNER_OCCUPANCY_COST];
    if (referenceCase.owner && occupancyCost === undefined) {
      throw new CaptureError('invalid-argument', `The flow cra-cfbc enters the property tax of an owner, and ${referenceCase.id} has no line ${OWNER_OCCUPANCY_COST}.`);
    }
    if (!referenceCase.owner && referenceCase.annualRent === null) {
      throw new CaptureError('invalid-argument', `The flow cra-cfbc enters the rent of the household, and ${referenceCase.id} has no household.annualRent.`);
    }
    const adults = householdAdults(referenceCase, 'cra-cfbc');
    const single = adults.length === 1;
    const netIncomes = adults.map((_, index) => {
      const line = single ? 'federal.net-income' : `adult-${index + 1}.federal.net-income`;
      const amount = referenceCase.lines[line];
      if (amount === undefined) {
        throw new CaptureError('invalid-argument', `The flow cra-cfbc enters the net income of the return, and ${referenceCase.id} has no line ${line}.`);
      }
      return amount;
    });
    const dollars = (amount: number, what: string): string => {
      if (!Number.isInteger(amount) || amount < 0) {
        throw new CaptureError('invalid-argument', `The calculator takes dollars without cents, and ${what} of ${referenceCase.id} is ${amount}.`);
      }
      return String(amount);
    };
    const birthDate = `${referenceCase.year - AGE}-01-01`;
    const common = {
      taxYear: String(referenceCase.year - 1),
      province,
      maritalStatus: single ? 'SINGLE' : 'MARRIED',
      children: String(referenceCase.children.length),
      birthDate,
      ...Object.fromEntries(referenceCase.children.map((child, index) => [`child${index + 1}BirthDate`, `${referenceCase.year - child.age}-01-01`])),
    };
    const housing =
      referenceCase.owner && occupancyCost !== undefined
        ? { rent: '0', propertyTaxes: dollars(Math.round(occupancyCost), 'the property tax') }
        : { rent: dollars(referenceCase.annualRent ?? 0, 'the annual rent'), propertyTaxes: '0' };
    const ontario = { ...housing, northernOntario: 'false', studentResidence: 'false' };
    const [first, second] = adults;
    const inputs: FlowInputs =
      second === undefined
        ? { ...common, netIncome: dollars(netIncomes[0]!, 'the net income'), workingIncome: dollars(first!.employmentIncome, 'the employment income'), ...ontario }
        : {
            ...common,
            spouseBirthDate: birthDate,
            netIncome: dollars(netIncomes[0]!, 'the net income of adult 1'),
            spouseNetIncome: dollars(netIncomes[1]!, 'the net income of adult 2'),
            workingIncome: dollars(first!.employmentIncome, 'the employment income of adult 1'),
            spouseWorkingIncome: dollars(second.employmentIncome, 'the employment income of adult 2'),
            ...ontario,
          };
    return inputs;
  },

  async run(page, inputs, record) {
    await page.locator('a', { hasText: 'Démarrez votre calcul' }).click();
    const years = page.locator('input[id^="proc_taxyear_taxYear"]');
    await years.first().waitFor({ state: 'attached' });
    requireOfferedYear('cra-cfbc', inputs['taxYear'] ?? '', await years.evaluateAll((radios) => radios.map((radio) => radio.id.replace('proc_taxyear_taxYear', ''))), 'base year');
    await page.locator(`[id="proc_taxyear_taxYear${inputs['taxYear'] ?? ''}"]`).check();
    await next(page, '#province');
    await page.locator('#proc_personal_residencyStatusCANADIAN').check();
    await page.selectOption('#province', inputs['province'] ?? '');
    await page.selectOption('#maritalStatus', inputs['maritalStatus'] ?? '');
    await next(page, '#numOfChildren');
    await page.selectOption('#numOfChildren', inputs['children'] ?? '');
    await page.fill('#dateOfBirth', inputs['birthDate'] ?? '');
    await page.locator('#proc_family_eligibleForDisabilitySupplementfalse').check();
    const couple = inputs['spouseNetIncome'] !== undefined;
    if (couple) {
      await page.fill('[id="spouse_dateOfBirth"]', inputs['spouseBirthDate'] ?? '');
      await page.locator('#proc_family_spouse_eligibleForDisabilitySupplementfalse').check();
    }
    if (inputs['child1BirthDate'] === undefined) {
      await next(page, '#netIncome');
    } else {
      await next(page, '#addchld_0');
      for (let child = 1; inputs[`child${child}BirthDate`] !== undefined; child++) {
        await page.fill('#dateOfBirth', inputs[`child${child}BirthDate`] ?? '');
        await page.locator('#addchld_disabledfalse').check();
        await page.locator('#addchld_inSharedCustodyfalse').check();
        await page.click('#addchld_0');
        await page.getByText(`Nombre total d'enfants : ${child}`).first().waitFor();
      }
      await next(page, '#netIncome');
    }
    await page.fill('#netIncome', inputs['netIncome'] ?? '');
    await page.fill('#workingIncome', inputs['workingIncome'] ?? '');
    if (couple) {
      await page.fill('[id="spouse.netIncome"]', inputs['spouseNetIncome'] ?? '');
      await page.fill('[id="spouse.workingIncome"]', inputs['spouseWorkingIncome'] ?? '');
    }
    await next(page, '#rent');
    await page.fill('#rent', inputs['rent'] ?? '');
    await page.fill('#propertyTaxes', inputs['propertyTaxes'] ?? '');
    await page.locator(`#proc_ontario_northernOntarioResident${inputs['northernOntario'] ?? ''}`).check();
    await page.locator(`#proc_ontario_livingInStudentResidence${inputs['studentResidence'] ?? ''}`).check();
    await next(page, '#results_ntr');
    await record(page);
    const total = await page.locator('main .jumbotron h3').first().innerText();
    // A row of the summary is a label and an amount in two columns; a note of the summary, such as « Renseignements supplémentaires »,
    // is an item of a list without columns.
    const rows = await page.locator('main #results-panel li.list-group-item').evaluateAll((items) =>
      items
        .map((item) => Array.from(item.querySelectorAll(':scope > .row > div')))
        .filter((cells) => cells.length >= 2)
        .map((cells) => [cells[0]?.textContent ?? '', cells[cells.length - 1]?.textContent ?? ''] as const),
    );
    return amountsOf(total, rows);
  },
};

/** Submits the step and waits for a field of the next one: the calculator answers each step with a new page. */
async function next(page: Page, field: string): Promise<void> {
  await page.click('#nxt');
  await page.locator(field).first().waitFor({ state: 'attached' });
}
