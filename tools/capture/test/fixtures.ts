import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { mkdtemp, readdir } from 'node:fs/promises';
import { createServer, type Server } from 'node:http';
import type { AddressInfo } from 'node:net';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { CFBC_PAGE, PDOC_PAGE, QUEBEC_PAGE, TAXTIPS_PAGE } from './oracle-pages.ts';

export const RATES_PAGE = `<!doctype html>
<html lang="fr">
<head><meta charset="utf-8"><title>Taux d'impôt fédéral</title></head>
<body style="margin:0">
  <h1>Taux d'impôt fédéral pour 2026</h1>
  <table id="rates" style="width:400px">
    <tr><td>15 % sur la première tranche de 58 523 $</td></tr>
    <tr><td>20,5 % sur la tranche suivante</td></tr>
  </table>
  <p style="display:none">Texte caché</p>
  <details><summary>Travail dans une province et résidence dans une autre</summary><p>Texte de la section repliée</p></details>
  <div style="height:3000px">Bas de page</div>
  <script>document.addEventListener('DOMContentLoaded', () => {
    const p = document.createElement('p');
    p.textContent = 'Ajouté par le script';
    document.body.appendChild(p);
  });</script>
</body>
</html>`;

export const PDF_PAGES = ['Premiere page du guide', 'Taux de 14 % en 2026'];
export const PDF = buildPdf(PDF_PAGES, 'Guide de test');

/** A local server of the pages the tests capture. Nothing reaches the Internet. */
export async function startServer(): Promise<{ server: Server; baseUrl: string }> {
  const server = createServer((request, response) => {
    // The payroll calculator answers its page at the path of each of its steps, as a single-page application does.
    if (request.url?.startsWith('/pdoc/beta/') === true) {
      response.writeHead(200, { 'content-type': 'text/html; charset=utf-8' });
      response.end(PDOC_PAGE);
      return;
    }
    switch (request.url) {
      case '/quebec.html':
      case '/taxtips.html':
      case '/cfbc.html':
        response.writeHead(200, { 'content-type': 'text/html; charset=utf-8' });
        response.end(request.url === '/quebec.html' ? QUEBEC_PAGE : request.url === '/taxtips.html' ? TAXTIPS_PAGE : CFBC_PAGE);
        return;
      case '/rates.html':
        response.writeHead(200, { 'content-type': 'text/html; charset=utf-8' });
        response.end(RATES_PAGE);
        return;
      case '/old-rates.html':
        response.writeHead(301, { location: '/rates.html' });
        response.end();
        return;
      case '/guide.pdf':
        response.writeHead(200, { 'content-type': 'application/pdf', 'content-length': PDF.length });
        response.end(PDF);
        return;
      case '/server-error':
        response.writeHead(500, { 'content-type': 'text/plain' });
        response.end('boom');
        return;
      case '/slow':
        // Never answers: the capture has to give up on its own.
        return;
      default:
        response.writeHead(404, { 'content-type': 'text/plain' });
        response.end('not found');
    }
  });
  server.listen(0, '127.0.0.1');
  await once(server, 'listening');
  const { port } = server.address() as AddressInfo;
  return { server, baseUrl: `http://127.0.0.1:${port}` };
}

/** A port of 127.0.0.1 that nothing listens on: taken, then released. */
export async function closedPort(): Promise<number> {
  const server = createServer();
  server.listen(0, '127.0.0.1');
  await once(server, 'listening');
  const { port } = server.address() as AddressInfo;
  server.close();
  await once(server, 'close');
  return port;
}

export async function stopServer(server: Server): Promise<void> {
  server.closeAllConnections();
  server.close();
  await once(server, 'close');
}

export interface Run {
  readonly code: number | null;
  readonly stdout: string;
  readonly stderr: string;
}

const CLI = fileURLToPath(new URL('../src/cli.ts', import.meta.url));

/** Runs the command line as an agent does, with its own captures folder. */
export async function runCapture(args: readonly string[]): Promise<Run> {
  const child = spawn(process.execPath, [CLI, ...args], { stdio: ['ignore', 'pipe', 'pipe'] });
  let stdout = '';
  let stderr = '';
  child.stdout.setEncoding('utf8').on('data', (chunk: string) => (stdout += chunk));
  child.stderr.setEncoding('utf8').on('data', (chunk: string) => (stderr += chunk));
  const [code] = (await once(child, 'close')) as [number | null];
  return { code, stdout, stderr };
}

export async function newCapturesDir(): Promise<string> {
  return mkdtemp(join(tmpdir(), 'capture-test-'));
}

/** Every entry of the captures folder, staging folders included. */
export async function entries(capturesDir: string): Promise<string[]> {
  return (await readdir(capturesDir)).sort();
}

/** Width and height of a PNG, read from its IHDR chunk. */
export function pngSize(png: Buffer): { width: number; height: number } {
  if (png.subarray(0, 8).toString('hex') !== '89504e470d0a1a0a') {
    throw new Error('not a PNG');
  }
  return { width: png.readUInt32BE(16), height: png.readUInt32BE(20) };
}

/** A minimal PDF, one line of Helvetica text per page, with a correct cross-reference table. */
function buildPdf(pages: readonly string[], title: string): Buffer {
  const objects: string[] = [];
  const pageIds = pages.map((_, index) => 4 + index * 2);
  objects[1] = '<< /Type /Catalog /Pages 2 0 R >>';
  objects[2] = `<< /Type /Pages /Kids [${pageIds.map((id) => `${id} 0 R`).join(' ')}] /Count ${pages.length} >>`;
  objects[3] = '<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>';
  pages.forEach((text, index) => {
    const content = `BT /F1 18 Tf 72 720 Td (${text}) Tj ET`;
    objects[pageIds[index]!] =
      '<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 3 0 R >> >> ' +
      `/Contents ${pageIds[index]! + 1} 0 R >>`;
    objects[pageIds[index]! + 1] = `<< /Length ${content.length} >>\nstream\n${content}\nendstream`;
  });
  const infoId = objects.length;
  objects[infoId] = `<< /Title (${title}) >>`;

  let pdf = '%PDF-1.4\n';
  const offsets: number[] = [];
  for (let id = 1; id < objects.length; id++) {
    offsets[id] = pdf.length;
    pdf += `${id} 0 obj\n${objects[id]}\nendobj\n`;
  }
  const xref = pdf.length;
  pdf += `xref\n0 ${objects.length}\n0000000000 65535 f \n`;
  for (let id = 1; id < objects.length; id++) {
    pdf += `${String(offsets[id]).padStart(10, '0')} 00000 n \n`;
  }
  pdf += `trailer\n<< /Size ${objects.length} /Root 1 0 R /Info ${infoId} 0 R >>\nstartxref\n${xref}\n%%EOF\n`;
  return Buffer.from(pdf, 'latin1');
}
