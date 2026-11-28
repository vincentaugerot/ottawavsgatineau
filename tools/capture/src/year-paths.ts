import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { CaptureError } from './errors.ts';

/**
 * The comparison of the JSON paths of two years of the reference data (task 5.1, `docs/sources/mise-a-jour-annuelle.md`): for each file
 * of `data/<year>/<jurisdiction>/<subject>.json`, the paths of its cited values that the other year does not have, and the points and
 * sides of `data/beyond-money/<year>.json`. A new year reuses the paths of the year before, except for a rule that changes: each path that
 * one year has and the other does not is a change of shape that the data task explains in its « Résultat ».
 */

/** The difference of one file: the paths that only the newer year has, those that only the older one has, or a file missing in one year. */
export interface FileDifference {
  /** `<jurisdiction>/<subject>`, or `beyond-money` for the points beyond money. */
  readonly file: string;
  /** The file of each year, `null` when that year does not have it. */
  readonly newer: string | null;
  readonly older: string | null;
  readonly added: readonly string[];
  readonly removed: readonly string[];
}

export interface YearComparison {
  readonly newer: number;
  readonly older: number;
  /** Every file of either year, in order, those that do not differ included. */
  readonly files: readonly FileDifference[];
}

const HEADER = new Set(['year', 'jurisdiction', 'subject']);

/**
 * The paths of the cited values of a data file, as `GET /sources` writes them (`$.brackets[1].rate`): a cited value is an object with a
 * `value`, whose `citation` the path does not go into. The three fields of the header are left out.
 */
export function valuePaths(json: unknown): string[] {
  const paths: string[] = [];
  const walk = (node: unknown, path: string): void => {
    if (Array.isArray(node)) {
      node.forEach((item, index) => walk(item, `${path}[${index}]`));
    } else if (node !== null && typeof node === 'object') {
      if ('value' in node) {
        paths.push(path);
        return;
      }
      for (const [key, child] of Object.entries(node)) {
        if (path === '$' && HEADER.has(key)) {
          continue;
        }
        walk(child, `${path}.${key}`);
      }
    } else {
      paths.push(path);
    }
  };
  walk(json, '$');
  return paths;
}

/**
 * The paths of a file of points beyond money: each point by its identifier, which the site names (`$.points[school-language]`), then each
 * of its sides (`$.points[school-language].ottawa`). Its texts and its citations change every year and are not paths.
 */
export function pointPaths(json: unknown): string[] {
  const points = (json as { points?: unknown } | null)?.points;
  if (!Array.isArray(points)) {
    throw new CaptureError('invalid-argument', 'A file of points beyond money has a list `points` (data/README.md).');
  }
  return points.flatMap((point: { id?: unknown; ottawa?: unknown; gatineau?: unknown; bothSides?: unknown }, index) => {
    const id = typeof point?.id === 'string' ? point.id : `#${index}`;
    return [`$.points[${id}]`, ...(['ottawa', 'gatineau', 'bothSides'] as const).filter((side) => point?.[side] !== undefined).map((side) => `$.points[${id}].${side}`)];
  });
}

/** Compares the years `newer` and `older` of the data folder, every file or only those of `only` (`<jurisdiction>/<subject>`, `beyond-money`). */
export function compareYears(dataDir: string, newer: number, older: number, only: readonly string[] = []): YearComparison {
  for (const year of [newer, older]) {
    if (!existsSync(join(dataDir, String(year))) && !existsSync(beyondMoneyFile(dataDir, year))) {
      throw new CaptureError('invalid-argument', `No data of ${year} in ${dataDir}: neither ${year}/ nor beyond-money/${year}.json.`);
    }
  }
  const newerFiles = dataFiles(dataDir, newer);
  const olderFiles = dataFiles(dataDir, older);
  const names = [...new Set([...newerFiles.keys(), ...olderFiles.keys()])].sort();
  for (const name of only) {
    if (!names.includes(name) && name !== 'beyond-money') {
      throw new CaptureError('invalid-argument', `--file ${name}: no data/${newer}/${name}.json nor data/${older}/${name}.json.`);
    }
  }
  const wanted = (name: string) => only.length === 0 || only.includes(name);
  const files: FileDifference[] = names.filter(wanted).map((name) => difference(name, newerFiles.get(name) ?? null, olderFiles.get(name) ?? null, valuePaths));
  const newerPoints = beyondMoneyFile(dataDir, newer);
  const olderPoints = beyondMoneyFile(dataDir, older);
  if (wanted('beyond-money') && (existsSync(newerPoints) || existsSync(olderPoints))) {
    files.push(difference('beyond-money', existsSync(newerPoints) ? newerPoints : null, existsSync(olderPoints) ? olderPoints : null, pointPaths));
  }
  return { newer, older, files };
}

/** The data files of a year, by `<jurisdiction>/<subject>`. */
function dataFiles(dataDir: string, year: number): Map<string, string> {
  const files = new Map<string, string>();
  const folder = join(dataDir, String(year));
  if (!existsSync(folder)) {
    return files;
  }
  for (const jurisdiction of readdirSync(folder).sort()) {
    const path = join(folder, jurisdiction);
    if (!statSync(path).isDirectory()) {
      continue;
    }
    for (const file of readdirSync(path).sort()) {
      if (file.endsWith('.json')) {
        files.set(`${jurisdiction}/${file.slice(0, -'.json'.length)}`, join(path, file));
      }
    }
  }
  return files;
}

function beyondMoneyFile(dataDir: string, year: number): string {
  return join(dataDir, 'beyond-money', `${year}.json`);
}

function difference(file: string, newer: string | null, older: string | null, pathsOf: (json: unknown) => string[]): FileDifference {
  const newerPaths = newer === null ? [] : pathsOf(readJson(newer));
  const olderPaths = older === null ? [] : pathsOf(readJson(older));
  const olderSet = new Set(olderPaths);
  const newerSet = new Set(newerPaths);
  return {
    file,
    newer,
    older,
    added: newerPaths.filter((path) => !olderSet.has(path)),
    removed: olderPaths.filter((path) => !newerSet.has(path)),
  };
}

function readJson(path: string): unknown {
  try {
    return JSON.parse(readFileSync(path, 'utf8'));
  } catch (error) {
    throw new CaptureError('invalid-argument', `Cannot read ${path}: ${error instanceof Error ? error.message.split('\n')[0] : String(error)}`);
  }
}

/** The report of a comparison, one block per file that differs, and whether the two years have the same paths. */
export function report(comparison: YearComparison, nameOf: (path: string) => string = (path) => path): { readonly text: string; readonly same: boolean } {
  const { newer, older } = comparison;
  const lines: string[] = [];
  let paths = 0;
  let files = 0;
  for (const file of comparison.files) {
    if (file.newer === null || file.older === null) {
      files++;
      const present = file.newer ?? file.older!;
      const count = file.newer === null ? file.removed.length : file.added.length;
      lines.push(`${nameOf(present)}: only in ${file.newer === null ? older : newer} (${count} paths)`);
      continue;
    }
    if (file.added.length === 0 && file.removed.length === 0) {
      continue;
    }
    files++;
    paths += file.added.length + file.removed.length;
    lines.push(nameOf(file.newer));
    lines.push(...file.added.map((path) => `  + ${path}  only in ${newer}`));
    lines.push(...file.removed.map((path) => `  - ${path}  only in ${older}`));
  }
  const compared = `${comparison.files.length} file${comparison.files.length === 1 ? '' : 's'}`;
  if (files === 0) {
    return { text: `${compared} compared, ${newer} against ${older}: the same paths in each.`, same: true };
  }
  lines.push(`${compared} compared, ${newer} against ${older}: ${files} differ, ${paths} paths in files of both years. Explain each in the « Résultat » of the data task.`);
  return { text: lines.join('\n'), same: false };
}
