import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { existsSync } from 'node:fs';
import { mkdir, readFile, stat, writeFile } from 'node:fs/promises';
import type { Server } from 'node:http';
import { join } from 'node:path';
import { after, before, describe, test } from 'node:test';
import type { CaptureMeta } from '../src/capture.ts';
import { closedPort, entries, newCapturesDir, PDF, pngSize, runCapture, startServer, stopServer } from './fixtures.ts';

const sha256 = (bytes: Uint8Array) => createHash('sha256').update(bytes).digest('hex');
const readMeta = async (dir: string) => JSON.parse(await readFile(join(dir, 'meta.json'), 'utf8')) as CaptureMeta;

let server: Server;
let baseUrl: string;
let unreachableUrl: string;

before(async () => {
  ({ server, baseUrl } = await startServer());
  unreachableUrl = `http://127.0.0.1:${await closedPort()}/`;
});

after(async () => {
  await stopServer(server);
});

describe('an HTML page', { concurrency: 3 }, () => {
  test('is captured whole: screenshot of the full page, visible text and its meta', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture(['--url', `${baseUrl}/rates.html`, '--id', '2026-11-24-test-taux', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    assert.deepEqual(await entries(capturesDir), ['2026-11-24-test-taux']);
    const dir = join(capturesDir, '2026-11-24-test-taux');
    assert.deepEqual((await entries(dir)), ['meta.json', 'screenshot.png', 'text.txt']);

    const text = await readFile(join(dir, 'text.txt'));
    const content = text.toString('utf8');
    assert.match(content, /15 % sur la première tranche de 58 523 \$/);
    assert.match(content, /20,5 % sur la tranche suivante/);
    assert.match(content, /Ajouté par le script/);
    assert.doesNotMatch(content, /Texte caché/);
    assert.match(content, /Travail dans une province et résidence dans une autre/);
    assert.doesNotMatch(content, /Texte de la section repliée/);
    assert.ok(content.endsWith('\n'));

    const size = pngSize(await readFile(join(dir, 'screenshot.png')));
    assert.equal(size.width, 1280);
    assert.ok(size.height >= 3000, `full page expected, got a height of ${size.height}`);

    const meta = await readMeta(dir);
    assert.equal(meta.id, '2026-11-24-test-taux');
    assert.equal(meta.requestedUrl, `${baseUrl}/rates.html`);
    assert.equal(meta.finalUrl, `${baseUrl}/rates.html`);
    assert.equal(meta.httpStatus, 200);
    assert.equal(meta.title, "Taux d'impôt fédéral");
    assert.equal(meta.contentType, 'text/html; charset=utf-8');
    assert.equal(meta.kind, 'html');
    assert.equal(meta.selector, null);
    assert.equal(meta.openDetails, false);
    assert.equal(meta.fileSha256, null);
    assert.equal(meta.textSha256, sha256(text));
    assert.deepEqual(meta.files, { screenshot: 'screenshot.png', text: 'text.txt' });
    assert.match(meta.capturedAt, /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{3}Z$/);
    assert.ok(Math.abs(Date.parse(meta.capturedAt) - Date.now()) < 60_000);
    assert.equal(meta.tool.name, '@ottawavsgatineau/capture');
    assert.match(meta.tool.version, /^\d+\.\d+\.\d+$/);
    assert.match(meta.tool.browser ?? '', /^chromium \d+\./);
    assert.equal(meta.acquisition, 'headless-chromium');
    assert.equal(meta.downloadedFile, null);
  });

  test('with a selector, screenshots that zone only and keeps the text of the whole page', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture([
      '--url', `${baseUrl}/rates.html`, '--id', '2026-11-24-test-zone', '--selector', '#rates', '--captures-dir', capturesDir,
    ]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-zone');
    const size = pngSize(await readFile(join(dir, 'screenshot.png')));
    assert.equal(size.width, 400);
    assert.ok(size.height < 200, `zone expected, got a height of ${size.height}`);
    assert.match(await readFile(join(dir, 'text.txt'), 'utf8'), /Bas de page/);
    assert.equal((await readMeta(dir)).selector, '#rates');
  });

  test('with --open-details, opens every closed section before the text and the screenshot', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture(['--url', `${baseUrl}/rates.html`, '--id', '2026-11-24-test-sections', '--open-details', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-sections');
    const content = await readFile(join(dir, 'text.txt'), 'utf8');
    assert.match(content, /Travail dans une province et résidence dans une autre\n+Texte de la section repliée/);
    assert.doesNotMatch(content, /Texte caché/);
    assert.equal((await readMeta(dir)).openDetails, true);
  });

  test('records the final URL after a redirect', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture(['--url', `${baseUrl}/old-rates.html`, '--id', '2026-11-24-test-redirection', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    const meta = await readMeta(join(capturesDir, '2026-11-24-test-redirection'));
    assert.equal(meta.requestedUrl, `${baseUrl}/old-rates.html`);
    assert.equal(meta.finalUrl, `${baseUrl}/rates.html`);
    assert.equal(meta.httpStatus, 200);
  });
});

describe('a PDF', { concurrency: 3 }, () => {
  test('keeps the hash of the file and the text of every page, without a screenshot', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture(['--url', `${baseUrl}/guide.pdf`, '--id', '2026-11-24-test-guide', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-guide');
    assert.deepEqual(await entries(dir), ['meta.json', 'text.txt']);
    const text = await readFile(join(dir, 'text.txt'));
    assert.match(text.toString('utf8'), /Premiere page du guide/);
    assert.match(text.toString('utf8'), /Taux de 14 % en 2026/);

    const meta = await readMeta(dir);
    assert.equal(meta.kind, 'pdf');
    assert.equal(meta.httpStatus, 200);
    assert.equal(meta.contentType, 'application/pdf');
    assert.equal(meta.title, 'Guide de test');
    assert.equal(meta.fileSha256, sha256(PDF));
    assert.equal(meta.textSha256, sha256(text));
    assert.equal(meta.pdfPageCount, 2);
    assert.equal(meta.pdfPage, null);
    assert.deepEqual(meta.files, { screenshot: null, text: 'text.txt' });
  });

  test('with --pdf-page, keeps the text of that page only', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture(['--url', `${baseUrl}/guide.pdf`, '--id', '2026-11-24-test-page', '--pdf-page', '2', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-page');
    const text = await readFile(join(dir, 'text.txt'), 'utf8');
    assert.match(text, /Taux de 14 % en 2026/);
    assert.doesNotMatch(text, /Premiere page/);
    const meta = await readMeta(dir);
    assert.equal(meta.pdfPage, 2);
    assert.equal(meta.fileSha256, sha256(PDF));
  });

  test('refuses a page beyond the document, and writes nothing', async () => {
    const capturesDir = await newCapturesDir();
    const run = await runCapture(['--url', `${baseUrl}/guide.pdf`, '--id', '2026-11-24-test-page', '--pdf-page', '3', '--captures-dir', capturesDir]);

    assert.equal(run.code, 1);
    assert.match(run.stderr, /--pdf-page 3 is out of range: the document has 2 pages/);
    assert.deepEqual(await entries(capturesDir), []);
  });
});

describe('a PDF downloaded by hand (--file)', { concurrency: 3 }, () => {
  const OFFICIAL_URL = 'https://www.revenuquebec.ca/documents/fr/formulaires/tp/2025-12/TP-1.D%282025-12%29.pdf';
  const writeDownload = async (bytes: Uint8Array, name = 'TP-1.D(2025-12).pdf') => {
    const folder = await newCapturesDir();
    const file = join(folder, name);
    await writeFile(file, bytes);
    return file;
  };

  test('records the file under its official URL without fetching anything', async () => {
    const capturesDir = await newCapturesDir();
    const file = await writeDownload(PDF);
    const run = await runCapture(['--url', OFFICIAL_URL, '--file', file, '--id', '2026-11-24-test-manuel', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    assert.match(run.stdout, /manual download  TP-1\.D\(2025-12\)\.pdf/);
    const dir = join(capturesDir, '2026-11-24-test-manuel');
    assert.deepEqual(await entries(dir), ['meta.json', 'text.txt']);
    const text = await readFile(join(dir, 'text.txt'));
    assert.match(text.toString('utf8'), /Premiere page du guide/);
    assert.match(text.toString('utf8'), /Taux de 14 % en 2026/);

    const meta = await readMeta(dir);
    assert.equal(meta.acquisition, 'manual-download');
    assert.equal(meta.requestedUrl, OFFICIAL_URL);
    assert.equal(meta.finalUrl, null);
    assert.equal(meta.httpStatus, null);
    assert.equal(meta.contentType, null);
    assert.equal(meta.locale, null);
    assert.equal(meta.kind, 'pdf');
    assert.equal(meta.title, 'Guide de test');
    assert.equal(meta.fileSha256, sha256(PDF));
    assert.equal(meta.textSha256, sha256(text));
    assert.equal(meta.pdfPageCount, 2);
    assert.equal(meta.pdfPage, null);
    assert.deepEqual(meta.files, { screenshot: null, text: 'text.txt' });
    assert.equal(meta.downloadedFile?.name, 'TP-1.D(2025-12).pdf');
    assert.equal(meta.downloadedFile?.modifiedAt, (await stat(file)).mtime.toISOString());
    assert.equal(meta.tool.browser, null);
    assert.ok(Math.abs(Date.parse(meta.capturedAt) - Date.now()) < 60_000);
  });

  test('with --pdf-page, keeps the text of that page only', async () => {
    const capturesDir = await newCapturesDir();
    const file = await writeDownload(PDF);
    const run = await runCapture(['--url', OFFICIAL_URL, '--file', file, '--pdf-page', '2', '--id', '2026-11-24-test-manuel', '--captures-dir', capturesDir]);

    assert.equal(run.code, 0, run.stderr);
    const dir = join(capturesDir, '2026-11-24-test-manuel');
    const text = await readFile(join(dir, 'text.txt'), 'utf8');
    assert.match(text, /Taux de 14 % en 2026/);
    assert.doesNotMatch(text, /Premiere page/);
    assert.equal((await readMeta(dir)).pdfPage, 2);
  });

  const refused: { name: string; args: (file: string) => string[]; bytes?: Uint8Array; code: number; message: RegExp }[] = [
    { name: 'a file that is not a PDF', args: (file) => ['--url', OFFICIAL_URL, '--file', file], bytes: Buffer.from('<!doctype html><title>Formulaire</title>'), code: 2, message: /is not a PDF/ },
    { name: 'a missing file', args: (file) => ['--url', OFFICIAL_URL, '--file', `${file}.absent`], code: 2, message: /Cannot read --file/ },
    { name: 'a selector', args: (file) => ['--url', OFFICIAL_URL, '--file', file, '--selector', 'body'], code: 2, message: /--selector and --open-details apply to a page only/ },
    { name: 'open details', args: (file) => ['--url', OFFICIAL_URL, '--file', file, '--open-details'], code: 2, message: /--selector and --open-details apply to a page only/ },
    { name: 'a timeout', args: (file) => ['--url', OFFICIAL_URL, '--file', file, '--timeout', '5'], code: 2, message: /--timeout and --locale apply to a fetch only/ },
    { name: 'a relative URL', args: (file) => ['--url', 'TP-1.D.pdf', '--file', file], code: 2, message: /Invalid URL/ },
    { name: 'a page beyond the document', args: (file) => ['--url', OFFICIAL_URL, '--file', file, '--pdf-page', '3'], code: 1, message: /--pdf-page 3 is out of range/ },
  ];
  for (const { name, args, bytes, code, message } of refused) {
    test(`refuses ${name}, and writes nothing`, async () => {
      const capturesDir = await newCapturesDir();
      const file = await writeDownload(bytes ?? PDF);
      const run = await runCapture([...args(file), '--id', '2026-11-24-test-echec', '--captures-dir', capturesDir]);

      assert.equal(run.code, code, run.stderr);
      assert.match(run.stderr, message);
      assert.deepEqual(await entries(capturesDir), []);
    });
  }
});

describe('a capture is immutable', { concurrency: 3 }, () => {
  test('an id that already exists is refused, and the existing capture is left as it was', async () => {
    const capturesDir = await newCapturesDir();
    const dir = join(capturesDir, '2026-11-24-test-taux');
    await mkdir(dir);
    await writeFile(join(dir, 'text.txt'), 'first capture\n');

    const run = await runCapture(['--url', `${baseUrl}/rates.html`, '--id', '2026-11-24-test-taux', '--captures-dir', capturesDir]);

    assert.equal(run.code, 1);
    assert.match(run.stderr, /Capture 2026-11-24-test-taux already exists/);
    assert.deepEqual(await entries(capturesDir), ['2026-11-24-test-taux']);
    assert.deepEqual(await entries(dir), ['text.txt']);
    assert.equal(await readFile(join(dir, 'text.txt'), 'utf8'), 'first capture\n');
  });

  test('a second capture with the same id is refused', async () => {
    const capturesDir = await newCapturesDir();
    const args = ['--url', `${baseUrl}/rates.html`, '--id', '2026-11-24-test-taux', '--captures-dir', capturesDir];
    assert.equal((await runCapture(args)).code, 0);
    const meta = await readFile(join(capturesDir, '2026-11-24-test-taux', 'meta.json'));

    const second = await runCapture(args);

    assert.equal(second.code, 1);
    assert.match(second.stderr, /already exists/);
    assert.deepEqual(await readFile(join(capturesDir, '2026-11-24-test-taux', 'meta.json')), meta);
  });
});

describe('a failed capture writes nothing and exits with a clear error', { concurrency: 3 }, () => {
  const cases: { name: string; args: (base: string) => string[]; code: number; message: RegExp }[] = [
    { name: 'a selector that matches nothing', args: (base) => ['--url', `${base}/rates.html`, '--selector', '#missing'], code: 1, message: /Selector "#missing" matches no visible element/ },
    { name: 'a selector of a hidden element', args: (base) => ['--url', `${base}/rates.html`, '--selector', 'p[style]'], code: 1, message: /matches no visible element/ },
    { name: 'an invalid selector', args: (base) => ['--url', `${base}/rates.html`, '--selector', '##'], code: 2, message: /is not a valid selector/ },
    { name: 'a 404', args: (base) => ['--url', `${base}/missing.html`], code: 1, message: /answered HTTP 404 Not Found/ },
    { name: 'a 500', args: (base) => ['--url', `${base}/server-error`], code: 1, message: /answered HTTP 500 Internal Server Error/ },
    { name: 'a timeout', args: (base) => ['--url', `${base}/slow`, '--timeout', '2'], code: 1, message: /\(timeout\).*did not finish loading within 2 s/ },
    { name: 'an unreachable URL', args: () => ['--url', unreachableUrl], code: 1, message: /\(unreachable\).*net::ERR_CONNECTION_REFUSED/ },
    { name: 'a selector on a PDF', args: (base) => ['--url', `${base}/guide.pdf`, '--selector', 'body'], code: 2, message: /--selector and --open-details apply to a page only/ },
    { name: 'open details on a PDF', args: (base) => ['--url', `${base}/guide.pdf`, '--open-details'], code: 2, message: /--selector and --open-details apply to a page only/ },
    { name: '--pdf-page on a page', args: (base) => ['--url', `${base}/rates.html`, '--pdf-page', '1'], code: 2, message: /--pdf-page applies to a PDF only/ },
  ];
  for (const { name, args, code, message } of cases) {
    test(name, async () => {
      const capturesDir = await newCapturesDir();
      const run = await runCapture([...args(baseUrl), '--id', '2026-11-24-test-echec', '--captures-dir', capturesDir]);

      assert.equal(run.code, code, run.stderr);
      assert.match(run.stderr, message);
      assert.deepEqual(await entries(capturesDir), []);
    });
  }
});

describe('arguments', { concurrency: 3 }, () => {
  const cases: { name: string; args: string[]; message: RegExp }[] = [
    { name: 'a missing --id', args: ['--url', 'http://127.0.0.1/'], message: /--url \(or --flow\) and --id are required/ },
    { name: 'an id in uppercase', args: ['--url', 'http://127.0.0.1/', '--id', '2026-11-24-CRA-taux'], message: /Invalid capture id/ },
    { name: 'an id without a subject', args: ['--url', 'http://127.0.0.1/', '--id', '2026-11-24-cra'], message: /Invalid capture id/ },
    { name: 'an id with a date that does not exist', args: ['--url', 'http://127.0.0.1/', '--id', '2026-02-30-cra-taux'], message: /2026-02-30 is not a calendar date/ },
    { name: 'a relative URL', args: ['--url', 'taux.html', '--id', '2026-11-24-cra-taux'], message: /Invalid URL/ },
    { name: 'a page number that is not a number', args: ['--url', 'http://127.0.0.1/', '--id', '2026-11-24-cra-taux', '--pdf-page', 'deux'], message: /--pdf-page must be a positive integer/ },
    { name: 'an unknown option', args: ['--url', 'http://127.0.0.1/', '--id', '2026-11-24-cra-taux', '--force'], message: /Unknown option '--force'/ },
  ];
  for (const { name, args, message } of cases) {
    test(`${name} is refused with exit code 2`, async () => {
      const capturesDir = await newCapturesDir();
      const run = await runCapture([...args, '--captures-dir', capturesDir]);

      assert.equal(run.code, 2, run.stderr);
      assert.match(run.stderr, message);
      assert.deepEqual(await entries(capturesDir), []);
    });
  }

  test('--help prints the usage', async () => {
    const run = await runCapture(['--help']);
    assert.equal(run.code, 0);
    assert.match(run.stdout, /Usage: pnpm --dir tools\/capture capture --url <url> --id <captureId>/);
  });

  test('the default captures folder is data/captures of the repository', () => {
    assert.ok(existsSync(new URL('../../../src/OttawaVsGatineau', import.meta.url)));
  });
});
