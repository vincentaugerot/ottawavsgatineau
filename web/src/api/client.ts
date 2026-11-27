// The client of the API, the same at build time and in the browser: only its address changes (see address.ts).
// Its paths, parameters and responses are the types generated from the OpenAPI document (schema.ts, D7). The 400 of the
// validation and the 429 of the rate limit are not in the document, which only declares the 200 (task 4.3): they are typed here.
import type { components, paths } from "./schema.ts";

export type Schemas = components["schemas"];

/** The paths that the API serves with GET, the only method it has. */
export type GetPath = { [P in keyof paths]: paths[P] extends { get: object } ? P : never }[keyof paths];

type Operation<P extends GetPath> = paths[P]["get"];

/** The query string parameters of a path, named as the API reads them. */
export type QueryOf<P extends GetPath> = NonNullable<Operation<P>["parameters"]["query"]>;

/** The body of the 200 of a path. */
export type ResponseOf<P extends GetPath> = Operation<P>["responses"][200]["content"]["application/json"];

/** A query string value: a list repeats its parameter (child, car), in its order. */
export type QueryValue = string | number | boolean | readonly (string | number)[] | undefined;

/**
 * What the API answers: its 200, or the errors of its validation by parameter (`income`, `child[1]`), as the site shows
 * them next to their field, or the seconds to wait after its rate limit.
 */
export type ApiResult<T> =
  | { readonly ok: true; readonly data: T }
  | { readonly ok: false; readonly status: 400; readonly errors: Readonly<Record<string, readonly string[]>> }
  | { readonly ok: false; readonly status: 429; readonly retryAfterSeconds: number | undefined };

/** An answer of the API that is neither its 200, nor its 400, nor its 429, or a body that is not its JSON. */
export class ApiError extends Error {
  readonly status: number | undefined;

  constructor(message: string, status: number | undefined) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

/** Writes a query string in the order of its parameters, a list as its parameter repeated, leaving out what is undefined. */
export function queryString(query: Readonly<Record<string, QueryValue>>): string {
  const search = new URLSearchParams();
  for (const [name, value] of Object.entries(query)) {
    if (value === undefined) {
      continue;
    }
    if (Array.isArray(value)) {
      for (const item of value as readonly (string | number)[]) {
        search.append(name, String(item));
      }
    } else {
      search.append(name, String(value));
    }
  }
  return search.toString();
}

export interface ApiClient {
  /**
   * GET of a path with its parameters, or with a query string as the API writes it, such as the `query` of a household
   * archetype, read as is.
   */
  get<P extends GetPath>(path: P, query?: QueryOf<P> | string): Promise<ApiResult<ResponseOf<P>>>;
  /** The same GET, whose 200 alone is an answer: a 400 or a 429 throws, as a build that cannot go on. */
  require<P extends GetPath>(path: P, query?: QueryOf<P> | string): Promise<ResponseOf<P>>;
}

export function createApiClient(baseUrl: string, fetchImpl: typeof fetch = fetch): ApiClient {
  const base = new URL(baseUrl);
  const urlOf = (path: string, query: object | string | undefined): URL => {
    const url = new URL(path, base);
    url.search = typeof query === "string" ? query.replace(/^\?/, "") : queryString((query ?? {}) as Record<string, QueryValue>);
    return url;
  };

  const get = async <P extends GetPath>(path: P, query?: QueryOf<P> | string): Promise<ApiResult<ResponseOf<P>>> => {
    const url = urlOf(path, query);
    let response: Response;
    try {
      response = await fetchImpl(url, { headers: { Accept: "application/json" } });
    } catch (error) {
      throw new ApiError(`GET ${url.pathname}${url.search}: the API did not answer (${(error as Error).message}).`, undefined);
    }
    if (response.status === 429) {
      const retryAfter = Number.parseInt(response.headers.get("Retry-After") ?? "", 10);
      return { ok: false, status: 429, retryAfterSeconds: Number.isNaN(retryAfter) ? undefined : retryAfter };
    }
    const body = await readJson(response, url);
    if (response.status === 400) {
      return { ok: false, status: 400, errors: validationErrorsOf(body) };
    }
    if (!response.ok) {
      throw new ApiError(`GET ${url.pathname}${url.search}: the API answered ${response.status}.`, response.status);
    }
    return { ok: true, data: body as ResponseOf<P> };
  };

  return {
    get,
    async require(path, query) {
      const result = await get(path, query);
      if (result.ok) {
        return result.data;
      }
      const detail = result.status === 400 ? JSON.stringify(result.errors) : "rate limited";
      throw new ApiError(`GET ${path}: the API answered ${result.status}, ${detail}.`, result.status);
    },
  };
}

async function readJson(response: Response, url: URL): Promise<unknown> {
  try {
    return await response.json();
  } catch {
    throw new ApiError(`GET ${url.pathname}${url.search}: the answer ${response.status} is not JSON.`, response.status);
  }
}

// The 400 of the API is a problem details whose errors name each parameter at fault (HttpValidationProblemDetails).
function validationErrorsOf(body: unknown): Record<string, readonly string[]> {
  const errors = (body as { errors?: unknown } | null)?.errors;
  if (typeof errors !== "object" || errors === null) {
    return {};
  }
  const result: Record<string, readonly string[]> = {};
  for (const [name, messages] of Object.entries(errors)) {
    result[name] = Array.isArray(messages) ? messages.map(String) : [String(messages)];
  }
  return result;
}
