/** Why a capture failed. Each kind has its own message and exit code (see `exitCodeOf`). */
export type CaptureErrorKind =
  | 'invalid-argument'
  | 'already-exists'
  | 'unreachable'
  | 'http-error'
  | 'timeout'
  | 'selector-not-found'
  | 'pdf-page-out-of-range'
  | 'navigation-failed'
  | 'year-not-offered'
  | 'browser-failed';

export class CaptureError extends Error {
  readonly kind: CaptureErrorKind;

  constructor(kind: CaptureErrorKind, message: string, options?: ErrorOptions) {
    super(message, options);
    this.name = 'CaptureError';
    this.kind = kind;
  }
}

/** 2 for a wrong argument, 1 for any other failure, as `scripts/check.sh` does. */
export function exitCodeOf(error: unknown): number {
  return error instanceof CaptureError && error.kind === 'invalid-argument' ? 2 : 1;
}
