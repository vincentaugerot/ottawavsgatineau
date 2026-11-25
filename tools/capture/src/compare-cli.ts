import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { parseArgs } from 'node:util';
import { compareCapture, report } from './compare.ts';
import { CaptureError, exitCodeOf } from './errors.ts';
import { casePathOf, DEFAULT_CAPTURES_DIR } from './repository.ts';

const USAGE = `Usage: pnpm --dir tools/capture compare --case <case.json> --capture <captureId> [--captures-dir <path>]

Compares a reading of an oracle redone by the maintainer, a capture taken by a flow of tools/capture/flows/ on a reference case,
with the reading of the same flow that the case keeps (docs/sources/contre-verification.md, "Contre-vérifier un cas de référence").
Each amount the case compares is read again in the amounts.json of the capture, then compared with the lines of the case and with
the amount the agent read: ok within a dollar of the case, EXPLAINED for a gap the case explains and that the oracle gives again
(reread its explanation), GAP for any other gap of more than a dollar, MISSING for an amount the capture does not have.

Options:
  --case <path>           The reference case of data/reference-cases/.
  --capture <captureId>   The capture of the redone reading, never the capture of the agent.
  --captures-dir <path>   Folder of the captures (default data/captures of the repository).
  --help                  Print this help.

Exit codes: 0 every amount within a dollar or explained, 1 a gap or a missing amount, 2 wrong argument.`;

function main(argv: readonly string[]): number {
  let values;
  try {
    ({ values } = parseArgs({
      args: [...argv],
      strict: true,
      allowPositionals: false,
      options: {
        case: { type: 'string' },
        capture: { type: 'string' },
        'captures-dir': { type: 'string' },
        help: { type: 'boolean' },
      },
    }));
  } catch (error) {
    return usageError(error instanceof Error ? error.message : String(error));
  }
  if (values.help === true) {
    console.log(USAGE);
    return 0;
  }
  if (values.case === undefined || values.capture === undefined) {
    return usageError('--case and --capture are required.');
  }
  // pnpm runs the script from tools/capture: a relative path is read from the folder the command was typed in.
  const base = process.env.INIT_CWD ?? process.cwd();
  const capturesDir = values['captures-dir'] === undefined ? DEFAULT_CAPTURES_DIR : resolve(base, values['captures-dir']);
  const casePath = resolve(base, values.case);

  try {
    let caseJson: unknown;
    try {
      caseJson = JSON.parse(readFileSync(casePath, 'utf8'));
    } catch (error) {
      throw new CaptureError('invalid-argument', `Cannot read the case ${casePath}: ${error instanceof Error ? error.message.split('\n')[0] : String(error)}`);
    }
    const { text, passed } = report(compareCapture(caseJson, casePathOf(casePath), capturesDir, values.capture));
    console.log(text);
    return passed ? 0 : 1;
  } catch (error) {
    if (error instanceof CaptureError) {
      console.error(`compare failed (${error.kind}): ${error.message}`);
    } else {
      console.error('compare failed:', error);
    }
    return exitCodeOf(error);
  }
}

function usageError(message: string): number {
  console.error(`compare failed (invalid-argument): ${message}`);
  console.error('Run with --help for the usage.');
  return 2;
}

process.exitCode = main(process.argv.slice(2));
