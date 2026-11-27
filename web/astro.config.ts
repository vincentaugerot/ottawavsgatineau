// The site is prerendered (D8): every page is a file of dist/, built from the API of the same commit (scripts/with-api.ts).
import { defineConfig } from "astro/config";
import { defaultLocale, locales } from "./src/i18n/locales.ts";

export default defineConfig({
  // The address of the site for its canonical and hreflang links: the domain of D9 until phase 5 deploys it, or SITE_URL.
  site: process.env.SITE_URL ?? "https://ottawavsgatineau.com",
  output: "static",
  trailingSlash: "always",
  build: { format: "directory" },
  // French first under /fr/, the structure of /en/ from the start; the root leads to /fr/ (src/pages/index.astro).
  i18n: {
    locales: [...locales],
    defaultLocale,
    routing: { prefixDefaultLocale: true, redirectToDefaultLocale: false },
  },
  // No request to a third party: no prefetch nor telemetry script, the fonts served by the site.
  prefetch: false,
  devToolbar: { enabled: false },
});
