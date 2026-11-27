// The address of the API, from the environment, never written in the site.
//
// - At build time, API_URL: the API of the same commit that scripts/with-api.ts starts, or the one it was given (D8).
// - In the browser, PUBLIC_API_URL, written into the bundle when the site is built: the public address of the API, whose
//   CORS policy allows the origin of the site (task 4.3). The simulator (task 4.6) is its first reader.
import { createApiClient, type ApiClient } from "./client.ts";

/** The API that the build reads, at API_URL. */
export function buildApi(env: Readonly<Record<string, string | undefined>> = process.env): ApiClient {
  const url = env.API_URL;
  if (url === undefined || url === "") {
    throw new Error("API_URL is not set: build the site with pnpm build, which starts the API of this commit, or set API_URL to a running API.");
  }
  return createApiClient(url);
}

/** The API that a page calls from the browser, at PUBLIC_API_URL. */
export function browserApi(url: string | undefined = import.meta.env.PUBLIC_API_URL): ApiClient {
  if (url === undefined || url === "") {
    throw new Error("PUBLIC_API_URL is not set: give the public address of the API when the site is built.");
  }
  return createApiClient(url);
}
