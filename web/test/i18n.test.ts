import { describe, expect, it } from "vitest";
import en from "../src/i18n/en.json";
import fr from "../src/i18n/fr.json";
import { locales, messagesOf, pages, pathOf } from "../src/i18n/index.ts";

type Tree = { readonly [key: string]: string | Tree };

function keysOf(tree: Tree, prefix = ""): string[] {
  return Object.entries(tree).flatMap(([key, value]) => (typeof value === "string" ? [prefix + key] : keysOf(value, `${prefix}${key}.`)));
}

function textsOf(tree: Tree): string[] {
  return Object.values(tree).flatMap((value) => (typeof value === "string" ? [value] : textsOf(value)));
}

describe("the translation files", () => {
  it("have the same keys in every language", () => {
    expect(keysOf(en).sort()).toEqual(keysOf(fr).sort());
  });

  it("write no figure: every figure of a page comes from the API", () => {
    for (const locale of locales) {
      const { forms: _forms, ...texts } = messagesOf(locale);
      for (const text of textsOf(texts)) {
        expect(text, `${locale}: ${text}`).not.toMatch(/\d/);
      }
    }
  });

  // The only exception, decided by the maintainer on the mockup of the simulator (2026-11-27): the name of each form that a trace
  // follows, whose number is its name (« T1, annexe 8 »). The end-to-end tests check that every form of the archetypes has one.
  it("name each form of a trace by its code, the only texts with digits", () => {
    for (const locale of locales) {
      const forms = messagesOf(locale).forms as Readonly<Record<string, string>>;
      expect(Object.keys(forms).length).toBeGreaterThan(0);
      for (const [code, name] of Object.entries(forms)) {
        expect(code, locale).toMatch(/^[a-z0-9]+(-[a-z0-9]+)*$/);
        expect(name.trim(), `${locale}: ${code}`).not.toBe("");
      }
    }
  });

  it("write no empty text", () => {
    for (const locale of locales) {
      for (const text of textsOf(messagesOf(locale))) {
        expect(text.trim(), locale).not.toBe("");
      }
    }
  });

  it("say the notice of independence of the spec (section 6) on every page, in French as it is written", () => {
    expect(fr.notice).toBe(
      "Site indépendant, sans lien avec les gouvernements du Canada, de l’Ontario ou du Québec, ni les villes d’Ottawa et de Gatineau.",
    );
    expect(fr.footer.disclaimer).toBe("Estimation, pas un avis fiscal.");
  });
});

describe("the pages", () => {
  it("have a path under the prefix of each language", () => {
    for (const page of Object.keys(pages) as (keyof typeof pages)[]) {
      for (const locale of locales) {
        expect(pathOf(page, locale)).toMatch(new RegExp(`^/${locale}/([a-z0-9-]+/)*$`));
      }
    }
  });
});
