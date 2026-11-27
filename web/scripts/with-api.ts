// Runs a command with the API of the same commit at API_URL (D8): every figure of a prerendered page comes from it.
//
//   node scripts/with-api.ts <command> [arguments...]
//
// With API_URL already set, the command runs against that API as is. Otherwise the script builds the API of the solution
// (src/OttawaVsGatineau, Release), starts it on a free port of 127.0.0.1, without a database (D2) and in Production, waits
// until it serves its OpenAPI document, runs the command with API_URL set, then stops the API. The rate limit of the API is
// raised for the build alone, which sends its requests from one address. The exit code is the one of the command.
import { spawn, type ChildProcess } from "node:child_process";
import { createServer } from "node:net";
import { fileURLToPath } from "node:url";
import { documentPath } from "../src/api/document.ts";

const solution = fileURLToPath(new URL("../../", import.meta.url));
const project = "src/OttawaVsGatineau/OttawaVsGatineau.csproj";
const startTimeoutSeconds = 120;

const [command, ...args] = process.argv.slice(2);
if (command === undefined) {
  console.error("Usage: node scripts/with-api.ts <command> [arguments...]");
  process.exit(2);
}

process.exit(await main(command, args));

async function main(command: string, args: string[]): Promise<number> {
  const given = process.env.API_URL;
  if (given !== undefined && given !== "") {
    return run(command, args, { ...process.env, API_URL: given });
  }

  const build = await run("dotnet", ["build", project, "--configuration", "Release", "--nologo", "--verbosity", "quiet"], process.env, solution);
  if (build !== 0) {
    console.error("with-api: the API did not build.");
    return build;
  }

  const port = await freePort();
  const url = `http://127.0.0.1:${port}`;
  const api = spawn(
    "dotnet",
    ["run", "--project", project, "--configuration", "Release", "--no-build", "--no-launch-profile", "--", "--urls", url],
    {
      cwd: solution,
      detached: true,
      stdio: ["ignore", "ignore", "inherit"],
      env: {
        ...process.env,
        ASPNETCORE_ENVIRONMENT: "Production",
        DOTNET_ENVIRONMENT: "Production",
        RateLimiting__PermitLimit: "100000",
        DOTNET_NOLOGO: "true",
        DOTNET_CLI_TELEMETRY_OPTOUT: "true",
      },
    },
  );
  const stop = (): void => stopTree(api);
  process.on("SIGINT", () => { stop(); process.exit(130); });
  process.on("SIGTERM", () => { stop(); process.exit(143); });

  try {
    await waitUntilServing(url, api);
    console.log(`with-api: the API of this commit serves ${url}.`);
    return await run(command, args, { ...process.env, API_URL: url });
  } catch (error) {
    console.error(`with-api: ${(error as Error).message}`);
    return 1;
  } finally {
    stop();
  }
}

function run(command: string, args: string[], env: NodeJS.ProcessEnv, cwd?: string): Promise<number> {
  return new Promise((resolve) => {
    const child = spawn(command, args, { cwd, env, stdio: "inherit" });
    child.on("error", (error) => {
      console.error(`with-api: ${command}: ${error.message}`);
      resolve(1);
    });
    child.on("exit", (code, signal) => resolve(code ?? (signal === null ? 1 : 128)));
  });
}

function freePort(): Promise<number> {
  return new Promise((resolve, reject) => {
    const server = createServer();
    server.once("error", reject);
    server.listen(0, "127.0.0.1", () => {
      const address = server.address();
      const port = typeof address === "object" && address !== null ? address.port : 0;
      server.close(() => resolve(port));
    });
  });
}

async function waitUntilServing(url: string, api: ChildProcess): Promise<void> {
  const deadline = Date.now() + startTimeoutSeconds * 1000;
  while (Date.now() < deadline) {
    if (api.exitCode !== null) {
      throw new Error(`the API stopped at start with exit code ${api.exitCode}.`);
    }
    try {
      const response = await fetch(new URL(documentPath, url));
      if (response.ok) {
        return;
      }
    } catch {
      // Not listening yet.
    }
    await new Promise((resolve) => setTimeout(resolve, 250));
  }
  throw new Error(`the API did not serve ${documentPath} within ${startTimeoutSeconds} seconds.`);
}

// dotnet run starts the API as a child of its own: the API runs in a process group of its own, stopped as a whole.
function stopTree(api: ChildProcess): void {
  if (api.pid === undefined || api.exitCode !== null) {
    return;
  }
  try {
    process.kill(-api.pid, "SIGTERM");
  } catch {
    api.kill("SIGTERM");
  }
}
