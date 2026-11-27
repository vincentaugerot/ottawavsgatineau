// The languages of the site (D8, D10): French first, under /fr/; English has its structure (routes, translation file,
// hreflang) from the start and its content after the launch. Until then its pages are not to be indexed.
export const locales = ["fr", "en"] as const;

export type Locale = (typeof locales)[number];

export const defaultLocale: Locale = "fr";

/** Whether the pages of a language are filled and may be indexed. */
export const published: Readonly<Record<Locale, boolean>> = { fr: true, en: false };
