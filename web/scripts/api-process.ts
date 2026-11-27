// Starts the API of the same commit and stops it: built from src/OttawaVsGatineau (Release), started on a free port of
// 127.0.0.1, in Production and without a database (D2), its rate limits, of the reads and of the writes, raised for one client that
// sends every request from one address. scripts/with-api.ts runs a command against it (the build), scripts/e2e.ts the end-to-end
// tests, which also give it the origin of the site they serve (CORS of task 4.3).
import { spawn, type ChildProcess } from "node:child_process";
import { createServer } from "node:net";
import { fileURLToPath } from "node:url";
import { documentPath } from "../src/api/document.ts";

export const solution = fileURLToPath(new URL("../../", import.meta.url));
const project = "src/OttawaVsGatineau/OttawaVsGatineau.csproj";
const startTimeoutSeconds = 120;

export interface RunningApi {
  readonly url: string;
  stop(): void;
}

/** Runs a command and resolves its exit code. */
export function run(command: string, args: readonly string[], env: NodeJS.ProcessEnv, cwd?: string): Promise<number> {
  return new Promise((resolve) => {
    const child = spawn(command, args, { cwd, env, stdio: "inherit" });
    child.on("error", (error) => {
      console.error(`${command}: ${error.message}`);
      resolve(1);
    });
    child.on("exit", (code, signal) => resolve(code ?? (signal === null ? 1 : 128)));
  });
}

/** A port of 127.0.0.1 that no process listens on. */
export function freePort(): Promise<number> {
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

/**
 * Builds and starts the API, and resolves once it serves its OpenAPI document. `env` adds to its environment, such as the
 * allowed origins of its CORS policy (`Cors__AllowedOrigins__0`).
 */
export async function startApi(env: Readonly<Record<string, string>> = {}): Promise<RunningApi> {
  const build = await run("dotnet", ["build", project, "--configuration", "Release", "--nologo", "--verbosity", "quiet"], process.env, solution);
  if (build !== 0) {
    throw new Error("the API did not build.");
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
        RateLimiting__WritePermitLimit: "100000",
        DOTNET_NOLOGO: "true",
        DOTNET_CLI_TELEMETRY_OPTOUT: "true",
        ...env,
      },
    },
  );
  const stop = (): void => stopTree(api);
  try {
    await waitUntilServing(url, api);
  } catch (error) {
    stop();
    throw error;
  }
  return { url, stop };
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
