import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { readFile } from 'node:fs/promises';
import type { Server } from 'node:http';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { after, before, describe, test } from 'node:test';
import type { CaptureMeta, FlowAmounts } from '../src/capture.ts';
import { parseEnglishAmount, parseFrenchAmount, readCase, sum } from '../src/flow.ts';
import { amountsOf as cfbcAmountsOf, flow as cfbc } from '../flows/cra-cfbc.ts';
import { amountsOf, parsePdocResult, PERIODS, type PdocResult } from '../flows/cra-pdoc.ts';
import { flow as quebec } from '../flows/finances-quebec-revenu-disponible.ts';
import { flow as taxtips } from '../flows/taxtips-ontario.ts';
import { entries, newCapturesDir, pngSize, runCapture, startServer, stopServer } from './fixtures.ts';

const CASES = fileURLToPath(new URL('../../../data/reference-cases/2026/', import.meta.url));
const ottawa = (income: number) => join(CASES, `ottawa-single-${income}.json`);
const gatineau = (income: number) => join(CASES, `gatineau-single-${income}.json`);
const gatineauCommuter = (income: number) => join(CASES, `gatineau-commuter-${income}.json`);
const ottawaCommuter = (income: number) => join(CASES, `ottawa-commuter-${income}.json`);
const couple = (side: string, first: number, second: number) => join(CASES, `${side}-couple-${first}-${second}.json`);
const family = (side: string, household: string) => join(CASES, `${side}-${household}.json`);

const readJson = async <T>(path: string) => JSON.parse(await readFile(path, 'utf8')) as T;
const amountOf = (amounts: FlowAmounts, key: string) => {
  const found = amounts.amounts.find((amount) => amount.key === key);
  assert.ok(found !== undefined, `no amount ${key}`);
  return found.amount;
};

let server: Server;
let baseUrl: string;

before(async () => {
  ({ server, baseUrl } = await startServer());
});

after(async () => {
  await stopServer(server);
});

describe('amounts as the calculators write them', () => {
  test('French: spaces between thousands, a decimal comma, a minus sign, a dash for none', () => {
    assert.equal(parseFrenchAmount('16 452,00'), 16452);
    assert.equal(parseFrenchAmount('25 000,00'), 25000);
    assert.equal(parseFrenchAmount('−1 003'), -1003);
    assert.equal(parseFrenchAmount('-4 632,07'), -4632.07);
    assert.equal(parseFrenchAmount('0,5'), 0.5);
    assert.equal(parseFrenchAmount('―'), null);
    assert.equal(parseFrenchAmount(''), null);
    assert.throws(() => parseFrenchAmount('(Maximum)'), /is not an amount/);
  });

  test('English: commas between thousands, parentheses for a negative amount, a hyphen for zero, n/a for none', () => {
    assert.equal(parseEnglishAmount('4,632'), 4632);
    assert.equal(parseEnglishAmount('$11,139'), 11139);
    assert.equal(parseEnglishAmount('(2,996)'), -2996);
    assert.equal(parseEnglishAmount(' - '), 0);
    assert.equal(parseEnglishAmount('1,234.56'), 1234.56);
    assert.equal(parseEnglishAmount('n/a in ON'), null);
    assert.throws(() => parseEnglishAmount('(2,996'), /is not an amount/);
    assert.throws(() => parseEnglishAmount('4.632,07'), /is not an amount/);
  });

  test('amounts add up in cents', () => {
    assert.equal(sum([0.1, 0.2]), 0.3);
    assert.equal(sum(Array.from({ length: 10 }, () => 1029.06)), 10290.6);
  });
});

describe('the result page of the payroll calculator', () => {
  // The tenth pay of the year of ottawa-single-250000, as the real calculator answered it on 2026-11-24 (an excerpt of text.txt).
  const TENTH_PAY = [
    "Revenu du salaire ou traitement\t\t25 000,00\t",
    "Retenue d'impôt fédéral\t5 385,38\t\t",
    "Retenue d'impôt provincial\t3 439,23\t\t",
    "Total des retenues d'impôts sur le revenu\t\t8 824,61\t",
    'Retenues pour le RPC\t\t0,00\t',
    'Retenues pour le RPC2\t\t0,00\t',
    "Retenues pour l'AE\t\t0,00\t",
    'Total des retenues\t\t\t8 824,61',
    'Autres montants',
    'Retenues des cotisations supplémentaires du RPC',
    '0,00',
    'Montants cumulatifs annuel\tMontant inscrit\tTotal pour ce dossier',
    'Gains ouvrant droit à pension\t85 000,00\t85 000,00\t(Maximum)',
    'Cotisations au RPC\t4 230,45\t4 230,45\t(Maximum)',
    'Cotisations au RPC2\t416,00\t416,00\t(Maximum)',
    'Gains assurables\t68 900,00\t68 900,00\t(Maximum)',
    "Cotisations à l'AE retenues\t1 123,07\t1 123,07\t(Maximum)",
  ].join('\n');

  test('gives the withholdings of the pay and the totals of the year, a note « (Maximum) » left aside', () => {
    assert.deepEqual(parsePdocResult(TENTH_PAY), {
      federalTax: 5385.38,
      provincialTax: 3439.23,
      pension: 0,
      secondPension: 0,
      ei: 0,
      additionalPension: 0,
      total: { pensionableEarnings: 85000, pension: 4230.45, secondPension: 416, insurableEarnings: 68900, ei: 1123.07 },
    });
  });

  test('reads the QPP for a pay in Quebec', () => {
    const quebecPay = TENTH_PAY.replace('le RPC\t', 'le RRQ (1)\t').replace('le RPC2\t', 'le RRQ2(1)\t').replace(/au RPC/g, 'au RRQ').replace('du RPC', 'du RRQ');
    assert.equal(parsePdocResult(quebecPay).total.pension, 4230.45);
  });

  test('refuses a page without its lines', () => {
    assert.throws(() => parsePdocResult('Calcul du salaire'), /No (line|amount)/);
  });

  test('refuses a year whose pays do not add up to the totals of the calculator', () => {
    const pay = (pension: number, total: number): PdocResult => ({
      federalTax: 1,
      provincialTax: 1,
      pension,
      secondPension: 0,
      ei: 0,
      additionalPension: 0,
      total: { pensionableEarnings: 1, pension: total, secondPension: 0, insurableEarnings: 1, ei: 0 },
    });
    assert.equal(amountsOf([pay(10, 10), pay(10, 20)]).find((amount) => amount.key === 'pension')?.amount, 20);
    assert.throws(() => amountsOf([pay(10, 10), pay(10, 10)]), /the year was not replayed/);
  });
});

describe('the summary of the benefits calculator', () => {
  test('gives each row as shown and the amount of the period beside it, a row not shown read as none', () => {
    const amounts = cfbcAmountsOf('2 038,85 $', [
      ['Le montant trimestriel de l’Allocation canadienne pour l’épicerie et les besoins essentiels', '169,75 $'],
      ["Montant mensuel du crédit d'impôt de l'Ontario pour les coûts d'énergie et l'impôt foncier", '59,10 $'],
      ["Montant trimestriel de l'AACT (3 versements au total)", '200,16 $'],
    ]);
    const of = (key: string) => amounts.find((amount) => amount.key === key)?.amount;
    assert.equal(of('total'), 2038.85);
    assert.equal(of('groceries-quarterly'), 169.75);
    assert.equal(of('groceries'), 679);
    assert.equal(of('energy-property'), 709.2);
    assert.equal(of('sales-tax-monthly'), null);
    assert.equal(of('sales-tax'), null);
    assert.equal(of('workers-advance'), null);
    assert.equal(of('child-benefit'), null);
    assert.equal(amounts.length, 15);
  });

  test('gives the child benefits of a family by month and for the period', () => {
    const amounts = cfbcAmountsOf('7 782,36 $', [
      ["Montant mensuel d'allocation canadienne pour enfants", '648,53 $'],
      ['Montant mensuel de la prestation ontarienne pour enfants', '0,81 $'],
    ]);
    const of = (key: string) => amounts.find((amount) => amount.key === key)?.amount;
    assert.equal(of('child-benefit-monthly'), 648.53);
    assert.equal(of('child-benefit'), 7782.36);
    assert.equal(of('ontario-child-benefit'), 9.72);
  });

  test('refuses a row it does not know, a benefit the reading would leave out', () => {
    assert.throws(() => cfbcAmountsOf('10,00 $', [['Montant mensuel du crédit pour les coûts d’énergie dans le Nord de l’Ontario', '10,00 $']]), /a row the flow does not read/);
  });
});

describe('a flow', { concurrency: 3 }, () => {
  test('cra-pdoc pays the salary in ten pays and replays the year to date, the contributions stopping at their maximums', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-pdoc', '--case', ottawa(250000), '--url', `${baseUrl}/pdoc/beta/entry`, '--id', '2026-11-24-test-cdrp', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-cdrp');
    assert.deepEqual(await entries(dir), ['amounts.json', 'meta.json', 'screenshot.png', 'text.txt']);
    const text = await readFile(join(dir, 'text.txt'), 'utf8');
    const pages = text.split('\f\n');
    assert.equal(pages.length, PERIODS);
    assert.match(pages[0]!, /Gains ouvrant droit à pension\t0,00\t25 000,00/);
    assert.match(pages[9]!, /Cotisations au RPC\t4 230,45\t4 230,45\t\(Maximum\)/);

    const meta = await readJson<CaptureMeta>(join(dir, 'meta.json'));
    assert.equal(meta.kind, 'html');
    assert.equal(meta.finalUrl, `${baseUrl}/pdoc/beta/results`);
    assert.equal(meta.textSha256, createHash('sha256').update(await readFile(join(dir, 'text.txt'))).digest('hex'));
    assert.deepEqual(meta.files, { screenshot: 'screenshot.png', text: 'text.txt', amounts: 'amounts.json' });
    assert.deepEqual(meta.flow, {
      name: 'cra-pdoc',
      // A case of the repository is named by its path from the root, as the case files name each other.
      case: 'data/reference-cases/2026/ottawa-single-250000.json',
      inputs: { year: '2026', province: 'ONTARIO', periods: '10', salaryPerPeriod: '25000.00', claimCode: 'CLAIM_CODE_1' },
      pages: PERIODS,
    });
    assert.equal(pngSize(await readFile(join(dir, 'screenshot.png'))).width, 1280);

    const amounts = await readJson<FlowAmounts>(join(dir, 'amounts.json'));
    assert.equal(amounts.flow, 'cra-pdoc');
    // The stand-in withholds 10 % and 5 % of each pay once the claim codes are chosen.
    assert.equal(amountOf(amounts, 'federal-tax'), 25000);
    assert.equal(amountOf(amounts, 'provincial-tax'), 12500);
    assert.equal(amountOf(amounts, 'pension'), 4230.45);
    assert.equal(amountOf(amounts, 'second-pension'), 416);
    assert.equal(amountOf(amounts, 'ei'), 1123.07);
    assert.equal(amountOf(amounts, 'pensionable-earnings'), 85000);
    assert.equal(amountOf(amounts, 'insurable-earnings'), 68900);
  });

  test('cra-pdoc calculates a pay in Quebec without provincial tax', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-pdoc', '--case', gatineau(30000), '--url', `${baseUrl}/pdoc/beta/entry`, '--id', '2026-11-24-test-cdrp-qc', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-24-test-cdrp-qc', 'amounts.json'));
    assert.equal(amounts.inputs['province'], 'QUEBEC');
    assert.equal(amountOf(amounts, 'federal-tax'), 3000);
    assert.equal(amountOf(amounts, 'provincial-tax'), 0);
    assert.equal(amountOf(amounts, 'pension'), sum(Array.from({ length: PERIODS }, () => Math.round((3000 - 350) * 0.0595 * 100) / 100)));
    assert.equal(amountOf(amounts, 'second-pension'), 0);
  });

  test('cra-pdoc takes the province of employment from the workplace of the case, not from its side', async () => {
    const capturesDir = await newCapturesDir();
    const toOttawa = await runCapture([
      '--flow', 'cra-pdoc', '--case', gatineauCommuter(30000), '--url', `${baseUrl}/pdoc/beta/entry`, '--id', '2026-11-25-test-cdrp-to-ottawa', '--captures-dir', capturesDir,
    ]);
    const toGatineau = await runCapture([
      '--flow', 'cra-pdoc', '--case', ottawaCommuter(30000), '--url', `${baseUrl}/pdoc/beta/entry`, '--id', '2026-11-25-test-cdrp-to-gatineau', '--captures-dir', capturesDir,
    ]);

    assert.equal(toOttawa.code, 0, toOttawa.stderr);
    assert.equal(toGatineau.code, 0, toGatineau.stderr);
    const ontario = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-cdrp-to-ottawa', 'amounts.json'));
    const quebecPay = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-cdrp-to-gatineau', 'amounts.json'));
    assert.equal(ontario.case, 'data/reference-cases/2026/gatineau-commuter-30000.json');
    assert.equal(ontario.inputs['province'], 'ONTARIO');
    assert.ok(amountOf(ontario, 'provincial-tax')! > 0);
    assert.equal(quebecPay.case, 'data/reference-cases/2026/ottawa-commuter-30000.json');
    assert.equal(quebecPay.inputs['province'], 'QUEBEC');
    assert.equal(amountOf(quebecPay, 'provincial-tax'), 0);
  });

  test('cra-pdoc enters the adult of a couple that --adult chooses, and records it in meta.json and amounts.json', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-pdoc', '--case', couple('ottawa', 125000, 12000), '--adult', '2', '--url', `${baseUrl}/pdoc/beta/entry`, '--id', '2026-11-25-test-cdrp-adult-2', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    assert.match(run.stdout, /case data\/reference-cases\/2026\/ottawa-couple-125000-12000\.json, adult 2,/);
    const dir = join(capturesDir, '2026-11-25-test-cdrp-adult-2');
    const meta = await readJson<CaptureMeta>(join(dir, 'meta.json'));
    assert.equal(meta.flow?.adult, 2);
    assert.equal(meta.flow?.inputs['salaryPerPeriod'], '1200.00');
    const amounts = await readJson<FlowAmounts>(join(dir, 'amounts.json'));
    assert.equal(amounts.adult, 2);
    assert.equal(amountOf(amounts, 'federal-tax'), 1200);
    assert.equal(amountOf(amounts, 'insurable-earnings'), 12000);
  });

  test('finances-quebec-revenu-disponible enters a couple, the income of each adult in its column, and reads the household', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'finances-quebec-revenu-disponible', '--case', couple('gatineau', 125000, 12000), '--url', `${baseUrl}/quebec.html`, '--id', '2026-11-25-test-rd-couple', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-25-test-rd-couple');
    const meta = await readJson<CaptureMeta>(join(dir, 'meta.json'));
    assert.equal(meta.flow?.adult, undefined);
    const amounts = await readJson<FlowAmounts>(join(dir, 'amounts.json'));
    assert.deepEqual(amounts.inputs, { year: '2026', situation: 'Couple', income: '125000', age: '40', income2: '12000', age2: '40', children: 'Aucun enfant' });
    assert.equal(amountOf(amounts, 'quebec-income-tax'), -13700);
    assert.equal(amountOf(amounts, 'quebec-solidarity'), null);
    assert.equal(amounts.amounts.length, 29);
  });

  test('taxtips-ontario enters a couple, adult 2 as the spouse, and reads the lines of each with its spouse amount', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'taxtips-ontario', '--case', couple('ottawa', 85000, 0), '--url', `${baseUrl}/taxtips.html`, '--id', '2026-11-25-test-taxtips-couple', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-taxtips-couple', 'amounts.json'));
    assert.deepEqual(amounts.inputs, {
      province: 'ON', year: '2026', birthYear: '1986', workersBenefit: 'N', employmentIncome: '85000', single: 'N', spouseBirthYear: '1986', spouseWorkersBenefit: 'N', spouseEmploymentIncome: '0',
    });
    assert.equal(amountOf(amounts, 'federal-net-tax'), 8500);
    assert.equal(amountOf(amounts, 'federal-spouse-amount'), 16452);
    assert.equal(amountOf(amounts, 'ontario-spouse-amount'), 12132);
    assert.equal(amountOf(amounts, 'federal-spouse-transfer'), 0);
    assert.equal(amountOf(amounts, 'spouse-federal-net-tax'), 0);
    assert.equal(amountOf(amounts, 'spouse-federal-spouse-amount'), 0);
    assert.equal(amountOf(amounts, 'spouse-cpp-enhanced-deduction'), 0);
    assert.equal(amountOf(amounts, 'spouse-ontario-tax'), 500);
    assert.equal(amounts.amounts.length, 2 * (28 + 4));
  });

  test('finances-quebec-revenu-disponible enters a person living alone and reads the column 2026, a dash read as none', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'finances-quebec-revenu-disponible', '--case', gatineau(55000), '--url', `${baseUrl}/quebec.html`, '--id', '2026-11-24-test-rd', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-rd');
    const text = await readFile(join(dir, 'text.txt'), 'utf8');
    // The amounts are read-only fields, written in the text as their values; the blocks of detail are open.
    assert.match(text, /Personne vivant seule/);
    // The column of 2026 is the second, after that of 2025 (nine tenths of each amount in the page of the tests).
    assert.match(text, /Impôt sur le revenu des particuliers\s+−4 950\s+−5 500/);
    assert.match(text, /Régime d’assurance médicaments du Québec\s+―/);
    const amounts = await readJson<FlowAmounts>(join(dir, 'amounts.json'));
    assert.deepEqual(amounts.inputs, { year: '2026', situation: 'Personne vivant seule', income: '55000', age: '40' });
    assert.equal(amountOf(amounts, 'quebec-income-tax'), -5500);
    assert.equal(amountOf(amounts, 'federal-income-tax'), -3850);
    assert.equal(amountOf(amounts, 'quebec-solidarity'), 500);
    assert.equal(amountOf(amounts, 'qpp'), -3245);
    assert.equal(amountOf(amounts, 'drug-insurance'), null);
    assert.equal(amountOf(amounts, 'disposable-income'), 55000 * 0.83 - 3000 + 40);
    assert.equal(amounts.amounts.length, 29);
  });

  test('taxtips-ontario enters an employment income of Ontario in 2026 and reads each line by its row and column', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'taxtips-ontario', '--case', ottawa(85000), '--url', `${baseUrl}/taxtips.html`, '--id', '2026-11-24-test-taxtips', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-taxtips');
    const amounts = await readJson<FlowAmounts>(join(dir, 'amounts.json'));
    assert.deepEqual(amounts.inputs, { province: 'ON', year: '2026', birthYear: '1986', workersBenefit: 'N', employmentIncome: '85000' });
    assert.equal(amountOf(amounts, 'federal-net-tax'), 8500);
    assert.equal(amountOf(amounts, 'ontario-tax'), 4750);
    assert.equal(amountOf(amounts, 'federal-tax-before-credits'), 11900);
    assert.equal(amountOf(amounts, 'ontario-tax-before-credits'), 4293);
    assert.equal(amountOf(amounts, 'federal-canada-employment-amount'), 1501);
    assert.equal(amountOf(amounts, 'ontario-lift-credit'), -100);
    assert.equal(amountOf(amounts, 'ontario-surtax'), 0);
    assert.equal(amountOf(amounts, 'cpp-enhanced-deduction'), -850);
    assert.equal(amounts.amounts.length, 28);
    assert.match(await readFile(join(dir, 'text.txt'), 'utf8'), /Fed Line 42000 Net federal tax\s+8,500/);
  });

  test('cra-cfbc enters a resident of Ontario, its net income, its working income and its rent, and reads the summary', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-cfbc', '--case', ottawa(30000), '--url', `${baseUrl}/cfbc.html`, '--id', '2026-11-25-test-cfbc', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-25-test-cfbc');
    const amounts = await readJson<FlowAmounts>(join(dir, 'amounts.json'));
    assert.deepEqual(amounts.inputs, {
      taxYear: '2025', province: 'ON', maritalStatus: 'SINGLE', children: '0', birthDate: '1986-01-01', netIncome: '29735', workingIncome: '30000',
      rent: '18000', propertyTaxes: '0', northernOntario: 'false', studentResidence: 'false',
    });
    assert.equal(amountOf(amounts, 'groceries-quarterly'), 297.35);
    assert.equal(amountOf(amounts, 'groceries'), 1189.4);
    assert.equal(amountOf(amounts, 'energy-property-monthly'), 18);
    assert.equal(amountOf(amounts, 'energy-property'), 216);
    assert.equal(amountOf(amounts, 'sales-tax'), 120);
    assert.equal(amountOf(amounts, 'trillium'), 336);
    assert.equal(amountOf(amounts, 'workers-advance'), 300);
    assert.equal(amountOf(amounts, 'total'), 1189.4 + 336 + 300);
    assert.equal(amounts.amounts.length, 15);
    const text = await readFile(join(dir, 'text.txt'), 'utf8');
    assert.match(text, /Estimé des prestations/);
    assert.match(text, /Date de naissance\s+1986-01-01/);
  });

  test('cra-cfbc enters an owner without rent, its property tax of the year rounded to the dollar', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-cfbc', '--case', family('ottawa', 'owner-single-55000'), '--url', `${baseUrl}/cfbc.html`, '--id', '2026-11-30-test-cfbc-owner', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-30-test-cfbc-owner', 'amounts.json'));
    assert.deepEqual(amounts.inputs, {
      taxYear: '2025', province: 'ON', maritalStatus: 'SINGLE', children: '0', birthDate: '1986-01-01', netIncome: '54485', workingIncome: '55000',
      rent: '0', propertyTaxes: '3081', northernOntario: 'false', studentResidence: 'false',
    });
  });

  test('cra-cfbc enters a couple, the net income and the working income of each adult, and reads a summary without rows as none', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-cfbc', '--case', couple('ottawa', 55000, 55000), '--url', `${baseUrl}/cfbc.html`, '--id', '2026-11-25-test-cfbc-couple', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-cfbc-couple', 'amounts.json'));
    assert.deepEqual(amounts.inputs, {
      taxYear: '2025', province: 'ON', maritalStatus: 'MARRIED', children: '0', birthDate: '1986-01-01', spouseBirthDate: '1986-01-01',
      netIncome: '54485', spouseNetIncome: '54485', workingIncome: '55000', spouseWorkingIncome: '55000', rent: '18000', propertyTaxes: '0',
      northernOntario: 'false', studentResidence: 'false',
    });
    assert.equal(amountOf(amounts, 'total'), 0);
    for (const key of ['groceries', 'trillium', 'energy-property', 'sales-tax', 'workers-advance']) {
      assert.equal(amountOf(amounts, key), null);
    }
  });

  test('finances-quebec-revenu-disponible enters a parent alone, its child, the fees of its subsidized place and its type', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'finances-quebec-revenu-disponible', '--case', family('gatineau', 'single-parent-55000'), '--url', `${baseUrl}/quebec.html`, '--id', '2026-11-25-test-rd-parent', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-rd-parent', 'amounts.json'));
    // The fees of the subsidized place are the line childcare.fees of the case (2 518,65 $), rounded to the dollar.
    assert.deepEqual(amounts.inputs, {
      year: '2026', situation: 'Famille monoparentale', income: '55000', age: '40', children: 'Un enfant', childAge1: '3', childcareFees1: '2519', childcareType1: 'Subventionné',
    });
    assert.equal(amountOf(amounts, 'childcare-fees'), -2519);
    assert.equal(amountOf(amounts, 'quebec-childcare'), 0);
    assert.equal(amountOf(amounts, 'federal-child-benefit'), 1000);
    assert.equal(amounts.amounts.length, 29);
  });

  test('finances-quebec-revenu-disponible enters the places that are not subsidized at their daily rate, at most 15 000 $ a child', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'finances-quebec-revenu-disponible', '--case', family('gatineau', 'family-unsubsidized-85000-55000'), '--url', `${baseUrl}/quebec.html`, '--id', '2026-11-25-test-rd-family', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-rd-family', 'amounts.json'));
    // 64 $ × 261 days = 16 704 $, entered as the maximum of the calculator; 54 $ × 261 days = 14 094 $.
    assert.deepEqual(amounts.inputs, {
      year: '2026', situation: 'Couple', income: '85000', age: '40', income2: '55000', age2: '40', children: 'Deux enfants',
      childAge1: '1', childcareFees1: '15000', childcareType1: 'Non subventionné', childAge2: '3', childcareFees2: '14094', childcareType2: 'Non subventionné',
    });
    assert.equal(amountOf(amounts, 'childcare-fees'), -29094);
    assert.equal(amountOf(amounts, 'quebec-childcare'), Math.round(29094 * 0.67));
  });

  test('taxtips-ontario enters a parent alone, its child as an eligible dependant and its childcare deduction, and reads them', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'taxtips-ontario', '--case', family('ottawa', 'single-parent-55000'), '--url', `${baseUrl}/taxtips.html`, '--id', '2026-11-25-test-taxtips-parent', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-taxtips-parent', 'amounts.json'));
    assert.deepEqual(amounts.inputs, {
      province: 'ON', year: '2026', birthYear: '1986', workersBenefit: 'N', employmentIncome: '55000', dependants: 'Y', childrenAged6OrLess: '1',
      childrenAged7To16: '0', childrenAged17: '0', eligibleDependant: 'Y', eligibleDependantAge: '3', eligibleDependantNetIncome: '0', childcareDeduction: '5742',
    });
    assert.equal(amountOf(amounts, 'childcare-deduction'), -5742);
    assert.equal(amountOf(amounts, 'ontario-care-credit'), -2871);
    assert.equal(amountOf(amounts, 'federal-eligible-dependant-amount'), 16452);
    assert.equal(amountOf(amounts, 'ontario-eligible-dependant-amount'), 11029);
    assert.equal(amounts.amounts.length, 28 + 2 + 2);
  });

  test('taxtips-ontario enters the childcare deduction of the spouse who claims it, and reads the lines of a family for each adult', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'taxtips-ontario', '--case', family('ottawa', 'family-subsidized-85000-55000'), '--url', `${baseUrl}/taxtips.html`, '--id', '2026-11-25-test-taxtips-family', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-taxtips-family', 'amounts.json'));
    assert.equal(amounts.inputs['spouseChildcareDeduction'], '11484');
    assert.equal(amounts.inputs['childcareDeduction'], undefined);
    assert.equal(amounts.inputs['eligibleDependant'], undefined);
    assert.equal(amountOf(amounts, 'childcare-deduction'), 0);
    assert.equal(amountOf(amounts, 'spouse-childcare-deduction'), -11484);
    assert.equal(amountOf(amounts, 'spouse-ontario-care-credit'), -5742);
    assert.equal(amounts.amounts.length, 2 * (28 + 4 + 2));
  });

  test('cra-cfbc adds each child of a family, born on January 1 of the year of its age, and reads the child benefits', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-cfbc', '--case', family('ottawa', 'family-school-age-125000-0'), '--url', `${baseUrl}/cfbc.html`, '--id', '2026-11-25-test-cfbc-family', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readJson<FlowAmounts>(join(capturesDir, '2026-11-25-test-cfbc-family', 'amounts.json'));
    assert.deepEqual(amounts.inputs, {
      taxYear: '2025', province: 'ON', maritalStatus: 'MARRIED', children: '2', birthDate: '1986-01-01', child1BirthDate: '2016-01-01', child2BirthDate: '2012-01-01',
      spouseBirthDate: '1986-01-01', netIncome: '123873', spouseNetIncome: '0', workingIncome: '125000', spouseWorkingIncome: '0', rent: '18000', propertyTaxes: '0',
      northernOntario: 'false', studentResidence: 'false',
    });
    assert.equal(amountOf(amounts, 'child-benefit-monthly'), 800);
    assert.equal(amountOf(amounts, 'child-benefit'), 9600);
    assert.equal(amountOf(amounts, 'ontario-child-benefit'), 2400);
    assert.equal(amountOf(amounts, 'groceries'), null);
    assert.equal(amountOf(amounts, 'total'), 12000);
  });

  test('that the page does not support fails, and writes nothing', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'taxtips-ontario', '--case', ottawa(85000), '--url', `${baseUrl}/quebec.html`, '--id', '2026-11-24-test-wrong-page', '--timeout', '20', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 1);
    assert.match(run.stderr, /capture failed \((navigation-failed|timeout)\)/);
    assert.deepEqual(await entries(capturesDir), []);
  });
});

describe('the arguments of a flow', { concurrency: 3 }, () => {
  const refusals: [string, string[], RegExp][] = [
    ['--flow without --case', ['--flow', 'cra-pdoc', '--id', '2026-11-24-test-x'], /--flow and --case go together/],
    ['--case without --flow', ['--case', ottawa(30000), '--url', 'https://example.org/', '--id', '2026-11-24-test-x'], /--flow and --case go together/],
    ['an unknown flow', ['--flow', 'wealthsimple', '--case', ottawa(30000), '--id', '2026-11-24-test-x'], /Unknown flow "wealthsimple"/],
    ['a case that does not exist', ['--flow', 'cra-pdoc', '--case', ottawa(31000), '--id', '2026-11-24-test-x'], /Cannot read the case/],
    ['a case of Gatineau for the calculator of Ontario', ['--flow', 'taxtips-ontario', '--case', gatineau(30000), '--id', '2026-11-24-test-x'], /covers a resident of Ontario/],
    ['a case of Ottawa for the calculator of Quebec', ['--flow', 'finances-quebec-revenu-disponible', '--case', ottawa(30000), '--id', '2026-11-24-test-x'], /covers a person living alone, a parent alone or a couple in Quebec/],
    ['a commuter of Gatineau for the calculator of Ontario', ['--flow', 'taxtips-ontario', '--case', gatineauCommuter(30000), '--id', '2026-11-25-test-x'], /covers a resident of Ontario/],
    ['a resident of Ottawa who works in Gatineau for the calculator of Quebec', ['--flow', 'finances-quebec-revenu-disponible', '--case', ottawaCommuter(30000), '--id', '2026-11-25-test-x'], /covers a person living alone, a parent alone or a couple in Quebec/],
    ['a case of Gatineau for the benefits calculator of Ontario', ['--flow', 'cra-cfbc', '--case', gatineau(30000), '--id', '2026-11-25-test-x'], /covers a resident of Ontario/],
    ['--adult for the benefits calculator, which enters the whole household', ['--flow', 'cra-cfbc', '--case', couple('ottawa', 85000, 0), '--adult', '1', '--id', '2026-11-25-test-x'], /--adult does not apply/],
    ['--adult without --flow', ['--adult', '1', '--url', 'https://example.org/', '--id', '2026-11-25-test-x'], /--adult goes with --flow/],
    ['--adult that is not a number', ['--flow', 'cra-pdoc', '--case', couple('ottawa', 85000, 0), '--adult', 'first', '--id', '2026-11-25-test-x'], /--adult must be a positive integer/],
    ['a couple without --adult for the payroll calculator', ['--flow', 'cra-pdoc', '--case', couple('ottawa', 85000, 0), '--id', '2026-11-25-test-x'], /give --adult 1 or --adult 2/],
    ['an adult a couple does not have', ['--flow', 'cra-pdoc', '--case', couple('ottawa', 85000, 0), '--adult', '3', '--id', '2026-11-25-test-x'], /--adult 3 is not an adult/],
    ['an adult without employment income for the payroll calculator', ['--flow', 'cra-pdoc', '--case', couple('ottawa', 85000, 0), '--adult', '2', '--id', '2026-11-25-test-x'], /has no employment income/],
    ['--adult for a single person', ['--flow', 'cra-pdoc', '--case', ottawa(30000), '--adult', '1', '--id', '2026-11-25-test-x'], /has one adult/],
    ['--adult for a calculator that enters the whole household', ['--flow', 'taxtips-ontario', '--case', couple('ottawa', 85000, 0), '--adult', '1', '--id', '2026-11-25-test-x'], /--adult does not apply/],
    ['a flow with a selector', ['--flow', 'cra-pdoc', '--case', ottawa(30000), '--selector', 'main', '--id', '2026-11-24-test-x'], /do not apply to a flow/],
    ['a flow with open details', ['--flow', 'cra-pdoc', '--case', ottawa(30000), '--open-details', '--id', '2026-11-24-test-x'], /do not apply to a flow/],
    ['a flow with a file', ['--flow', 'cra-pdoc', '--case', ottawa(30000), '--file', 'guide.pdf', '--url', 'https://example.org/', '--id', '2026-11-24-test-x'], /give one of them/],
  ];
  for (const [name, args, message] of refusals) {
    test(`${name} is refused with exit code 2, before any page opens`, async () => {
      const capturesDir = await newCapturesDir();
      const run = await runCapture([...args, '--captures-dir', capturesDir]);

      assert.equal(run.code, 2, run.stderr);
      assert.match(run.stderr, message);
      assert.deepEqual(await entries(capturesDir), []);
    });
  }

  test('a flow knows the official URL of its calculator, and the inputs of each case', () => {
    assert.equal(quebec.url, 'https://www.finances.gouv.qc.ca/ministere/outils_services/outils_calcul/revenu_disponible/outil_revenu.asp');
    assert.equal(taxtips.url, 'https://www.taxtips.ca/calculators/canadian-tax/canadian-tax-calculator.htm');
    assert.equal(cfbc.url, 'https://www.canada.ca/fr/agence-revenu/services/prestations-enfants-familles/calculateur-prestations-enfants-familles.html');
    assert.deepEqual(taxtips.inputsOf(readCase(ottawa(125000))), { province: 'ON', year: '2026', birthYear: '1986', workersBenefit: 'N', employmentIncome: '125000' });
  });

  test('a calculator that asks no workplace enters a commuter as the single person of the same side and income', () => {
    for (const income of [30000, 55000, 85000, 125000, 250000]) {
      assert.deepEqual(quebec.inputsOf(readCase(gatineauCommuter(income))), quebec.inputsOf(readCase(gatineau(income))));
      assert.deepEqual(taxtips.inputsOf(readCase(ottawaCommuter(income))), taxtips.inputsOf(readCase(ottawa(income))));
      assert.deepEqual(cfbc.inputsOf(readCase(ottawaCommuter(income))), cfbc.inputsOf(readCase(ottawa(income))));
    }
  });

  test('a calculator that asks no workplace enters the couple who works on both sides as the couple of the same side and incomes', () => {
    for (const side of ['ottawa', 'gatineau']) {
      for (const flow of side === 'ottawa' ? [taxtips, cfbc] : [quebec]) {
        const commuters = readCase(join(CASES, `${side}-commuter-couple-85000-55000.json`));
        assert.deepEqual(flow.inputsOf(commuters), flow.inputsOf({ ...commuters, adults: commuters.adults.map((adult) => ({ ...adult, workplace: side })) }));
      }
    }
  });

  test('a family gives its children, their age and their childcare, to the flows that read the case', () => {
    assert.deepEqual(readCase(family('gatineau', 'family-unsubsidized-85000-55000')).children, [
      { age: 1, childcare: { daysPerWeek: 5, subsidized: false, dailyRate: 64 } },
      { age: 3, childcare: { daysPerWeek: 5, subsidized: false, dailyRate: 54 } },
    ]);
    assert.deepEqual(readCase(family('ottawa', 'family-school-age-125000-0')).children, [
      { age: 10, childcare: null },
      { age: 14, childcare: null },
    ]);
  });

  test('an adult without employment income has no workplace in the case that the flows read', () => {
    const household = readCase(couple('gatineau', 85000, 0));
    assert.deepEqual(household.adults, [
      { age: 'under-65', employmentIncome: 85000, workplace: 'gatineau' },
      { age: 'under-65', employmentIncome: 0, workplace: null },
    ]);
    assert.equal(household.livesAlone, false);
  });
});
