// Runs a command with the API of the same commit at API_URL (D8): every figure of a prerendered page comes from it.
//
//   node scripts/with-api.ts <command> [arguments...]
//
// With API_URL already set, the command runs against that API as is. Otherwise the script builds the API of the solution,
// starts it without a database (D2) and in Production (scripts/api-process.ts), runs the command with API_URL set, then stops the
// API. The rate limit of the API is raised for the build alone, which sends its requests from one address. The exit code is the
// one of the command.
import { run, startApi } from "./api-process.ts";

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

  let api;
  try {
    api = await startApi();
  } catch (error) {
    console.error(`with-api: ${(error as Error).message}`);
    return 1;
  }
  const stop = api.stop;
  process.on("SIGINT", () => { stop(); process.exit(130); });
  process.on("SIGTERM", () => { stop(); process.exit(143); });
  try {
    console.log(`with-api: the API of this commit serves ${api.url}.`);
    return await run(command, args, { ...process.env, API_URL: api.url });
  } finally {
    stop();
  }
}
