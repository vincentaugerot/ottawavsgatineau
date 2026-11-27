// The end-to-end tests of the site (e2e/), run by scripts/e2e.ts, which serves the site at SITE_ORIGIN and the API of the same
// commit at API_URL. Chromium only: the site has no code of its own per browser.
import { defineConfig, devices } from "@playwright/test";

const origin = process.env.SITE_ORIGIN;
if (origin === undefined || origin === "") {
  throw new Error("SITE_ORIGIN is not set: run the end-to-end tests with pnpm e2e (scripts/e2e.ts).");
}

export default defineConfig({
  testDir: "e2e",
  fullyParallel: true,
  forbidOnly: process.env.CI !== undefined,
  retries: 0,
  reporter: process.env.CI === undefined ? "list" : [["list"], ["github"]],
  outputDir: "test-results",
  use: {
    baseURL: origin,
    locale: "fr-CA",
    timezoneId: "America/Toronto",
    trace: "retain-on-failure",
  },
  projects: [
    { name: "mobile", use: { ...devices["Desktop Chrome"], viewport: { width: 375, height: 812 } } },
    { name: "desktop", use: { ...devices["Desktop Chrome"], viewport: { width: 1440, height: 900 } } },
  ],
});
