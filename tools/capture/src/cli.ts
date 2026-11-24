import { relative, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';
import { parseArgs } from 'node:util';
import { capture, DEFAULT_FLOW_TIMEOUT_MS, DEFAULT_TIMEOUT_MS } from './capture.ts';
import { CaptureError, exitCodeOf } from './errors.ts';
import { readCase } from './flow.ts';
import { FLOWS, flowNamed } from './flows.ts';

const USAGE = `Usage: pnpm --dir tools/capture capture --url <url> --id <captureId> [options]
       pnpm --dir tools/capture capture --flow <name> --case <case.json> --id <captureId> [--url <url>]

Captures a source into data/captures/<captureId>/: screenshot.png (none for a PDF), text.txt and meta.json.
With --flow, fills the form of a calculator with the data of a reference case first, keeps the text of each result
page and the screenshot of the last one, and writes the amounts it reads into amounts.json.

Options:
  --url <url>             Absolute http or https URL of the page or PDF.
  --file <path>           A PDF downloaded by hand from --url, for a source that refuses headless Chromium:
                          nothing is fetched, the file is recorded as a manual download.
  --id <captureId>        <yyyy-mm-dd>-<publisher>-<subject>, such as 2026-11-25-cra-taux-federaux.
  --flow <name>           A scripted run of a calculator of tools/capture/flows/: ${FLOWS.map((flow) => flow.name).join(', ')}.
                          --url then defaults to the official URL of the calculator.
  --case <path>           With --flow, the reference case of data/reference-cases/ whose data the flow enters.
  --selector <css>        Screenshot this zone of the page instead of the whole page.
  --pdf-page <n>          Keep the text of page n of a PDF (from 1) instead of the whole document.
  --timeout <seconds>     Budget of the loading of the source (default ${DEFAULT_TIMEOUT_MS / 1000}, ${DEFAULT_FLOW_TIMEOUT_MS / 1000} for a flow).
  --locale <locale>       Locale of the browser and its Accept-Language (default fr-CA).
  --captures-dir <path>   Folder of the captures (default data/captures of the repository).
  --help                  Print this help.

Exit codes: 0 captured, 1 capture failed, 2 wrong argument.`;

const REPOSITORY = fileURLToPath(new URL('../../../', import.meta.url));
const DEFAULT_CAPTURES_DIR = fileURLToPath(new URL('../../../data/captures', import.meta.url));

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
        timeout: { type: 'string' },
        locale: { type: 'string' },
        file: { type: 'string' },
        flow: { type: 'string' },
        case: { type: 'string' },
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
        : { flow: flowNamed(values.flow), referenceCase: readCase(resolve(base, values.case)), casePath: casePathOf(resolve(base, values.case)) };
    const { directory, meta } = await capture({
      url: values.url ?? flow?.flow.url ?? '',
      id: values.id,
      capturesDir,
      selector: values.selector,
      pdfPage,
      timeoutMs: timeout === undefined ? undefined : timeout * 1000,
      locale: values.locale,
      file: values.file === undefined ? undefined : resolve(base, values.file),
      flow,
    });
    console.log(`Captured ${meta.requestedUrl} into ${directory}`);
    if (meta.downloadedFile !== null) {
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
      console.log(`  flow          ${meta.flow.name}, case ${meta.flow.case}, ${meta.flow.pages} result page(s), amounts in amounts.json`);
    }
    if (meta.fileSha256 !== null) {
      console.log(`  file SHA-256  ${meta.fileSha256} (${meta.pdfPageCount} pages, text of ${meta.pdfPage === null ? 'every page' : `page ${meta.pdfPage}`})`);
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

/** A case of the repository by its path from the root of the repository, as the case files name each other; any other by its full path. */
function casePathOf(path: string): string {
  const fromRoot = relative(REPOSITORY, path);
  return fromRoot.startsWith('..') ? path : fromRoot.split(sep).join('/');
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
