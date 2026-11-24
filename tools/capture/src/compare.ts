import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { CaptureError } from './errors.ts';
import type { FlowAmount } from './flow.ts';
import { sum } from './flow.ts';

/**
 * The comparison of a reading of an oracle redone by the maintainer with the reading of the agent that the case keeps (procedure
 * "Contre-vérifier un cas de référence" of docs/sources/contre-verification.md). Each amount the case compares is read again in the
 * amounts.json of the new capture, as the case reads it (the sum of the amounts of `from`, each without its sign, a dash counting as
 * zero), then compared with the lines of the case (`expected`) and with the amount the agent read (`amount`).
 */

/** A comparison of a reading of an oracle of a case file (format in data/reference-cases/README.md). */
export interface OracleLine {
  readonly label: string;
  readonly amount: number;
  readonly from: readonly string[];
  readonly expected: number;
  readonly explanation?: string;
}

/** A reading of an oracle of a case file. */
export interface Oracle {
  readonly source: string;
  readonly capture: string;
  readonly flow: string;
  readonly lines: readonly OracleLine[];
}

/**
 * - `within-a-dollar`: the new amount is within a dollar of the lines of the case;
 * - `explained`: more than a dollar away, but the oracle gives again, within a dollar, what the agent read, and the case explains that
 *   gap: the maintainer rereads the explanation;
 * - `gap`: more than a dollar away from the case, and the case does not explain it, or the oracle no longer gives what the agent read;
 * - `missing`: an amount of `from` is not in the new amounts.json.
 */
export type Verdict = 'within-a-dollar' | 'explained' | 'gap' | 'missing';

export interface ComparedLine {
  readonly label: string;
  readonly verdict: Verdict;
  /** The new amount, without its sign, `null` when an amount of `from` is missing. */
  readonly amount: number | null;
  /** The amount the agent read. */
  readonly reading: number;
  /** The amount of the lines of the case. */
  readonly expected: number;
  /** The new amount less the amount of the case, `null` when an amount of `from` is missing. */
  readonly gap: number | null;
  readonly missing: readonly string[];
  readonly explanation?: string;
}

/** Compares each line of a reading of the case with the amounts of the new capture. */
export function compareReading(oracle: Oracle, amounts: readonly FlowAmount[]): ComparedLine[] {
  const read = new Map(amounts.map((amount) => [amount.key, amount.amount]));
  return oracle.lines.map((line) => {
    const missing = line.from.filter((key) => !read.has(key));
    const base = { label: line.label, reading: line.amount, expected: line.expected, missing, ...(line.explanation === undefined ? {} : { explanation: line.explanation }) };
    if (missing.length > 0) {
      return { ...base, verdict: 'missing', amount: null, gap: null };
    }
    const amount = sum(line.from.map((key) => Math.abs(read.get(key) ?? 0)));
    const gap = sum([amount, -line.expected]);
    const verdict: Verdict =
      Math.abs(gap) <= 1
        ? 'within-a-dollar'
        : line.explanation !== undefined && line.explanation.trim() !== '' && Math.abs(sum([amount, -line.amount])) <= 1
          ? 'explained'
          : 'gap';
    return { ...base, verdict, amount, gap };
  });
}

export interface Comparison {
  readonly caseFile: string;
  readonly capture: string;
  readonly flow: string;
  /** Each reading of the case taken by the flow of the capture, with its lines compared. */
  readonly readings: readonly { readonly oracle: Oracle; readonly lines: readonly ComparedLine[] }[];
}

/**
 * Compares the capture `id` of `capturesDir`, taken by a flow on the case `caseFile` (its path from the root of the repository, as
 * meta.json names it), with the readings of that flow in the case. Throws an `invalid-argument` error for a capture that is not a
 * reading of that case, or that is the capture of the agent.
 */
export function compareCapture(caseJson: unknown, caseFile: string, capturesDir: string, id: string): Comparison {
  const oracles = oraclesOf(caseJson, caseFile);
  const folder = join(capturesDir, id);
  const metaFile = join(folder, 'meta.json');
  const amountsFile = join(folder, 'amounts.json');
  if (!existsSync(metaFile)) {
    throw new CaptureError('invalid-argument', `No capture ${id} in ${capturesDir} (no meta.json).`);
  }
  const meta = JSON.parse(readFileSync(metaFile, 'utf8')) as { flow?: { name?: unknown; case?: unknown } | null };
  if (meta.flow === undefined || meta.flow === null || typeof meta.flow.name !== 'string' || !existsSync(amountsFile)) {
    throw new CaptureError('invalid-argument', `The capture ${id} was not taken by a flow: its meta.json names none, or it has no amounts.json.`);
  }
  if (meta.flow.case !== caseFile) {
    throw new CaptureError('invalid-argument', `The capture ${id} was taken on the case ${String(meta.flow.case)}, not ${caseFile}.`);
  }
  if (oracles.some((oracle) => oracle.capture === id)) {
    throw new CaptureError('invalid-argument', `The capture ${id} is the capture of the agent: redo the reading under a capture of your own.`);
  }
  const flow = meta.flow.name;
  const readings = oracles.filter((oracle) => oracle.flow === flow);
  if (readings.length === 0) {
    throw new CaptureError('invalid-argument', `The case ${caseFile} has no reading of the flow ${flow}: its readings are those of ${oracles.map((oracle) => oracle.flow).join(', ')}.`);
  }
  const { amounts } = JSON.parse(readFileSync(amountsFile, 'utf8')) as { amounts: FlowAmount[] };
  return { caseFile, capture: id, flow, readings: readings.map((oracle) => ({ oracle, lines: compareReading(oracle, amounts) })) };
}

function oraclesOf(caseJson: unknown, caseFile: string): Oracle[] {
  const oracles = (caseJson as { oracles?: unknown }).oracles;
  const isOracle = (value: unknown): value is Oracle => {
    const oracle = value as Partial<Oracle>;
    return (
      typeof oracle.capture === 'string' &&
      typeof oracle.flow === 'string' &&
      Array.isArray(oracle.lines) &&
      oracle.lines.every((line: Partial<OracleLine>) => typeof line.label === 'string' && typeof line.amount === 'number' && typeof line.expected === 'number' && Array.isArray(line.from))
    );
  };
  if (!Array.isArray(oracles) || !oracles.every(isOracle)) {
    throw new CaptureError('invalid-argument', `${caseFile} is not a reference case with readings of oracles (see data/reference-cases/README.md).`);
  }
  return oracles;
}

/** The comparison as the command line prints it, and whether every amount is within a dollar or explained. */
export function report(comparison: Comparison): { readonly text: string; readonly passed: boolean } {
  const lines = [`Case ${comparison.caseFile}, flow ${comparison.flow}, capture ${comparison.capture}`];
  const all = comparison.readings.flatMap((reading) => reading.lines);
  for (const { oracle, lines: compared } of comparison.readings) {
    lines.push('', `Reading of the agent: ${oracle.capture} (source ${oracle.source})`);
    for (const line of compared) {
      const label = { 'within-a-dollar': 'ok', explained: 'EXPLAINED', gap: 'GAP', missing: 'MISSING' }[line.verdict];
      const figures =
        line.amount === null || line.gap === null
          ? `no ${line.missing.join(', ')} in amounts.json`
          : `${money(line.amount)}, agent ${money(line.reading)}, case ${money(line.expected)}, gap ${signed(line.gap)}`;
      lines.push(`  ${label.padEnd(9)} ${line.label}: ${figures}`);
      if (line.verdict !== 'within-a-dollar' && line.explanation !== undefined) {
        lines.push(`            explanation of the case: ${line.explanation}`);
      }
    }
  }
  const count = (verdict: Verdict) => all.filter((line) => line.verdict === verdict).length;
  lines.push(
    '',
    `${all.length} amounts: ${count('within-a-dollar')} within a dollar of the case, ${count('explained')} explained gaps to reread, ` +
      `${count('gap')} unexplained gaps, ${count('missing')} missing.`,
  );
  return { text: lines.join('\n'), passed: count('gap') === 0 && count('missing') === 0 };
}

const money = (amount: number) => amount.toFixed(2);
const signed = (amount: number) => `${amount > 0 ? '+' : ''}${amount.toFixed(2)}`;
