import { inflateRawSync } from 'node:zlib';
import { CaptureError } from './errors.ts';

/**
 * The User-Agent of `--http`: it names the tool and where to read about it, so a site sees who fetches its page and can answer
 * or refuse it. Never the User-Agent of a browser: the tool never passes itself off as a person (docs/architecture.md, D4).
 */
export function honestUserAgent(version: string): string {
  return `ottawavsgatineau-capture/${version} (+https://github.com/vincentaugerot/ottawavsgatineau)`;
}

export interface HttpResponse {
  readonly finalUrl: string;
  readonly status: number;
  readonly statusText: string;
  readonly contentType: string | null;
  readonly body: Buffer;
}

/** Fetches `url` with a plain HTTP client, following redirects, within `timeoutMs` from the request to the last byte read. */
export async function fetchHttp(url: string, userAgent: string, locale: string, timeoutMs: number): Promise<HttpResponse> {
  let response: Response;
  let body: Buffer;
  try {
    response = await fetch(url, {
      redirect: 'follow',
      headers: { 'user-agent': userAgent, 'accept-language': `${locale},${locale.split('-')[0]};q=0.9` },
      signal: AbortSignal.timeout(timeoutMs),
    });
    body = Buffer.from(await response.arrayBuffer());
  } catch (error) {
    if (error instanceof Error && (error.name === 'TimeoutError' || error.name === 'AbortError')) {
      throw new CaptureError('timeout', `${url} did not finish loading within ${timeoutMs / 1000} s.`, { cause: error });
    }
    const code = (error as { cause?: { code?: unknown } }).cause?.code;
    if (typeof code === 'string') {
      throw new CaptureError('unreachable', `${url} is unreachable (${code}).`, { cause: error });
    }
    throw new CaptureError('navigation-failed', `Could not fetch ${url}: ${error instanceof Error ? error.message : String(error)}`, { cause: error });
  }
  return { finalUrl: response.url, status: response.status, statusText: response.statusText, contentType: response.headers.get('content-type'), body };
}

/** Decodes a text body with the charset of its content type, UTF-8 by default, without its byte order mark. */
export function decodeText(body: Uint8Array, contentType: string | null): string {
  const charset = /charset="?([\w-]+)"?/i.exec(contentType ?? '')?.[1] ?? 'utf-8';
  let decoder: TextDecoder;
  try {
    decoder = new TextDecoder(charset);
  } catch {
    decoder = new TextDecoder('utf-8');
  }
  return decoder.decode(body).replace(/^﻿/, '');
}

export function isZip(body: Uint8Array): boolean {
  return body[0] === 0x50 && body[1] === 0x4b && body[2] === 0x03 && body[3] === 0x04;
}

/** The names of the files of a ZIP archive, in the order of its central directory. */
export function zipEntries(archive: Buffer): string[] {
  return centralDirectory(archive).map((entry) => entry.name);
}

/** The bytes of the file `name` of a ZIP archive, stored or deflated. ZIP64 is refused: no source needs it yet. */
export function readZipEntry(archive: Buffer, name: string): Buffer {
  const entry = centralDirectory(archive).find((candidate) => candidate.name === name);
  if (entry === undefined) {
    throw new CaptureError('invalid-argument', `--zip-entry ${name} is not in the archive, which holds ${zipEntries(archive).join(', ')}.`);
  }
  if (archive.readUInt32LE(entry.localOffset) !== 0x04034b50) {
    throw new CaptureError('navigation-failed', `The archive is damaged: no local header for ${name}.`);
  }
  const start = entry.localOffset + 30 + archive.readUInt16LE(entry.localOffset + 26) + archive.readUInt16LE(entry.localOffset + 28);
  const data = archive.subarray(start, start + entry.compressedSize);
  const content = entry.method === 0 ? Buffer.from(data) : entry.method === 8 ? inflateRawSync(data) : null;
  if (content === null) {
    throw new CaptureError('navigation-failed', `${name} is compressed with method ${entry.method}, which the tool does not read.`);
  }
  if (content.length !== entry.size) {
    throw new CaptureError('navigation-failed', `The archive is damaged: ${name} has ${content.length} bytes instead of ${entry.size}.`);
  }
  return content;
}

interface ZipEntry {
  readonly name: string;
  readonly method: number;
  readonly compressedSize: number;
  readonly size: number;
  readonly localOffset: number;
}

function centralDirectory(archive: Buffer): ZipEntry[] {
  // The end of central directory record is in the last 64 KiB and 22 bytes, after the comment of the archive.
  let end = -1;
  for (let offset = archive.length - 22; offset >= Math.max(0, archive.length - 65_557); offset--) {
    if (archive.readUInt32LE(offset) === 0x06054b50) {
      end = offset;
      break;
    }
  }
  if (end < 0) {
    throw new CaptureError('navigation-failed', 'The archive is not a ZIP file the tool can read: no end of central directory.');
  }
  const count = archive.readUInt16LE(end + 10);
  let offset = archive.readUInt32LE(end + 16);
  if (count === 0xffff || offset === 0xffffffff) {
    throw new CaptureError('navigation-failed', 'The archive is a ZIP64 file, which the tool does not read.');
  }
  const entries: ZipEntry[] = [];
  for (let index = 0; index < count; index++) {
    if (archive.readUInt32LE(offset) !== 0x02014b50) {
      throw new CaptureError('navigation-failed', 'The archive is damaged: its central directory is cut.');
    }
    const nameLength = archive.readUInt16LE(offset + 28);
    const entry = {
      name: archive.toString('utf8', offset + 46, offset + 46 + nameLength),
      method: archive.readUInt16LE(offset + 10),
      compressedSize: archive.readUInt32LE(offset + 20),
      size: archive.readUInt32LE(offset + 24),
      localOffset: archive.readUInt32LE(offset + 42),
    };
    if (entry.compressedSize === 0xffffffff || entry.size === 0xffffffff || entry.localOffset === 0xffffffff) {
      throw new CaptureError('navigation-failed', 'The archive is a ZIP64 file, which the tool does not read.');
    }
    entries.push(entry);
    offset += 46 + nameLength + archive.readUInt16LE(offset + 30) + archive.readUInt16LE(offset + 32);
  }
  return entries;
}

/** One condition of `--csv-where`: the column and the values it may hold, one of them at least. */
export interface CsvCondition {
  readonly column: string;
  readonly values: readonly string[];
}

/**
 * Groups the `--csv-where <column>=<value>` options: the values of one column are alternatives, the columns must all match.
 * The text after the first `=` is the value, kept as written.
 */
export function csvConditions(options: readonly string[]): CsvCondition[] {
  const byColumn = new Map<string, string[]>();
  for (const option of options) {
    const equals = option.indexOf('=');
    if (equals <= 0) {
      throw new CaptureError('invalid-argument', `--csv-where must be <column>=<value>, got "${option}".`);
    }
    const column = option.slice(0, equals);
    byColumn.set(column, [...(byColumn.get(column) ?? []), option.slice(equals + 1)]);
  }
  return [...byColumn].map(([column, values]) => ({ column, values }));
}

export interface FilteredCsv {
  /** The header line and the lines of the rows kept, each as the file writes it. */
  readonly text: string;
  readonly delimiter: string;
  readonly rows: number;
}

/**
 * Keeps the header and the rows of a CSV that match every condition, each line byte for byte as the file writes it, so a citation
 * quotes the line itself. The delimiter is that of the header, a semicolon (the French tables of Statistics Canada) or a comma.
 */
export function filterCsv(text: string, conditions: readonly CsvCondition[]): FilteredCsv {
  const records = csvRecords(text);
  const header = records[0];
  if (header === undefined) {
    throw new CaptureError('navigation-failed', 'The CSV file is empty.');
  }
  const delimiter = header.delimiter;
  const columns = header.fields;
  const indexes = conditions.map((condition) => {
    const index = columns.indexOf(condition.column);
    if (index < 0) {
      throw new CaptureError('invalid-argument', `--csv-where names the column "${condition.column}", which the CSV does not have: ${columns.map((column) => `"${column}"`).join(', ')}.`);
    }
    return { index, values: new Set(condition.values) };
  });
  const kept = records.slice(1).filter((record) => indexes.every(({ index, values }) => values.has(record.fields[index] ?? '')));
  if (kept.length === 0) {
    throw new CaptureError('invalid-argument', `No row of the CSV matches every --csv-where: check each value against the file.`);
  }
  return { text: [header, ...kept].map((record) => record.line).join('\n'), delimiter, rows: kept.length };
}

interface CsvRecord {
  readonly line: string;
  readonly fields: readonly string[];
  readonly delimiter: string;
}

/** The records of a CSV (RFC 4180: quoted fields, doubled quotes, line breaks inside quotes), each with its text as written. */
function csvRecords(text: string): CsvRecord[] {
  const firstLine = text.slice(0, text.search(/\r?\n|$/));
  const delimiter = (firstLine.match(/;/g)?.length ?? 0) > (firstLine.match(/,/g)?.length ?? 0) ? ';' : ',';
  const records: CsvRecord[] = [];
  let fields: string[] = [];
  let field = '';
  let quoted = false;
  let start = 0;
  const endRecord = (end: number) => {
    fields.push(field);
    const line = text.slice(start, end);
    if (line !== '') {
      records.push({ line, fields, delimiter });
    }
    fields = [];
    field = '';
  };
  for (let index = 0; index < text.length; index++) {
    const character = text[index];
    if (quoted) {
      if (character === '"' && text[index + 1] === '"') {
        field += '"';
        index++;
      } else if (character === '"') {
        quoted = false;
      } else {
        field += character;
      }
    } else if (character === '"') {
      quoted = true;
    } else if (character === delimiter) {
      fields.push(field);
      field = '';
    } else if (character === '\n' || character === '\r') {
      endRecord(index);
      if (character === '\r' && text[index + 1] === '\n') {
        index++;
      }
      start = index + 1;
    } else {
      field += character;
    }
  }
  endRecord(text.length);
  return records;
}
