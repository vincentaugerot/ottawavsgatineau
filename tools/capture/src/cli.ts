import { resolve } from 'node:path';
import { parseArgs } from 'node:util';
import { capture, DEFAULT_FLOW_TIMEOUT_MS, DEFAULT_TIMEOUT_MS } from './capture.ts';
import { CaptureError, exitCodeOf } from './errors.ts';
import { readCase } from './flow.ts';
import { FLOWS, flowNamed } from './flows.ts';
import { casePathOf, DEFAULT_CAPTURES_DIR } from './repository.ts';

const USAGE = `Usage: pnpm --dir tools/capture capture --url <url> --id <captureId> [options]
       pnpm --dir tools/capture capture --flow <name> --case <case.json> [--adult <n>] --id <captureId> [--url <url>]

Captures a source into data/captures/<captureId>/: screenshot.png (none for a PDF), text.txt and meta.json.
With --flow, fills the form of a calculator with the data of a reference case first, keeps the text of each result
page and the screenshot of the last one, and writes the amounts it reads into amounts.json.

Options:
  --url <url>             Absolute http or https URL of the page or PDF.
  --file <path>           A PDF downloaded by hand from --url, for a source that refuses headless Chromium:
                          nothing is fetched, the file is recorded as a manual download.
  --http                  Fetch the source with a plain HTTP client, under the honest User-Agent of the tool, instead of
                          headless Chromium: for a site that serves that client but refuses the browser. No screenshot.
                          Reads a page, a PDF, a CSV, or a CSV in a ZIP archive.
  --zip-entry <name>      With --http, the file of a ZIP archive whose text is kept, when the archive holds several.
  --csv-where <col>=<v>   With --http, keep only the rows of the CSV whose column <col> is <v>, with its header line, each
                          line as served. Repeat it: the values of one column are alternatives, the columns must all match.
  --id <captureId>        <yyyy-mm-dd>-<publisher>-<subject>, such as 2026-11-25-cra-taux-federaux.
  --flow <name>           A scripted run of a calculator of tools/capture/flows/: ${FLOWS.map((flow) => flow.name).join(', ')}.
                          --url then defaults to the official URL of the calculator.
  --case <path>           With --flow, the reference case of data/reference-cases/ whose data the flow enters.
  --adult <n>             With --flow, for a calculator that computes one adult (cra-pdoc), the adult of a couple whose
                          data it enters, 1 or 2; refused for a single person or a flow that enters the whole household.
  --selector <css>        Screenshot this zone of the page instead of the whole page.
  --open-details          Open every <details> element of the page before the screenshot and the text (HTML only),
                          for a value shown in a section the reader expands.
  --pdf-page <n>          Keep the text of page n of a PDF (from 1) instead of the whole document.
  --timeout <seconds>     Budget of the loading of the source (default ${DEFAULT_TIMEOUT_MS / 1000}, ${DEFAULT_FLOW_TIMEOUT_MS / 1000} for a flow).
  --locale <locale>       Locale of the browser and its Accept-Language (default fr-CA).
  --captures-dir <path>   Folder of the captures (default data/captures of the repository).
  --help                  Print this help.

Exit codes: 0 captured, 1 capture failed, 2 wrong argument.`;

async function main(argv: readonly string[]): Promise<number> {
  let values;
  try {
    ({ values } = parseArgs({
      args: [...argv],
      strict: true,
      allowPositionals: false,
      options: {
        url: { type: 'string' },
        id: { type: 'string' },
        selector: { type: 'string' },
        'pdf-page': { type: 'string' },
        'open-details': { type: 'boolean' },
        timeout: { type: 'string' },
        locale: { type: 'string' },
        file: { type: 'string' },
        http: { type: 'boolean' },
        'zip-entry': { type: 'string' },
        'csv-where': { type: 'string', multiple: true },
        flow: { type: 'string' },
        case: { type: 'string' },
        adult: { type: 'string' },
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
  if ((values.flow === undefined) !== (values.case === undefined)) {
    return usageError('--flow and --case go together: a flow enters the data of a reference case.');
  }
  if ((values.url === undefined && values.flow === undefined) || values.id === undefined) {
    return usageError('--url (or --flow) and --id are required.');
  }
  if (values.adult !== undefined && values.flow === undefined) {
    return usageError('--adult goes with --flow: it chooses the adult of a couple whose data the flow enters.');
  }
  const adult = values.adult === undefined ? undefined : parsePositiveInteger('--adult', values.adult);
  if (adult === null) {
    return 2;
  }
  const pdfPage = values['pdf-page'] === undefined ? undefined : parsePositiveInteger('--pdf-page', values['pdf-page']);
  const timeout = values.timeout === undefined ? undefined : parsePositiveInteger('--timeout', values.timeout);
  if (pdfPage === null || timeout === null) {
    return 2;
  }
  // pnpm runs the script from tools/capture: a relative path is read from the folder the command was typed in.
  const base = process.env.INIT_CWD ?? process.cwd();
  const capturesDir = values['captures-dir'] === undefined ? DEFAULT_CAPTURES_DIR : resolve(base, values['captures-dir']);

  try {
    const flow =
      values.flow === undefined || values.case === undefined
        ? undefined
        : {
            flow: flowNamed(values.flow),
            referenceCase: readCase(resolve(base, values.case)),
            casePath: casePathOf(resolve(base, values.case)),
            adult,
          };
    const { directory, meta } = await capture({
      url: values.url ?? flow?.flow.url ?? '',
      id: values.id,
      capturesDir,
      selector: values.selector,
      openDetails: values['open-details'] === true ? true : undefined,
      pdfPage,
      timeoutMs: timeout === undefined ? undefined : timeout * 1000,
      locale: values.locale,
      file: values.file === undefined ? undefined : resolve(base, values.file),
      http: values.http === true ? true : undefined,
      zipEntry: values['zip-entry'],
      csvWhere: values['csv-where'],
      flow,
    });
    console.log(`Captured ${meta.requestedUrl} into ${directory}`);
    if (meta.request !== undefined) {
      console.log(`  plain HTTP    ${meta.request.userAgent}`);
      console.log(`  final URL     ${meta.finalUrl}`);
      console.log(`  HTTP status   ${meta.httpStatus}`);
      if (meta.request.zipEntry !== null) {
        console.log(`  zip entry     ${meta.request.zipEntry}`);
      }
      if (meta.request.csvRows !== null) {
        console.log(`  CSV rows      ${meta.request.csvRows} kept, with the header`);
      }
    } else if (meta.downloadedFile !== null) {
      console.log(`  manual download  ${meta.downloadedFile.name}, modified at ${meta.downloadedFile.modifiedAt}`);
    } else {
      console.log(`  final URL     ${meta.finalUrl}`);
      console.log(`  HTTP status   ${meta.httpStatus}`);
    }
    console.log(`  title         ${meta.title ?? '(none)'}`);
    console.log(`  content type  ${meta.contentType ?? '(none)'}`);
    console.log(`  captured at   ${meta.capturedAt}`);
    console.log(`  text SHA-256  ${meta.textSha256}`);
    if (meta.flow !== undefined && meta.flow !== null) {
      const of = meta.flow.adult === undefined ? '' : `, adult ${meta.flow.adult}`;
      console.log(`  flow          ${meta.flow.name}, case ${meta.flow.case}${of}, ${meta.flow.pages} result page(s), amounts in amounts.json`);
    }
    if (meta.fileSha256 !== null) {
      const of = meta.kind === 'pdf' ? ` (${meta.pdfPageCount} pages, text of ${meta.pdfPage === null ? 'every page' : `page ${meta.pdfPage}`})` : ` (${meta.kind}, as served)`;
      console.log(`  file SHA-256  ${meta.fileSha256}${of}`);
    }
    return 0;
  } catch (error) {
    if (error instanceof CaptureError) {
      console.error(`capture failed (${error.kind}): ${error.message}`);
      if (error.kind === 'invalid-argument') {
        console.error('Run with --help for the usage.');
      }
    } else {
      console.error('capture failed:', error);
    }
    return exitCodeOf(error);
  }
}

function parsePositiveInteger(name: string, value: string): number | null {
  if (!/^[1-9]\d*$/.test(value)) {
    usageError(`${name} must be a positive integer, got "${value}".`);
    return null;
  }
  return Number(value);
}

function usageError(message: string): number {
  console.error(`capture failed (invalid-argument): ${message}`);
  console.error('Run with --help for the usage.');
  return 2;
}

process.exitCode = await main(process.argv.slice(2));
