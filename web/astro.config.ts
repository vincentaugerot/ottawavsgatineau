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
  // No prefetch nor telemetry script, the fonts served by the site: the script of src/seo/audience.ts is the only third-party request.
  prefetch: false,
  devToolbar: { enabled: false },
  vite: {
    build: {
      // A script of a component is always a file of _astro/, never inlined into its page however small: the content security
      // policy of the server (web/deploy/Caddyfile, task 5.14) runs the scripts of the site alone, and no inline one. Any other
      // asset, a style sheet included, keeps the limit of Vite (undefined).
      assetsInlineLimit: (file: string) => (file.endsWith(".js") ? false : undefined),
    },
  },
});
