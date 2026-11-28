// The rehearsal of a deployment (task 5.14), on this machine and in web.yml, before any deployment reaches Railway:
//
//   node scripts/rehearse-deployment.ts      (pnpm --dir web deployment:rehearse)
//
// It builds the two images that Railway runs, that of the API (Dockerfile of the solution) and that of the site (web/deploy/), from
// this commit; builds the site into dist-deployment/ against the API of this commit (scripts/api-process.ts), as web.yml builds it,
// with PUBLIC_API_URL at the container of the API; starts both containers with the settings of Railway (.railway/railway.ts), the
// site closed by a password of this run alone; then runs the verification after a deployment (scripts/verify-deployment.ts) on them,
// in Chromium too. The site answers at http://localhost:<port>, and http://127.0.0.1:<port> stands for another host, redirected to it.
// It removes the containers and their images, and exits with 1 when a check fails. It needs Docker.
import { randomBytes } from "node:crypto";
import { execFileSync } from "node:child_process";
import { cpSync, mkdtempSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { freePort, run, solution, startApi, type RunningApi } from "./api-process.ts";
import { verify } from "./verify-deployment.ts";

const web = fileURLToPath(new URL("../", import.meta.url));
const outDir = join(web, "dist-deployment");
const caddyImage = "caddy:2.10.2-alpine";
const startTimeoutSeconds = 60;

process.exit(await main());

async function main(): Promise<number> {
  const run_ = `ovg-rehearsal-${process.pid}`;
  const [sitePort, apiPort] = [await freePort(), await freePort()];
  const site = `http://localhost:${sitePort}`;
  const api = `http://localhost:${apiPort}`;
  const user = "apercu";
  const password = randomBytes(18).toString("base64url");
  const stage = mkdtempSync(join(tmpdir(), "ovg-site-"));
  let buildApi: RunningApi | undefined;
  const cleanup = (): void => {
    buildApi?.stop();
    for (const container of [`${run_}-site`, `${run_}-api`]) {
      quiet(["rm", "--force", container]);
    }
    for (const image of [`${run_}-site`, `${run_}-api`]) {
      quiet(["image", "rm", "--force", image]);
    }
    rmSync(stage, { recursive: true, force: true });
  };
  process.on("SIGINT", () => { cleanup(); process.exit(130); });
  process.on("SIGTERM", () => { cleanup(); process.exit(143); });

  try {
    console.log("rehearse-deployment: the image of the API.");
    await must(run("docker", ["build", "--quiet", "--tag", `${run_}-api`, solution], process.env), "the image of the API did not build.");
    await must(
      run("docker", [
        "run", "--detach", "--name", `${run_}-api`, "--publish", `127.0.0.1:${apiPort}:8080`,
        "--env", "PORT=8080", "--env", `Cors__AllowedOrigins__0=${site}`, "--env", "ForwardedHeaders__RailwayEdge=true",
        `${run_}-api`,
      ], process.env),
      "the container of the API did not start.",
    );

    console.log("rehearse-deployment: the site, built against the API of this commit, calling the container of the API.");
    buildApi = await startApi();
    await must(
      run("pnpm", ["exec", "astro", "build", "--outDir", outDir], { ...process.env, API_URL: buildApi.url, PUBLIC_API_URL: api, SITE_URL: site }, web),
      "the site did not build.",
    );
    buildApi.stop();
    buildApi = undefined;

    console.log("rehearse-deployment: the image of the site.");
    cpSync(join(web, "deploy"), stage, { recursive: true });
    cpSync(outDir, join(stage, "dist"), { recursive: true });
    await must(run("docker", ["build", "--quiet", "--tag", `${run_}-site`, stage], process.env), "the image of the site did not build.");
    const hash = execFileSync("docker", ["run", "--rm", caddyImage, "caddy", "hash-password", "--plaintext", password], { encoding: "utf8" }).trim();
    await must(
      run("docker", [
        "run", "--detach", "--name", `${run_}-site`, "--publish", `127.0.0.1:${sitePort}:8080`,
        "--env", "PORT=8080", "--env", "SITE_HOST=localhost", "--env", `SITE_ORIGIN=${site}`, "--env", `API_ORIGIN=${api}`,
        "--env", `SITE_USER=${user}`, "--env", `SITE_PASSWORD_HASH=${hash}`,
        `${run_}-site`,
      ], process.env),
      "the container of the site did not start.",
    );

    await waitForHealth(`${api}/health`, `${run_}-api`);
    await waitForHealth(`${site}/health`, `${run_}-site`);
    console.log(`rehearse-deployment: the site at ${site}, the API at ${api}.`);
    const passed = await verify({ site, api, user, password, otherOrigins: [`http://127.0.0.1:${sitePort}`] }, true);
    if (!passed) {
      for (const container of [`${run_}-site`, `${run_}-api`]) {
        console.error(`rehearse-deployment: the last lines of ${container}:`);
        quiet(["logs", "--tail", "20", container], "inherit");
      }
    }
    return passed ? 0 : 1;
  } catch (error) {
    console.error(`rehearse-deployment: ${(error as Error).message}`);
    return 1;
  } finally {
    cleanup();
  }
}

async function must(code: Promise<number>, failure: string): Promise<void> {
  if ((await code) !== 0) {
    throw new Error(failure);
  }
}

async function waitForHealth(url: string, container: string): Promise<void> {
  const deadline = Date.now() + startTimeoutSeconds * 1000;
  while (Date.now() < deadline) {
    try {
      if ((await fetch(url)).ok) {
        return;
      }
    } catch {
      // Not listening yet.
    }
    await new Promise((resolve) => setTimeout(resolve, 500));
  }
  quiet(["logs", "--tail", "20", container], "inherit");
  throw new Error(`${container} did not answer ${url} within ${startTimeoutSeconds} seconds.`);
}

function quiet(args: string[], stdio: "ignore" | "inherit" = "ignore"): void {
  try {
    execFileSync("docker", args, { stdio });
  } catch {
    // Already gone.
  }
}
