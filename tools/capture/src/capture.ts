import { createHash, randomUUID } from 'node:crypto';
import { existsSync, readFileSync } from 'node:fs';
import { mkdir, readFile, rename, rm, stat, writeFile } from 'node:fs/promises';
import { basename, join } from 'node:path';
import { chromium, errors, type Browser, type BrowserContext, type Page, type Response } from 'playwright';
import { assertCaptureId } from './capture-id.ts';
import { CaptureError } from './errors.ts';
import { extractPdfText } from './pdf.ts';

const TOOL = JSON.parse(readFileSync(new URL('../package.json', import.meta.url), 'utf8')) as { name: string; version: string };

export const DEFAULT_TIMEOUT_MS = 60_000;
const LAUNCH_TIMEOUT_MS = 60_000;
const NETWORK_IDLE_MS = 5_000;
const SELECTOR_WAIT_MS = 5_000;

export interface CaptureOptions {
  /** The URL to open, or, with `file`, the official URL the file was downloaded from. */
  readonly url: string;
  readonly id: string;
  /** The folder that holds one folder per capture, `data/captures` of the repository by default. */
  readonly capturesDir: string;
  /** CSS selector of the zone to screenshot, instead of the whole page. HTML only. */
  readonly selector?: string | undefined;
  /** 1-based page of a PDF whose text is kept, instead of the whole document. PDF only. */
  readonly pdfPage?: number | undefined;
  /** Budget of the source, from the request to the last byte read (60 s by default). */
  readonly timeoutMs?: number | undefined;
  /** Locale of the browser, which also sets its Accept-Language header. */
  readonly locale?: string | undefined;
  /**
   * A PDF that a person downloaded from `url` in their own browser, for a source that refuses headless Chromium.
   * Nothing is fetched: the capture records the file, its hash and its text.
   */
  readonly file?: string | undefined;
}

/** The content of `meta.json`. */
export interface CaptureMeta {
  readonly id: string;
  /**
   * `headless-chromium`: the tool fetched the source itself. `manual-download`: a person downloaded the PDF in their
   * browser and the tool recorded the file (`--file`). Absent from the captures of version 0.1.0, all fetched.
   */
  readonly acquisition: 'headless-chromium' | 'manual-download';
  readonly requestedUrl: string;
  /** The URL after the redirects, null for a manual download. */
  readonly finalUrl: string | null;
  /** Instant of the response, or of the recording of a manual download, in UTC (ISO 8601). */
  readonly capturedAt: string;
  /** Null for a manual download. */
  readonly httpStatus: number | null;
  readonly title: string | null;
  readonly contentType: string | null;
  readonly kind: 'html' | 'pdf';
  readonly selector: string | null;
  readonly pdfPage: number | null;
  readonly pdfPageCount: number | null;
  /** SHA-256 of the PDF file as downloaded, null for a page. */
  readonly fileSha256: string | null;
  /** SHA-256 of the bytes of `text.txt`. */
  readonly textSha256: string;
  readonly files: { readonly screenshot: string | null; readonly text: string };
  /** The file of a manual download: its name and its last modification, in UTC, usually the instant of the download. */
  readonly downloadedFile: { readonly name: string; readonly modifiedAt: string } | null;
  /** Null for a manual download. */
  readonly locale: string | null;
  readonly tool: { readonly name: string; readonly version: string; readonly browser: string | null };
}

export interface CaptureResult {
  readonly directory: string;
  readonly meta: CaptureMeta;
}

interface Snapshot {
  readonly finalUrl: string;
  readonly capturedAt: string;
  readonly httpStatus: number;
  readonly title: string | null;
  readonly contentType: string | null;
  readonly text: string;
  readonly screenshot: Buffer | null;
  readonly pdf: { readonly sha256: string; readonly pageCount: number } | null;
}

/**
 * Opens `url` in headless Chromium, or reads the PDF `file` downloaded from it by hand, and writes `screenshot.png` (none for a PDF), `text.txt` and `meta.json`
 * into `<capturesDir>/<id>/`. A capture is immutable: an id that exists is refused, and a failed capture
 * writes nothing.
 */
export async function capture(options: CaptureOptions): Promise<CaptureResult> {
  assertCaptureId(options.id);
  const url = parseUrl(options.url);
  if (options.pdfPage !== undefined && (!Number.isInteger(options.pdfPage) || options.pdfPage < 1)) {
    throw new CaptureError('invalid-argument', `--pdf-page must be a page number from 1, got ${options.pdfPage}.`);
  }
  if (options.selector !== undefined && options.selector.trim() === '') {
    throw new CaptureError('invalid-argument', '--selector must not be empty.');
  }
  const directory = join(options.capturesDir, options.id);
  assertFree(directory, options.id);
  if (options.file !== undefined) {
    return captureFile(options, options.file, url, directory);
  }

  const timeoutMs = options.timeoutMs ?? DEFAULT_TIMEOUT_MS;
  const locale = options.locale ?? 'fr-CA';
  const browser = await launch();
  let snapshot: Snapshot;
  try {
    // The budget covers the source, from the request to the last byte read, not the start of the browser.
    const deadline = Date.now() + timeoutMs;
    const context = await browser.newContext({
      locale,
      timezoneId: 'America/Toronto',
      viewport: { width: 1280, height: 1024 },
      deviceScaleFactor: 1,
    });
    snapshot = await take(context, url, options, deadline, timeoutMs);
  } finally {
    await browser.close();
  }

  const textBytes = Buffer.from(snapshot.text, 'utf8');
  const meta: CaptureMeta = {
    id: options.id,
    acquisition: 'headless-chromium',
    requestedUrl: url,
    finalUrl: snapshot.finalUrl,
    capturedAt: snapshot.capturedAt,
    httpStatus: snapshot.httpStatus,
    title: snapshot.title,
    contentType: snapshot.contentType,
    kind: snapshot.pdf === null ? 'html' : 'pdf',
    selector: options.selector ?? null,
    pdfPage: snapshot.pdf === null ? null : (options.pdfPage ?? null),
    pdfPageCount: snapshot.pdf?.pageCount ?? null,
    fileSha256: snapshot.pdf?.sha256 ?? null,
    textSha256: sha256(textBytes),
    files: { screenshot: snapshot.screenshot === null ? null : 'screenshot.png', text: 'text.txt' },
    downloadedFile: null,
    locale,
    tool: { name: TOOL.name, version: TOOL.version, browser: `chromium ${browser.version()}` },
  };
  await write(directory, options, meta, textBytes, snapshot.screenshot);
  return { directory, meta };
}

async function captureFile(options: CaptureOptions, file: string, url: string, directory: string): Promise<CaptureResult> {
  if (options.selector !== undefined) {
    throw new CaptureError('invalid-argument', '--selector applies to a page only, and --file is a PDF: use --pdf-page.');
  }
  if (options.timeoutMs !== undefined || options.locale !== undefined) {
    throw new CaptureError('invalid-argument', '--timeout and --locale apply to a fetch only, and --file fetches nothing.');
  }
  let body: Buffer;
  let modifiedAt: string;
  try {
    body = await readFile(file);
    modifiedAt = (await stat(file)).mtime.toISOString();
  } catch (error) {
    throw new CaptureError('invalid-argument', `Cannot read --file ${file}: ${firstLine(error)}`, { cause: error });
  }
  if (body.subarray(0, 5).toString('latin1') !== '%PDF-') {
    throw new CaptureError('invalid-argument', `--file ${file} is not a PDF: download the PDF itself, not the page that links to it.`);
  }
  const capturedAt = new Date().toISOString();
  const pdf = await extractPdfText(body, options.pdfPage);
  const textBytes = Buffer.from(normalize(pdf.text), 'utf8');
  const meta: CaptureMeta = {
    id: options.id,
    acquisition: 'manual-download',
    requestedUrl: url,
    finalUrl: null,
    capturedAt,
    httpStatus: null,
    title: pdf.title,
    contentType: null,
    kind: 'pdf',
    selector: null,
    pdfPage: options.pdfPage ?? null,
    pdfPageCount: pdf.pageCount,
    fileSha256: sha256(body),
    textSha256: sha256(textBytes),
    files: { screenshot: null, text: 'text.txt' },
    downloadedFile: { name: basename(file), modifiedAt },
    locale: null,
    tool: { name: TOOL.name, version: TOOL.version, browser: null },
  };
  await write(directory, options, meta, textBytes, null);
  return { directory, meta };
}

async function launch(): Promise<Browser> {
  try {
    return await chromium.launch({
      headless: true,
      // The agents run as root on the VPS, where the sandbox of Chromium cannot start.
      chromiumSandbox: process.getuid?.() !== 0,
      timeout: LAUNCH_TIMEOUT_MS,
    });
  } catch (error) {
    throw new CaptureError(
      'browser-failed',
      `Chromium of Playwright did not start: ${firstLine(error)} Install it with \`pnpm --dir tools/capture exec playwright install chromium\`.`,
      { cause: error },
    );
  }
}

async function take(context: BrowserContext, url: string, options: CaptureOptions, deadline: number, timeoutMs: number): Promise<Snapshot> {
  const page = await context.newPage();
  let response: Response | null;
  try {
    response = await page.goto(url, { waitUntil: 'load', timeout: remaining(deadline, timeoutMs) });
  } catch (error) {
    // Headless Chromium downloads a PDF instead of showing it: read it through the request API of the context.
    if (error instanceof Error && error.message.includes('Download is starting')) {
      return takePdf(context, url, options, deadline, timeoutMs);
    }
    throw navigationError(error, url, timeoutMs);
  }
  if (response === null) {
    throw new CaptureError('navigation-failed', `${url} gave no response.`);
  }
  assertStatus(response.status(), response.statusText(), url);
  const contentType = response.headers()['content-type'] ?? null;
  if (isPdf(contentType)) {
    return takePdf(context, url, options, deadline, timeoutMs);
  }
  if (options.pdfPage !== undefined) {
    throw new CaptureError('invalid-argument', `--pdf-page applies to a PDF only, and ${url} answered ${contentType ?? 'without a content type'}.`);
  }
  const capturedAt = new Date().toISOString();
  // Best effort: a page that keeps polling never goes idle, and still counts as loaded.
  await page.waitForLoadState('networkidle', { timeout: Math.min(NETWORK_IDLE_MS, remaining(deadline, timeoutMs)) }).catch(() => undefined);
  const screenshot = await screenshotOf(page, options.selector, deadline, timeoutMs);
  const text = normalize(await page.evaluate(() => document.body?.innerText ?? ''));
  const title = (await page.title()).trim() || null;
  return { finalUrl: page.url(), capturedAt, httpStatus: response.status(), title, contentType, text, screenshot, pdf: null };
}

async function takePdf(context: BrowserContext, url: string, options: CaptureOptions, deadline: number, timeoutMs: number): Promise<Snapshot> {
  if (options.selector !== undefined) {
    throw new CaptureError('invalid-argument', `--selector applies to a page only, and ${url} is a PDF: use --pdf-page.`);
  }
  let response;
  try {
    response = await context.request.get(url, { timeout: remaining(deadline, timeoutMs), failOnStatusCode: false });
  } catch (error) {
    throw navigationError(error, url, timeoutMs);
  }
  const capturedAt = new Date().toISOString();
  assertStatus(response.status(), response.statusText(), url);
  const body = await response.body();
  const pdf = await extractPdfText(body, options.pdfPage);
  return {
    finalUrl: response.url(),
    capturedAt,
    httpStatus: response.status(),
    title: pdf.title,
    contentType: response.headers()['content-type'] ?? null,
    text: normalize(pdf.text),
    screenshot: null,
    pdf: { sha256: sha256(body), pageCount: pdf.pageCount },
  };
}

async function screenshotOf(page: Page, selector: string | undefined, deadline: number, timeoutMs: number): Promise<Buffer> {
  if (selector === undefined) {
    return page.screenshot({ fullPage: true, timeout: remaining(deadline, timeoutMs) });
  }
  const zone = page.locator(selector).first();
  try {
    await zone.waitFor({ state: 'visible', timeout: Math.min(SELECTOR_WAIT_MS, remaining(deadline, timeoutMs)) });
  } catch (error) {
    if (error instanceof errors.TimeoutError) {
      throw new CaptureError('selector-not-found', `Selector "${selector}" matches no visible element on ${page.url()}.`);
    }
    throw new CaptureError('invalid-argument', `Selector "${selector}" is not a valid selector: ${firstLine(error)}`, { cause: error });
  }
  return zone.screenshot({ timeout: remaining(deadline, timeoutMs) });
}

async function write(directory: string, options: CaptureOptions, meta: CaptureMeta, text: Buffer, screenshot: Buffer | null): Promise<void> {
  // Written next to its final place, then renamed: a capture appears whole or not at all.
  await mkdir(options.capturesDir, { recursive: true });
  const staging = join(options.capturesDir, `.${options.id}.${randomUUID()}.tmp`);
  await mkdir(staging);
  try {
    if (screenshot !== null) {
      await writeFile(join(staging, 'screenshot.png'), screenshot);
    }
    await writeFile(join(staging, 'text.txt'), text);
    await writeFile(join(staging, 'meta.json'), `${JSON.stringify(meta, null, 2)}\n`);
    assertFree(directory, options.id);
    await rename(staging, directory);
  } catch (error) {
    await rm(staging, { recursive: true, force: true });
    throw error;
  }
}

function assertFree(directory: string, id: string): void {
  if (existsSync(directory)) {
    throw new CaptureError('already-exists', `Capture ${id} already exists in ${directory}: a capture is immutable, choose another id.`);
  }
}

function parseUrl(value: string): string {
  let url: URL;
  try {
    url = new URL(value);
  } catch {
    throw new CaptureError('invalid-argument', `Invalid URL "${value}": expected an absolute http or https URL.`);
  }
  if (url.protocol !== 'http:' && url.protocol !== 'https:') {
    throw new CaptureError('invalid-argument', `Invalid URL "${value}": expected an absolute http or https URL.`);
  }
  return url.href;
}

function assertStatus(status: number, statusText: string, url: string): void {
  if (status >= 400) {
    throw new CaptureError('http-error', `${url} answered HTTP ${status}${statusText ? ` ${statusText}` : ''}.`);
  }
}

function navigationError(error: unknown, url: string, timeoutMs: number): CaptureError {
  if (error instanceof errors.TimeoutError || (error instanceof Error && /Timeout \d+ms exceeded/.test(error.message))) {
    return new CaptureError('timeout', `${url} did not finish loading within ${timeoutMs / 1000} s.`, { cause: error });
  }
  const message = firstLine(error);
  const network = /net::ERR_[A-Z_]+|ECONNREFUSED|ENOTFOUND|EAI_AGAIN|ECONNRESET|EHOSTUNREACH|ENETUNREACH/.exec(message);
  if (network !== null) {
    return new CaptureError('unreachable', `${url} is unreachable (${network[0]}).`, { cause: error });
  }
  return new CaptureError('navigation-failed', `Could not open ${url}: ${message}`, { cause: error });
}

function remaining(deadline: number, timeoutMs: number): number {
  const left = deadline - Date.now();
  if (left <= 0) {
    throw new CaptureError('timeout', `The capture did not finish within ${timeoutMs / 1000} s.`);
  }
  return left;
}

function isPdf(contentType: string | null): boolean {
  return contentType !== null && /^application\/(x-)?pdf\b/i.test(contentType);
}

/** One trailing newline, Unix line ends; every other character is kept as served, non-breaking spaces included. */
function normalize(text: string): string {
  const unix = text.replace(/\r\n?/g, '\n').replace(/\n+$/, '');
  return `${unix}\n`;
}

function sha256(bytes: Uint8Array): string {
  return createHash('sha256').update(bytes).digest('hex');
}

function firstLine(error: unknown): string {
  return (error instanceof Error ? error.message : String(error)).split('\n')[0] ?? '';
}
