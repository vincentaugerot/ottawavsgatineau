// The end-to-end tests of the site (task 4.6), on the API of the same commit, as a browser reaches them:
//
//   node scripts/e2e.ts [arguments of playwright test...]
//
// It chooses the origin of the site, starts the API with that origin allowed by its CORS policy (scripts/api-process.ts), builds
// the site into dist-e2e/ with API_URL and PUBLIC_API_URL at that API, serves dist-e2e/ at the origin (scripts/site-server.ts, its
// page 404 at any unknown path, task 4.12), then runs Playwright
// (playwright.config.ts, e2e/), with SITE_ORIGIN and API_URL set. It stops the server and the API, and exits with the code of
// Playwright. dist/ is left as it is: its tests (pnpm test) read the build of pnpm build.
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import type { Server } from "node:http";
import { freePort, run, startApi, type RunningApi } from "./api-process.ts";
import { serveSite } from "./site-server.ts";

const web = fileURLToPath(new URL("../", import.meta.url));
const outDir = join(web, "dist-e2e");

process.exit(await main(process.argv.slice(2)));

async function main(args: string[]): Promise<number> {
  const port = await freePort();
  const origin = `http://127.0.0.1:${port}`;
  let api: RunningApi | undefined;
  let server: Server | undefined;
  const stop = (): void => {
    server?.close();
    api?.stop();
  };
  process.on("SIGINT", () => { stop(); process.exit(130); });
  process.on("SIGTERM", () => { stop(); process.exit(143); });

  try {
    api = await startApi({ Cors__AllowedOrigins__0: origin });
    console.log(`e2e: the API of this commit serves ${api.url}, for the site at ${origin}.`);
    const env = { ...process.env, API_URL: api.url, PUBLIC_API_URL: api.url };
    const built = await run("pnpm", ["exec", "astro", "build", "--outDir", outDir], env, web);
    if (built !== 0) {
      console.error("e2e: the site did not build.");
      return built;
    }
    server = await serveSite(outDir, port);
    return await run("pnpm", ["exec", "playwright", "test", ...args], { ...env, SITE_ORIGIN: origin }, web);
  } catch (error) {
    console.error(`e2e: ${(error as Error).message}`);
    return 1;
  } finally {
    stop();
  }
}
