// Points beyond money as GET /sources/beyond-money serves them, written for the tests of the page (task 4.9): one point with a
// rule on each side, one with a rule of both sides, and texts to escape.
import type { BeyondMoneyPoint } from "../../src/beyond-money/data.ts";

type Citation = NonNullable<BeyondMoneyPoint["bothSides"]>["citations"][number];

export const citation = (quote: string, confidence: string, extra: Partial<Citation> = {}): Citation => ({
  source: { id: "ontario-loi", publisher: "Gouvernement de l’Ontario", title: "Loi <de 2006>", url: "https://www.ontario.ca/fr", authority: "A" },
  quote,
  location: "Article 120",
  capture: "2026-11-27-ontario-loi",
  recordedOn: "2026-11-27",
  interpretation: { level: 1, justification: "Lu tel quel." },
  verification: { status: "captured", by: "agent", on: "2026-11-27" },
  confidence,
  ...extra,
});

export const points: BeyondMoneyPoint[] = [
  {
    id: "rent-increases",
    title: "L’encadrement des loyers",
    recordedOn: "2026-11-27",
    ottawa: { rule: "Une règle d’Ottawa.", citations: [citation("Le taux légal.", "to-confirm"), citation("Une autre phrase.", "official", { validUntil: "2026-12-31" })] },
    gatineau: {
      rule: "Une règle de Gatineau.",
      citations: [citation("Le Tribunal.", "estimate", { interpretation: { level: 3, justification: "Une lecture <prudente>." }, verification: { status: "reviewed", by: "maintainer", on: "2026-11-28" } })],
    },
    newcomer: "Ce que cela change & pourquoi.",
  },
  {
    id: "bridges-and-commute",
    title: "Les ponts et le trajet",
    recordedOn: "2026-11-26",
    bothSides: { rule: "Une règle des deux côtés.", citations: [citation("Cinq ponts.", "to-confirm")] },
    newcomer: "Traverser la rivière.",
  },
];
