import { resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { parseArgs } from 'node:util';
import { CaptureError, exitCodeOf } from './errors.ts';
import { casePathOf } from './repository.ts';
import { compareYears, report } from './year-paths.ts';

const USAGE = `Usage: pnpm --dir tools/capture year-paths --year <year> [--previous <year>] [--file <jurisdiction>/<subject> ...] [--data-dir <path>]

Lists, file by file, the JSON paths of the cited values of data/<year>/ that data/<previous>/ does not have, and the other way round,
a file that only one year has, and the points and sides of data/beyond-money/<year>.json that the other year does not have
(docs/sources/mise-a-jour-annuelle.md). A new year keeps the paths of the year before, except for a rule that changes: the data task
explains each line in its « Résultat ».

Options:
  --year <year>           The new year, such as 2027.
  --previous <year>       The year it is compared with (default the year before).
  --file <name>           Compare only this file, <jurisdiction>/<subject> (federal/payroll) or beyond-money. Repeat it.
  --data-dir <path>       Folder of the data (default data of the repository).
  --help                  Print this help.

Exit codes: 0 the same paths in both years, 1 a path or a file that only one year has, 2 wrong argument.`;

const DEFAULT_DATA_DIR = fileURLToPath(new URL('../../../data', import.meta.url));

function main(argv: readonly string[]): number {
  let values;
  try {
    ({ values } = parseArgs({
      args: [...argv],
      strict: true,
      allowPositionals: false,
      options: {
        year: { type: 'string' },
        previous: { type: 'string' },
        file: { type: 'string', multiple: true },
        'data-dir': { type: 'string' },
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
  if (values.year === undefined) {
    return usageError('--year is required.');
  }
  const year = yearOf(values.year);
  const previous = values.previous === undefined ? year - 1 : yearOf(values.previous);
  if (Number.isNaN(year) || Number.isNaN(previous)) {
    return usageError('--year and --previous are years of four digits.');
  }
  if (year === previous) {
    return usageError('--year and --previous are two different years.');
  }
  // pnpm runs the script from tools/capture: a relative path is read from the folder the command was typed in.
  const base = process.env.INIT_CWD ?? process.cwd();
  const dataDir = values['data-dir'] === undefined ? DEFAULT_DATA_DIR : resolve(base, values['data-dir']);
  try {
    const { text, same } = report(compareYears(dataDir, year, previous, values.file ?? []), casePathOf);
    console.log(text);
    return same ? 0 : 1;
  } catch (error) {
    if (error instanceof CaptureError) {
      console.error(`year-paths failed (${error.kind}): ${error.message}`);
    } else {
      console.error('year-paths failed:', error);
    }
    return exitCodeOf(error);
  }
}

function yearOf(text: string): number {
  return /^\d{4}$/.test(text) ? Number(text) : Number.NaN;
}

function usageError(message: string): number {
  console.error(`year-paths failed (invalid-argument): ${message}`);
  console.error('Run with --help for the usage.');
  return 2;
}

process.exitCode = main(process.argv.slice(2));
