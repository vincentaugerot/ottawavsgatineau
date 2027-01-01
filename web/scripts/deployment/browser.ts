// The verification of a deployment in Chromium (task 5.14): what the HTTP checks cannot see. Each kind of page loads without a single
// violation of its content security policy (a script, a style or a request that the policy of web/deploy/Caddyfile refuses fails in
// the browser alone, silently), and the simulator of the home page computes the first household type through the API of the
// deployment, whose origin the policy and CORS allow.
import { chromium } from "@playwright/test";
import { audienceOrigin } from "../../src/seo/audience.ts";
import type { CheckResult, Deployment } from "./checks.ts";

/** Opens each page in Chromium, and the home page with the query of its first household type. */
export async function verifyInBrowser(deployment: Deployment, paths: readonly string[]): Promise<CheckResult[]> {
  const results: CheckResult[] = [];
  const browser = await chromium.launch({ args: ["--no-sandbox"] });
  try {
    const context = await browser.newContext();
    // Every violation of the policy, as the browser reports it to the page, kept until the check reads it.
    await context.addInitScript(() => {
      const violations: string[] = [];
      (window as unknown as { cspViolations: string[] }).cspViolations = violations;
      document.addEventListener("securitypolicyviolation", (event) => violations.push(`${event.effectiveDirective} refused ${event.blockedURI || "inline"}`));
    });
    // The visits of this verification are not those of a reader: they stop here, once the policy has let them out.
    await context.route((url) => url.origin === audienceOrigin && !url.pathname.endsWith(".js"), (route) => route.abort());
    const page = await context.newPage();
    const violations = async (): Promise<string[]> => page.evaluate(() => (window as unknown as { cspViolations: string[] }).cspViolations);

    for (const path of paths) {
      try {
        const response = await page.goto(new URL(path, deployment.site).href, { waitUntil: "load" });
        const refused = await violations();
        if (response?.status() !== 200 && response?.status() !== 404) {
          throw new Error(`Status ${response?.status() ?? "none"}.`);
        }
        if (refused.length > 0) {
          throw new Error(`The content security policy refused: ${refused.join("; ")}.`);
        }
        results.push({ name: `browser: ${path} without a violation of its policy`, ok: true, detail: "none" });
      } catch (error) {
        results.push({ name: `browser: ${path} without a violation of its policy`, ok: false, detail: message(error) });
      }
    }

    try {
      await page.goto(new URL("/fr/", deployment.site).href, { waitUntil: "load" });
      const query = await page.evaluate(() => {
        const data = JSON.parse(document.querySelector("[data-simulator-data]")?.textContent ?? "{}") as { archetypes?: { query: string }[] };
        return data.archetypes?.[0]?.query;
      });
      if (query === undefined) {
        throw new Error("The home page holds no household type.");
      }
      const answer = page.waitForResponse((response) => response.url().startsWith(new URL("/comparisons?", deployment.api).href), { timeout: 30_000 });
      await page.goto(new URL(`/fr/?${query}`, deployment.site).href, { waitUntil: "load" });
      const response = await answer;
      if (response.status() !== 200) {
        throw new Error(`GET /comparisons answered ${response.status()}.`);
      }
      const refused = await violations();
      if (refused.length > 0) {
        throw new Error(`The content security policy refused: ${refused.join("; ")}.`);
      }
      results.push({ name: "browser: the simulator computes through the API", ok: true, detail: `/fr/?${query}` });
    } catch (error) {
      results.push({ name: "browser: the simulator computes through the API", ok: false, detail: message(error) });
    }
  } finally {
    await browser.close();
  }
  return results;
}

function message(error: unknown): string {
  return error instanceof Error ? error.message.split("\n")[0] ?? error.message : String(error);
}
