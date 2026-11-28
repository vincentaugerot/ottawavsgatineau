import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { mkdtemp, readdir } from 'node:fs/promises';
import { createServer, type Server } from 'node:http';
import type { AddressInfo } from 'node:net';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { crc32, deflateRawSync } from 'node:zlib';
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

/** A table of Statistics Canada in French: a semicolon between quoted fields, a byte order mark, CRLF line ends. */
export const TABLE_CSV =
  '﻿"PÉRIODE DE RÉFÉRENCE";"GÉO";"Quintile";"Catégorie";"VALEUR"\r\n'
  + '"2022";"Canada";"Tous les quintiles";"Dépenses totales";"99 000"\r\n'
  + '"2023";"Canada";"Tous les quintiles";"Dépenses totales";"105367"\r\n'
  + '"2023";"Canada";"Quintile inférieur";"Aliments achetés au magasin";"5 012"\r\n'
  + '"2023";"Ontario";"Tous les quintiles";"Dépenses totales";"117000"\r\n'
  + '"2023";"Canada";"Quintile supérieur";"Vêtements; chaussures ""enfants""";"1 940"\r\n';
export const TABLE_METADATA = '"Titre du tableau"\r\n"Dépenses des ménages selon le quintile"\r\n';
/** The archive of a table, as Statistics Canada serves it: its data, deflated, then its metadata, stored. */
export const TABLE_ZIP = buildZip([
  { name: '11100223.csv', content: Buffer.from(TABLE_CSV, 'utf8'), deflate: true },
  { name: '11100223_MetaData.csv', content: Buffer.from(TABLE_METADATA, 'utf8'), deflate: false },
]);
/** A page that refuses headless Chromium, as a security check does, and serves any other client its User-Agent. */
const browserCheckPage = (userAgent: string) =>
  `<!doctype html><html lang="fr"><head><meta charset="utf-8"><title>Le Quotidien</title><link rel="stylesheet" href="/style.css"></head>`
  + `<body><h1>Enquête sur les dépenses des ménages, 2023</h1><p>Dépenses moyennes : 105 367 $</p>`
  + `<p style="display:none">Texte caché</p><script>document.write('Ajouté par le script')</script>`
  + `<p>Client : ${userAgent.replace(/[<&]/g, '')}</p></body></html>`;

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
    const userAgent = request.headers['user-agent'] ?? '';
    // A page of a calculator reads its query string itself (`?years=`).
    const path = new URL(request.url ?? '/', 'http://localhost').pathname;
    switch (path) {
      case '/quotidien.html':
        if (userAgent.includes('HeadlessChrome')) {
          response.writeHead(403, { 'content-type': 'text/html; charset=utf-8' });
          response.end('<title>Vérification de sécurité</title>');
          return;
        }
        response.writeHead(200, { 'content-type': 'text/html; charset=UTF-8' });
        response.end(browserCheckPage(userAgent));
        return;
      case '/old-table.zip':
        response.writeHead(302, { location: '/table.zip' });
        response.end();
        return;
      case '/table.zip':
        response.writeHead(200, { 'content-type': 'application/zip', 'content-length': TABLE_ZIP.length });
        response.end(TABLE_ZIP);
        return;
      case '/table.csv':
        response.writeHead(200, { 'content-type': 'text/csv; charset=utf-8' });
        response.end(TABLE_CSV);
        return;
      case '/guide-octet.pdf':
        // A PDF served without its content type, as some servers do: the tool recognizes it by its first bytes.
        response.writeHead(200, { 'content-type': 'application/octet-stream' });
        response.end(PDF);
        return;
      case '/quebec.html':
      case '/taxtips.html':
      case '/cfbc.html':
        response.writeHead(200, { 'content-type': 'text/html; charset=utf-8' });
        response.end(path === '/quebec.html' ? QUEBEC_PAGE : path === '/taxtips.html' ? TAXTIPS_PAGE : CFBC_PAGE);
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

/** A ZIP archive (no ZIP64), each file stored or deflated, with its CRC-32 and a central directory. */
function buildZip(files: readonly { name: string; content: Buffer; deflate: boolean }[]): Buffer {
  const locals: Buffer[] = [];
  const centrals: Buffer[] = [];
  let offset = 0;
  for (const file of files) {
    const name = Buffer.from(file.name, 'utf8');
    const data = file.deflate ? deflateRawSync(file.content) : file.content;
    // The fields that the local header and the central directory share, from "version needed" to the length of the name.
    const shared = (header: Buffer, at: number) => {
      header.writeUInt16LE(20, at);
      header.writeUInt16LE(0x0800, at + 2); // UTF-8 names
      header.writeUInt16LE(file.deflate ? 8 : 0, at + 4);
      header.writeUInt32LE(0, at + 6); // time and date
      header.writeUInt32LE(crc32(file.content), at + 10);
      header.writeUInt32LE(data.length, at + 14);
      header.writeUInt32LE(file.content.length, at + 18);
      header.writeUInt16LE(name.length, at + 22);
    };
    const local = Buffer.alloc(30);
    local.writeUInt32LE(0x04034b50, 0);
    shared(local, 4);
    const central = Buffer.alloc(46);
    central.writeUInt32LE(0x02014b50, 0);
    central.writeUInt16LE(20, 4); // version made by
    shared(central, 6);
    central.writeUInt32LE(offset, 42);
    locals.push(local, name, data);
    centrals.push(central, name);
    offset += local.length + name.length + data.length;
  }
  const directory = Buffer.concat(centrals);
  const end = Buffer.alloc(22);
  end.writeUInt32LE(0x06054b50, 0);
  end.writeUInt16LE(files.length, 8);
  end.writeUInt16LE(files.length, 10);
  end.writeUInt32LE(directory.length, 12);
  end.writeUInt32LE(offset, 16);
  return Buffer.concat([...locals, directory, end]);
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
