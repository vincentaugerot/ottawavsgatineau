import { mkdtempSync, mkdirSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { describe, expect, it } from "vitest";
import { hasReferenceCases, readCase, readReferenceCases, referenceCaseYears, referenceCasesFolder } from "../../src/method/cases.ts";
import { posteOf } from "../../src/method/postes.ts";

const minimal = {
  id: "ottawa-single-55000",
  year: 2026,
  side: "ottawa",
  household: { description: "Un foyer." },
  worksheet: "docs/reference-cases/2026/ottawa-single-55000.md",
  forms: [],
  lines: [{ id: "federal.net-tax", amount: 1 }],
  oracles: [{ source: "cra-cdrp", capture: "c", flow: "cra-pdoc", lines: [{ label: "Impôt", amount: 1, add: ["federal.net-tax"], expected: 1, gap: 0 }] }],
  verification: { status: "captured", by: "agent", on: "2026-11-27" },
};

describe("the reference cases read at build time", () => {
  it("are those of data/reference-cases/ of the repository, each line under a line item of the page", () => {
    const folder = referenceCasesFolder();
    expect(folder.endsWith(join("data", "reference-cases"))).toBe(true);
    const cases = readReferenceCases(2026, folder);
    // The 52 cases of 2026 (task 4.1).
    expect(cases.length).toBeGreaterThanOrEqual(52);
    expect(cases.map((item) => item.id)).toEqual([...cases.map((item) => item.id)].sort());
    for (const item of cases) {
      expect(item.worksheet).toBe(`docs/reference-cases/2026/${item.id}.md`);
      for (const line of item.lines) {
        expect(posteOf(line.id), `${item.id}: ${line.id}`).toBeDefined();
      }
      for (const oracle of item.oracles) {
        for (const comparison of oracle.lines) {
          expect([...comparison.add, ...(comparison.subtract ?? [])].some((lineId) => posteOf(lineId) !== undefined), `${item.id}: ${comparison.label}`).toBe(true);
        }
      }
    }
  });

  it("stop the build on a year without any", () => {
    expect(() => readReferenceCases(1999)).toThrow(/data\/reference-cases\/1999\/: no reference case/);
  });

  it("stop the build on a file whose fields the page cannot read", () => {
    expect(readCase("2026/ottawa-single-55000.json", minimal, 2026).id).toBe("ottawa-single-55000");
    expect(() => readCase("2026/ottawa-single-30000.json", minimal, 2026)).toThrow(/2026\/ottawa-single-30000.json: its id and year/);
    expect(() => readCase("2026/ottawa-single-55000.json", { ...minimal, side: "chelsea" }, 2026)).toThrow(/side « chelsea »/);
    expect(() => readCase("2026/ottawa-single-55000.json", { ...minimal, oracles: {} }, 2026)).toThrow(/are not lists/);
    const comparison = { label: "Impôt", amount: "1", add: [], expected: 1, gap: 0 };
    expect(() => readCase("2026/ottawa-single-55000.json", { ...minimal, oracles: [{ ...minimal.oracles[0], lines: [comparison] }] }, 2026)).toThrow(/« Impôt » of the oracle cra-cdrp is incomplete/);
  });

  it("are found from a folder below the repository", () => {
    const root = mkdtempSync(join(tmpdir(), "cases-"));
    mkdirSync(join(root, "data", "reference-cases", "2026"), { recursive: true });
    mkdirSync(join(root, "web", "src"), { recursive: true });
    writeFileSync(join(root, "data", "reference-cases", "2026", "ottawa-single-55000.json"), JSON.stringify(minimal));
    const folder = referenceCasesFolder(join(root, "web", "src"));
    expect(readReferenceCases(2026, folder).map((item) => item.id)).toEqual(["ottawa-single-55000"]);
  });

  it("read the cases of an owner with the others, since task 5.21 gives their lines their line items", () => {
    const root = mkdtempSync(join(tmpdir(), "owner-cases-"));
    const folder = join(root, "data", "reference-cases");
    mkdirSync(join(folder, "2026"), { recursive: true });
    writeFileSync(join(folder, "2026", "ottawa-single-55000.json"), JSON.stringify({ ...minimal, household: { description: "Un foyer.", housing: "tenant" } }));
    const owner = { ...minimal, id: "ottawa-owner-single-55000", worksheet: "docs/reference-cases/2026/ottawa-owner-single-55000.md", household: { description: "Un propriétaire.", housing: "owner" }, lines: [{ id: "property.total", amount: 1 }] };
    writeFileSync(join(folder, "2026", "ottawa-owner-single-55000.json"), JSON.stringify(owner));

    expect(readReferenceCases(2026, folder).map((item) => item.id)).toEqual(["ottawa-owner-single-55000", "ottawa-single-55000"]);
    expect(readReferenceCases(2026).filter((item) => item.id.includes("-owner-"))).toHaveLength(6);
  });

  it("tell which years hold cases: a folder with at least one case, the year of the site needing its own (task 5.2)", () => {
    const root = mkdtempSync(join(tmpdir(), "case-years-"));
    const folder = join(root, "data", "reference-cases");
    mkdirSync(join(folder, "2026"), { recursive: true });
    mkdirSync(join(folder, "2027"), { recursive: true });
    mkdirSync(join(folder, "notes"), { recursive: true });
    writeFileSync(join(folder, "2026", "ottawa-single-55000.json"), JSON.stringify(minimal));
    writeFileSync(join(folder, "2027", "README.md"), "Les cas de 2027 viendront.");
    writeFileSync(join(folder, "notes", "a.json"), "{}");

    expect(hasReferenceCases(2026, folder)).toBe(true);
    expect(hasReferenceCases(2027, folder)).toBe(false);
    expect(hasReferenceCases(2028, folder)).toBe(false);
    expect(referenceCaseYears(folder)).toEqual([2026]);
    expect(hasReferenceCases(2026)).toBe(true);
    expect(referenceCaseYears()).toContain(2026);
  });
});
