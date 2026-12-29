// The Lighthouse measure of the site in mobile mode (task 4.12), on the API of the same commit, as a visitor on a phone reaches it:
//
//   node scripts/lighthouse.ts
//
// It chooses the origin of the site, starts the API with that origin allowed by its CORS policy (scripts/api-process.ts), builds
// the site into dist-lighthouse/ with API_URL and PUBLIC_API_URL at that API, so that the island of the simulator calls it as in
// production, serves it compressed (scripts/site-server.ts), then runs Lighthouse, in its mobile mode (a mid-range phone on a slow
// 4G network, simulated), in the Chromium of Playwright, on the heaviest page of each kind (perf/weights.ts), three times, keeping
// the median run as Lighthouse computes it (computeMedianRun: one slow or fast sample, on a busy machine, decides nothing). Each must hold
// the budget of its kind (perf/budgets.ts): its performance score, its largest contentful paint, its total blocking time, its
// cumulative layout shift, and a score of 100 in accessibility, in best practices and in SEO, but for the audit that a page kept out
// of the indexing fails (D9: the page 404 and the pages of a language not yet published). It prints what each page measures, writes
// the reports in lighthouse-results/, and exits with 1 when a budget does not hold.
import { mkdirSync, writeFileSync } from "node:fs";
import type { Server } from "node:http";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { chromium, type Browser } from "@playwright/test";
import lighthouse, { type RunnerResult } from "lighthouse";
import { computeMedianRun } from "lighthouse/core/lib/median-run.js";
import { budgets, closedIndexingAudits, type LighthouseBudget } from "../perf/budgets.ts";
import { pageKinds, type PageKind } from "../perf/kinds.ts";
import { pageWeights } from "../perf/weights.ts";
import { freePort, run, startApi, type RunningApi } from "./api-process.ts";
import { serveSite } from "./site-server.ts";

const web = fileURLToPath(new URL("../", import.meta.url));
const outDir = join(web, "dist-lighthouse");
const reports = join(web, "lighthouse-results");
const categories = ["performance", "accessibility", "best-practices", "seo"] as const;
/** The runs of each page, of which the median one is checked: the number that Lighthouse advises against its variance. */
const runsPerPage = 3;

process.exit(await main());

async function main(): Promise<number> {
  const port = await freePort();
  const origin = `http://127.0.0.1:${port}`;
  let api: RunningApi | undefined;
  let server: Server | undefined;
  let browser: Browser | undefined;
  const stop = (): void => {
    server?.close();
    api?.stop();
  };
  process.on("SIGINT", () => { stop(); process.exit(130); });
  process.on("SIGTERM", () => { stop(); process.exit(143); });

  try {
    api = await startApi({ Cors__AllowedOrigins__0: origin });
    console.log(`lighthouse: the API of this commit serves ${api.url}, for the site at ${origin}.`);
    const env = { ...process.env, API_URL: api.url, PUBLIC_API_URL: api.url };
    const built = await run("pnpm", ["exec", "astro", "build", "--outDir", outDir], env, web);
    if (built !== 0) {
      console.error("lighthouse: the site did not build.");
      return 1;
    }
    server = await serveSite(outDir, port);

    const weights = pageWeights(outDir);
    const targets = pageKinds
      .map((kind) => ({ kind, budget: budgets[kind].lighthouse, page: weights.filter((weight) => weight.kind === kind).sort((a, b) => b.total - a.total)[0] }))
      .filter((target): target is { kind: PageKind; budget: LighthouseBudget; page: NonNullable<typeof target.page> } => target.budget !== undefined && target.page !== undefined);

    const debuggingPort = await freePort();
    browser = await chromium.launch({ channel: "chromium", args: [`--remote-debugging-port=${debuggingPort}`] });
    mkdirSync(reports, { recursive: true });

    const failures: string[] = [];
    for (const { kind, budget, page } of targets) {
      const runs: RunnerResult["lhr"][] = [];
      for (let run = 0; run < runsPerPage; run += 1) {
        const result = await lighthouse(new URL(page.path, origin).href, { port: debuggingPort, output: "json", logLevel: "error", onlyCategories: [...categories] });
        if (result !== undefined) {
          runs.push(result.lhr);
        }
      }
      const broken = runs.find((run) => run.runtimeError !== undefined);
      if (runs.length < runsPerPage || broken !== undefined) {
        failures.push(`${page.path}: ${broken?.runtimeError === undefined ? "Lighthouse gave no result" : `${broken.runtimeError.code}, ${broken.runtimeError.message}`}.`);
        continue;
      }
      // Its declaration names the global type of Lighthouse, which this project does not load: the same report.
      const lhr: RunnerResult["lhr"] = computeMedianRun(runs);
      writeFileSync(join(reports, `${kind}.json`), JSON.stringify(lhr, null, 2));
      const measured = {
        performance: Math.round((lhr.categories.performance?.score ?? 0) * 100),
        lcp: lhr.audits["largest-contentful-paint"]?.numericValue ?? Number.POSITIVE_INFINITY,
        tbt: lhr.audits["total-blocking-time"]?.numericValue ?? Number.POSITIVE_INFINITY,
        cls: lhr.audits["cumulative-layout-shift"]?.numericValue ?? Number.POSITIVE_INFINITY,
        bytes: lhr.audits["total-byte-weight"]?.numericValue ?? Number.POSITIVE_INFINITY,
      };
      console.log(
        `lighthouse: ${kind.padEnd(14)} ${page.path.padEnd(62)} median of ${runsPerPage}: performance ${measured.performance}, LCP ${Math.round(measured.lcp)} ms, TBT ${Math.round(measured.tbt)} ms, CLS ${measured.cls.toFixed(3)}, ${Math.round(measured.bytes / 1024)} KiB transferred`,
      );
      const fail = (what: string): void => { failures.push(`${page.path} (${kind}): ${what}`); };
      if (measured.performance < budget.performance) fail(`performance ${measured.performance}, under its budget of ${budget.performance}`);
      if (measured.lcp > budget.largestContentfulPaintMs) fail(`largest contentful paint ${Math.round(measured.lcp)} ms, over its budget of ${budget.largestContentfulPaintMs} ms`);
      if (measured.tbt > budget.totalBlockingTimeMs) fail(`total blocking time ${Math.round(measured.tbt)} ms, over its budget of ${budget.totalBlockingTimeMs} ms`);
      if (measured.cls > budget.cumulativeLayoutShift) fail(`cumulative layout shift ${measured.cls.toFixed(3)}, over its budget of ${budget.cumulativeLayoutShift}`);
      for (const category of categories.filter((name) => name !== "performance")) {
        const failed = (lhr.categories[category]?.auditRefs ?? [])
          .filter((ref) => ref.weight > 0 && !closedIndexingAudits(kind).includes(ref.id))
          .map((ref) => lhr.audits[ref.id])
          .filter((audit) => audit !== undefined && audit.score !== null && audit.score < 1);
        for (const audit of failed) {
          fail(`${category}: ${audit?.id}, ${audit?.title}`);
        }
      }
    }

    if (failures.length > 0) {
      console.error(`lighthouse: ${failures.length} budget(s) not held:\n${failures.map((failure) => `  - ${failure}`).join("\n")}`);
      return 1;
    }
    console.log(`lighthouse: ${targets.length} pages, each within the budget of its kind; the reports are in lighthouse-results/.`);
    return 0;
  } catch (error) {
    console.error(`lighthouse: ${(error as Error).message}`);
    return 1;
  } finally {
    await browser?.close();
    stop();
  }
}
