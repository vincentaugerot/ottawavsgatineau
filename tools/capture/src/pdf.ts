import { getDocument } from 'pdfjs-dist/legacy/build/pdf.mjs';
import { CaptureError } from './errors.ts';

export interface PdfText {
  readonly title: string | null;
  readonly pageCount: number;
  readonly text: string;
}

/** Extracts the text of one page of a PDF (1-based), or of every page when `page` is undefined. */
export async function extractPdfText(data: Uint8Array, page: number | undefined): Promise<PdfText> {
  // pdf.js takes ownership of the buffer it reads: give it a copy.
  const task = getDocument({
    data: new Uint8Array(data),
    disableFontFace: true,
    useSystemFonts: false,
    verbosity: 0,
  });
  const document = await task.promise;
  try {
    const pageCount = document.numPages;
    if (page !== undefined && (page < 1 || page > pageCount)) {
      throw new CaptureError(
        'pdf-page-out-of-range',
        `--pdf-page ${page} is out of range: the document has ${pageCount} page${pageCount === 1 ? '' : 's'}.`,
      );
    }
    const pages = page === undefined ? range(1, pageCount) : [page];
    const texts: string[] = [];
    for (const number of pages) {
      texts.push(await pageText(await document.getPage(number)));
    }
    const { info } = await document.getMetadata();
    const title = typeof (info as { Title?: unknown }).Title === 'string' ? ((info as { Title: string }).Title.trim() || null) : null;
    // Pages of the whole document are separated by a form feed, as pdftotext does.
    return { title, pageCount, text: texts.join('\f\n') };
  } finally {
    await task.destroy();
  }
}

async function pageText(page: { getTextContent(): Promise<{ items: readonly unknown[] }> }): Promise<string> {
  const content = await page.getTextContent();
  let text = '';
  for (const item of content.items) {
    if (typeof item === 'object' && item !== null && 'str' in item) {
      const { str, hasEOL } = item as { str: string; hasEOL?: boolean };
      text += str;
      if (hasEOL === true) {
        text += '\n';
      }
    }
  }
  return text.endsWith('\n') ? text : `${text}\n`;
}

function range(from: number, to: number): number[] {
  return Array.from({ length: to - from + 1 }, (_, index) => from + index);
}
