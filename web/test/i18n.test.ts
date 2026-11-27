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
      for (const text of textsOf(messagesOf(locale))) {
        expect(text, `${locale}: ${text}`).not.toMatch(/\d/);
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
