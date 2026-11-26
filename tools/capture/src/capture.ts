import { createHash, randomUUID } from 'node:crypto';
import { existsSync, readFileSync } from 'node:fs';
import { mkdir, readFile, rename, rm, stat, writeFile } from 'node:fs/promises';
import { basename, join } from 'node:path';
import { chromium, errors, type Browser, type BrowserContext, type Page, type Response } from 'playwright';
import { assertCaptureId } from './capture-id.ts';
import { CaptureError } from './errors.ts';
import { pageText, type Flow, type FlowAmount, type FlowInputs, type ReferenceCase } from './flow.ts';
import { csvConditions, decodeText, fetchHttp, filterCsv, honestUserAgent, isZip, readZipEntry, zipEntries, type CsvCondition } from './http.ts';
import { extractPdfText } from './pdf.ts';

const TOOL = JSON.parse(readFileSync(new URL('../package.json', import.meta.url), 'utf8')) as { name: string; version: string };

export const DEFAULT_TIMEOUT_MS = 60_000;
/** Budget of a flow, from the request to the last result page: the payroll calculator takes ten pays. */
export const DEFAULT_FLOW_TIMEOUT_MS = 300_000;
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
  /**
   * Opens every `<details>` element of the page before the screenshot and the text, for a value that the page shows in a section
   * the reader expands (the closed sections of canada.ca). HTML only.
   */
  readonly openDetails?: boolean | undefined;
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
  /**
   * Fetches the source with a plain HTTP client instead of headless Chromium, under the honest User-Agent of the tool, for a site
   * that serves that client but refuses the browser (the security check of Statistics Canada). No screenshot: the text of a page is
   * read from the HTML as served, rendered offline without its scripts; a PDF, a CSV or a ZIP archive of a CSV is read as served.
   */
  readonly http?: boolean | undefined;
  /** With `http`, the file of a ZIP archive whose text is kept (the data of a table of Statistics Canada, not its metadata). */
  readonly zipEntry?: string | undefined;
  /**
   * With `http`, the `<column>=<value>` conditions of the rows of a CSV kept in `text.txt`, with its header: the values of one
   * column are alternatives, the columns must all match. The hash of the whole file stays in `fileSha256`.
   */
  readonly csvWhere?: readonly string[] | undefined;
  /**
   * A scripted run of a calculator (`tools/capture/flows/`), with the reference case whose data it enters: the capture keeps the text
   * of each result page it records, the screenshot of the last one and the amounts it reads, in `amounts.json`.
   */
  readonly flow?: { readonly flow: Flow; readonly referenceCase: ReferenceCase; readonly casePath: string; readonly adult?: number | undefined } | undefined;
}

/** The content of `amounts.json`, written by a flow only. */
export interface FlowAmounts {
  readonly flow: string;
  readonly case: string;
  /** The adult of a couple whose data the flow entered (from 1), absent when it entered the whole household. */
  readonly adult?: number;
  readonly inputs: FlowInputs;
  readonly amounts: readonly FlowAmount[];
}

/** The content of `meta.json`. */
export interface CaptureMeta {
  readonly id: string;
  /**
   * `headless-chromium`: the tool fetched the source itself. `manual-download`: a person downloaded the PDF in their
   * browser and the tool recorded the file (`--file`). `http`: the tool fetched the source with a plain HTTP client, under the
   * User-Agent of `request` (`--http`, since version 0.9.0). Absent from the captures of version 0.1.0, all fetched.
   */
  readonly acquisition: 'headless-chromium' | 'manual-download' | 'http';
  readonly requestedUrl: string;
  /** The URL after the redirects, null for a manual download. */
  readonly finalUrl: string | null;
  /** Instant of the response, or of the recording of a manual download, in UTC (ISO 8601). */
  readonly capturedAt: string;
  /** Null for a manual download. */
  readonly httpStatus: number | null;
  readonly title: string | null;
  readonly contentType: string | null;
  /** `csv` since version 0.9.0, fetched with `--http` only. */
  readonly kind: 'html' | 'pdf' | 'csv';
  readonly selector: string | null;
  /**
   * True when every `<details>` element of the page was opened before the screenshot and the text (`--open-details`). Absent from the
   * captures of the versions before 0.5.0, none of which opened them.
   */
  readonly openDetails?: boolean;
  readonly pdfPage: number | null;
  readonly pdfPageCount: number | null;
  /** SHA-256 of the PDF file as downloaded, null for a page in Chromium; with `--http`, of the body as served, whatever its kind. */
  readonly fileSha256: string | null;
  /** SHA-256 of the bytes of `text.txt`. */
  readonly textSha256: string;
  /** `amounts` only for a flow. */
  readonly files: { readonly screenshot: string | null; readonly text: string; readonly amounts?: string };
  /**
   * The flow that filled the form before the capture: its name, the case file whose data it entered, the inputs, and the number of
   * result pages whose text `text.txt` keeps, separated by a form feed. Absent from the captures of the versions before 0.3.0. `adult`,
   * the adult of a couple whose data it entered (from 1, `--adult`), is absent when it entered the whole household.
   */
  readonly flow?: { readonly name: string; readonly case: string; readonly adult?: number; readonly inputs: FlowInputs; readonly pages: number } | null;
  /** The file of a manual download: its name and its last modification, in UTC, usually the instant of the download. */
  readonly downloadedFile: { readonly name: string; readonly modifiedAt: string } | null;
  /**
   * How `--http` fetched the source and read its text: the User-Agent it sent, the file of the archive it read and the conditions
   * of the rows it kept, with their count. Absent from every other capture.
   */
  readonly request?: {
    readonly userAgent: string;
    readonly zipEntry: string | null;
    readonly csvWhere: readonly CsvCondition[] | null;
    readonly csvRows: number | null;
  };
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
  readonly flow: { readonly inputs: FlowInputs; readonly pages: number; readonly amounts: readonly FlowAmount[] } | null;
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
  if (options.flow !== undefined && options.file !== undefined) {
    throw new CaptureError('invalid-argument', '--file records a PDF, and a flow fills the form of a page: give one of them.');
  }
  // A case the flow does not cover is refused before the browser starts.
  const flowInputs = options.flow?.flow.inputsOf(options.flow.referenceCase, options.flow.adult);
  if (options.http !== true && (options.zipEntry !== undefined || options.csvWhere !== undefined)) {
    throw new CaptureError('invalid-argument', '--zip-entry and --csv-where go with --http, which reads an archive or a CSV as served.');
  }
  if (options.http === true) {
    if (options.file !== undefined || options.flow !== undefined) {
      throw new CaptureError('invalid-argument', '--http fetches the source itself: --file and --flow do not go with it.');
    }
    if (options.selector !== undefined || options.openDetails === true) {
      throw new CaptureError('invalid-argument', '--selector and --open-details need the browser, and --http takes no screenshot.');
    }
    return captureHttp(options, url, directory);
  }
  if (options.file !== undefined) {
    return captureFile(options, options.file, url, directory);
  }
  if (options.flow !== undefined && (options.selector !== undefined || options.pdfPage !== undefined || options.openDetails === true)) {
    throw new CaptureError('invalid-argument', '--selector, --pdf-page and --open-details do not apply to a flow, which captures its last result page whole.');
  }

  const timeoutMs = options.timeoutMs ?? (options.flow === undefined ? DEFAULT_TIMEOUT_MS : DEFAULT_FLOW_TIMEOUT_MS);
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
    snapshot = await take(context, url, options, deadline, timeoutMs, flowInputs);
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
    openDetails: snapshot.pdf === null && options.openDetails === true,
    pdfPage: snapshot.pdf === null ? null : (options.pdfPage ?? null),
    pdfPageCount: snapshot.pdf?.pageCount ?? null,
    fileSha256: snapshot.pdf?.sha256 ?? null,
    textSha256: sha256(textBytes),
    files: { screenshot: snapshot.screenshot === null ? null : 'screenshot.png', text: 'text.txt', ...(snapshot.flow === null ? {} : { amounts: 'amounts.json' }) },
    ...(options.flow === undefined || snapshot.flow === null
      ? {}
      : {
          flow: {
            name: options.flow.flow.name,
            case: options.flow.casePath,
            ...(options.flow.adult === undefined ? {} : { adult: options.flow.adult }),
            inputs: snapshot.flow.inputs,
            pages: snapshot.flow.pages,
          },
        }),
    downloadedFile: null,
    locale,
    tool: { name: TOOL.name, version: TOOL.version, browser: `chromium ${browser.version()}` },
  };
  const amounts: FlowAmounts | null =
    options.flow === undefined || snapshot.flow === null
      ? null
      : {
          flow: options.flow.flow.name,
          case: options.flow.casePath,
          ...(options.flow.adult === undefined ? {} : { adult: options.flow.adult }),
          inputs: snapshot.flow.inputs,
          amounts: snapshot.flow.amounts,
        };
  await write(directory, options, meta, textBytes, snapshot.screenshot, amounts);
  return { directory, meta };
}

async function captureFile(options: CaptureOptions, file: string, url: string, directory: string): Promise<CaptureResult> {
  if (options.selector !== undefined || options.openDetails === true) {
    throw new CaptureError('invalid-argument', '--selector and --open-details apply to a page only, and --file is a PDF: use --pdf-page.');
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
    openDetails: false,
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

async function captureHttp(options: CaptureOptions, url: string, directory: string): Promise<CaptureResult> {
  const conditions = options.csvWhere === undefined ? null : csvConditions(options.csvWhere);
  const timeoutMs = options.timeoutMs ?? DEFAULT_TIMEOUT_MS;
  const locale = options.locale ?? 'fr-CA';
  const userAgent = honestUserAgent(TOOL.version);
  const response = await fetchHttp(url, userAgent, locale, timeoutMs);
  const capturedAt = new Date().toISOString();
  assertStatus(response.status, response.statusText, url);

  let kind: CaptureMeta['kind'];
  let text: string;
  let title: string | null = null;
  let pdf: { pageCount: number } | null = null;
  let csvRows: number | null = null;
  let browser: string | null = null;
  const zip = isZip(response.body);
  if (!zip && options.zipEntry !== undefined) {
    throw new CaptureError('invalid-argument', `--zip-entry applies to a ZIP archive, and ${url} answered ${response.contentType ?? 'without a content type'}.`);
  }
  const csv = zip || isCsv(response.contentType);
  if (options.pdfPage !== undefined && (csv || !(isPdf(response.contentType) || isPdfBody(response.body)))) {
    throw new CaptureError('invalid-argument', `--pdf-page applies to a PDF only, and ${url} answered ${response.contentType ?? 'without a content type'}.`);
  }
  if (!csv && conditions !== null) {
    throw new CaptureError('invalid-argument', `--csv-where applies to a CSV only, and ${url} answered ${response.contentType ?? 'without a content type'}.`);
  }
  if (csv) {
    kind = 'csv';
    let content = response.body;
    if (zip) {
      const names = zipEntries(response.body);
      const entry = options.zipEntry ?? (names.length === 1 ? names[0] : undefined);
      if (entry === undefined) {
        throw new CaptureError('invalid-argument', `${url} is an archive of ${names.length} files: choose one with --zip-entry (${names.join(', ')}).`);
      }
      content = readZipEntry(response.body, entry);
    }
    const decoded = decodeText(content, zip ? null : response.contentType);
    if (conditions === null) {
      text = decoded;
    } else {
      const filtered = filterCsv(decoded, conditions);
      text = filtered.text;
      csvRows = filtered.rows;
    }
  } else if (isPdf(response.contentType) || isPdfBody(response.body)) {
    kind = 'pdf';
    const extracted = await extractPdfText(response.body, options.pdfPage);
    text = extracted.text;
    title = extracted.title;
    pdf = { pageCount: extracted.pageCount };
  } else {
    kind = 'html';
    const rendered = await renderOffline(decodeText(response.body, response.contentType), timeoutMs);
    text = rendered.text;
    title = rendered.title;
    browser = rendered.browser;
  }

  const textBytes = Buffer.from(normalize(text), 'utf8');
  const meta: CaptureMeta = {
    id: options.id,
    acquisition: 'http',
    requestedUrl: url,
    finalUrl: response.finalUrl,
    capturedAt,
    httpStatus: response.status,
    title,
    contentType: response.contentType,
    kind,
    selector: null,
    openDetails: false,
    pdfPage: kind === 'pdf' ? (options.pdfPage ?? null) : null,
    pdfPageCount: pdf?.pageCount ?? null,
    fileSha256: sha256(response.body),
    textSha256: sha256(textBytes),
    files: { screenshot: null, text: 'text.txt' },
    downloadedFile: null,
    request: {
      userAgent,
      zipEntry: zip ? (options.zipEntry ?? zipEntries(response.body)[0] ?? null) : null,
      csvWhere: conditions,
      csvRows,
    },
    locale,
    tool: { name: TOOL.name, version: TOOL.version, browser },
  };
  await write(directory, options, meta, textBytes, null);
  return { directory, meta };
}

/**
 * The visible text of an HTML page fetched with `--http`, as `innerText` gives it: Chromium renders the HTML as served, offline,
 * without its scripts nor any request, so the text is that of the bytes whose hash `fileSha256` keeps.
 */
async function renderOffline(html: string, timeoutMs: number): Promise<{ text: string; title: string | null; browser: string }> {
  const browser = await launch();
  try {
    const context = await browser.newContext({ javaScriptEnabled: false, offline: true, viewport: { width: 1280, height: 1024 } });
    const page = await context.newPage();
    await page.route('**/*', (route) => route.abort());
    await page.setContent(html, { waitUntil: 'load', timeout: timeoutMs });
    const text = await page.evaluate(() => document.body?.innerText ?? '');
    const title = (await page.title()).trim() || null;
    return { text, title, browser: `chromium ${browser.version()}` };
  } finally {
    await browser.close();
  }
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

async function take(
  context: BrowserContext,
  url: string,
  options: CaptureOptions,
  deadline: number,
  timeoutMs: number,
  flowInputs: FlowInputs | undefined,
): Promise<Snapshot> {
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
  if (response.status() === 403) {
    throw new CaptureError(
      'http-error',
      `${url} answered HTTP 403 to headless Chromium. If the site serves a plain client, capture it with --http, under the honest `
        + 'User-Agent of the tool; if it refuses that too, take another official source or ask the maintainer to download it (--file). '
        + 'Never disguise the tool as a browser.',
    );
  }
  assertStatus(response.status(), response.statusText(), url);
  const contentType = response.headers()['content-type'] ?? null;
  if (isPdf(contentType)) {
    return takePdf(context, url, options, deadline, timeoutMs);
  }
  if (options.pdfPage !== undefined) {
    throw new CaptureError('invalid-argument', `--pdf-page applies to a PDF only, and ${url} answered ${contentType ?? 'without a content type'}.`);
  }
  let capturedAt = new Date().toISOString();
  // Best effort: a page that keeps polling never goes idle, and still counts as loaded.
  await page.waitForLoadState('networkidle', { timeout: Math.min(NETWORK_IDLE_MS, remaining(deadline, timeoutMs)) }).catch(() => undefined);
  if (options.flow !== undefined && flowInputs !== undefined) {
    const run = await runFlow(page, options.flow.flow, flowInputs, deadline, timeoutMs);
    capturedAt = run.capturedAt;
    const screenshot = await screenshotOf(page, undefined, deadline, timeoutMs);
    const title = (await page.title()).trim() || null;
    return {
      finalUrl: page.url(),
      capturedAt,
      httpStatus: response.status(),
      title,
      contentType,
      // Like the pages of a PDF, the result pages are separated by a form feed.
      text: normalize(run.pages.map((text) => text.replace(/\n+$/, '')).join('\f\n')),
      screenshot,
      pdf: null,
      flow: { inputs: run.inputs, pages: run.pages.length, amounts: run.amounts },
    };
  }
  if (options.openDetails === true) {
    // A closed <details> keeps its content out of innerText and of the screenshot: open them all, as a reader expands each section.
    await page.evaluate(() => {
      for (const details of document.querySelectorAll('details')) {
        details.open = true;
      }
    });
  }
  const screenshot = await screenshotOf(page, options.selector, deadline, timeoutMs);
  const text = normalize(await page.evaluate(() => document.body?.innerText ?? ''));
  const title = (await page.title()).trim() || null;
  return { finalUrl: page.url(), capturedAt, httpStatus: response.status(), title, contentType, text, screenshot, pdf: null, flow: null };
}

interface FlowRun {
  readonly inputs: FlowInputs;
  readonly pages: readonly string[];
  readonly amounts: readonly FlowAmount[];
  /** The instant of the last result page recorded. */
  readonly capturedAt: string;
}

async function runFlow(page: Page, flow: Flow, inputs: FlowInputs, deadline: number, timeoutMs: number): Promise<FlowRun> {
  const pages: string[] = [];
  let capturedAt = new Date().toISOString();
  const record = async (current: Page): Promise<string> => {
    const text = (await pageText(current)).replace(/\r\n?/g, '\n');
    capturedAt = new Date().toISOString();
    pages.push(text);
    return text;
  };
  page.setDefaultTimeout(Math.min(30_000, remaining(deadline, timeoutMs)));
  let timer: NodeJS.Timeout | undefined;
  const expired = new Promise<never>((_, reject) => {
    timer = setTimeout(
      () => reject(new CaptureError('timeout', `The flow ${flow.name} did not finish within ${timeoutMs / 1000} s.`)),
      remaining(deadline, timeoutMs),
    );
  });
  let amounts: readonly FlowAmount[];
  try {
    amounts = await Promise.race([flow.run(page, inputs, record), expired]);
  } catch (error) {
    if (error instanceof CaptureError) {
      throw error;
    }
    throw new CaptureError('navigation-failed', `The flow ${flow.name} failed on ${page.url()}: ${firstLine(error)}`, { cause: error });
  } finally {
    clearTimeout(timer);
  }
  if (pages.length === 0) {
    throw new CaptureError('navigation-failed', `The flow ${flow.name} recorded no result page.`);
  }
  return { inputs, pages, amounts, capturedAt };
}

async function takePdf(context: BrowserContext, url: string, options: CaptureOptions, deadline: number, timeoutMs: number): Promise<Snapshot> {
  if (options.flow !== undefined) {
    throw new CaptureError('navigation-failed', `The flow ${options.flow.flow.name} fills a form, and ${url} is a PDF.`);
  }
  if (options.selector !== undefined || options.openDetails === true) {
    throw new CaptureError('invalid-argument', `--selector and --open-details apply to a page only, and ${url} is a PDF: use --pdf-page.`);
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
    flow: null,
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

async function write(
  directory: string,
  options: CaptureOptions,
  meta: CaptureMeta,
  text: Buffer,
  screenshot: Buffer | null,
  amounts: FlowAmounts | null = null,
): Promise<void> {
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
    if (amounts !== null) {
      await writeFile(join(staging, 'amounts.json'), `${JSON.stringify(amounts, null, 2)}\n`);
    }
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

function isPdfBody(body: Uint8Array): boolean {
  return Buffer.from(body.subarray(0, 5)).toString('latin1') === '%PDF-';
}

function isCsv(contentType: string | null): boolean {
  return contentType !== null && /^(text\/csv|application\/csv|application\/vnd\.ms-excel)\b/i.test(contentType);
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
