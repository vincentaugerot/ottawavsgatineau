import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { cp, readFile, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { describe, test } from 'node:test';
import { compareReading, type Oracle } from '../src/compare.ts';
import { newCapturesDir, type Run } from './fixtures.ts';

const ROOT = fileURLToPath(new URL('../../../', import.meta.url));
const CAPTURES = join(ROOT, 'data', 'captures');
const CASE = 'data/reference-cases/2026/ottawa-single-30000.json';
const AGENT = '2026-11-24-cra-cdrp-ottawa-single-30000';
const MINE = '2026-11-25-cra-cdrp-ottawa-single-30000';
const CLI = fileURLToPath(new URL('../src/compare-cli.ts', import.meta.url));

/** Runs the command line from the root of the repository, as the procedure does. */
async function runCompare(args: readonly string[]): Promise<Run> {
  const child = spawn(process.execPath, [CLI, ...args], { cwd: ROOT, stdio: ['ignore', 'pipe', 'pipe'], env: { ...process.env, INIT_CWD: ROOT } });
  let stdout = '';
  let stderr = '';
  child.stdout.setEncoding('utf8').on('data', (chunk: string) => (stdout += chunk));
  child.stderr.setEncoding('utf8').on('data', (chunk: string) => (stderr += chunk));
  const [code] = (await once(child, 'close')) as [number | null];
  return { code, stdout, stderr };
}

/** A captures folder holding a copy of the reading of the agent under a capture of the maintainer, its amounts changed by `change`. */
async function myReading(change: (amounts: { key: string; amount: number | null }[]) => void = () => {}): Promise<string> {
  const capturesDir = await newCapturesDir();
  await cp(join(CAPTURES, AGENT), join(capturesDir, MINE), { recursive: true });
  const file = join(capturesDir, MINE, 'amounts.json');
  const json = JSON.parse(await readFile(file, 'utf8')) as { amounts: { key: string; amount: number | null }[] };
  change(json.amounts);
  await writeFile(file, JSON.stringify(json));
  return capturesDir;
}

describe('a reading compared with the case', () => {
  const oracle: Oracle = {
    source: 'cra-cdrp',
    capture: AGENT,
    flow: 'cra-pdoc',
    lines: [
      { label: 'rounded', amount: 100.4, from: ['a'], expected: 100 },
      { label: 'two amounts without their sign, a dash for zero', amount: 300, from: ['b', 'c', 'd'], expected: 300.5 },
      { label: 'explained', amount: 766, from: ['e'], expected: 0, explanation: 'Another assumption.' },
      { label: 'explained, but the oracle changed', amount: 766, from: ['f'], expected: 0, explanation: 'Another assumption.' },
      { label: 'unexplained', amount: 102, from: ['a'], expected: 98 },
      { label: 'missing', amount: 1, from: ['a', 'z'], expected: 1 },
    ],
  };
  const lines = compareReading(oracle, [
    { key: 'a', label: 'a', amount: 100.4 },
    { key: 'b', label: 'b', amount: -100 },
    { key: 'c', label: 'c', amount: 200 },
    { key: 'd', label: 'd', amount: null },
    { key: 'e', label: 'e', amount: 766 },
    { key: 'f', label: 'f', amount: 800 },
  ]);

  test('within a dollar of the case, from the amounts of from as the case reads them', () => {
    assert.deepEqual(
      lines.slice(0, 2).map((line) => [line.verdict, line.amount, line.gap]),
      [
        ['within-a-dollar', 100.4, 0.4],
        ['within-a-dollar', 300, -0.5],
      ],
    );
  });

  test('a gap the case explains, only while the oracle gives what the agent read', () => {
    assert.deepEqual(
      lines.slice(2, 4).map((line) => [line.verdict, line.amount, line.gap]),
      [
        ['explained', 766, 766],
        ['gap', 800, 800],
      ],
    );
  });

  test('a gap of more than a dollar without explanation, and an amount the capture does not have', () => {
    assert.equal(lines[4]!.verdict, 'gap');
    assert.equal(lines[4]!.gap, 2.4);
    assert.equal(lines[5]!.verdict, 'missing');
    assert.deepEqual(lines[5]!.missing, ['z']);
  });
});

describe('the command line', () => {
  test('compares a reading redone on a real case: every amount within a dollar, or its gap explained', async () => {
    const run = await runCompare(['--case', CASE, '--capture', MINE, '--captures-dir', await myReading()]);

    assert.equal(run.code, 0, run.stderr);
    assert.match(run.stdout, new RegExp(`Reading of the agent: ${AGENT} \\(source cra-cdrp\\)`));
    assert.match(run.stdout, /^ {2}ok {8}Retenue d'impôt fédéral, somme des 10 paies: 1397\.40, agent 1397\.40, case 1397\.37, gap \+0\.03$/m);
    assert.match(run.stdout, /^ {2}EXPLAINED Retenue d'impôt provincial, somme des 10 paies: /m);
    assert.match(run.stdout, /explanation of the case: /);
    assert.match(run.stdout, /9 amounts: 7 within a dollar of the case, 2 explained gaps to reread, 0 unexplained gaps, 0 missing\./);
  });

  test('fails on a gap of more than a dollar and on a missing amount', async () => {
    const capturesDir = await myReading((amounts) => {
      amounts.find((amount) => amount.key === 'federal-tax')!.amount! += 5;
      amounts.splice(amounts.findIndex((amount) => amount.key === 'ei'), 1);
    });

    const run = await runCompare(['--case', CASE, '--capture', MINE, '--captures-dir', capturesDir]);

    assert.equal(run.code, 1, run.stderr);
    assert.match(run.stdout, /^ {2}GAP {7}Retenue d'impôt fédéral, somme des 10 paies: 1402\.40, agent 1397\.40, case 1397\.37, gap \+5\.03$/m);
    assert.match(run.stdout, /^ {2}MISSING {3}Cotisations à l'AE retenues, .*: no ei in amounts\.json$/m);
  });

  test('refuses the capture of the agent', async () => {
    const run = await runCompare(['--case', CASE, '--capture', AGENT]);

    assert.equal(run.code, 2);
    assert.match(run.stderr, /is the capture of the agent: redo the reading under a capture of your own/);
  });

  test('refuses a capture taken on another case, a missing capture and a missing option', async () => {
    const other = await runCompare(['--case', 'data/reference-cases/2026/ottawa-single-55000.json', '--capture', MINE, '--captures-dir', await myReading()]);
    const missing = await runCompare(['--case', CASE, '--capture', MINE, '--captures-dir', await newCapturesDir()]);
    const option = await runCompare(['--case', CASE]);

    assert.equal(other.code, 2);
    assert.match(other.stderr, /was taken on the case data\/reference-cases\/2026\/ottawa-single-30000\.json, not data\/reference-cases\/2026\/ottawa-single-55000\.json/);
    assert.equal(missing.code, 2);
    assert.match(missing.stderr, /No capture 2026-11-25-cra-cdrp-ottawa-single-30000 in /);
    assert.equal(option.code, 2);
    assert.match(option.stderr, /--case and --capture are required/);
  });
});
