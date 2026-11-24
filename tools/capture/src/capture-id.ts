import { CaptureError } from './errors.ts';

// <yyyy-mm-dd>-<publisher>-<subject>: lowercase letters and digits, words separated by single hyphens.
const CAPTURE_ID = /^(\d{4})-(\d{2})-(\d{2})-[a-z0-9]+(?:-[a-z0-9]+)+$/;

/** Throws an `invalid-argument` error unless `id` reads `<yyyy-mm-dd>-<publisher>-<subject>` with a real date. */
export function assertCaptureId(id: string): void {
  const match = CAPTURE_ID.exec(id);
  if (match === null) {
    throw new CaptureError(
      'invalid-argument',
      `Invalid capture id "${id}": expected <yyyy-mm-dd>-<publisher>-<subject> in lowercase letters, digits and hyphens, such as 2026-11-25-cra-taux-federaux.`,
    );
  }
  const [, year, month, day] = match.map(Number);
  const date = new Date(Date.UTC(year!, month! - 1, day!));
  if (date.getUTCFullYear() !== year || date.getUTCMonth() !== month! - 1 || date.getUTCDate() !== day) {
    throw new CaptureError('invalid-argument', `Invalid capture id "${id}": ${id.slice(0, 10)} is not a calendar date.`);
  }
}
