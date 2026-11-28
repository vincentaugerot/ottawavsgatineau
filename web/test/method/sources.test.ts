import { describe, expect, it } from "vitest";
import type { Schemas } from "../../src/api/client.ts";
import type { ReferenceCase } from "../../src/method/cases.ts";
import { sourcesOfYear, sourcesUsedBy } from "../../src/method/sources.ts";
import { points } from "../beyond-money/fixture.ts";

type Source = Schemas["SourceDto"];
type Citation = Source["citations"][number];

const citation = (year: number, path: string): Citation => ({
  file: `data/${year}/federal/payroll.json`,
  year,
  path,
  value: 0.0595,
  quote: "Le taux est de 5,95 %.",
  location: "Page 3",
  capture: `${year}-01-05-cra-taux`,
  recordedOn: `${year}-01-05`,
  interpretation: { level: 1, justification: "Lu tel quel." },
  verification: { status: "captured", by: "agent", on: `${year}-01-05`, note: null },
  validUntil: null,
  confidence: "to-confirm",
});

const source = (id: string, citations: Citation[]): Source => ({
  id,
  publisher: "Agence du revenu du Canada",
  title: id,
  url: `https://www.canada.ca/${id}`,
  authority: "A",
  authorityJustification: "L'agence qui l'administre.",
  language: "fr",
  citations,
});

const both = source("cra-taux", [citation(2026, "$.cpp.rate"), citation(2027, "$.cpp.rate")]);
const of2027 = source("cra-taux-2027", [citation(2027, "$.cpp.firstRate")]);
const form2025 = source("cra-t1-2025", []);
const form2026 = source("cra-t1-2026", []);
const research = source("schl-methode", []);
const oracle = source("cra-cdrp", []);
const registry = [both, of2027, form2025, form2026, research, oracle];

const caseOf = (year: number, forms: string[], oracles: string[]): ReferenceCase => ({
  id: "ottawa-single-55000",
  year,
  side: "ottawa",
  household: { description: "Un foyer." },
  worksheet: `docs/reference-cases/${year}/ottawa-single-55000.md`,
  forms: forms.map((id) => ({ id: "t1", source: id, capture: "c" })),
  lines: [],
  oracles: oracles.map((id) => ({ source: id, capture: "c", flow: "cra-pdoc", lines: [] })),
  verification: { status: "captured", by: "agent", on: `${year}-11-27` },
});

describe("the sources of the page of a year", () => {
  it("are the sources of every case and every point, their forms, their oracles and the citations of each rule", () => {
    const used = sourcesUsedBy([caseOf(2026, ["cra-t1-2025"], ["cra-cdrp"])], points);

    expect([...used].sort()).toEqual(["cra-cdrp", "cra-t1-2025", "ontario-loi"]);
  });

  it("keep the sources of the year with their citations of the year alone, in the order of the registry", () => {
    const shown = sourcesOfYear({
      registry,
      ofYear: [{ ...both, citations: [both.citations[0]!] }],
      usedInYear: new Set(["cra-t1-2025", "cra-cdrp"]),
      usedInOtherYears: new Set(["cra-t1-2026", "cra-cdrp"]),
    });

    expect(shown.map((item) => item.id)).toEqual(["cra-taux", "cra-t1-2025", "schl-methode", "cra-cdrp"]);
    expect(shown[0]!.citations.map((item) => item.year)).toEqual([2026]);
  });

  it("leave out a source of another year alone: its citations, or the form of a case of the year after", () => {
    const shown = sourcesOfYear({ registry, ofYear: [{ ...both, citations: [both.citations[0]!] }], usedInYear: new Set(), usedInOtherYears: new Set(["cra-t1-2026"]) });

    expect(shown.map((item) => item.id)).not.toContain("cra-taux-2027");
    expect(shown.map((item) => item.id)).not.toContain("cra-t1-2026");
  });

  it("keep a source that the year uses without the citations of another year", () => {
    const shown = sourcesOfYear({ registry, ofYear: [], usedInYear: new Set(["cra-taux-2027"]), usedInOtherYears: new Set() });

    expect(shown.find((item) => item.id === "cra-taux-2027")?.citations).toEqual([]);
  });

  it("are every source of the registry while it holds one year alone, as the page showed them before task 5.2", () => {
    const one = [source("cra-taux", [citation(2026, "$.cpp.rate")]), form2025, research];

    expect(sourcesOfYear({ registry: one, ofYear: [one[0]!], usedInYear: new Set(["cra-t1-2025"]), usedInOtherYears: new Set() })).toEqual(one);
  });

  it("stop the build on a source of the year that the registry does not have", () => {
    expect(() => sourcesOfYear({ registry: [], ofYear: [both], usedInYear: new Set(), usedInOtherYears: new Set() })).toThrow(/cra-taux not in GET \/sources/);
  });
});
