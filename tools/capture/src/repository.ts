import { relative, sep } from 'node:path';
import { fileURLToPath } from 'node:url';

/** The root of the clone this tool belongs to. */
export const REPOSITORY = fileURLToPath(new URL('../../../', import.meta.url));

/** The captures of the clone, `data/captures/`. */
export const DEFAULT_CAPTURES_DIR = fileURLToPath(new URL('../../../data/captures', import.meta.url));

/** A case of the repository by its path from the root of the repository, as the case files name each other; any other by its full path. */
export function casePathOf(path: string): string {
  const fromRoot = relative(REPOSITORY, path);
  return fromRoot.startsWith('..') ? path : fromRoot.split(sep).join('/');
}
