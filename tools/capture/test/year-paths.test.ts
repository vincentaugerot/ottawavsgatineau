import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { cp, mkdir, mkdtemp, readFile, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { describe, test } from 'node:test';
import { pointPaths, valuePaths } from '../src/year-paths.ts';
import type { Run } from './fixtures.ts';

const ROOT = fileURLToPath(new URL('../../../', import.meta.url));
const CLI = fileURLToPath(new URL('../src/year-paths-cli.ts', import.meta.url));

/** Runs the command line from the root of the repository, as a data task does. */
async function runYearPaths(args: readonly string[]): Promise<Run> {
  const child = spawn(process.execPath, [CLI, ...args], { cwd: ROOT, stdio: ['ignore', 'pipe', 'pipe'], env: { ...process.env, INIT_CWD: ROOT } });
  let stdout = '';
  let stderr = '';
  child.stdout.setEncoding('utf8').on('data', (chunk: string) => (stdout += chunk));
  child.stderr.setEncoding('utf8').on('data', (chunk: string) => (stderr += chunk));
  const [code] = (await once(child, 'close')) as [number | null];
  return { code, stdout, stderr };
}

const cited = (value: number) => ({ value, citation: { source: 's', quote: String(value), capture: '2026-11-28-x' } });

/** A data file of `year` with two brackets, a credit and, unless `change` says otherwise, the same shape every year. */
function incomeTax(year: number, change: (json: Record<string, unknown>) => void = () => {}): Record<string, unknown> {
  const json: Record<string, unknown> = {
    year,
    jurisdiction: 'federal',
    subject: 'income-tax',
    brackets: [{ upTo: cited(58523), rate: cited(0.14) }, { rate: cited(0.33) }],
    credits: { basicPersonalAmount: { maximum: cited(16452), minimum: cited(14829) } },
  };
  change(json);
  return json;
}

const points = (year: number, change: (points: Record<string, unknown>[]) => void = () => {}) => {
  const list: Record<string, unknown>[] = [
    { id: 'school-language', title: 'La langue de l’école', ottawa: { rule: 'r', citations: [] }, gatineau: { rule: 'r', citations: [] }, newcomer: 'n' },
    { id: 'bridges', title: 'Les ponts', bothSides: { rule: 'r', citations: [] }, newcomer: 'n' },
  ];
  change(list);
  return { year, points: list };
};

/** A data folder with the files of each year, `<jurisdiction>/<subject>` or `beyond-money` for the points. */
async function dataDir(files: Record<number, Record<string, unknown>>): Promise<string> {
  const root = await mkdtemp(join(tmpdir(), 'year-paths-'));
  for (const [year, byName] of Object.entries(files)) {
    for (const [name, json] of Object.entries(byName)) {
      const path = name === 'beyond-money' ? join(root, 'beyond-money', `${year}.json`) : join(root, year, `${name}.json`);
      await mkdir(dirname(path), { recursive: true });
      await writeFile(path, JSON.stringify(json));
    }
  }
  return root;
}

describe('the paths of a file', () => {
  test('a data file: the path of each cited value, never into its citation, without the header', () => {
    assert.deepEqual(valuePaths(incomeTax(2026)), [
      '$.brackets[0].upTo',
      '$.brackets[0].rate',
      '$.brackets[1].rate',
      '$.credits.basicPersonalAmount.maximum',
      '$.credits.basicPersonalAmount.minimum',
    ]);
  });

  test('a file of points beyond money: each point by its identifier, then each of its sides', () => {
    assert.deepEqual(pointPaths(points(2026)), [
      '$.points[school-language]',
      '$.points[school-language].ottawa',
      '$.points[school-language].gatineau',
      '$.points[bridges]',
      '$.points[bridges].bothSides',
    ]);
    assert.throws(() => pointPaths({ year: 2026 }), /has a list `points`/);
  });
});

describe('year-paths', { concurrency: 4 }, () => {
  test('two years of the same shape: exit 0, whatever their values', async () => {
    const data = await dataDir({
      2026: { 'federal/income-tax': incomeTax(2026), 'beyond-money': points(2026) },
      2027: { 'federal/income-tax': incomeTax(2027, (json) => ((json['brackets'] as { rate: unknown }[])[1]!.rate = cited(0.32))), 'beyond-money': points(2027) },
    });
    const run = await runYearPaths(['--year', '2027', '--data-dir', data]);

    assert.equal(run.code, 0, run.stderr);
    assert.equal(run.stdout.trim(), '2 files compared, 2027 against 2026: the same paths in each.');
  });

  test('a bracket more, a credit less, a file and a point of one year only: each listed under its file, exit 1', async () => {
    const data = await dataDir({
      2026: { 'federal/income-tax': incomeTax(2026), 'ontario/childcare': incomeTax(2026), 'beyond-money': points(2026) },
      2027: {
        'federal/income-tax': incomeTax(2027, (json) => {
          (json['brackets'] as unknown[]).splice(1, 0, { upTo: cited(117045), rate: cited(0.205) });
          delete (json['credits'] as { basicPersonalAmount: Record<string, unknown> }).basicPersonalAmount['minimum'];
        }),
        'quebec/vehicle': incomeTax(2027),
        'beyond-money': points(2027, (list) => {
          list.splice(1, 1);
          list[0]!['bothSides'] = list[0]!['ottawa'];
          delete list[0]!['ottawa'];
          delete list[0]!['gatineau'];
        }),
      },
    });
    const run = await runYearPaths(['--year', '2027', '--previous', '2026', '--data-dir', data]);

    assert.equal(run.code, 1, run.stderr);
    assert.equal(
      run.stdout.trim(),
      [
        `${data}/2027/federal/income-tax.json`,
        '  + $.brackets[1].upTo  only in 2027',
        '  + $.brackets[2].rate  only in 2027',
        '  - $.credits.basicPersonalAmount.minimum  only in 2026',
        `${data}/2026/ontario/childcare.json: only in 2026 (5 paths)`,
        `${data}/2027/quebec/vehicle.json: only in 2027 (5 paths)`,
        `${data}/beyond-money/2027.json`,
        '  + $.points[school-language].bothSides  only in 2027',
        '  - $.points[school-language].ottawa  only in 2026',
        '  - $.points[school-language].gatineau  only in 2026',
        '  - $.points[bridges]  only in 2026',
        '  - $.points[bridges].bothSides  only in 2026',
        '4 files compared, 2027 against 2026: 4 differ, 8 paths in files of both years. Explain each in the « Résultat » of the data task.',
      ].join('\n'),
    );
  });

  test('--file compares only the files it names, those of the data task', async () => {
    const data = await dataDir({
      2026: { 'federal/income-tax': incomeTax(2026), 'ontario/childcare': incomeTax(2026) },
      2027: { 'federal/income-tax': incomeTax(2027) },
    });
    const run = await runYearPaths(['--year', '2027', '--file', 'federal/income-tax', '--data-dir', data]);

    assert.equal(run.code, 0, run.stderr);
    assert.equal(run.stdout.trim(), '1 file compared, 2027 against 2026: the same paths in each.');
  });

  test('every file of 2026 in the repository has the paths of its copy as another year', async () => {
    const data = await mkdtemp(join(tmpdir(), 'year-paths-'));
    await cp(join(ROOT, 'data', '2026'), join(data, '2026'), { recursive: true });
    await cp(join(ROOT, 'data', '2026'), join(data, '2027'), { recursive: true });
    await mkdir(join(data, 'beyond-money'));
    for (const year of [2026, 2027]) {
      await writeFile(join(data, 'beyond-money', `${year}.json`), await readFile(join(ROOT, 'data', 'beyond-money', '2026.json')));
    }
    const run = await runYearPaths(['--year', '2027', '--data-dir', data]);

    assert.equal(run.code, 0, run.stderr);
    assert.equal(run.stdout.trim(), '43 files compared, 2027 against 2026: the same paths in each.');
  });

  const refusals: [string, string[], RegExp][] = [
    ['no --year', [], /--year is required/],
    ['a year that is not one', ['--year', '27'], /years of four digits/],
    ['the same year twice', ['--year', '2026', '--previous', '2026'], /two different years/],
    ['a year without data', ['--year', '2031'], /No data of 2031 in .*data: neither 2031\/ nor beyond-money\/2031\.json/],
    ['an unknown option', ['--year', '2027', '--years', '2026'], /Unknown option '--years'/],
  ];
  for (const [name, args, message] of refusals) {
    test(`${name} is refused with exit code 2`, async () => {
      const run = await runYearPaths(args);

      assert.equal(run.code, 2, run.stdout);
      assert.match(run.stderr, /year-paths failed \(invalid-argument\)/);
      assert.match(run.stderr, message);
    });
  }

  test('a file that no year has, and a file that is not JSON, are refused with exit code 2', async () => {
    const data = await dataDir({ 2026: { 'federal/income-tax': incomeTax(2026) }, 2027: { 'federal/income-tax': incomeTax(2027) } });
    const unknown = await runYearPaths(['--year', '2027', '--file', 'federal/payroll', '--data-dir', data]);
    assert.equal(unknown.code, 2);
    assert.match(unknown.stderr, /--file federal\/payroll: no data\/2027\/federal\/payroll\.json nor data\/2026\/federal\/payroll\.json/);

    await writeFile(join(data, '2027', 'federal', 'income-tax.json'), '{ "year": 2027,');
    const broken = await runYearPaths(['--year', '2027', '--data-dir', data]);
    assert.equal(broken.code, 2);
    assert.match(broken.stderr, /Cannot read .*2027\/federal\/income-tax\.json/);
  });
});
