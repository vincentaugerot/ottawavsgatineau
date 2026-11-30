// The reference cases of a year, read at build time from data/reference-cases/<year>/ (task 4.10, D5): data files, written by hand
// before the code and checked by ReferenceCasesTests, that the page Méthode et sources shows as they are, without any calculation.
// The API does not serve them (data/README.md): they are not cited values but what the calculation must find, and the oracles
// that check it. Only the fields that the page shows are typed; a file whose shape the page cannot read stops the build.
import { existsSync, readdirSync, readFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";

export interface OracleComparison {
  readonly label: string;
  readonly amount: number;
  readonly add: readonly string[];
  readonly subtract?: readonly string[];
  readonly expected: number;
  readonly gap: number;
  readonly explanation?: string;
}

export interface Oracle {
  readonly source: string;
  readonly capture: string;
  readonly flow: string;
  readonly adult?: number;
  readonly lines: readonly OracleComparison[];
  readonly counterCheck?: { readonly on: string; readonly capture?: string; readonly note?: string };
}

export interface ReferenceCase {
  readonly id: string;
  readonly year: number;
  readonly side: "ottawa" | "gatineau";
  readonly household: { readonly description: string };
  readonly worksheet: string;
  readonly forms: readonly { readonly id: string; readonly source: string; readonly capture: string }[];
  readonly lines: readonly { readonly id: string; readonly amount: number }[];
  readonly oracles: readonly Oracle[];
  readonly verification: { readonly status: string; readonly by: string; readonly on: string; readonly note?: string };
}

/** The folder data/reference-cases/ of the repository: the first one up from the working folder (web/ for pnpm --dir web). */
export function referenceCasesFolder(from: string = process.cwd()): string {
  for (let folder = resolve(from); ; folder = dirname(folder)) {
    const candidate = join(folder, "data", "reference-cases");
    if (existsSync(candidate)) {
      return candidate;
    }
    if (dirname(folder) === folder) {
      throw new Error(`data/reference-cases/: not found above ${from}.`);
    }
  }
}

function fail(file: string, message: string): never {
  throw new Error(`data/reference-cases/${file}: ${message} (src/method/cases.ts).`);
}

function isArray(value: unknown): value is readonly unknown[] {
  return Array.isArray(value);
}

/** A case as its file writes it, after the checks of the fields that the page reads: the shape itself is ReferenceCasesTests'. */
export function readCase(file: string, json: unknown, year: number): ReferenceCase {
  const value = json as Partial<ReferenceCase> | null;
  const id = file.replace(/^\d+\//, "").replace(/\.json$/, "");
  if (value === null || typeof value !== "object") {
    fail(file, "not an object");
  }
  if (value.id !== id || value.year !== year) {
    fail(file, `its id and year are not those of its file (${String(value.id)}, ${String(value.year)})`);
  }
  if (value.side !== "ottawa" && value.side !== "gatineau") {
    fail(file, `its side « ${String(value.side)} » is neither ottawa nor gatineau`);
  }
  if (typeof value.household?.description !== "string" || typeof value.worksheet !== "string" || typeof value.verification?.status !== "string") {
    fail(file, "its household, its worksheet or its verification is missing");
  }
  if (!isArray(value.forms) || !isArray(value.lines) || !isArray(value.oracles)) {
    fail(file, "its forms, its lines or its oracles are not lists");
  }
  for (const oracle of value.oracles) {
    if (typeof oracle.source !== "string" || typeof oracle.capture !== "string" || !isArray(oracle.lines)) {
      fail(file, "an oracle has no source, capture or lines");
    }
    for (const comparison of oracle.lines) {
      if (typeof comparison.label !== "string" || typeof comparison.amount !== "number" || typeof comparison.expected !== "number" || typeof comparison.gap !== "number" || !isArray(comparison.add)) {
        fail(file, `the comparison « ${String(comparison.label)} » of the oracle ${oracle.source} is incomplete`);
      }
    }
  }
  return value as ReferenceCase;
}

/** The names of the files of the reference cases of a year, in their order; none for a year without its folder. */
function caseFiles(year: number, folder: string): readonly string[] {
  const yearFolder = join(folder, String(year));
  return existsSync(yearFolder) ? readdirSync(yearFolder).filter((name) => name.endsWith(".json")).sort() : [];
}

/** Whether data/reference-cases/<year>/ holds at least one reference case: a year that the site may show (task 5.2). */
export function hasReferenceCases(year: number, folder: string = referenceCasesFolder()): boolean {
  return caseFiles(year, folder).length > 0;
}

/** The years of data/reference-cases/ that hold reference cases, in their order. */
export function referenceCaseYears(folder: string = referenceCasesFolder()): readonly number[] {
  return readdirSync(folder)
    .filter((name) => /^\d{4}$/.test(name))
    .map(Number)
    .filter((year) => hasReferenceCases(year, folder))
    .sort((a, b) => a - b);
}

/**
 * The reference cases of a year, in the order of their identifiers. A year that the site shows has its cases (D5): the build stops
 * on a year without any, since every line item of the page would then say that nothing checks it.
 */
export function readReferenceCases(year: number, folder: string = referenceCasesFolder()): readonly ReferenceCase[] {
  const yearFolder = join(folder, String(year));
  const names = caseFiles(year, folder);
  if (names.length === 0) {
    throw new Error(`data/reference-cases/${year}/: no reference case for the year of the site.`);
  }
  return names
    .map((name) => [name, JSON.parse(readFileSync(join(yearFolder, name), "utf8")) as unknown] as const)
    .filter(([, json]) => !isOfAnOwner(json))
    .map(([name, json]) => readCase(`${year}/${name}`, json, year));
}

/**
 * Whether a case is that of an owner (task 5.19): the site sets those aside until task 5.21, which gives their lines property.* and
 * purchase.* their line item in src/method/postes.ts once the API serves it (task 5.20). The page then names them with the others.
 */
function isOfAnOwner(json: unknown): boolean {
  const household = (json as { readonly household?: { readonly housing?: unknown } } | null)?.household;
  return household?.housing === "owner";
}
