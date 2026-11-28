import assert from 'node:assert/strict';
import { mkdtemp, readFile, writeFile } from 'node:fs/promises';
import type { Server } from 'node:http';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { after, before, describe, test } from 'node:test';
import type { FlowAmounts } from '../src/capture.ts';
import { CaptureError } from '../src/errors.ts';
import { readCase, requireOfferedYear, weekdaysOf } from '../src/flow.ts';
import { childcareFeesOf, columnOf } from '../flows/finances-quebec-revenu-disponible.ts';
import { entries, newCapturesDir, runCapture, startServer, stopServer } from './fixtures.ts';

// Task 5.1: each flow enters the year of its case, and a calculator that does not offer that year fails the reading rather than reading
// another year. The cases of another year are copies of the cases of 2026 in a folder of their own, their year changed: the tests write
// nothing in data/.

const CASES = fileURLToPath(new URL('../../../data/reference-cases/2026/', import.meta.url));

/** A copy of the case `name` of 2026 as a case of `year`, in a temporary folder. */
async function caseOf(year: number, name: string): Promise<string> {
  const json = JSON.parse(await readFile(join(CASES, `${name}.json`), 'utf8')) as { year: number };
  json.year = year;
  const path = join(await mkdtemp(join(tmpdir(), 'capture-case-')), `${name}.json`);
  await writeFile(path, JSON.stringify(json));
  return path;
}

const readAmounts = async (dir: string) => JSON.parse(await readFile(join(dir, 'amounts.json'), 'utf8')) as FlowAmounts;
const amountOf = (amounts: FlowAmounts, key: string) => amounts.amounts.find((amount) => amount.key === key);

let server: Server;
let baseUrl: string;

before(async () => {
  ({ server, baseUrl } = await startServer());
});

after(async () => {
  await stopServer(server);
});

describe('the year a calculator offers', () => {
  test('a year among those offered passes, the labels of a list left aside', () => {
    assert.doesNotThrow(() => requireOfferedYear('cra-pdoc', '2026', ['', 'Année', '2026', '2025', '2024']));
  });

  test('a year the calculator does not offer fails with year-not-offered, naming the years it offers', () => {
    assert.throws(
      () => requireOfferedYear('cra-pdoc', '2027', ['', 'Année', '2026', '2025']),
      (error: unknown) =>
        error instanceof CaptureError &&
        error.kind === 'year-not-offered' &&
        /offers the years 2026, 2025, and not 2027: the flow reads the year of the case, never another one/.test(error.message),
    );
    assert.throws(() => requireOfferedYear('cra-cfbc', '2026', ['2025', '2024'], 'base year'), /offers the base years 2025, 2024, and not 2026/);
    assert.throws(() => requireOfferedYear('taxtips-ontario', '2027', []), /offers no year, and not 2027/);
  });

  test('the weekdays of a year, the days of a place five days a week', () => {
    assert.equal(weekdaysOf(2024), 262);
    assert.equal(weekdaysOf(2026), 261);
    assert.equal(weekdaysOf(2027), 261);
    assert.equal(weekdaysOf(2028), 260);
  });

  test('the fees of a place not subsidized count the weekdays of the year of the case', async () => {
    // 54 $ a day, five days a week: 261 days in 2026 and in 2027, 260 in 2028.
    const fees = async (year: number) => childcareFeesOf(readCase(await caseOf(year, 'gatineau-family-unsubsidized-85000-55000')));
    assert.deepEqual(await fees(2026), [15000, 54 * 261]);
    assert.deepEqual(await fees(2028), [15000, 54 * 260]);
  });

  test('the disposable income calculator: the column of each of the two years of its title, and no other year', () => {
    const title = 'Ministère des Finances\nCalcul de votre revenu disponible\n2026 et 2027\nVotre situation familiale';
    assert.equal(columnOf('2027', title), 'new');
    assert.equal(columnOf('2026', title), 'old');
    assert.throws(() => columnOf('2028', title), /offers the years 2026, 2027, and not 2028/);
    assert.throws(() => columnOf('2026', 'Calcul de votre revenu disponible'), /No years « <année> et <année> »/);
  });
});

describe('a flow on a case of another year', { concurrency: 4 }, () => {
  const refusals: [string, string, string, RegExp][] = [
    ['cra-pdoc', 'ottawa-single-30000', '/pdoc/beta/entry', /offers the years 2026, 2025, and not 2027/],
    ['taxtips-ontario', 'ottawa-single-85000', '/taxtips.html', /offers the years 2025, 2026, and not 2027/],
    ['cra-cfbc', 'ottawa-single-30000', '/cfbc.html', /offers the base years 2025, 2024, and not 2026/],
    ['finances-quebec-revenu-disponible', 'gatineau-single-55000', '/quebec.html', /offers the years 2025, 2026, and not 2027/],
  ];
  for (const [flow, name, path, message] of refusals) {
    test(`${flow} fails a case of 2027 that its calculator does not offer yet, and writes nothing`, async () => {
      const capturesDir = await newCapturesDir();
      const run = await runCapture(['--flow', flow, '--case', await caseOf(2027, name), '--url', `${baseUrl}${path}`, '--id', '2026-11-28-test-year', '--captures-dir', capturesDir]);

      assert.equal(run.code, 1, run.stderr);
      assert.match(run.stderr, /capture failed \(year-not-offered\)/);
      assert.match(run.stderr, message);
      assert.deepEqual(await entries(capturesDir), []);
    });
  }

  test('cra-pdoc pays the ten pays of 2027 once the calculator offers it', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-pdoc', '--case', await caseOf(2027, 'ottawa-single-30000'), '--url', `${baseUrl}/pdoc/beta/entry?years=2027,2026`, '--id', '2026-11-28-test-cdrp-2027', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readAmounts(join(capturesDir, '2026-11-28-test-cdrp-2027'));
    assert.equal(amounts.inputs['year'], '2027');
    assert.equal(amountOf(amounts, 'federal-tax')?.amount, 3000);
  });

  test('taxtips-ontario chooses the tax year 2027 and a birth year forty years before', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'taxtips-ontario', '--case', await caseOf(2027, 'ottawa-single-85000'), '--url', `${baseUrl}/taxtips.html?years=2026,2027`, '--id', '2026-11-28-test-taxtips-2027', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readAmounts(join(capturesDir, '2026-11-28-test-taxtips-2027'));
    assert.deepEqual(amounts.inputs, { province: 'ON', year: '2027', birthYear: '1987', workersBenefit: 'N', employmentIncome: '85000' });
    // The page of the tests computes only for the newer of its years: a reading of another year would give no tax.
    assert.equal(amountOf(amounts, 'federal-net-tax')?.amount, 8500);
  });

  test('cra-cfbc chooses the base year 2026 for a case of 2027, and the birth dates of 2027', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'cra-cfbc', '--case', await caseOf(2027, 'ottawa-family-school-age-125000-0'), '--url', `${baseUrl}/cfbc.html?years=2026,2025`, '--id', '2026-11-28-test-cfbc-2027', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readAmounts(join(capturesDir, '2026-11-28-test-cfbc-2027'));
    assert.equal(amounts.inputs['taxYear'], '2026');
    assert.equal(amounts.inputs['birthDate'], '1987-01-01');
    assert.equal(amounts.inputs['child1BirthDate'], '2017-01-01');
    const text = await readFile(join(capturesDir, '2026-11-28-test-cfbc-2027', 'text.txt'), 'utf8');
    assert.match(text, /Année\s+2026/);
  });

  test('finances-quebec-revenu-disponible reads the newer column for a case of its newer year', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'finances-quebec-revenu-disponible', '--case', await caseOf(2027, 'gatineau-single-55000'), '--url', `${baseUrl}/quebec.html?years=2026,2027`, '--id', '2026-11-28-test-rd-2027', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readAmounts(join(capturesDir, '2026-11-28-test-rd-2027'));
    assert.equal(amounts.inputs['year'], '2027');
    assert.deepEqual(amountOf(amounts, 'quebec-income-tax'), { key: 'quebec-income-tax', label: 'Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2027', amount: -5500 });
  });

  test('finances-quebec-revenu-disponible reads the older column for a case of its older year', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--flow', 'finances-quebec-revenu-disponible', '--case', join(CASES, 'gatineau-single-55000.json'), '--url', `${baseUrl}/quebec.html?years=2026,2027`, '--id', '2026-11-28-test-rd-older', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const amounts = await readAmounts(join(capturesDir, '2026-11-28-test-rd-older'));
    // The older column of the page of the tests shows nine tenths of each amount.
    assert.deepEqual(amountOf(amounts, 'quebec-income-tax'), { key: 'quebec-income-tax', label: 'Régime fiscal du Québec : Impôt sur le revenu des particuliers, 2026', amount: -4950 });
    assert.equal(amountOf(amounts, 'quebec-solidarity')?.amount, 450);
  });
});
